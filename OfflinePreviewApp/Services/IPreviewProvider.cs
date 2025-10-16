using System.Threading;
using System.Threading.Tasks;
using OfflinePreviewApp.Models;

namespace OfflinePreviewApp.Services
{
    public interface IPreviewProvider
    {
        QueueItemCategory Category { get; }

        Task<PreviewResult> GenerateAsync(QueueItem item, PreviewGenerationContext context, CancellationToken cancellationToken);
    }
}
