using System;
using System.Collections.Concurrent;
using System.IO;
using ConversionPipeline.Core.FileSystem;

namespace ConversionPipeline.Tests.Fakes;

public sealed class FakeFileSystem : IFileSystem
{
    private readonly ConcurrentDictionary<string, bool> _files = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _directories = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, bool> _writableDirectories = new(StringComparer.OrdinalIgnoreCase);

    public FakeFileSystem WithFile(string path)
    {
        _files[path] = true;
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            WithDirectory(directory);
        }

        return this;
    }

    public FakeFileSystem WithDirectory(string path, bool writable = true)
    {
        _directories[path] = true;
        _writableDirectories[path] = writable;
        return this;
    }

    public bool FileExists(string path) => _files.ContainsKey(path);

    public bool DirectoryExists(string path) => _directories.ContainsKey(path);

    public bool CanWriteToDirectory(string path)
    {
        if (!_directories.ContainsKey(path))
        {
            return false;
        }

        return _writableDirectories.TryGetValue(path, out var writable) && writable;
    }
}
