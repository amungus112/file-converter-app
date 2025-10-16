using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ConversionPipeline.Core.Abstractions;

/// <summary>
/// Describes a single conversion request submitted by a consumer.
/// </summary>
public sealed record ConversionRequest
{
    public ConversionRequest(
        string inputPath,
        string outputPath,
        string inputFormat,
        string outputFormat,
        IReadOnlyDictionary<string, string>? metadata = null)
    {
        InputPath = inputPath;
        OutputPath = outputPath;
        InputFormat = inputFormat;
        OutputFormat = outputFormat;
        Metadata = metadata is null ? null : new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(metadata));
    }

    public string InputPath { get; }

    public string OutputPath { get; }

    public string InputFormat { get; }

    public string OutputFormat { get; }

    public IReadOnlyDictionary<string, string>? Metadata { get; }

    public string BuildDeduplicationKey() => string.Join("|", InputPath, OutputPath, InputFormat, OutputFormat).ToLowerInvariant();
}
