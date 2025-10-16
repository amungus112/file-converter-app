using System;
using System.Collections.Concurrent;
using System.IO;

namespace OfflinePreviewApp.Logging
{
    internal sealed class FileLoggerFactory : ILoggerFactory, IDisposable
    {
        private readonly StreamWriter _writer;
        private readonly object _lock = new();
        private readonly ConcurrentDictionary<string, FileLogger> _loggers = new();
        private bool _disposed;

        public FileLoggerFactory(string logDirectory)
        {
            LogDirectory = logDirectory;
            Directory.CreateDirectory(logDirectory);
            LogFilePath = Path.Combine(logDirectory, $"offline-preview-{DateTime.UtcNow:yyyyMMdd_HHmmss}.log");
            var stream = new FileStream(LogFilePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            _writer = new StreamWriter(stream) { AutoFlush = true };
        }

        public string LogDirectory { get; }

        public string LogFilePath { get; }

        public ILogger CreateLogger(string categoryName)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(FileLoggerFactory));
            }

            return _loggers.GetOrAdd(categoryName, name => new FileLogger(name, _writer, _lock));
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _writer.Dispose();
        }
    }
}
