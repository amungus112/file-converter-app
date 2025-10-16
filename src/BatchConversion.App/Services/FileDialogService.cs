using Microsoft.Win32;
using System.Windows.Forms;

namespace BatchConversion.App.Services;

public class FileDialogService : IFileDialogService
{
    public IEnumerable<string> OpenFiles(string filter, bool allowMultiple = true)
    {
        var dialog = new OpenFileDialog
        {
            Filter = string.IsNullOrWhiteSpace(filter) ? "All files (*.*)|*.*" : filter,
            Multiselect = allowMultiple,
            CheckFileExists = true,
            DereferenceLinks = true
        };

        return dialog.ShowDialog() == true ? dialog.FileNames : Array.Empty<string>();
    }

    public string? PickFolder(string? initialPath = null)
    {
        using var dialog = new FolderBrowserDialog
        {
            SelectedPath = string.IsNullOrWhiteSpace(initialPath) ? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) : initialPath,
            ShowNewFolderButton = true,
            Description = "Select an output folder"
        };

        var result = dialog.ShowDialog();
        return result == DialogResult.OK ? dialog.SelectedPath : null;
    }
}
