using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ConversionPipeline.Core.Abstractions;

/// <summary>
/// Terminal outcome of a conversion job.
/// </summary>
public sealed record ConversionJobResult
{
    public ConversionJobResult(
        Guid jobId,
        ConversionJobStatus status,
        IReadOnlyList<ConversionError> errors,
        int attempts,
        DateTimeOffset startedAt,
        DateTimeOffset completedAt,
        ConversionResponse? response = null)
    {
        JobId = jobId;
        Status = status;
        Errors = new ReadOnlyCollection<ConversionError>(errors.ToArray());
        Attempts = attempts;
        StartedAt = startedAt;
        CompletedAt = completedAt;
        Response = response;
    }

    public Guid JobId { get; }

    public ConversionJobStatus Status { get; }

    public IReadOnlyList<ConversionError> Errors { get; }

    public int Attempts { get; }

    public DateTimeOffset StartedAt { get; }

    public DateTimeOffset CompletedAt { get; }

    public ConversionResponse? Response { get; }
}
