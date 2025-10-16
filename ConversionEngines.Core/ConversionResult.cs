using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ConversionEngines;

public sealed class ConversionResult
{
    public ConversionResult(string engineName, bool success, TimeSpan duration, string? message = null, Exception? error = null, IReadOnlyDictionary<string, string>? metadata = null)
    {
        EngineName = engineName ?? throw new ArgumentNullException(nameof(engineName));
        Success = success;
        Duration = duration;
        Message = message;
        Error = error;
        Metadata = metadata ?? new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
    }

    public string EngineName { get; }

    public bool Success { get; }

    public TimeSpan Duration { get; }

    public string? Message { get; }

    public Exception? Error { get; }

    public IReadOnlyDictionary<string, string> Metadata { get; }
}
