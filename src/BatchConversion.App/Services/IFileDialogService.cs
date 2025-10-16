namespace BatchConversion.App.Services;

public interface IFileDialogService
{
    IEnumerable<string> OpenFiles(string filter, bool allowMultiple = true);

    string? PickFolder(string? initialPath = null);
}
