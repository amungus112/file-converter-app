using System.Diagnostics;

namespace FileConverter.Converters;

public sealed class VideoConversionService
{
    private readonly string _ffmpegExecutable;

    public VideoConversionService(string ffmpegExecutable)
    {
        _ffmpegExecutable = ffmpegExecutable;
    }

    public async Task<string> ConvertAsync(string inputPath, string outputDirectory, string targetFormat, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_ffmpegExecutable))
        {
            throw new FileNotFoundException("FFmpeg executable not found. Ensure ffmpeg.exe is present in the ffmpeg folder.", _ffmpegExecutable);
        }

        if (!File.Exists(inputPath))
        {
            throw new FileNotFoundException("Video input file not found", inputPath);
        }

        targetFormat = string.IsNullOrWhiteSpace(targetFormat)
            ? "mp4"
            : targetFormat.Trim().ToLowerInvariant();

        Directory.CreateDirectory(outputDirectory);
        var outputFilePath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + "." + targetFormat);

        var arguments = $"-y -i \"{inputPath}\" \"{outputFilePath}\"";

        var processStartInfo = new ProcessStartInfo
        {
            FileName = _ffmpegExecutable,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = Path.GetDirectoryName(_ffmpegExecutable) ?? AppContext.BaseDirectory
        };

        using var process = new Process
        {
            StartInfo = processStartInfo
        };

        process.Start();

        var stdErrorTask = process.StandardError.ReadToEndAsync();
        var stdOutTask = process.StandardOutput.ReadToEndAsync();

        await process.WaitForExitAsync(cancellationToken);
        var stdError = await stdErrorTask;
        var stdOut = await stdOutTask;

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"FFmpeg exited with code {process.ExitCode}:\n{stdError}\n{stdOut}");
        }

        return outputFilePath;
    }
}
