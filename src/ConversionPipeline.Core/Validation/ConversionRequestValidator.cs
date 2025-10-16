using System;
using System.Collections.Generic;
using System.IO;
using ConversionPipeline.Core.Abstractions;
using ConversionPipeline.Core.FileSystem;

namespace ConversionPipeline.Core.Validation;

/// <summary>
/// Validates conversion requests before they are accepted by the queue.
/// </summary>
public sealed class ConversionRequestValidator
{
    private readonly IFileSystem _fileSystem;
    private readonly HashSet<string> _unsupportedCombinations;

    public ConversionRequestValidator(IFileSystem fileSystem, IEnumerable<(string Input, string Output)>? unsupportedCombinations = null)
    {
        _fileSystem = fileSystem;
        _unsupportedCombinations = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (unsupportedCombinations is not null)
        {
            foreach (var (input, output) in unsupportedCombinations)
            {
                _unsupportedCombinations.Add(NormalizeCombination(input, output));
            }
        }
    }

    public ConversionValidationResult Validate(ConversionRequest request, bool duplicateExists)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.InputPath))
        {
            errors.Add("Input path must be provided.");
        }
        else if (!_fileSystem.FileExists(request.InputPath))
        {
            errors.Add($"Input file '{request.InputPath}' could not be found.");
        }

        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            errors.Add("Output path must be provided.");
        }
        else
        {
            var directory = Path.GetDirectoryName(request.OutputPath);
            if (string.IsNullOrWhiteSpace(directory))
            {
                errors.Add("Output path must include a directory component.");
            }
            else if (!_fileSystem.DirectoryExists(directory))
            {
                errors.Add($"Output directory '{directory}' does not exist.");
            }
            else if (!_fileSystem.CanWriteToDirectory(directory))
            {
                errors.Add($"Output directory '{directory}' is not writable.");
            }
        }

        if (string.Equals(request.InputPath, request.OutputPath, StringComparison.OrdinalIgnoreCase))
        {
            errors.Add("Input and output paths must differ to avoid overwriting the source file.");
        }

        if (duplicateExists)
        {
            errors.Add("An identical conversion request is already queued or running.");
        }

        if (string.IsNullOrWhiteSpace(request.InputFormat))
        {
            errors.Add("Input format must be specified.");
        }

        if (string.IsNullOrWhiteSpace(request.OutputFormat))
        {
            errors.Add("Output format must be specified.");
        }

        if (!string.IsNullOrWhiteSpace(request.InputFormat) &&
            !string.IsNullOrWhiteSpace(request.OutputFormat))
        {
            var combination = NormalizeCombination(request.InputFormat, request.OutputFormat);
            if (_unsupportedCombinations.Contains(combination))
            {
                errors.Add($"Converting from '{request.InputFormat}' to '{request.OutputFormat}' is not supported.");
            }
        }

        return new ConversionValidationResult(errors);
    }

    private static string NormalizeCombination(string input, string output) =>
        string.Concat(input.Trim().ToLowerInvariant(), "|", output.Trim().ToLowerInvariant());
}
