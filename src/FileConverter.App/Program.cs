using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;

namespace FileConverter.App;

[SupportedOSPlatform("windows")]
internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var version = assembly.GetName().Version?.ToString() ?? "1.0.0";
        Console.WriteLine($"FileConverter v{version}");

        var ffmpegDirectory = Path.Combine(AppContext.BaseDirectory, "ffmpeg");
        var ffmpegExecutable = Path.Combine(ffmpegDirectory, "ffmpeg.exe");

        if (!File.Exists(ffmpegExecutable))
        {
            Console.Error.WriteLine("ERROR: ffmpeg.exe was not found in the installation directory.\n" +
                                    "Make sure the offline installer bundled all FFmpeg binaries.");
            return 1;
        }

        if (args.Length == 0)
        {
            Console.WriteLine("FFmpeg binaries detected. Provide arguments to pass through to FFmpeg.");
            Console.WriteLine("Example: FileConverter.App -i input.mp4 output.webm");
            return 0;
        }

        var processStartInfo = new ProcessStartInfo(ffmpegExecutable)
        {
            Arguments = BuildArgumentString(args),
            WorkingDirectory = Environment.CurrentDirectory,
            UseShellExecute = false
        };

        using var ffmpegProcess = Process.Start(processStartInfo);
        if (ffmpegProcess is null)
        {
            Console.Error.WriteLine("Failed to launch FFmpeg process.");
            return 1;
        }

        await ffmpegProcess.WaitForExitAsync();
        return ffmpegProcess.ExitCode;
    }

    private static string BuildArgumentString(IReadOnlyList<string> args)
    {
        return string.Join(' ', args.Select(EscapeArgument));
    }

    private static string EscapeArgument(string value)
    {
        if (value.Length == 0)
        {
            return "\"\"";
        }

        var needsQuotes = value.Contains(' ') || value.Contains('\t') || value.Contains('"');
        if (!needsQuotes)
        {
            return value;
        }

        var escaped = value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        return $"\"{escaped}\"";
    }
}
