using System.IO;

namespace ConversionPipeline.Core.FileSystem;

/// <summary>
/// Lightweight abstraction over file-system interactions to enable testing.
/// </summary>
public interface IFileSystem
{
    bool FileExists(string path);

    bool DirectoryExists(string path);

    bool CanWriteToDirectory(string path);
}
