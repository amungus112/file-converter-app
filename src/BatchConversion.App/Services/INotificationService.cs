namespace BatchConversion.App.Services;

public interface INotificationService
{
    void ShowInformation(string message, string? caption = null);

    void ShowError(string message, string? caption = null);
}
