using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;
using OfflinePreviewApp.Diagnostics;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;
using OfflinePreviewApp.Services;

namespace OfflinePreviewApp.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ILoggerFactory _loggerFactory;
        private readonly ILogger _logger;
        private readonly PreviewManager _previewManager;
        private readonly DiagnosticsManager _diagnosticsManager;
        private readonly QueueScanner _queueScanner;
        private readonly string _defaultQueueDirectory;

        private string _filterText = string.Empty;
        private QueueItemViewModel? _selectedItem;

        public MainViewModel(ILoggerFactory loggerFactory, PreviewManager previewManager, DiagnosticsManager diagnosticsManager)
        {
            _loggerFactory = loggerFactory;
            _logger = loggerFactory.CreateLogger(nameof(MainViewModel));
            _previewManager = previewManager;
            _diagnosticsManager = diagnosticsManager;
            _queueScanner = new QueueScanner(_logger);
            Preview = new PreviewPaneViewModel(_previewManager, _logger);

            QueueItems = new ObservableCollection<QueueItemViewModel>();
            QueueItems.CollectionChanged += OnQueueItemsChanged;

            _defaultQueueDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "queue");
            Directory.CreateDirectory(_defaultQueueDirectory);

            LoadQueueItems();

            ExportDiagnosticsCommand = new AsyncRelayCommand(ExportDiagnosticsAsync, () => QueueItems.Any());
            OpenLogFolderCommand = new RelayCommand(OpenLogFolder);
            RefreshQueueCommand = new RelayCommand(LoadQueueItems);
        }

        public ObservableCollection<QueueItemViewModel> QueueItems { get; }

        public IEnumerable<QueueItemViewModel> FilteredQueueItems
        {
            get
            {
                var filter = _filterText?.Trim();
                return string.IsNullOrWhiteSpace(filter)
                    ? QueueItems
                    : QueueItems.Where(item => item.DisplayName.Contains(filter!, StringComparison.OrdinalIgnoreCase));
            }
        }

        public string FilterText
        {
            get => _filterText;
            set
            {
                if (SetProperty(ref _filterText, value))
                {
                    OnPropertyChanged(nameof(FilteredQueueItems));
                }
            }
        }

        public QueueItemViewModel? SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (SetProperty(ref _selectedItem, value))
                {
                    _ = Preview.LoadAsync(value ?? null);
                }
            }
        }

        public PreviewPaneViewModel Preview { get; }

        public RelayCommand RefreshQueueCommand { get; }

        public AsyncRelayCommand ExportDiagnosticsCommand { get; }

        public RelayCommand OpenLogFolderCommand { get; }

        private void LoadQueueItems()
        {
            try
            {
                var previousSelection = SelectedItem?.Item.FilePath;
                var items = _queueScanner.LoadFromDirectory(_defaultQueueDirectory).ToList();

                QueueItems.CollectionChanged -= OnQueueItemsChanged;
                QueueItems.Clear();
                foreach (var item in items)
                {
                    QueueItems.Add(new QueueItemViewModel(item));
                }
                QueueItems.CollectionChanged += OnQueueItemsChanged;

                OnPropertyChanged(nameof(FilteredQueueItems));
                ExportDiagnosticsCommand.RaiseCanExecuteChanged();
                _logger.Info($"Queue refreshed with {QueueItems.Count} item(s).");

                if (QueueItems.Count == 0)
                {
                    SelectedItem = null;
                }
                else if (!string.IsNullOrWhiteSpace(previousSelection))
                {
                    var restored = QueueItems.FirstOrDefault(item => string.Equals(item.Item.FilePath, previousSelection, StringComparison.OrdinalIgnoreCase));
                    SelectedItem = restored ?? QueueItems.FirstOrDefault();
                }
                else if (SelectedItem == null)
                {
                    SelectedItem = QueueItems.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to load queue items", ex);
                MessageBox.Show($"Unable to load queue items: {ex.Message}", "Queue", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnQueueItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(FilteredQueueItems));
            ExportDiagnosticsCommand.RaiseCanExecuteChanged();
        }

        private async Task ExportDiagnosticsAsync()
        {
            var dialog = new SaveFileDialog
            {
                FileName = $"offline-preview-session-{DateTime.Now:yyyyMMdd_HHmmss}.zip",
                DefaultExt = ".zip",
                Filter = "Diagnostics report (*.zip)|*.zip"
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                var snapshot = QueueItems
                    .Select(item => new SessionReportItem(item.DisplayName, item.Item.FilePath, item.Category, item.Item.LastModifiedUtc))
                    .ToList();

                var report = new SessionReport(_diagnosticsManager.SessionId, snapshot, SelectedItem?.Item.FilePath, null);
                await _diagnosticsManager.CreateSessionReportAsync(report, dialog.FileName, CancellationToken.None);

                MessageBox.Show($"Session report exported to {dialog.FileName}", "Diagnostics", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to export diagnostics", ex);
                MessageBox.Show($"Failed to export diagnostics: {ex.Message}", "Diagnostics", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenLogFolder()
        {
            _diagnosticsManager.OpenLogDirectory();
        }
    }
}
