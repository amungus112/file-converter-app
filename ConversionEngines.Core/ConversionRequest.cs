using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;

namespace ConversionEngines;

public sealed record ConversionRequest
{
    private static readonly IReadOnlyDictionary<string, string> EmptyMetadata =
        new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

    public ConversionRequest(string inputPath, string outputPath, IReadOnlyDictionary<string, string>? metadata = null)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            throw new ArgumentException("An input path must be provided.", nameof(inputPath));
        }

        if (string.IsNullOrWhiteSpace(outputPath))
        {
            throw new ArgumentException("An output path must be provided.", nameof(outputPath));
        }

        InputPath = inputPath;
        OutputPath = outputPath;
        Metadata = metadata != null
            ? new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(metadata, StringComparer.OrdinalIgnoreCase))
            : EmptyMetadata;
    }

    public string InputPath { get; }

    public string OutputPath { get; }

    public IReadOnlyDictionary<string, string> Metadata { get; }

    public string InputExtension => Path.GetExtension(InputPath).TrimStart('.').ToLowerInvariant();

    public string OutputExtension => Path.GetExtension(OutputPath).TrimStart('.').ToLowerInvariant();
}
