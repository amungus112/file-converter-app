using System;
using System.IO;

namespace ConversionPipeline.Core.FileSystem;

/// <summary>
/// Default implementation that touches the physical file system.
/// </summary>
public sealed class PhysicalFileSystem : IFileSystem
{
    public bool FileExists(string path) => File.Exists(path);

    public bool DirectoryExists(string path) => Directory.Exists(path);

    public bool CanWriteToDirectory(string path)
    {
        try
        {
            var directory = new DirectoryInfo(path);
            if (!directory.Exists)
            {
                return false;
            }

            var testFilePath = Path.Combine(path, $".__writecheck_{Guid.NewGuid():N}");
            using (File.Create(testFilePath, 1, FileOptions.DeleteOnClose))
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
