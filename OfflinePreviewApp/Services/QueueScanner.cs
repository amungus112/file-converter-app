using System;
using System.Collections.Generic;
using System.IO;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;

namespace OfflinePreviewApp.Services
{
    public class QueueScanner
    {
        private readonly ILogger _logger;

        public QueueScanner(ILogger logger)
        {
            _logger = logger;
        }

        public IEnumerable<QueueItem> LoadFromDirectory(string directoryPath, bool includeSubdirectories = true)
        {
            if (!Directory.Exists(directoryPath))
            {
                _logger.Warn($"Queue directory '{directoryPath}' does not exist");
                yield break;
            }

            var searchOption = includeSubdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

            foreach (var file in Directory.EnumerateFiles(directoryPath, "*", searchOption))
            {
                QueueItem? item = null;
                try
                {
                    item = new QueueItem(file);
                }
                catch (Exception ex)
                {
                    _logger.Warn($"Skipping queue item '{file}': {ex.Message}");
                }

                if (item != null)
                {
                    yield return item;
                }
            }
        }
    }
}
