using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FFmpeg.Net;

namespace ConversionEngines;

public sealed class MediaConversionEngine : IConversionEngine
{
    private static readonly string[] FormatsArray =
    {
        "mp4",
        "mkv",
        "avi",
        "mov",
        "wmv",
        "mp3",
        "wav",
        "aac",
        "flac"
    };

    private static readonly IReadOnlyCollection<string> SupportedFormats = new ReadOnlyCollection<string>(FormatsArray);
    private static readonly HashSet<string> FormatSet = new(FormatsArray, StringComparer.OrdinalIgnoreCase);

    private readonly string _ffmpegBinaryPath;
    private readonly FFmpegClient _client;

    public MediaConversionEngine(string ffmpegBinaryPath, bool deleteSourceAfterConversion = false)
    {
        if (string.IsNullOrWhiteSpace(ffmpegBinaryPath))
        {
            throw new ArgumentException("A valid ffmpeg binary path must be supplied.", nameof(ffmpegBinaryPath));
        }

        if (!File.Exists(ffmpegBinaryPath))
        {
            throw new FileNotFoundException($"FFmpeg binary was not found at '{ffmpegBinaryPath}'.", ffmpegBinaryPath);
        }

        _ffmpegBinaryPath = ffmpegBinaryPath;
        EnsureUnixExecutePermissionsIfNeeded(ffmpegBinaryPath);
        _client = new FFmpegClient(new FFmpegClientOptions(ffmpegBinaryPath, deleteSourceAfterConversion));
    }

    public string Name => "Media Conversion";

    public IReadOnlyCollection<string> SupportedInputFormats => SupportedFormats;

    public IReadOnlyCollection<string> SupportedOutputFormats => SupportedFormats;

    public bool CanConvert(string inputExtension, string outputExtension)
    {
        return FormatSet.Contains(Normalize(inputExtension)) && FormatSet.Contains(Normalize(outputExtension));
    }

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(request.InputPath))
        {
            throw new FileNotFoundException($"Media input file '{request.InputPath}' was not found.", request.InputPath);
        }

        if (!CanConvert(request.InputExtension, request.OutputExtension))
        {
            throw new ConversionException($"Media conversion from '{request.InputExtension}' to '{request.OutputExtension}' is not supported.");
        }

        var directory = Path.GetDirectoryName(request.OutputPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var command = BuildCommand(request, request.Metadata);
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _client.RunAsync(command).WaitAsync(cancellationToken);
            stopwatch.Stop();

            var metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["InputFormat"] = request.InputExtension,
                ["OutputFormat"] = request.OutputExtension,
                ["FFmpegBinary"] = _ffmpegBinaryPath
            };

            if (File.Exists(request.OutputPath))
            {
                metadata["OutputSizeBytes"] = new FileInfo(request.OutputPath).Length.ToString();
            }

            return new ConversionResult(Name, true, stopwatch.Elapsed, "Media conversion completed.", null, metadata);
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();
            throw;
        }
        catch (Exception ex) when (ex is not ConversionException)
        {
            stopwatch.Stop();
            throw new ConversionException($"Failed to convert media '{Path.GetFileName(request.InputPath)}' to '{request.OutputExtension}'.", ex);
        }
    }

    private static string BuildCommand(ConversionRequest request, IReadOnlyDictionary<string, string> metadata)
    {
        var builder = new StringBuilder("-y ");

        if (metadata.TryGetValue("additionalArguments", out var additionalArguments) && !string.IsNullOrWhiteSpace(additionalArguments))
        {
            builder.Append(additionalArguments.Trim()).Append(' ');
        }

        builder.Append("-i \"").Append(request.InputPath).Append("\" ");

        if (metadata.TryGetValue("audioCodec", out var audioCodec) && !string.IsNullOrWhiteSpace(audioCodec))
        {
            builder.Append("-c:a ").Append(audioCodec).Append(' ');
        }

        if (metadata.TryGetValue("videoCodec", out var videoCodec) && !string.IsNullOrWhiteSpace(videoCodec))
        {
            builder.Append("-c:v ").Append(videoCodec).Append(' ');
        }

        if (metadata.TryGetValue("bitrate", out var bitrate) && !string.IsNullOrWhiteSpace(bitrate))
        {
            builder.Append("-b:v ").Append(bitrate).Append(' ');
        }

        builder.Append('"').Append(request.OutputPath).Append('"');

        return builder.ToString();
    }

    private static string Normalize(string extension)
    {
        return extension.Trim().TrimStart('.').ToLowerInvariant();
    }

    private static void EnsureUnixExecutePermissionsIfNeeded(string ffmpegBinaryPath)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return;
        }

        try
        {
            var mode = File.GetUnixFileMode(ffmpegBinaryPath);
            const UnixFileMode executeFlags = UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;
            if (!mode.HasFlag(UnixFileMode.UserExecute))
            {
                File.SetUnixFileMode(ffmpegBinaryPath, mode | executeFlags);
            }
        }
        catch (PlatformNotSupportedException)
        {
            // Ignore when Unix file mode APIs are unavailable (e.g., on older runtimes).
        }
        catch (IOException)
        {
            // Ignore inability to adjust permissions and proceed regardless.
        }
        catch (UnauthorizedAccessException)
        {
            // Ignore inability to adjust permissions and proceed regardless.
        }
    }
}
