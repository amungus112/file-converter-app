using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;
using OfflinePreviewApp.Services;

namespace OfflinePreviewApp.Diagnostics
{
    public class DiagnosticsManager
    {
        private readonly string _logDirectory;
        private readonly string _logFilePath;
        private readonly PreviewCache _previewCache;
        private readonly ILogger _logger;
        private readonly string _sessionId;

        public DiagnosticsManager(string logDirectory, string logFilePath, PreviewCache previewCache, ILogger logger)
        {
            _logDirectory = logDirectory;
            _logFilePath = logFilePath;
            _previewCache = previewCache;
            _logger = logger;
            _sessionId = Guid.NewGuid().ToString("N");
        }

        public string LogDirectory => _logDirectory;

        public string SessionId => _sessionId;

        public Task<string> CreateSessionReportAsync(SessionReport report, string destinationZipPath, CancellationToken cancellationToken)
        {
            return Task.Run(() => CreateReportInternal(report, destinationZipPath, cancellationToken), cancellationToken);
        }

        public void OpenLogDirectory()
        {
            try
            {
                var processInfo = new ProcessStartInfo
                {
                    FileName = _logDirectory,
                    UseShellExecute = true
                };
                Process.Start(processInfo);
            }
            catch (Exception ex)
            {
                _logger.Warn($"Unable to open log directory {_logDirectory}: {ex.Message}");
            }
        }

        private string CreateReportInternal(SessionReport report, string destinationZipPath, CancellationToken cancellationToken)
        {
            var workingDirectory = Path.Combine(Path.GetTempPath(), "OfflinePreviewApp", "reports", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(workingDirectory);

            try
            {
                var summaryPath = Path.Combine(workingDirectory, "summary.txt");
                File.WriteAllText(summaryPath, ComposeSummary(report), Encoding.UTF8);

                cancellationToken.ThrowIfCancellationRequested();

                CopyLogs(Path.Combine(workingDirectory, "logs"));
                cancellationToken.ThrowIfCancellationRequested();

                CopyPreviewArtifacts(Path.Combine(workingDirectory, "previews"));

                cancellationToken.ThrowIfCancellationRequested();

                var destinationDirectory = Path.GetDirectoryName(destinationZipPath);
                if (!string.IsNullOrWhiteSpace(destinationDirectory))
                {
                    Directory.CreateDirectory(destinationDirectory);
                }

                if (File.Exists(destinationZipPath))
                {
                    File.Delete(destinationZipPath);
                }

                ZipFile.CreateFromDirectory(workingDirectory, destinationZipPath, CompressionLevel.Optimal, includeBaseDirectory: false);
                return destinationZipPath;
            }
            finally
            {
                try
                {
                    if (Directory.Exists(workingDirectory))
                    {
                        Directory.Delete(workingDirectory, recursive: true);
                    }
                }
                catch (Exception ex)
                {
                    _logger.Warn($"Failed to clean up diagnostics working directory {workingDirectory}: {ex.Message}");
                }
            }
        }

        private void CopyLogs(string destination)
        {
            Directory.CreateDirectory(destination);
            var logFiles = new List<string>();
            if (Directory.Exists(_logDirectory))
            {
                logFiles.AddRange(Directory.GetFiles(_logDirectory, "*.log", SearchOption.TopDirectoryOnly));
            }

            if (!logFiles.Contains(_logFilePath) && File.Exists(_logFilePath))
            {
                logFiles.Add(_logFilePath);
            }

            foreach (var file in logFiles.Distinct())
            {
                try
                {
                    var targetPath = Path.Combine(destination, Path.GetFileName(file));
                    File.Copy(file, targetPath, overwrite: true);
                }
                catch (Exception ex)
                {
                    _logger.Warn($"Unable to copy log file {file}: {ex.Message}");
                }
            }
        }

        private void CopyPreviewArtifacts(string destination)
        {
            Directory.CreateDirectory(destination);
            foreach (var artifact in _previewCache.SnapshotArtifacts())
            {
                try
                {
                    var cacheFolder = Path.GetFileName(Path.GetDirectoryName(artifact) ?? string.Empty);
                    var targetFolder = string.IsNullOrWhiteSpace(cacheFolder) ? destination : Path.Combine(destination, cacheFolder);
                    Directory.CreateDirectory(targetFolder);

                    var fileName = Path.GetFileName(artifact);
                    var target = Path.Combine(targetFolder, fileName);
                    File.Copy(artifact, target, overwrite: true);
                }
                catch (Exception ex)
                {
                    _logger.Warn($"Unable to copy preview artifact {artifact}: {ex.Message}");
                }
            }
        }

        private string ComposeSummary(SessionReport report)
        {
            var builder = new StringBuilder();
            builder.AppendLine($"Offline Preview Session Report");
            builder.AppendLine($"Generated: {DateTime.UtcNow:O}");
            builder.AppendLine($"Session Id: {report.SessionId}");
            builder.AppendLine($"Selected Item: {report.SelectedItemPath ?? "(none)"}");
            builder.AppendLine();
            builder.AppendLine("Queue Items:");
            foreach (var item in report.Items)
            {
                builder.AppendLine($"- {item.DisplayName} ({item.Category})");
                builder.AppendLine($"  Path: {item.FilePath}");
                builder.AppendLine($"  Last Modified: {item.LastModifiedUtc:O}");
            }

            var artifacts = _previewCache.SnapshotArtifacts();
            builder.AppendLine();
            builder.AppendLine($"Cached preview artifacts: {artifacts.Count}");

            if (!string.IsNullOrWhiteSpace(report.Notes))
            {
                builder.AppendLine();
                builder.AppendLine("Notes:");
                builder.AppendLine(report.Notes);
            }

            return builder.ToString();
        }
    }
}
