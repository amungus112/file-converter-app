using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BatchConversion.App.Infrastructure;
using BatchConversion.App.Models;
using BatchConversion.App.Services;

namespace BatchConversion.App.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IConversionJobService _conversionJobService;
    private readonly IFileDialogService _fileDialogService;
    private readonly INotificationService _notificationService;
    private readonly SettingsViewModel _settingsViewModel;
    private CancellationTokenSource? _batchCancellationTokenSource;
    private bool _isBusy;
    private string _statusMessage = "Ready";
    private FormatCategory? _selectedFormatCategory;
    private FormatOption? _selectedTargetFormat;
    private ConversionItemViewModel? _selectedItem;
    private double _overallProgress;

    public MainViewModel(IConversionJobService conversionJobService,
        IFileDialogService fileDialogService,
        INotificationService notificationService,
        SettingsViewModel settingsViewModel)
    {
        _conversionJobService = conversionJobService ?? throw new ArgumentNullException(nameof(conversionJobService));
        _fileDialogService = fileDialogService ?? throw new ArgumentNullException(nameof(fileDialogService));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _settingsViewModel = settingsViewModel ?? throw new ArgumentNullException(nameof(settingsViewModel));

        Items = new ObservableCollection<ConversionItemViewModel>();
        Items.CollectionChanged += OnItemsCollectionChanged;

        FormatCategories = new ObservableCollection<FormatCategory>(BuildFormatCatalog());
        RestoreSelectionFromSettings();

        AddFilesCommand = new RelayCommand(AddFilesFromPicker);
        BrowseForFilesCommand = AddFilesCommand;
        StartBatchCommand = new AsyncRelayCommand(StartBatchAsync, CanStartBatch);
        StopBatchCommand = new RelayCommand(StopBatch, () => IsBusy);
        RemoveItemCommand = new RelayCommand(RemoveItem, CanRemoveItem);
        ClearCompletedCommand = new RelayCommand(ClearCompleted, () => Items.Any(i => i.Status is ConversionStatus.Completed or ConversionStatus.Cancelled));
        PreviewItemCommand = new RelayCommand(PreviewItem, param => param is ConversionItemViewModel vm && File.Exists(vm.FilePath));
        OpenOutputCommand = new RelayCommand(OpenOutput, param => param is ConversionItemViewModel vm && !string.IsNullOrWhiteSpace(vm.OutputPath) && File.Exists(vm.OutputPath));
    }

    public ObservableCollection<ConversionItemViewModel> Items { get; }

    public ObservableCollection<FormatCategory> FormatCategories { get; }

    public SettingsViewModel SettingsViewModel => _settingsViewModel;

    public RelayCommand AddFilesCommand { get; }

    public RelayCommand BrowseForFilesCommand { get; }

    public AsyncRelayCommand StartBatchCommand { get; }

    public RelayCommand StopBatchCommand { get; }

    public RelayCommand RemoveItemCommand { get; }

    public RelayCommand ClearCompletedCommand { get; }

    public RelayCommand PreviewItemCommand { get; }

    public RelayCommand OpenOutputCommand { get; }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                StartBatchCommand.RaiseCanExecuteChanged();
                StopBatchCommand.RaiseCanExecuteChanged();
                RemoveItemCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public ConversionItemViewModel? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }

    public FormatCategory? SelectedFormatCategory
    {
        get => _selectedFormatCategory;
        set
        {
            if (SetProperty(ref _selectedFormatCategory, value))
            {
                _settingsViewModel.SelectedCategoryName = value?.Name;
                SelectedTargetFormat = value?.Formats.FirstOrDefault(f => f.Name == _settingsViewModel.SelectedFormatName) ?? value?.Formats.FirstOrDefault();
            }
        }
    }

    public FormatOption? SelectedTargetFormat
    {
        get => _selectedTargetFormat;
        set
        {
            if (SetProperty(ref _selectedTargetFormat, value))
            {
                _settingsViewModel.SelectedFormatName = value?.Name;
                foreach (var item in Items.Where(i => i.Status is ConversionStatus.Queued or ConversionStatus.Pending))
                {
                    item.TargetFormat = value;
                    item.Refresh();
                }
            }
        }
    }

    public double OverallProgress
    {
        get => _overallProgress;
        private set => SetProperty(ref _overallProgress, value);
    }

    public void HandleDroppedFiles(IEnumerable<string> filePaths)
    {
        AddFiles(filePaths);
    }

    private void RestoreSelectionFromSettings()
    {
        if (_settingsViewModel.SelectedCategoryName is not null)
        {
            var category = FormatCategories.FirstOrDefault(c => string.Equals(c.Name, _settingsViewModel.SelectedCategoryName, StringComparison.OrdinalIgnoreCase));
            if (category is not null)
            {
                SelectedFormatCategory = category;
            }
        }

        if (SelectedFormatCategory is null)
        {
            SelectedFormatCategory = FormatCategories.FirstOrDefault();
        }

        if (SelectedTargetFormat is null && SelectedFormatCategory is not null)
        {
            SelectedTargetFormat = SelectedFormatCategory.Formats.FirstOrDefault();
        }

        if (!string.IsNullOrWhiteSpace(_settingsViewModel.OutputFolder))
        {
            StatusMessage = $"Output folder set to {_settingsViewModel.OutputFolder}";
        }
    }

    private void AddFilesFromPicker()
    {
        var filter = BuildDialogFilter();
        var files = _fileDialogService.OpenFiles(filter, true);
        AddFiles(files);
    }

    private string BuildDialogFilter()
    {
        var parts = new List<string>();
        foreach (var category in FormatCategories)
        {
            var extensions = string.Join(';', category.Formats.Select(f => $"*{f.Extension}"));
            parts.Add($"{category.Name}|{extensions}");
        }

        parts.Add("All files (*.*)|*.*");
        return string.Join('|', parts);
    }

    private void AddFiles(IEnumerable<string> filePaths)
    {
        var added = false;
        foreach (var filePath in filePaths)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                continue;
            }

            if (Items.Any(item => string.Equals(item.FilePath, filePath, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            var model = new ConversionItem(filePath)
            {
                SourceFormat = DetectSourceFormat(filePath),
                TargetFormat = SelectedTargetFormat,
                Status = ConversionStatus.Queued
            };

            var viewModel = new ConversionItemViewModel(model);
            Items.Add(viewModel);
            added = true;
        }

        if (added)
        {
            StatusMessage = $"{Items.Count} item(s) queued.";
            UpdateOverallProgress();
            StartBatchCommand.RaiseCanExecuteChanged();
            ClearCompletedCommand.RaiseCanExecuteChanged();

            if (_settingsViewModel.AutoStartOnDrop && !IsBusy && StartBatchCommand.CanExecute(null))
            {
                StartBatchCommand.Execute(null);
            }
        }
    }

    private string DetectSourceFormat(string filePath)
    {
        var extension = Path.GetExtension(filePath);
        if (string.IsNullOrWhiteSpace(extension))
        {
            return "Unknown";
        }

        extension = extension.TrimStart('.').ToUpperInvariant();
        return extension switch
        {
            "JPG" or "JPEG" => "JPEG Image",
            "PNG" => "PNG Image",
            "TIFF" or "TIF" => "TIFF Image",
            "BMP" => "Bitmap",
            "GIF" => "GIF Image",
            "PDF" => "PDF Document",
            "DOC" or "DOCX" => "Word Document",
            "XLS" or "XLSX" => "Excel Document",
            "TXT" => "Plain Text",
            "MP3" => "MP3 Audio",
            "WAV" => "Waveform Audio",
            "MP4" => "MPEG-4 Video",
            "MKV" => "Matroska Video",
            "MOV" => "QuickTime Video",
            "AVI" => "AVI Video",
            _ => extension + " File"
        };
    }

    private bool CanStartBatch()
    {
        return !IsBusy && Items.Any(item => item.Status is ConversionStatus.Pending or ConversionStatus.Queued or ConversionStatus.Failed);
    }

    private bool CanRemoveItem(object? parameter)
    {
        if (IsBusy)
        {
            return false;
        }

        return parameter is ConversionItemViewModel vm && vm.Status is not ConversionStatus.Processing;
    }

    private void RemoveItem(object? parameter)
    {
        if (parameter is not ConversionItemViewModel vm)
        {
            return;
        }

        vm.PropertyChanged -= OnItemPropertyChanged;
        Items.Remove(vm);
        UpdateOverallProgress();
        ClearCompletedCommand.RaiseCanExecuteChanged();
        StartBatchCommand.RaiseCanExecuteChanged();
        StatusMessage = $"{Items.Count} item(s) queued.";
    }

    private void ClearCompleted()
    {
        var removable = Items.Where(item => item.Status is ConversionStatus.Completed or ConversionStatus.Cancelled).ToList();
        foreach (var item in removable)
        {
            item.PropertyChanged -= OnItemPropertyChanged;
            Items.Remove(item);
        }

        UpdateOverallProgress();
        ClearCompletedCommand.RaiseCanExecuteChanged();
        StartBatchCommand.RaiseCanExecuteChanged();
    }

    private async Task StartBatchAsync()
    {
        if (IsBusy)
        {
            return;
        }

        var itemsToProcess = Items.Where(item => item.Status is ConversionStatus.Pending or ConversionStatus.Failed or ConversionStatus.Queued).ToList();
        if (itemsToProcess.Count == 0)
        {
            StatusMessage = "No pending items to process.";
            return;
        }

        var outputFolder = _settingsViewModel.OutputFolder;
        if (string.IsNullOrWhiteSpace(outputFolder))
        {
            outputFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BatchConversionOutput");
            _settingsViewModel.OutputFolder = outputFolder;
        }

        Directory.CreateDirectory(outputFolder);

        foreach (var item in itemsToProcess)
        {
            if (item.TargetFormat is null)
            {
                item.TargetFormat = SelectedTargetFormat;
            }
            item.Status = ConversionStatus.Pending;
            item.Progress = 0d;
            item.Refresh();
        }

        _batchCancellationTokenSource = new CancellationTokenSource();
        IsBusy = true;
        StatusMessage = "Converting files...";
        UpdateOverallProgress();

        var progress = new Progress<ConversionProgressReport>(HandleProgressReport);

        try
        {
            await _conversionJobService.RunBatchAsync(itemsToProcess.Select(item => item.Model).ToList(), outputFolder, progress, _batchCancellationTokenSource.Token);
            UpdateOverallProgress();
            StatusMessage = "Conversion batch complete.";

            if (_settingsViewModel.EnableNotifications)
            {
                _notificationService.ShowInformation($"Successfully converted {itemsToProcess.Count} item(s).");
            }
        }
        catch (OperationCanceledException)
        {
            foreach (var item in itemsToProcess.Where(i => i.Status is ConversionStatus.Pending))
            {
                item.Status = ConversionStatus.Queued;
                item.Progress = 0;
                item.Refresh();
            }

            StatusMessage = "Conversion cancelled.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Conversion failed.";
            if (_settingsViewModel.EnableNotifications)
            {
                _notificationService.ShowError(ex.Message);
            }

            foreach (var item in itemsToProcess.Where(i => i.Status is ConversionStatus.Pending))
            {
                item.Status = ConversionStatus.Queued;
                item.Progress = 0;
                item.Refresh();
            }
        }
        finally
        {
            _batchCancellationTokenSource?.Dispose();
            _batchCancellationTokenSource = null;
            IsBusy = false;
            UpdateOverallProgress();
            StartBatchCommand.RaiseCanExecuteChanged();
            ClearCompletedCommand.RaiseCanExecuteChanged();
        }
    }

    private void StopBatch()
    {
        if (!IsBusy)
        {
            return;
        }

        _batchCancellationTokenSource?.Cancel();
        StatusMessage = "Stopping conversion...";
    }

    private void PreviewItem(object? parameter)
    {
        if (parameter is not ConversionItemViewModel item || !File.Exists(item.FilePath))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(item.FilePath)
            {
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            _notificationService.ShowError($"Unable to preview file: {ex.Message}");
        }
    }

    private void OpenOutput(object? parameter)
    {
        if (parameter is not ConversionItemViewModel item)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(item.OutputPath) && File.Exists(item.OutputPath))
        {
            try
            {
                Process.Start(new ProcessStartInfo(item.OutputPath)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                _notificationService.ShowError($"Unable to open output file: {ex.Message}");
            }
        }
        else if (!string.IsNullOrWhiteSpace(_settingsViewModel.OutputFolder) && Directory.Exists(_settingsViewModel.OutputFolder))
        {
            try
            {
                Process.Start(new ProcessStartInfo(_settingsViewModel.OutputFolder)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                _notificationService.ShowError($"Unable to open output folder: {ex.Message}");
            }
        }
    }

    private void HandleProgressReport(ConversionProgressReport report)
    {
        var itemViewModel = Items.FirstOrDefault(item => ReferenceEquals(item.Model, report.Item));
        if (itemViewModel is null)
        {
            return;
        }

        itemViewModel.Status = report.Status;
        itemViewModel.Progress = report.Progress;
        itemViewModel.OutputPath = report.Item.OutputPath;
        itemViewModel.Refresh();

        ClearCompletedCommand.RaiseCanExecuteChanged();
        StartBatchCommand.RaiseCanExecuteChanged();
        UpdateOverallProgress();

        if (report.Status == ConversionStatus.Failed && report.Error is not null && _settingsViewModel.EnableNotifications)
        {
            _notificationService.ShowError($"Failed to convert {itemViewModel.FileName}: {report.Error.Message}");
        }
    }

    private void UpdateOverallProgress()
    {
        if (Items.Count == 0)
        {
            OverallProgress = 0;
            return;
        }

        OverallProgress = Items.Average(item => item.Progress);
    }

    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (ConversionItemViewModel item in e.OldItems)
            {
                item.PropertyChanged -= OnItemPropertyChanged;
            }
        }

        if (e.NewItems is not null)
        {
            foreach (ConversionItemViewModel item in e.NewItems)
            {
                item.PropertyChanged += OnItemPropertyChanged;
            }
        }

        UpdateOverallProgress();
        ClearCompletedCommand.RaiseCanExecuteChanged();
        StartBatchCommand.RaiseCanExecuteChanged();
    }

    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ConversionItemViewModel.Progress) or nameof(ConversionItemViewModel.Status))
        {
            UpdateOverallProgress();
            ClearCompletedCommand.RaiseCanExecuteChanged();
            StartBatchCommand.RaiseCanExecuteChanged();
            RemoveItemCommand.RaiseCanExecuteChanged();
        }
    }

    private static IEnumerable<FormatCategory> BuildFormatCatalog()
    {
        return new List<FormatCategory>
        {
            new("Images", new []
            {
                new FormatOption("JPEG Image", ".jpg", "images"),
                new FormatOption("PNG Image", ".png", "images"),
                new FormatOption("TIFF Image", ".tiff", "images"),
                new FormatOption("Bitmap", ".bmp", "images"),
                new FormatOption("GIF Image", ".gif", "images")
            }),
            new("Documents", new []
            {
                new FormatOption("PDF Document", ".pdf", "documents"),
                new FormatOption("Word Document", ".docx", "documents"),
                new FormatOption("Plain Text", ".txt", "documents"),
                new FormatOption("Markdown", ".md", "documents")
            }),
            new("Audio", new []
            {
                new FormatOption("MP3 Audio", ".mp3", "audio"),
                new FormatOption("Waveform Audio", ".wav", "audio"),
                new FormatOption("FLAC Audio", ".flac", "audio")
            }),
            new("Video", new []
            {
                new FormatOption("MP4 Video", ".mp4", "video"),
                new FormatOption("Matroska Video", ".mkv", "video"),
                new FormatOption("MOV Video", ".mov", "video")
            }),
            new("Archive", new []
            {
                new FormatOption("Zip Archive", ".zip", "archive"),
                new FormatOption("7z Archive", ".7z", "archive"),
                new FormatOption("Tarball", ".tar", "archive")
            })
        };
    }
}
