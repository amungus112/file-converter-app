using System;
using System.Collections.Generic;

namespace ConversionPipeline.Core.Services;

/// <summary>
/// Configuration knobs for <see cref="ConversionJobService"/>.
/// </summary>
public sealed class ConversionJobServiceOptions
{
    public int BatchSize { get; init; } = 4;

    public TimeSpan BatchFlushInterval { get; init; } = TimeSpan.FromMilliseconds(75);

    public int MaxRetries { get; init; } = 2;

    public TimeSpan RetryBackoff { get; init; } = TimeSpan.FromMilliseconds(200);

    public IReadOnlyCollection<(string Input, string Output)> UnsupportedConversions { get; init; }
        = Array.Empty<(string, string)>();
}
