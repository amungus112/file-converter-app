using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConversionPipeline.Core.Abstractions;
using ConversionPipeline.Core.Services;
using ConversionPipeline.Core.Validation;
using ConversionPipeline.Tests.Fakes;
using ConversionPipeline.Tests.Logging;
using Serilog;
using Xunit;

namespace ConversionPipeline.Tests;

public class ConversionJobServiceTests
{
    [Fact]
    public async Task ScheduleAsync_ProcessesJobsInBatchOrder()
    {
        var fileSystem = new FakeFileSystem()
            .WithDirectory("/out", writable: true)
            .WithFile("/input/file0.dat")
            .WithFile("/input/file1.dat")
            .WithFile("/input/file2.dat")
            .WithFile("/input/file3.dat");

        var sink = new TestLogSink();
        var logger = CreateLogger(sink);

        var engine = new TestConversionEngine(async (request, attempt, progress, token) =>
        {
            await Task.Delay(5, token);
            return new ConversionResponse(request.OutputPath);
        });

        var options = new ConversionJobServiceOptions
        {
            BatchSize = 2,
            BatchFlushInterval = TimeSpan.FromMilliseconds(1),
            RetryBackoff = TimeSpan.Zero
        };

        await using var service = new ConversionJobService(engine, fileSystem, logger, options);

        var handles = new List<ConversionJobHandle>
        {
            await service.ScheduleAsync(new ConversionRequest("/input/file0.dat", "/out/file0.bin", "dat", "bin")),
            await service.ScheduleAsync(new ConversionRequest("/input/file1.dat", "/out/file1.bin", "dat", "bin")),
            await service.ScheduleAsync(new ConversionRequest("/input/file2.dat", "/out/file2.bin", "dat", "bin")),
            await service.ScheduleAsync(new ConversionRequest("/input/file3.dat", "/out/file3.bin", "dat", "bin"))
        };

        var results = await Task.WhenAll(handles.Select(handle => handle.Completion));

        Assert.All(results, result => Assert.Equal(ConversionJobStatus.Succeeded, result.Status));
        Assert.Equal(new[]
        {
            "/input/file0.dat",
            "/input/file1.dat",
            "/input/file2.dat",
            "/input/file3.dat"
        }, engine.InvocationOrder);
    }

    [Fact]
    public async Task ProgressIsReportedAcrossStages()
    {
        var fileSystem = new FakeFileSystem()
            .WithDirectory("/out", writable: true)
            .WithFile("/input/progress.dat");

        var sink = new TestLogSink();
        var logger = CreateLogger(sink);

        var engine = new TestConversionEngine(async (request, attempt, progress, token) =>
        {
            progress.Report(new ConversionProgress(Guid.Empty, ConversionStage.Executing, 10, "Downloaded dependencies"));
            await Task.Delay(5, token);
            progress.Report(new ConversionProgress(Guid.Empty, ConversionStage.Executing, 60, "Processing payload"));
            progress.Report(new ConversionProgress(Guid.Empty, ConversionStage.Finalizing, 100, "Cleaning up"));
            return new ConversionResponse(request.OutputPath);
        });

        var options = new ConversionJobServiceOptions
        {
            BatchSize = 1,
            BatchFlushInterval = TimeSpan.FromMilliseconds(1),
            RetryBackoff = TimeSpan.Zero
        };

        await using var service = new ConversionJobService(engine, fileSystem, logger, options);

        var recorder = new ProgressRecorder();
        var handle = await service.ScheduleAsync(new ConversionRequest("/input/progress.dat", "/out/progress.bin", "dat", "bin"), recorder);
        var result = await handle.Completion;

        Assert.Equal(ConversionJobStatus.Succeeded, result.Status);

        var stages = recorder.Updates.Select(update => update.Stage).ToList();
        Assert.Contains(ConversionStage.Queued, stages);
        Assert.Contains(ConversionStage.Validating, stages);
        Assert.Contains(ConversionStage.PreparingBatch, stages);
        Assert.Contains(ConversionStage.Executing, stages);
        Assert.Contains(ConversionStage.Finalizing, stages);
        Assert.Contains(ConversionStage.Completed, stages);

        var orderedPercentages = recorder.Updates.Select(update => update.Percentage).ToArray();
        for (var i = 1; i < orderedPercentages.Length; i++)
        {
            Assert.True(orderedPercentages[i] >= orderedPercentages[i - 1], "Progress percentage should be non-decreasing");
        }

        Assert.Equal(100, recorder.Updates.Last().Percentage);
        Assert.Equal(ConversionStage.Completed, recorder.Updates.Last().Stage);
    }

    [Fact]
    public async Task RetriesAreAppliedBeforeFailing()
    {
        var fileSystem = new FakeFileSystem()
            .WithDirectory("/out", writable: true)
            .WithFile("/input/flaky.dat");

        var sink = new TestLogSink();
        var logger = CreateLogger(sink);

        var failureCount = 0;
        var engine = new TestConversionEngine(async (request, attempt, progress, token) =>
        {
            if (attempt <= 2)
            {
                Interlocked.Increment(ref failureCount);
                throw new InvalidOperationException($"Transient failure {attempt}");
            }

            return new ConversionResponse(request.OutputPath);
        });

        var options = new ConversionJobServiceOptions
        {
            BatchSize = 1,
            MaxRetries = 2,
            RetryBackoff = TimeSpan.Zero
        };

        await using var service = new ConversionJobService(engine, fileSystem, logger, options);

        var handle = await service.ScheduleAsync(new ConversionRequest("/input/flaky.dat", "/out/flaky.bin", "dat", "bin"));
        var result = await handle.Completion;

        Assert.Equal(3, result.Attempts);
        Assert.Equal(ConversionJobStatus.Succeeded, result.Status);
        Assert.Equal(2, result.Errors.Count);
        Assert.All(result.Errors, error => Assert.True(error.IsRetryable));
        Assert.Equal(2, failureCount);
    }

    [Fact]
    public async Task DuplicateRequestsAreRejected()
    {
        var fileSystem = new FakeFileSystem()
            .WithDirectory("/out", writable: true)
            .WithFile("/input/dup.dat");

        var sink = new TestLogSink();
        var logger = CreateLogger(sink);
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        var engine = new TestConversionEngine(async (request, attempt, progress, token) =>
        {
            await gate.Task.WaitAsync(token);
            return new ConversionResponse(request.OutputPath);
        });

        var options = new ConversionJobServiceOptions
        {
            BatchSize = 1,
            BatchFlushInterval = TimeSpan.FromMilliseconds(1)
        };

        await using var service = new ConversionJobService(engine, fileSystem, logger, options);

        var request = new ConversionRequest("/input/dup.dat", "/out/dup.bin", "dat", "bin");
        var handle = await service.ScheduleAsync(request);

        var validationException = await Assert.ThrowsAsync<ConversionValidationException>(() => service.ScheduleAsync(request));
        Assert.Contains("already queued", validationException.Errors.Single());

        gate.TrySetResult(true);
        await handle.Completion;
    }

    private static ILogger CreateLogger(TestLogSink sink)
        => new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Sink(sink)
            .CreateLogger();

    private sealed class ProgressRecorder : IProgress<ConversionProgress>
    {
        private readonly List<ConversionProgress> _updates = new();
        private readonly object _sync = new();

        public IReadOnlyList<ConversionProgress> Updates
        {
            get
            {
                lock (_sync)
                {
                    return _updates.ToArray();
                }
            }
        }

        public void Report(ConversionProgress value)
        {
            lock (_sync)
            {
                _updates.Add(value);
            }
        }
    }
}
