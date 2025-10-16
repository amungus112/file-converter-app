using OfflinePreviewApp.Models;

namespace OfflinePreviewApp.ViewModels
{
    public class QueueItemViewModel : ViewModelBase
    {
        public QueueItemViewModel(QueueItem item)
        {
            Item = item;
        }

        public QueueItem Item { get; }

        public string DisplayName => Item.DisplayName;

        public QueueItemCategory Category => Item.Category;

        public string Tooltip => Item.FilePath;
    }
}
