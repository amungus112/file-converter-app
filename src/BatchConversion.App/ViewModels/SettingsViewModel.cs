using BatchConversion.App.Infrastructure;
using BatchConversion.App.Models;
using BatchConversion.App.Services;

namespace BatchConversion.App.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private readonly IUserSettingsService _settingsService;
    private readonly IFileDialogService _fileDialogService;
    private readonly UserSettings _userSettings;
    private string _outputFolder = string.Empty;
    private bool _autoStartOnDrop;
    private bool _enableNotifications;
    private string? _selectedCategoryName;
    private string? _selectedFormatName;

    public SettingsViewModel(IUserSettingsService settingsService, IFileDialogService fileDialogService, UserSettings userSettings)
    {
        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
        _fileDialogService = fileDialogService ?? throw new ArgumentNullException(nameof(fileDialogService));
        _userSettings = userSettings ?? new UserSettings();

        _outputFolder = _userSettings.LastOutputFolder ?? string.Empty;
        _autoStartOnDrop = _userSettings.AutoStartOnDrop;
        _enableNotifications = _userSettings.EnableNotifications;
        _selectedCategoryName = _userSettings.SelectedCategoryName;
        _selectedFormatName = _userSettings.SelectedFormatName;

        BrowseForOutputFolderCommand = new RelayCommand(BrowseForOutputFolder);
    }

    public RelayCommand BrowseForOutputFolderCommand { get; }

    public string OutputFolder
    {
        get => _outputFolder;
        set
        {
            var normalized = value?.Trim() ?? string.Empty;
            if (SetProperty(ref _outputFolder, normalized))
            {
                _userSettings.LastOutputFolder = string.IsNullOrWhiteSpace(normalized) ? null : normalized;
                Persist();
            }
        }
    }

    public bool AutoStartOnDrop
    {
        get => _autoStartOnDrop;
        set
        {
            if (SetProperty(ref _autoStartOnDrop, value))
            {
                _userSettings.AutoStartOnDrop = value;
                Persist();
            }
        }
    }

    public bool EnableNotifications
    {
        get => _enableNotifications;
        set
        {
            if (SetProperty(ref _enableNotifications, value))
            {
                _userSettings.EnableNotifications = value;
                Persist();
            }
        }
    }

    public string? SelectedCategoryName
    {
        get => _selectedCategoryName;
        set
        {
            if (SetProperty(ref _selectedCategoryName, value))
            {
                _userSettings.SelectedCategoryName = value;
                Persist();
            }
        }
    }

    public string? SelectedFormatName
    {
        get => _selectedFormatName;
        set
        {
            if (SetProperty(ref _selectedFormatName, value))
            {
                _userSettings.SelectedFormatName = value;
                Persist();
            }
        }
    }

    public void Persist()
    {
        _settingsService.Save(_userSettings);
    }

    private void BrowseForOutputFolder()
    {
        var folder = _fileDialogService.PickFolder(OutputFolder);
        if (!string.IsNullOrWhiteSpace(folder))
        {
            OutputFolder = folder!;
        }
    }
}
