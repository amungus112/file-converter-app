using System.Windows;

namespace BatchConversion.App.Services;

public class NotificationService : INotificationService
{
    public void ShowInformation(string message, string? caption = null)
    {
        Show(message, caption ?? "Conversion complete", MessageBoxImage.Information);
    }

    public void ShowError(string message, string? caption = null)
    {
        Show(message, caption ?? "Conversion error", MessageBoxImage.Error);
    }

    private static void Show(string message, string caption, MessageBoxImage image)
    {
        if (Application.Current?.Dispatcher is { } dispatcher && !dispatcher.CheckAccess())
        {
            dispatcher.Invoke(() => MessageBox.Show(Application.Current.MainWindow ?? new Window(), message, caption, MessageBoxButton.OK, image));
        }
        else
        {
            MessageBox.Show(Application.Current?.MainWindow ?? new Window(), message, caption, MessageBoxButton.OK, image);
        }
    }
}
