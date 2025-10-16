using System;
using System.Collections.Generic;
using System.Linq;

namespace FileConverter.Core.Models;

public sealed record ConversionResult
{
    private ConversionResult(bool success, string? outputPath, IReadOnlyCollection<string> messages)
    {
        Success = success;
        OutputPath = outputPath;
        Messages = messages;
    }

    public bool Success { get; }

    public string? OutputPath { get; }

    public IReadOnlyCollection<string> Messages { get; }

    public static ConversionResult Succeeded(string outputPath, IEnumerable<string>? messages = null)
    {
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            throw new ArgumentException("An output path must be provided when the conversion succeeds.", nameof(outputPath));
        }

        return new ConversionResult(true, outputPath, NormalizeMessages(messages));
    }

    public static ConversionResult Failed(params string[] messages)
    {
        return new ConversionResult(false, null, NormalizeMessages(messages));
    }

    private static IReadOnlyCollection<string> NormalizeMessages(IEnumerable<string>? messages)
    {
        return (messages ?? Array.Empty<string>()).Where(message => !string.IsNullOrWhiteSpace(message)).Select(message => message.Trim()).ToArray();
    }
}
