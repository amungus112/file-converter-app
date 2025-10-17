using ImageMagick;
using iText.Kernel.Pdf;
using SixLabors.ImageSharp;
using Xceed.Words.NET;
using System.Runtime.InteropServices;

namespace FileConverter;

internal static class Program
{
    [DllImport("kernel32.dll")]
    private static extern bool SetDllDirectory(string? lpPathName);

    private static int Main()
    {
        ConfigureNativeSearchPaths();
        WarmupDependencies();

        Console.WriteLine("FileConverter self-contained package validation");
        Console.WriteLine("------------------------------------------------");
        Console.WriteLine($"Runtime Identifier: {RuntimeInformation.RuntimeIdentifier}");
        Console.WriteLine($"Process Architecture: {RuntimeInformation.ProcessArchitecture}");

        if (!VerifyExecutable("ffmpeg.exe"))
        {
            Console.Error.WriteLine("FFmpeg is missing. Ensure build script downloaded the binaries.");
            return 1;
        }

        Console.WriteLine("Environment verified. Launching application logic...");
        return 0;
    }

    private static void ConfigureNativeSearchPaths()
    {
        var baseDirectory = AppContext.BaseDirectory;
        var ffmpegDirectory = Path.Combine(baseDirectory, "ffmpeg");
        var magickNativeDirectory = Path.Combine(baseDirectory, "runtimes");

        if (Directory.Exists(ffmpegDirectory))
        {
            AddPathVariable(ffmpegDirectory);
            foreach (var nested in Directory.EnumerateDirectories(ffmpegDirectory))
            {
                AddPathVariable(nested);
            }
        }

        if (Directory.Exists(magickNativeDirectory))
        {
            foreach (var nativePath in Directory.EnumerateDirectories(magickNativeDirectory, "win*", SearchOption.AllDirectories))
            {
                AddPathVariable(nativePath);
            }
        }
    }

    private static void WarmupDependencies()
    {
        // Touch types to ensure assemblies remain preserved in publish output.
        _ = typeof(Configuration);
        _ = typeof(MagickImage);
        _ = typeof(DocX);
        _ = typeof(PdfWriter);
    }

    private static void AddPathVariable(string directory)
    {
        var currentPath = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        if (!currentPath.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries).Contains(directory, StringComparer.OrdinalIgnoreCase))
        {
            Environment.SetEnvironmentVariable("PATH", currentPath + Path.PathSeparator + directory);
            _ = SetDllDirectory(directory);
        }
    }

    private static bool VerifyExecutable(string exeName)
    {
        var baseDirectory = AppContext.BaseDirectory;
        var directPath = Path.Combine(baseDirectory, exeName);
        if (File.Exists(directPath))
        {
            return true;
        }

        var ffmpegDirectory = Path.Combine(baseDirectory, "ffmpeg");
        if (!Directory.Exists(ffmpegDirectory))
        {
            return false;
        }

        return Directory.EnumerateFiles(ffmpegDirectory, exeName, SearchOption.AllDirectories).Any();
    }
}
