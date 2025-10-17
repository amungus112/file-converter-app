using System.Globalization;
using System.Linq;
using System.Text.Json;
using FileConverter.Converters;
using FileConverter.Models;
using FileConverter.Services;
using Microsoft.Extensions.Configuration;

namespace FileConverter;

internal static class Program
{
    private const string DefaultImageFormat = "png";
    private const string DefaultVideoFormat = "mp4";

    private static async Task<int> Main(string[] args)
    {
        DisplayBanner();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .Build();

        var settingsService = new SettingsService();
        var settings = await settingsService.LoadAsync();

        var ffmpegRelativePath = configuration["ffmpeg:relativePath"] ?? "ffmpeg/ffmpeg.exe";
        var ffmpegExecutable = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, ffmpegRelativePath));

        var imageConverter = new ImageConversionService();
        var videoConverter = new VideoConversionService(ffmpegExecutable);
        var documentConverter = new DocumentConversionService();

        if (args.Length == 0)
        {
            ShowHelp(ffmpegExecutable, settingsService.SettingsLocation);
            return 0;
        }

        var command = args[0].ToLower(CultureInfo.InvariantCulture);

        try
        {
            switch (command)
            {
                case "convert-image":
                    await HandleImageConversionAsync(args.Skip(1).ToArray(), imageConverter, settings, settingsService);
                    break;
                case "convert-video":
                    await HandleVideoConversionAsync(args.Skip(1).ToArray(), videoConverter, settings, settingsService);
                    break;
                case "convert-docx":
                    await HandleDocumentConversionAsync(args.Skip(1).ToArray(), documentConverter, settings, settingsService);
                    break;
                case "show-settings":
                    PrintSettings(settings, settingsService.SettingsLocation);
                    break;
                case "reset-settings":
                    settings = new UserSettings();
                    await settingsService.SaveAsync(settings);
                    Console.WriteLine("Settings reset to defaults.");
                    break;
                case "help":
                default:
                    ShowHelp(ffmpegExecutable, settingsService.SettingsLocation);
                    break;
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
            return 1;
        }
    }

    private static void DisplayBanner()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("====================================");
        Console.WriteLine("      FileConverter Portable App     ");
        Console.WriteLine("====================================");
        Console.ResetColor();
    }

    private static void ShowHelp(string ffmpegExecutable, string settingsLocation)
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  FileConverter.exe convert-image --input <path> --output <directory> [--format png]");
        Console.WriteLine("  FileConverter.exe convert-video --input <path> --output <directory> [--format mp4]");
        Console.WriteLine("  FileConverter.exe convert-docx --input <path> --output <directory>");
        Console.WriteLine("  FileConverter.exe show-settings");
        Console.WriteLine("  FileConverter.exe reset-settings");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  FileConverter.exe convert-image --input image.jpg --output output-folder --format webp");
        Console.WriteLine("  FileConverter.exe convert-video --input demo.mov --output output-folder --format mp4");
        Console.WriteLine("  FileConverter.exe convert-docx --input report.docx --output output-folder");
        Console.WriteLine();
        Console.WriteLine($"FFmpeg executable location: {ffmpegExecutable}");
        Console.WriteLine($"Settings stored at: {settingsLocation}");
        Console.WriteLine();
    }

    private static async Task HandleImageConversionAsync(string[] args, ImageConversionService converter, UserSettings settings, SettingsService settingsService)
    {
        var input = RequireArgument(args, "--input");
        var outputDirectory = GetArgument(args, "--output") ?? settings.LastOutputDirectory;
        var format = GetArgument(args, "--format") ?? settings.PreferredImageFormat ?? DefaultImageFormat;

        if (string.IsNullOrWhiteSpace(outputDirectory))
        {
            throw new InvalidOperationException("An output directory must be provided either via --output or stored settings.");
        }

        var result = await converter.ConvertAsync(input, outputDirectory, format);
        Console.WriteLine($"Image converted successfully: {result}");

        settings.LastInputPath = input;
        settings.LastOutputDirectory = outputDirectory;
        settings.PreferredImageFormat = format;
        await settingsService.SaveAsync(settings);
    }

    private static async Task HandleVideoConversionAsync(string[] args, VideoConversionService converter, UserSettings settings, SettingsService settingsService)
    {
        var input = RequireArgument(args, "--input");
        var outputDirectory = GetArgument(args, "--output") ?? settings.LastOutputDirectory;
        var format = GetArgument(args, "--format") ?? settings.PreferredVideoFormat ?? DefaultVideoFormat;

        if (string.IsNullOrWhiteSpace(outputDirectory))
        {
            throw new InvalidOperationException("An output directory must be provided either via --output or stored settings.");
        }

        var result = await converter.ConvertAsync(input, outputDirectory, format);
        Console.WriteLine($"Video converted successfully: {result}");

        settings.LastInputPath = input;
        settings.LastOutputDirectory = outputDirectory;
        settings.PreferredVideoFormat = format;
        await settingsService.SaveAsync(settings);
    }

    private static async Task HandleDocumentConversionAsync(string[] args, DocumentConversionService converter, UserSettings settings, SettingsService settingsService)
    {
        var input = RequireArgument(args, "--input");
        var outputDirectory = GetArgument(args, "--output") ?? settings.LastOutputDirectory;

        if (string.IsNullOrWhiteSpace(outputDirectory))
        {
            throw new InvalidOperationException("An output directory must be provided either via --output or stored settings.");
        }

        var result = await converter.ConvertDocxToPdfAsync(input, outputDirectory);
        Console.WriteLine($"DOCX converted successfully: {result}");

        settings.LastInputPath = input;
        settings.LastOutputDirectory = outputDirectory;
        await settingsService.SaveAsync(settings);
    }

    private static void PrintSettings(UserSettings settings, string settingsLocation)
    {
        Console.WriteLine("Active settings:");
        Console.WriteLine(JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Settings file path: {settingsLocation}");
    }

    private static string? GetArgument(string[] args, string name)
    {
        for (var index = 0; index < args.Length; index++)
        {
            if (args[index].Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                var valueIndex = index + 1;
                if (valueIndex < args.Length)
                {
                    return args[valueIndex];
                }
            }
        }

        return null;
    }

    private static string RequireArgument(string[] args, string name)
    {
        var value = GetArgument(args, name);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Missing required argument {name}.");
        }

        return value;
    }
}
