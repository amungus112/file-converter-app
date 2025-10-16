using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;

namespace OfflinePreviewApp.Services
{
    public class PreviewManager
    {
        private readonly PreviewCache _cache;
        private readonly ILogger _logger;
        private readonly IDictionary<QueueItemCategory, IPreviewProvider> _providers;

        public PreviewManager(PreviewCache cache, ILogger logger)
        {
            _cache = cache;
            _logger = logger;
            _providers = new Dictionary<QueueItemCategory, IPreviewProvider>
            {
                { QueueItemCategory.Image, new ImagePreviewProvider(logger) },
                { QueueItemCategory.Pdf, new PdfPreviewProvider(logger) },
                { QueueItemCategory.Audio, new AudioPreviewProvider(logger) },
                { QueueItemCategory.Video, new VideoPreviewProvider(logger) }
            };
        }

        public async Task<PreviewResult> GetPreviewAsync(QueueItem item, CancellationToken cancellationToken)
        {
            if (!_providers.TryGetValue(item.Category, out var provider))
            {
                _logger.Warn($"No preview provider registered for {item.Category}");
                return PreviewResult.Unsupported("Preview not available for this file type").WithTitle(item.DisplayName);
            }

            var cacheKey = BuildCacheKey(item, provider);
            try
            {
                var result = await _cache.GetOrAddAsync(cacheKey, directory =>
                {
                    var context = new PreviewGenerationContext(directory, _logger);
                    return provider.GenerateAsync(item, context, cancellationToken);
                }).ConfigureAwait(false);

                return result;
            }
            catch (Exception ex) when (ex is OperationCanceledException)
            {
                _logger.Warn($"Preview generation cancelled for {item.FilePath}");
                return PreviewResult.Unsupported("Preview cancelled").WithTitle(item.DisplayName);
            }
            catch (Exception ex)
            {
                _logger.Error($"Preview generation failed for {item.FilePath}", ex);
                return PreviewResult.Error("Preview generation failed", ex).WithTitle(item.DisplayName);
            }
        }

        private static string BuildCacheKey(QueueItem item, IPreviewProvider provider)
        {
            using var hasher = SHA256.Create();
            var input = $"{item.FilePath.ToLowerInvariant()}|{item.LastModifiedUtc.Ticks}|{provider.Category}";
            var hashBytes = hasher.ComputeHash(Encoding.UTF8.GetBytes(input));
            return BitConverter.ToString(hashBytes).Replace("-", string.Empty);
        }
    }
}
