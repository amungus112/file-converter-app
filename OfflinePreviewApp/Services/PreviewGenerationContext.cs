using System.IO;
using OfflinePreviewApp.Logging;

namespace OfflinePreviewApp.Services
{
    public class PreviewGenerationContext
    {
        public PreviewGenerationContext(string cacheDirectory, ILogger logger)
        {
            CacheDirectory = cacheDirectory;
            Logger = logger;
        }

        public string CacheDirectory { get; }

        public ILogger Logger { get; }

        public string CreateArtifactPath(string fileName)
        {
            Directory.CreateDirectory(CacheDirectory);
            return Path.Combine(CacheDirectory, fileName);
        }
    }
}
