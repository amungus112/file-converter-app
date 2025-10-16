using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BatchConversion.App.Models;

namespace BatchConversion.App.Services;

public class ConversionJobService : IConversionJobService
{
    private readonly SemaphoreSlim _gate = new(1, 1);

    public bool IsBusy { get; private set; }

    public async Task RunBatchAsync(IReadOnlyList<ConversionItem> items,
        string outputFolder,
        IProgress<ConversionProgressReport> progress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputFolder);
        ArgumentNullException.ThrowIfNull(progress);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        if (IsBusy)
        {
            _gate.Release();
            throw new InvalidOperationException("Conversion job is already running.");
        }

        IsBusy = true;
        Directory.CreateDirectory(outputFolder);

        ConversionItem? currentItem = null;

        try
        {
            foreach (var item in items)
            {
                cancellationToken.ThrowIfCancellationRequested();
                currentItem = item;

                item.Status = ConversionStatus.Processing;
                item.Progress = 0d;
                progress.Report(new ConversionProgressReport(item, item.Progress, item.Status));

                const int updates = 10;
                for (var index = 1; index <= updates; index++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await Task.Delay(200, cancellationToken).ConfigureAwait(false);

                    item.Progress = index / (double)updates;
                    progress.Report(new ConversionProgressReport(item, item.Progress, item.Status));
                }

                var extension = item.TargetFormat?.Extension ?? Path.GetExtension(item.FilePath);
                var outputFileName = Path.GetFileNameWithoutExtension(item.FilePath) + extension;
                var outputPath = Path.Combine(outputFolder, outputFileName);
                item.OutputPath = outputPath;

                item.Progress = 1d;
                item.Status = ConversionStatus.Completed;
                progress.Report(new ConversionProgressReport(item, item.Progress, item.Status));
            }
        }
        catch (OperationCanceledException)
        {
            if (currentItem is not null)
            {
                currentItem.Status = ConversionStatus.Cancelled;
                progress.Report(new ConversionProgressReport(currentItem, currentItem.Progress, currentItem.Status));
            }

            throw;
        }
        catch (Exception ex)
        {
            if (currentItem is not null)
            {
                currentItem.Status = ConversionStatus.Failed;
                progress.Report(new ConversionProgressReport(currentItem, currentItem.Progress, currentItem.Status, ex));
            }

            throw;
        }
        finally
        {
            IsBusy = false;
            _gate.Release();
        }
    }
}
