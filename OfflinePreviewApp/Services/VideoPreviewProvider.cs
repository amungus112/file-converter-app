using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ImageMagick;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;
using TagLib;

namespace OfflinePreviewApp.Services
{
    public class VideoPreviewProvider : IPreviewProvider
    {
        private readonly ILogger _logger;

        public VideoPreviewProvider(ILogger logger)
        {
            _logger = logger;
        }

        public QueueItemCategory Category => QueueItemCategory.Video;

        public async Task<PreviewResult> GenerateAsync(QueueItem item, PreviewGenerationContext context, CancellationToken cancellationToken)
        {
            try
            {
                return await Task.Run(() => GenerateInternal(item, context), cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is OperationCanceledException)
            {
                _logger.Warn($"Video preview cancelled for {item.FilePath}");
                return PreviewResult.Unsupported("Preview cancelled").WithTitle(item.DisplayName);
            }
            catch (Exception ex)
            {
                _logger.Error($"Video preview failed for {item.FilePath}", ex);
                return PreviewResult.Error("Unable to generate video preview", ex).WithTitle(item.DisplayName);
            }
        }

        private PreviewResult GenerateInternal(QueueItem item, PreviewGenerationContext context)
        {
            string? posterPath = null;
            try
            {
                var posterCandidate = context.CreateArtifactPath("video-poster.png");
                var magickSettings = new MagickReadSettings
                {
                    FrameIndex = 0,
                    FrameCount = 1
                };

                using var frames = new MagickImageCollection();
                frames.Read(item.FilePath, magickSettings);
                if (frames.Count > 0)
                {
                    using var poster = (MagickImage)frames[0].Clone();
                    poster.Format = MagickFormat.Png;
                    poster.Write(posterCandidate);
                    posterPath = posterCandidate;
                }
            }
            catch (Exception ex)
            {
                _logger.Warn($"Poster extraction failed for {item.FilePath}: {ex.Message}");
                posterPath = null;
            }

            var description = BuildMetadataDescription(item);

            if (!string.IsNullOrWhiteSpace(posterPath))
            {
                return PreviewResult.Image(posterPath, description).WithTitle(item.DisplayName);
            }

            return PreviewResult.Metadata(item.DisplayName, description);
        }

        private string BuildMetadataDescription(QueueItem item)
        {
            var info = new FileInfo(item.FilePath);
            try
            {
                using var tagFile = TagLib.File.Create(item.FilePath);
                var builder = new StringBuilder();
                builder.AppendLine($"Title: {tagFile.Tag.Title ?? item.DisplayName}");
                builder.AppendLine($"Duration: {tagFile.Properties.Duration}");
                if (tagFile.Properties.VideoWidth > 0 && tagFile.Properties.VideoHeight > 0)
                {
                    builder.AppendLine($"Resolution: {tagFile.Properties.VideoWidth}x{tagFile.Properties.VideoHeight} @ {tagFile.Properties.VideoFrameRate:F2}fps");
                }
                if (!string.IsNullOrWhiteSpace(tagFile.Properties.Codecs))
                {
                    builder.AppendLine($"Codecs: {tagFile.Properties.Codecs}");
                }
                builder.AppendLine($"Size: {info.Length / 1024.0 / 1024.0:F1} MB");
                if (tagFile.Tag.Performers.Length > 0)
                {
                    builder.AppendLine($"Cast/Artists: {string.Join(", ", tagFile.Tag.Performers)}");
                }
                return builder.ToString();
            }
            catch (Exception ex)
            {
                _logger.Warn($"Unable to read video metadata for {item.FilePath}: {ex.Message}");
                var builder = new StringBuilder();
                builder.AppendLine(item.DisplayName);
                builder.AppendLine($"Path: {item.FilePath}");
                builder.AppendLine($"Size: {info.Length / 1024.0 / 1024.0:F1} MB");
                return builder.ToString();
            }
        }
    }
}
