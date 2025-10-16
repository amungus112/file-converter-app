using System;
using System.IO;
using System.Text;

namespace OfflinePreviewApp.Logging
{
    internal sealed class FileLogger : ILogger
    {
        private readonly string _category;
        private readonly StreamWriter _writer;
        private readonly object _lock;

        public FileLogger(string category, StreamWriter writer, object syncLock)
        {
            _category = category;
            _writer = writer;
            _lock = syncLock;
        }

        public void Trace(string message) => Write("TRACE", message);

        public void Info(string message) => Write("INFO", message);

        public void Warn(string message) => Write("WARN", message);

        public void Error(string message, Exception? exception = null)
        {
            if (exception == null)
            {
                Write("ERROR", message);
            }
            else
            {
                Write("ERROR", message, exception);
            }
        }

        private void Write(string level, string message, Exception? exception = null)
        {
            var line = new StringBuilder();
            var timestamp = DateTime.UtcNow.ToString("o");
            line.Append(timestamp).Append(' ')
                .Append('[').Append(level).Append(']').Append(' ')
                .Append(_category).Append(" - ")
                .Append(message);

            lock (_lock)
            {
                _writer.WriteLine(line.ToString());
                if (exception != null)
                {
                    _writer.WriteLine(exception.ToString());
                }

                _writer.Flush();
            }
        }
    }
}
