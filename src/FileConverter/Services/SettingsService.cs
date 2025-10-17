using System.Text.Json;
using FileConverter.Models;

namespace FileConverter.Services;

public sealed class SettingsService
{
    private readonly string _portableSettingsPath;
    private readonly string _roamingSettingsPath;
    private readonly string _activeSettingsPath;

    public SettingsService()
    {
        var baseDirectory = AppContext.BaseDirectory;
        _portableSettingsPath = Path.Combine(baseDirectory, "FileConverter.settings.json");

        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var roamingDirectory = Path.Combine(localAppData, "FileConverter");
        Directory.CreateDirectory(roamingDirectory);
        _roamingSettingsPath = Path.Combine(roamingDirectory, "settings.json");

        _activeSettingsPath = ResolveSettingsPath();
    }

    public string SettingsLocation => _activeSettingsPath;

    public async Task<UserSettings> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_activeSettingsPath))
        {
            return new UserSettings
            {
                UsePortableStorage = string.Equals(_activeSettingsPath, _portableSettingsPath, StringComparison.OrdinalIgnoreCase)
            };
        }

        await using var stream = File.OpenRead(_activeSettingsPath);
        var settings = await JsonSerializer.DeserializeAsync<UserSettings>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        }, cancellationToken);

        settings ??= new UserSettings();
        settings.UsePortableStorage = string.Equals(_activeSettingsPath, _portableSettingsPath, StringComparison.OrdinalIgnoreCase);
        return settings;
    }

    public async Task SaveAsync(UserSettings settings, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_activeSettingsPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        settings.UsePortableStorage = string.Equals(_activeSettingsPath, _portableSettingsPath, StringComparison.OrdinalIgnoreCase);

        await using var stream = File.Create(_activeSettingsPath);
        await JsonSerializer.SerializeAsync(stream, settings, new JsonSerializerOptions
        {
            WriteIndented = true
        }, cancellationToken);
    }

    private string ResolveSettingsPath()
    {
        if (File.Exists(_portableSettingsPath))
        {
            return _portableSettingsPath;
        }

        var portableDirectory = Path.GetDirectoryName(_portableSettingsPath);
        if (!string.IsNullOrEmpty(portableDirectory) && IsDirectoryWritable(portableDirectory))
        {
            return _portableSettingsPath;
        }

        return _roamingSettingsPath;
    }

    private static bool IsDirectoryWritable(string directory)
    {
        try
        {
            Directory.CreateDirectory(directory);
            var testFile = Path.Combine(directory, Path.GetRandomFileName());
            using (File.Create(testFile, 1, FileOptions.DeleteOnClose))
            {
                // Intentionally empty.
            }

            return true;
        }
        catch
        {
            return false;
        }
    }
}
