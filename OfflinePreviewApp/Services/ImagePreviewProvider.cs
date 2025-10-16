using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace OfflinePreviewApp.Services
{
    public class ImagePreviewProvider : IPreviewProvider
    {
        private readonly ILogger _logger;

        public ImagePreviewProvider(ILogger logger)
        {
            _logger = logger;
        }

        public QueueItemCategory Category => QueueItemCategory.Image;

        public async Task<PreviewResult> GenerateAsync(QueueItem item, PreviewGenerationContext context, CancellationToken cancellationToken)
        {
            try
            {
                var targetPath = context.CreateArtifactPath("thumbnail.png");

                await using var inputStream = File.OpenRead(item.FilePath);
                using var image = await Image.LoadAsync(inputStream, cancellationToken).ConfigureAwait(false);

                var previewSize = CalculateThumbnailSize(image.Width, image.Height, 512);
                var originalDimensions = $"Original: {image.Width}x{image.Height}";

                image.Mutate(operation => operation.Resize(new ResizeOptions
                {
                    Size = previewSize,
                    Mode = ResizeMode.Max,
                    Sampler = KnownResamplers.Lanczos3
                }));

                await image.SaveAsPngAsync(targetPath, cancellationToken).ConfigureAwait(false);

                return PreviewResult.Image(targetPath, $"{originalDimensions}\nPreview: {previewSize.Width}x{previewSize.Height}")
                    .WithTitle(item.DisplayName);
            }
            catch (Exception ex)
            {
                _logger.Error($"Image preview failed for {item.FilePath}", ex);
                return PreviewResult.Error("Image preview failed", ex)
                    .WithTitle(item.DisplayName);
            }
        }

        private static Size CalculateThumbnailSize(int width, int height, int maxSize)
        {
            if (width <= maxSize && height <= maxSize)
            {
                return new Size(width, height);
            }

            var ratio = (double)width / height;
            if (ratio > 1)
            {
                var scaledHeight = (int)Math.Round(maxSize / ratio);
                return new Size(maxSize, Math.Max(1, scaledHeight));
            }
            else
            {
                var scaledWidth = (int)Math.Round(maxSize * ratio);
                return new Size(Math.Max(1, scaledWidth), maxSize);
            }
        }
    }
}
