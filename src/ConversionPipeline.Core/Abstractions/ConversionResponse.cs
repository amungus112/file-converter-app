using System;

namespace ConversionPipeline.Core.Abstractions;

/// <summary>
/// Result payload returned by conversion engines upon success.
/// </summary>
/// <param name="OutputPath">Path to the generated artifact.</param>
/// <param name="ArtifactSize">Optional size hint of the generated artifact.</param>
public sealed record ConversionResponse(string OutputPath, long? ArtifactSize = null)
{
    public DateTimeOffset CompletedAt { get; init; } = DateTimeOffset.UtcNow;
}
