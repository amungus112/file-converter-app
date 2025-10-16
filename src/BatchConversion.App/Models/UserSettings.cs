namespace BatchConversion.App.Models;

public class UserSettings
{
    public string? LastOutputFolder { get; set; }

    public string? SelectedCategoryName { get; set; }

    public string? SelectedFormatName { get; set; }

    public bool AutoStartOnDrop { get; set; } = false;

    public bool EnableNotifications { get; set; } = true;
}
