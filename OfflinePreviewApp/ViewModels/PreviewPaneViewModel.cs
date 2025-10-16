using System;
using System.Threading;
using System.Threading.Tasks;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;
using OfflinePreviewApp.Services;

namespace OfflinePreviewApp.ViewModels
{
    public class PreviewPaneViewModel : ViewModelBase
    {
        private readonly PreviewManager _previewManager;
        private readonly ILogger _logger;
        private CancellationTokenSource? _cts;
        private QueueItemViewModel? _selectedItem;
        private PreviewResult? _currentResult;
        private bool _isBusy;
        private string _statusMessage = "Ready";
        private string _title = "Preview";
        private string _subtitle = "Select an item to generate a preview.";

        public PreviewPaneViewModel(PreviewManager previewManager, ILogger logger)
        {
            _previewManager = previewManager;
            _logger = logger;
        }

        public QueueItemViewModel? SelectedItem
        {
            get => _selectedItem;
            private set => SetProperty(ref _selectedItem, value);
        }

        public PreviewResult? CurrentResult
        {
            get => _currentResult;
            private set
            {
                if (SetProperty(ref _currentResult, value))
                {
                    OnPropertyChanged(nameof(UnsupportedMessage));
                    OnPropertyChanged(nameof(HasUnsupportedPreview));
                }
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set => SetProperty(ref _isBusy, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            private set => SetProperty(ref _statusMessage, value);
        }

        public string Title
        {
            get => _title;
            private set => SetProperty(ref _title, value);
        }

        public string Subtitle
        {
            get => _subtitle;
            private set => SetProperty(ref _subtitle, value);
        }

        public string UnsupportedMessage => CurrentResult?.Description ?? "Preview not available for this item.";

        public bool HasUnsupportedPreview => CurrentResult?.Kind == PreviewKind.Unsupported;

        public async Task LoadAsync(QueueItemViewModel? item)
        {
            SelectedItem = item;

            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            if (item == null)
            {
                CurrentResult = null;
                Title = "Preview";
                Subtitle = "Select an item to generate a preview.";
                StatusMessage = "No item selected.";
                return;
            }

            try
            {
                IsBusy = true;
                StatusMessage = "Generating preview...";
                Title = item.DisplayName;
                Subtitle = $"Preparing preview for {item.Category}.";

                var result = await _previewManager.GetPreviewAsync(item.Item, token);

                CurrentResult = result;
                Title = result.Title ?? item.DisplayName;
                Subtitle = BuildSubtitle(result, item);
                StatusMessage = result.Success ? "Preview ready." : "Preview unavailable.";
            }
            catch (OperationCanceledException)
            {
                StatusMessage = "Preview cancelled.";
            }
            catch (Exception ex)
            {
                _logger.Error($"Preview load failed for {item.Item.FilePath}", ex);
                CurrentResult = PreviewResult.Error("Preview failed", ex).WithTitle(item.DisplayName);
                Subtitle = "An unexpected error occurred.";
                StatusMessage = "Preview failed.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private static string BuildSubtitle(PreviewResult result, QueueItemViewModel item)
        {
            return result.Kind switch
            {
                PreviewKind.Image => "Rendered image thumbnail.",
                PreviewKind.MediaClip => $"Audio/Video clip ready ({result.ClipDuration?.TotalSeconds:F0}s).",
                PreviewKind.Metadata => "Metadata snapshot available.",
                PreviewKind.Text => "Text preview ready.",
                PreviewKind.Unsupported => "No preview available for this format.",
                PreviewKind.Error => "Failed to generate preview.",
                _ => $"Preview generated for {item.Category}."
            };
        }
    }
}
