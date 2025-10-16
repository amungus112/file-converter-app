using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using ConversionPipeline.Core.Abstractions;
using ConversionPipeline.Core.FileSystem;
using ConversionPipeline.Core.Validation;
using Serilog;

namespace ConversionPipeline.Core.Services;

/// <summary>
/// Manages queueing, batching, execution, and cancellation of conversion jobs.
/// </summary>
public sealed class ConversionJobService : IAsyncDisposable
{
    private static readonly IReadOnlyDictionary<ConversionStage, (double Start, double Span)> StageSegments =
        new Dictionary<ConversionStage, (double, double)>
        {
            [ConversionStage.Queued] = (0, 0),
            [ConversionStage.Validating] = (5, 10),
            [ConversionStage.PreparingBatch] = (15, 15),
            [ConversionStage.Executing] = (30, 60),
            [ConversionStage.Finalizing] = (90, 9),
            [ConversionStage.Completed] = (100, 0),
            [ConversionStage.Failed] = (100, 0),
            [ConversionStage.Cancelled] = (100, 0)
        };

    private readonly IConversionEngine _engine;
    private readonly ConversionRequestValidator _validator;
    private readonly ConversionJobServiceOptions _options;
    private readonly ILogger _logger;
    private readonly Channel<ConversionJob> _channel;
    private readonly CancellationTokenSource _shutdown;
    private readonly Task _processingTask;
    private readonly ConcurrentDictionary<string, byte> _deduplicationKeys = new(StringComparer.OrdinalIgnoreCase);

    public ConversionJobService(
        IConversionEngine engine,
        IFileSystem fileSystem,
        ILogger logger,
        ConversionJobServiceOptions? options = null)
        : this(engine, CreateValidator(fileSystem, options), logger, options)
    {
    }

    public ConversionJobService(
        IConversionEngine engine,
        ConversionRequestValidator validator,
        ILogger logger,
        ConversionJobServiceOptions? options = null)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options ?? new ConversionJobServiceOptions();

