using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ImageMagick;
using iTextSharp.text.pdf;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;

namespace OfflinePreviewApp.Services
{
    public class PdfPreviewProvider : IPreviewProvider
    {
        private readonly ILogger _logger;

        public PdfPreviewProvider(ILogger logger)
        {
            _logger = logger;
        }

        public QueueItemCategory Category => QueueItemCategory.Pdf;

        public async Task<PreviewResult> GenerateAsync(QueueItem item, PreviewGenerationContext context, CancellationToken cancellationToken)
        {
            try
            {
                return await Task.Run(() => GenerateInternal(item, context), cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is OperationCanceledException)
            {
                _logger.Warn($"PDF preview cancelled for {item.FilePath}");
                return PreviewResult.Unsupported("Preview cancelled").WithTitle(item.DisplayName);
            }
            catch (Exception ex)
            {
                _logger.Error($"PDF preview failed for {item.FilePath}", ex);
                return PreviewResult.Error("Unable to generate PDF preview", ex).WithTitle(item.DisplayName);
            }
        }

        private PreviewResult GenerateInternal(QueueItem item, PreviewGenerationContext context)
        {
            var outputPath = context.CreateArtifactPath("pdf-preview.png");
            int pageCount;

            using (var reader = new PdfReader(item.FilePath))
            {
                pageCount = reader.NumberOfPages;
            }

            var readSettings = new MagickReadSettings
            {
                Density = new Density(144, 144),
                FrameCount = 1,
                FrameIndex = 0
            };

            using var collection = new MagickImageCollection();
            collection.Read(item.FilePath, readSettings);

            if (collection.Count == 0)
            {
                return PreviewResult.Unsupported("Unable to render PDF preview").WithTitle(item.DisplayName);
            }

            using var page = (MagickImage)collection[0].Clone();
            page.Format = MagickFormat.Png;
            page.Write(outputPath);

            var description = $"Pages: {pageCount}\nRendered at {readSettings.Density?.X:F0} DPI";
            return PreviewResult.Image(outputPath, description).WithTitle(item.DisplayName);
        }
    }
}
