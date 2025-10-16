namespace BatchConversion.App.Models;

public enum ConversionStatus
{
    Queued,
    DetectingFormat,
    Pending,
    Processing,
    Completed,
    Failed,
    Cancelled
}
