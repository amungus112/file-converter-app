using System;

namespace ConversionPipeline.Core.Abstractions;

/// <summary>
/// Represents an actionable error produced while executing a conversion job.
/// </summary>
/// <param name="Message">Human-readable diagnostic description.</param>
/// <param name="Exception">Optional raw exception for diagnostics.</param>
/// <param name="IsRetryable">Indicates whether the error can be retried.</param>
/// <param name="Attempt">The attempt number where the error occurred.</param>
public sealed record ConversionError(
    string Message,
    Exception? Exception,
    bool IsRetryable,
    int Attempt);
