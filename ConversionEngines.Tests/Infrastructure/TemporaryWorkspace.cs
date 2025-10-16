using System;
using System.IO;

namespace ConversionEngines.Tests.Infrastructure;

public sealed class TemporaryWorkspace : IDisposable
{
    public TemporaryWorkspace()
    {
        DirectoryPath = Path.Combine(Path.GetTempPath(), "ConversionManagerTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(DirectoryPath);
    }

    public string DirectoryPath { get; }

    public string GetPath(string relativePath)
    {
        return Path.Combine(DirectoryPath, relativePath);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(DirectoryPath))
            {
                Directory.Delete(DirectoryPath, recursive: true);
            }
        }
        catch
        {
            // best effort cleanup
        }
    }
}
