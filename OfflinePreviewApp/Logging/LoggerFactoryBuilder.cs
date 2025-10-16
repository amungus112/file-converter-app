using System;
using System.IO;

namespace OfflinePreviewApp.Logging
{
    public static class LoggerFactoryBuilder
    {
        public static ILoggerFactory Create(string logDirectory)
        {
            if (string.IsNullOrWhiteSpace(logDirectory))
            {
                throw new ArgumentException("Log directory is required", nameof(logDirectory));
            }

            var fullPath = Path.GetFullPath(logDirectory);
            Directory.CreateDirectory(fullPath);
            return new FileLoggerFactory(fullPath);
        }
    }
}
