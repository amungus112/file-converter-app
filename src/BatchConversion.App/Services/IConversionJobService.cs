using BatchConversion.App.Models;

namespace BatchConversion.App.Services;

public interface IConversionJobService
{
    bool IsBusy { get; }

    Task RunBatchAsync(IReadOnlyList<ConversionItem> items,
        string outputFolder,
        IProgress<ConversionProgressReport> progress,
        CancellationToken cancellationToken);
}
