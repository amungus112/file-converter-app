using System;
using System.Collections.Generic;

namespace FileConverter.Core.Models;

public sealed record ConversionRequest
{
    public ConversionRequest(
        string sourcePath,
        string? destinationDirectory,
        string targetFormat,
        ConversionCategory category,
        IReadOnlyDictionary<string, string>? metadata = null)
    {
        if (string.IsNullOrWhiteSpace(sourcePath))
        {
            throw new ArgumentException("Source path must be provided.", nameof(sourcePath));
        }

        if (string.IsNullOrWhiteSpace(targetFormat))
        {
            throw new ArgumentException("Target format must be provided.", nameof(targetFormat));
        }

        SourcePath = sourcePath;
        DestinationDirectory = destinationDirectory;
        TargetFormat = targetFormat;
        Category = category;
        Metadata = metadata ?? new Dictionary<string, string>();
    }

    public string SourcePath { get; init; }

    public string? DestinationDirectory { get; init; }

    public string TargetFormat { get; init; }

    public ConversionCategory Category { get; init; }

    public IReadOnlyDictionary<string, string> Metadata { get; init; }
}
