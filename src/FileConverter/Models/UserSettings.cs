using System.Text.Json.Serialization;

namespace FileConverter.Models;

public sealed class UserSettings
{
    [JsonPropertyName("lastInputPath")]
    public string LastInputPath { get; set; } = string.Empty;

    [JsonPropertyName("lastOutputDirectory")]
    public string LastOutputDirectory { get; set; } = string.Empty;

    [JsonPropertyName("preferredImageFormat")]
    public string PreferredImageFormat { get; set; } = "png";

    [JsonPropertyName("preferredVideoFormat")]
    public string PreferredVideoFormat { get; set; } = "mp4";

    [JsonPropertyName("usePortableStorage")]
    public bool UsePortableStorage { get; set; } = true;
}
