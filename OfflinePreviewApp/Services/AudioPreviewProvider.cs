using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NAudio.Wave;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Models;
using TagLib;

namespace OfflinePreviewApp.Services
{
    public class AudioPreviewProvider : IPreviewProvider
    {
        private readonly ILogger _logger;

        public AudioPreviewProvider(ILogger logger)
        {
            _logger = logger;
        }

        public QueueItemCategory Category => QueueItemCategory.Audio;

        public async Task<PreviewResult> GenerateAsync(QueueItem item, PreviewGenerationContext context, CancellationToken cancellationToken)
        {
            try
            {
                return await Task.Run(() => GeneratePreview(item, context), cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is OperationCanceledException)
            {
                _logger.Warn($"Audio preview cancelled for {item.FilePath}");
                return PreviewResult.Unsupported("Preview cancelled").WithTitle(item.DisplayName);
            }
            catch (Exception ex)
            {
                _logger.Error($"Audio preview failed for {item.FilePath}", ex);
                return PreviewResult.Error("Unable to generate audio preview", ex).WithTitle(item.DisplayName);
            }
        }

        private PreviewResult GeneratePreview(QueueItem item, PreviewGenerationContext context)
        {
            var clipDuration = TimeSpan.FromSeconds(10);
            var clipPath = context.CreateArtifactPath("audio-preview.wav");
            string? description = null;
            TimeSpan generatedDuration = TimeSpan.Zero;

            try
            {
                using var reader = new MediaFoundationReader(item.FilePath);
                using var writer = new WaveFileWriter(clipPath, reader.WaveFormat);

                var bytesPerMillisecond = reader.WaveFormat.AverageBytesPerSecond / 1000;
                var totalBytesToWrite = (int)(clipDuration.TotalMilliseconds * bytesPerMillisecond);

                var buffer = new byte[reader.WaveFormat.AverageBytesPerSecond * 4];
                var bytesWritten = 0;

                while (bytesWritten < totalBytesToWrite)
                {
                    var bytesToRead = Math.Min(buffer.Length, totalBytesToWrite - bytesWritten);
                    var bytesRead = reader.Read(buffer, 0, bytesToRead);
                    if (bytesRead <= 0)
                    {
                        break;
                    }

                    writer.Write(buffer, 0, bytesRead);
                    bytesWritten += bytesRead;
                }

                writer.Flush();
                generatedDuration = TimeSpan.FromSeconds(bytesWritten / (double)reader.WaveFormat.AverageBytesPerSecond);

                if (generatedDuration <= TimeSpan.Zero)
                {
                    throw new InvalidDataException("Unable to decode audio stream");
                }
            }
            catch (Exception ex)
            {
                _logger.Warn($"Falling back to metadata-only preview for {item.FilePath}: {ex.Message}");
                var metadataOnly = ComposeMetadata(item, clipDuration, null, ex.Message);
                return PreviewResult.Metadata(item.DisplayName, metadataOnly);
            }

            description = ComposeMetadata(item, clipDuration, generatedDuration, null);
            return PreviewResult.MediaClip(clipPath, generatedDuration, description).WithTitle(item.DisplayName);
        }

        private string ComposeMetadata(QueueItem item, TimeSpan? requested, TimeSpan? actual, string? note)
        {
            try
            {
                using var taggedFile = TagLib.File.Create(item.FilePath);
                var builder = new StringBuilder();
                builder.AppendLine($"Title: {taggedFile.Tag.Title ?? item.DisplayName}");
                if (taggedFile.Tag.Performers.Length > 0)
                {
                    builder.AppendLine($"Artist: {string.Join(", ", taggedFile.Tag.Performers)}");
                }
                if (!string.IsNullOrWhiteSpace(taggedFile.Tag.Album))
                {
                    builder.AppendLine($"Album: {taggedFile.Tag.Album}");
                }
                builder.AppendLine($"Duration: {taggedFile.Properties.Duration}");
                builder.AppendLine($"Bitrate: {taggedFile.Properties.AudioBitrate} kbps");

                if (actual.HasValue)
                {
                    var requestedText = requested.HasValue ? requested.Value.ToString("c") : "n/a";
                    builder.AppendLine($"Preview clip length: {actual.Value:c} (requested {requestedText})");
                }

                if (!string.IsNullOrWhiteSpace(note))
                {
                    builder.AppendLine();
                    builder.AppendLine($"Note: {note}");
                }

                return builder.ToString();
            }
            catch (Exception ex)
            {
                _logger.Warn($"Unable to read audio metadata for {item.FilePath}: {ex.Message}");
                var builder = new StringBuilder();
                builder.AppendLine(item.DisplayName);
                builder.AppendLine($"Path: {item.FilePath}");
                if (!string.IsNullOrWhiteSpace(note))
                {
                    builder.AppendLine($"Note: {note}");
                }

                return builder.ToString();
            }
        }
    }
}
