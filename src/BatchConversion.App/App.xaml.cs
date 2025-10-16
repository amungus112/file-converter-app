using System.Windows;
using BatchConversion.App.Services;
using BatchConversion.App.ViewModels;

namespace BatchConversion.App;

public partial class App : Application
{
    private SettingsViewModel? _settingsViewModel;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var userSettingsService = new UserSettingsService();
        var fileDialogService = new FileDialogService();
        var notificationService = new NotificationService();
        var conversionJobService = new ConversionJobService();

        var userSettings = userSettingsService.Load();
        _settingsViewModel = new SettingsViewModel(userSettingsService, fileDialogService, userSettings);

        var mainViewModel = new MainViewModel(conversionJobService, fileDialogService, notificationService, _settingsViewModel);

        var mainWindow = new MainWindow
        {
            DataContext = mainViewModel
        };

        MainWindow = mainWindow;
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _settingsViewModel?.Persist();
        base.OnExit(e);
    }
}
