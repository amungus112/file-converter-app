using System;
using System.IO;

namespace OfflinePreviewApp.Models
{
    public class QueueItem
    {
        public QueueItem(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path must be provided", nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Queue item not found", filePath);
            }

            FilePath = filePath;
            DisplayName = Path.GetFileName(filePath);
            LastModifiedUtc = File.GetLastWriteTimeUtc(filePath);
            Category = DetermineCategory(Path.GetExtension(filePath));
        }

        public string FilePath { get; }

        public string DisplayName { get; }

        public DateTime LastModifiedUtc { get; }

        public QueueItemCategory Category { get; }

        private static QueueItemCategory DetermineCategory(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                return QueueItemCategory.Other;
            }

            extension = extension.TrimStart('.').ToLowerInvariant();

            if (extension is "jpg" or "jpeg" or "png" or "gif" or "bmp" or "tiff" or "tif" or "webp")
            {
                return QueueItemCategory.Image;
            }

            if (extension is "pdf")
            {
                return QueueItemCategory.Pdf;
            }

            if (extension is "mp3" or "wav" or "wma" or "aac" or "flac" or "ogg" or "m4a")
            {
                return QueueItemCategory.Audio;
            }

            if (extension is "mp4" or "mov" or "avi" or "mkv" or "wmv" or "m4v" or "webm")
            {
                return QueueItemCategory.Video;
            }

            return QueueItemCategory.Other;
        }
    }
}
