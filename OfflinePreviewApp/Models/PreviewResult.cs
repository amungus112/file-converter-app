using System;

namespace OfflinePreviewApp.Models
{
    public class PreviewResult
    {
        private PreviewResult(PreviewKind kind)
        {
            Kind = kind;
        }

        public PreviewKind Kind { get; private set; }

        public string? Title { get; private set; }

        public string? Description { get; private set; }

        public string? ImagePath { get; private set; }

        public string? MediaPath { get; private set; }

        public TimeSpan? ClipDuration { get; private set; }

        public bool Success { get; private set; }

        public string? ErrorMessage { get; private set; }

        public bool SupportsCaching { get; private set; } = true;

        public static PreviewResult Image(string imagePath, string? description = null)
        {
            return new PreviewResult(PreviewKind.Image)
            {
                ImagePath = imagePath,
                Description = description,
                Success = true
            };
        }

        public static PreviewResult MediaClip(string mediaPath, TimeSpan clipDuration, string? description = null)
        {
            return new PreviewResult(PreviewKind.MediaClip)
            {
                MediaPath = mediaPath,
                ClipDuration = clipDuration,
                Description = description,
                Success = true
            };
        }

        public static PreviewResult Metadata(string title, string description)
        {
            return new PreviewResult(PreviewKind.Metadata)
            {
                Title = title,
                Description = description,
                Success = true
            };
        }

        public static PreviewResult Text(string title, string body)
        {
            return new PreviewResult(PreviewKind.Text)
            {
                Title = title,
                Description = body,
                Success = true
            };
        }

        public static PreviewResult Unsupported(string message)
        {
            return new PreviewResult(PreviewKind.Unsupported)
            {
                Description = message,
                Success = false,
                SupportsCaching = false
            };
        }

        public static PreviewResult Error(string message, Exception exception)
        {
            return new PreviewResult(PreviewKind.Error)
            {
                Description = message,
                ErrorMessage = exception.ToString(),
                Success = false,
                SupportsCaching = false
            };
        }

        public PreviewResult WithTitle(string? title)
        {
            Title = title;
            return this;
        }

        public PreviewResult WithDescription(string? description)
        {
            Description = description;
            return this;
        }
    }
}
