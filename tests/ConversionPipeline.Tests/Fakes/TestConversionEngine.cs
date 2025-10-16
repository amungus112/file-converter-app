using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConversionPipeline.Core.Abstractions;

namespace ConversionPipeline.Tests.Fakes;

public sealed class TestConversionEngine : IConversionEngine
{
    private readonly Func<ConversionRequest, int, IProgress<ConversionProgress>, CancellationToken, Task<ConversionResponse>> _handler;
    private readonly ConcurrentDictionary<string, int> _attempts = new();
    private readonly List<string> _order = new();
    private readonly object _sync = new();

    public TestConversionEngine(
        Func<ConversionRequest, int, IProgress<ConversionProgress>, CancellationToken, Task<ConversionResponse>> handler)
    {
        _handler = handler ?? throw new ArgumentNullException(nameof(handler));
    }

    public IReadOnlyList<string> InvocationOrder
    {
        get
        {
            lock (_sync)
            {
                return _order.ToArray();
            }
        }
    }

    public Task<ConversionResponse> ExecuteAsync(
        ConversionRequest request,
        IProgress<ConversionProgress> progress,
        CancellationToken cancellationToken)
    {
        var attempt = _attempts.AddOrUpdate(request.BuildDeduplicationKey(), 1, (_, current) => current + 1);
        lock (_sync)
        {
            _order.Add(request.InputPath);
        }

        return _handler(request, attempt, progress, cancellationToken);
    }
}
