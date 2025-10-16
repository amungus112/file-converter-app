namespace ConversionPipeline.Core.Abstractions;

/// <summary>
/// Represents the high-level stages that a conversion job moves through during
/// its lifecycle. These values are shared across services and engines to
/// provide a consistent progress reporting contract.
/// </summary>
public enum ConversionStage
{
    Queued = 0,
    Validating = 1,
    PreparingBatch = 2,
    Executing = 3,
    Finalizing = 4,
    Completed = 5,
    Failed = 6,
    Cancelled = 7
}
