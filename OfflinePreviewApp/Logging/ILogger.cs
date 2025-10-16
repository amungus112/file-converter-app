using System;

namespace OfflinePreviewApp.Logging
{
    public interface ILogger
    {
        void Trace(string message);

        void Info(string message);

        void Warn(string message);

        void Error(string message, Exception? exception = null);
    }
}