        if (_options.BatchSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ConversionJobServiceOptions.BatchSize), "Batch size must be greater than zero.");
        }

        if (_options.MaxRetries < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ConversionJobServiceOptions.MaxRetries), "Max retries cannot be negative.");
        }

        if (_options.BatchFlushInterval < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(ConversionJobServiceOptions.BatchFlushInterval), "Batch flush interval must be non-negative.");
        }

        if (_options.RetryBackoff < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(ConversionJobServiceOptions.RetryBackoff), "Retry backoff must be non-negative.");
        }

        _shutdown = new CancellationTokenSource();
        _channel = Channel.CreateUnbounded<ConversionJob>(new UnboundedChannelOptions
        {
            AllowSynchronousContinuations = false,
            SingleReader = true,
            SingleWriter = false
        });

        _processingTask = Task.Run(ProcessQueueAsync, CancellationToken.None);
    }

    private static ConversionRequestValidator CreateValidator(IFileSystem fileSystem, ConversionJobServiceOptions? options)
    {
        ArgumentNullException.ThrowIfNull(fileSystem);
        return new ConversionRequestValidator(fileSystem, options?.UnsupportedConversions);
    }

    public async Task<ConversionJobHandle> ScheduleAsync(
        ConversionRequest request,
        IProgress<ConversionProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(request);

        var deduplicationKey = request.BuildDeduplicationKey();
        var duplicateExists = _deduplicationKeys.ContainsKey(deduplicationKey);

        var validationResult = _validator.Validate(request, duplicateExists);
        if (!validationResult.IsValid)
        {
            throw new ConversionValidationException(validationResult.Errors);
        }

        if (!_deduplicationKeys.TryAdd(deduplicationKey, 0))
        {
            throw new ConversionValidationException(new[] { "An identical conversion request is already queued or running." });
        }

        var jobCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _shutdown.Token);
        var job = new ConversionJob(request, progress, jobCts, deduplicationKey);

        ReportStage(job, ConversionStage.Queued, 0, "Job queued.");

        try
        {
            await _channel.Writer.WriteAsync(job, cancellationToken);
        }
        catch
        {
            jobCts.Cancel();
            jobCts.Dispose();
            _deduplicationKeys.TryRemove(deduplicationKey, out _);
            throw;
        }

        return new ConversionJobHandle(job.Id, job.Completion, job.Cancel);
    }

    public async ValueTask DisposeAsync()
    {
        _shutdown.Cancel();
        _channel.Writer.TryComplete();
        try
        {
            await _processingTask.ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // Ignored: service is shutting down.
        }
        finally
        {
            _shutdown.Dispose();
        }
    }

    private async Task ProcessQueueAsync()
    {
        try
        {
            var reader = _channel.Reader;
            while (await reader.WaitToReadAsync(_shutdown.Token).ConfigureAwait(false))
            {
                var batch = await ReadBatchAsync(reader, _shutdown.Token).ConfigureAwait(false);
                if (batch.Count == 0)
                {
                    continue;
                }

                await ProcessBatchAsync(batch).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Swallow: triggered when service is disposed or shutdown.
        }
        finally
        {
            DrainPendingJobs();
        }
    }

    private async Task<IReadOnlyList<ConversionJob>> ReadBatchAsync(ChannelReader<ConversionJob> reader, CancellationToken cancellationToken)
    {
        var batch = new List<ConversionJob>(_options.BatchSize);
        var firstJob = await reader.ReadAsync(cancellationToken).ConfigureAwait(false);
        batch.Add(firstJob);

        if (_options.BatchSize == 1)
        {
            return batch;
        }

        var flushInterval = _options.BatchFlushInterval;
        Task? flushDelayTask = flushInterval > TimeSpan.Zero
            ? Task.Delay(flushInterval, cancellationToken)
            : null;

        while (batch.Count < _options.BatchSize)
        {
            if (reader.TryRead(out var nextJob))
            {
                batch.Add(nextJob);
                continue;
            }

            if (flushDelayTask is null)
            {
                break;
            }

            var waitToReadTask = reader.WaitToReadAsync(cancellationToken).AsTask();

            Task completedTask;
            try
            {
                completedTask = await Task.WhenAny(flushDelayTask, waitToReadTask).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            if (completedTask == waitToReadTask)
            {
                if (reader.TryRead(out nextJob))
                {
                    batch.Add(nextJob);
                    continue;
                }
            }

            if (flushDelayTask.IsCompleted)
            {
                break;
            }
        }

        return batch;
    }

    private async Task ProcessBatchAsync(IReadOnlyList<ConversionJob> batch)
    {
        foreach (var job in batch)
        {
            if (!job.Token.IsCancellationRequested)
            {
                ReportStage(job, ConversionStage.Validating, 100, "Pre-flight checks complete.");
            }
        }

        ReportBatchPreparation(batch);

        foreach (var job in batch)
        {
            if (job.Token.IsCancellationRequested)
            {
                HandleCancelled(job);
                continue;
            }

            await ExecuteJobAsync(job).ConfigureAwait(false);
        }
    }

    private void ReportBatchPreparation(IReadOnlyList<ConversionJob> batch)
    {
        foreach (var job in batch)
        {
            ReportStage(job, ConversionStage.PreparingBatch, 100, $"Batch prepared (size {batch.Count}).");
        }
    }

    private async Task ExecuteJobAsync(ConversionJob job)
    {
        job.MarkStarted();

        while (!job.Token.IsCancellationRequested)
        {
            var attemptNumber = job.IncrementAttempt();
            try
            {
                var engineProgress = new Progress<ConversionProgress>(update =>
                {
                    var stage = update.Stage == ConversionStage.Completed ? ConversionStage.Finalizing : update.Stage;
                    var stagePercentage = stage switch
                    {
                        ConversionStage.Executing => update.Percentage,
                        ConversionStage.Finalizing => update.Percentage,
                        _ => 100d
                    };

                    ReportStage(job, stage, stagePercentage, update.Message, update.Details);
                });

                var response = await _engine.ExecuteAsync(job.Request, engineProgress, job.Token).ConfigureAwait(false);

                ReportStage(job, ConversionStage.Finalizing, 100, "Finalising artefacts.");
                var result = job.CompleteSuccess(response);
                ReportStage(job, ConversionStage.Completed, 100, "Conversion completed successfully.");
                _logger.Information("Conversion job {JobId} completed in {Duration} ms", job.Id, (result.CompletedAt - result.StartedAt).TotalMilliseconds);
                _deduplicationKeys.TryRemove(job.DeduplicationKey, out _);
                return;
            }
            catch (OperationCanceledException)
            {
                HandleCancelled(job);
                _deduplicationKeys.TryRemove(job.DeduplicationKey, out _);
                return;
            }
            catch (Exception ex)
            {
                var error = job.RegisterError(ex, attemptNumber, attemptNumber <= _options.MaxRetries);
                _logger.Error(ex, "Conversion job {JobId} failed on attempt {Attempt}: {Message}", job.Id, attemptNumber, error.Message);

                if (attemptNumber > _options.MaxRetries)
                {
                    var failureDetails = job.SnapshotErrors().Select(e => e.Message).ToArray();
                    ReportStage(job, ConversionStage.Failed, 100, "Job failed after exhausting retries.", failureDetails);
                    job.CompleteFailure();
                    _deduplicationKeys.TryRemove(job.DeduplicationKey, out _);
                    return;
                }

                if (_options.RetryBackoff > TimeSpan.Zero)
                {
                    try
                    {
                        await Task.Delay(_options.RetryBackoff, job.Token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        HandleCancelled(job);
                        _deduplicationKeys.TryRemove(job.DeduplicationKey, out _);
                        return;
                    }
                }
            }
        }

        HandleCancelled(job);
        _deduplicationKeys.TryRemove(job.DeduplicationKey, out _);
    }

    private void HandleCancelled(ConversionJob job)
    {
        ReportStage(job, ConversionStage.Cancelled, 100, "Job cancelled.");
        job.CompleteCancelled();
        _logger.Warning("Conversion job {JobId} was cancelled after {Attempts} attempts.", job.Id, job.Attempts);
        _deduplicationKeys.TryRemove(job.DeduplicationKey, out _);
    }

    private void DrainPendingJobs()
    {
        while (_channel.Reader.TryRead(out var job))
        {
            HandleCancelled(job);
        }
    }

    private static double CalculateOverallPercentage(ConversionStage stage, double stagePercentage)
    {
        if (!StageSegments.TryGetValue(stage, out var segment))
        {
            return Math.Clamp(stagePercentage, 0, 100);
        }

        if (segment.Span <= 0)
        {
            return Math.Clamp(segment.Start, 0, 100);
        }

        var normalized = Math.Clamp(stagePercentage, 0, 100);
        return Math.Clamp(segment.Start + (normalized / 100d * segment.Span), 0, 100);
    }

    private void ReportStage(
        ConversionJob job,
        ConversionStage stage,
        double stagePercentage,
        string? message = null,
        IReadOnlyList<string>? details = null)
    {
        var overall = CalculateOverallPercentage(stage, stagePercentage);
        job.Progress.Report(new ConversionProgress(job.Id, stage, overall, message, details));
    }

    private sealed class ConversionJob
    {
        private readonly CancellationTokenSource _cts;
        private readonly TaskCompletionSource<ConversionJobResult> _completionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly List<ConversionError> _errors = new();
        private readonly object _sync = new();
        private readonly IProgress<ConversionProgress> _progress;
        private DateTimeOffset? _startedAt;
        private int _attempts;

        public ConversionJob(ConversionRequest request, IProgress<ConversionProgress>? progress, CancellationTokenSource cts, string deduplicationKey)
        {
            Request = request;
            _progress = progress ?? new Progress<ConversionProgress>(_ => { });
            _cts = cts;
            DeduplicationKey = deduplicationKey;
            Id = Guid.NewGuid();
        }

        public Guid Id { get; }
        public ConversionRequest Request { get; }
        public CancellationToken Token => _cts.Token;
        public Task<ConversionJobResult> Completion => _completionSource.Task;
        public int Attempts => Volatile.Read(ref _attempts);
        public string DeduplicationKey { get; }

        public IProgress<ConversionProgress> Progress => _progress;

        public void Cancel() => _cts.Cancel();

        public void MarkStarted()
        {
            if (_startedAt is null)
            {
                _startedAt = DateTimeOffset.UtcNow;
            }
        }

        public int IncrementAttempt()
        {
            return Interlocked.Increment(ref _attempts);
        }

        public ConversionError RegisterError(Exception exception, int attempt, bool retryable)
        {
            var message = exception.Message;
            var error = new ConversionError(message, exception, retryable, attempt);
            lock (_sync)
            {
                _errors.Add(error);
            }

            return error;
        }

        public ConversionError[] SnapshotErrors()
        {
            lock (_sync)
            {
                return _errors.ToArray();
            }
        }

        public ConversionJobResult CompleteSuccess(ConversionResponse response)
        {
            var startedAt = _startedAt ?? DateTimeOffset.UtcNow;
            var result = new ConversionJobResult(Id, ConversionJobStatus.Succeeded, SnapshotErrors(), Attempts, startedAt, DateTimeOffset.UtcNow, response);
            _completionSource.TrySetResult(result);
            _cts.Dispose();
            return result;
        }

        public void CompleteFailure()
        {
            var startedAt = _startedAt ?? DateTimeOffset.UtcNow;
            var result = new ConversionJobResult(Id, ConversionJobStatus.Failed, SnapshotErrors(), Attempts, startedAt, DateTimeOffset.UtcNow);
            _completionSource.TrySetResult(result);
            _cts.Dispose();
        }

        public void CompleteCancelled()
        {
            var startedAt = _startedAt ?? DateTimeOffset.UtcNow;
            var result = new ConversionJobResult(Id, ConversionJobStatus.Cancelled, SnapshotErrors(), Attempts, startedAt, DateTimeOffset.UtcNow);
            _completionSource.TrySetResult(result);
            _cts.Dispose();
        }
    }
}
