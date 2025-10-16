using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;

namespace OfflinePreviewApp.Services
{
    public class PreviewCache : IDisposable
    {
        private readonly ConcurrentDictionary<string, Lazy<Task<PreviewResult>>> _cache = new();
        private readonly string _rootDirectory;
        private readonly ILogger _logger;

        public PreviewCache(ILogger logger)
        {
            _logger = logger;
            _rootDirectory = Path.Combine(Path.GetTempPath(), "OfflinePreviewApp", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_rootDirectory);
        }

        public Task<PreviewResult> GetOrAddAsync(string cacheKey, Func<string, Task<PreviewResult>> factory)
        {
            var lazy = _cache.GetOrAdd(cacheKey, key => new Lazy<Task<PreviewResult>>(() => CreateEntryAsync(key, factory)));
            return lazy.Value;
        }

        public string GetCacheDirectory(string cacheKey)
        {
            return Path.Combine(_rootDirectory, cacheKey);
        }

        public IReadOnlyCollection<string> SnapshotArtifacts()
        {
            if (!Directory.Exists(_rootDirectory))
            {
                return Array.Empty<string>();
            }

            var files = Directory.GetFiles(_rootDirectory, "*", SearchOption.AllDirectories);
            return files;
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(_rootDirectory))
                {
                    Directory.Delete(_rootDirectory, recursive: true);
                }
            }
            catch (Exception ex)
            {
                _logger.Warn($"Failed to remove preview cache directory {_rootDirectory}: {ex.Message}");
            }
        }

        private async Task<PreviewResult> CreateEntryAsync(string cacheKey, Func<string, Task<PreviewResult>> factory)
        {
            var directory = GetCacheDirectory(cacheKey);
            Directory.CreateDirectory(directory);

            try
            {
                var result = await factory(directory).ConfigureAwait(false);
                if (!result.Success || !result.SupportsCaching)
                {
                    CleanupDirectory(directory);
                    _cache.TryRemove(cacheKey, out _);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.Error($"Preview cache generation failed for key {cacheKey}", ex);
                CleanupDirectory(directory);
                _cache.TryRemove(cacheKey, out _);
                throw;
            }
        }

        private void CleanupDirectory(string directory)
        {
            try
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, recursive: true);
                }
            }
            catch (Exception ex)
            {
                _logger.Warn($"Unable to delete preview cache directory {directory}: {ex.Message}");
            }
        }
    }
}
