namespace ConversionPipeline.Core.Abstractions;

/// <summary>
/// Indicates the terminal status of a conversion job after processing.
/// </summary>
public enum ConversionJobStatus
{
    Succeeded,
    Failed,
    Cancelled
}
