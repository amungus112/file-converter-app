using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ConversionPipeline.Core.Abstractions;

/// <summary>
/// Immutable snapshot describing the state of a conversion job at a specific
/// point in time.
/// </summary>
public sealed record ConversionProgress
{
    public ConversionProgress(
        Guid JobId,
        ConversionStage Stage,
        double Percentage,
        string? Message = null,
        IReadOnlyList<string>? Details = null)
    {
        this.JobId = JobId;
        this.Stage = Stage;
        this.Percentage = Percentage;
        this.Message = Message;
        this.Details = Details is null
            ? null
            : new ReadOnlyCollection<string>(Details.ToArray());
    }

    public Guid JobId { get; }

    public ConversionStage Stage { get; }

    public double Percentage { get; }

    public string? Message { get; }

    public IReadOnlyList<string>? Details { get; }
}
