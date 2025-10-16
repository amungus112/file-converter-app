using System.Reflection;

namespace FileConverter.App;

internal static class Program
{
    private static readonly string Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0.0.0";

    private static int Main(string[] args)
    {
        Console.WriteLine($"FileConverter.App {Version}");
        Console.WriteLine("This is a placeholder application entry point. Replace with the real application logic.");

        if (args.Length > 0)
        {
            Console.WriteLine("Arguments:");
            foreach (var argument in args)
            {
                Console.WriteLine($"  {argument}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("FFmpeg binaries are expected to be located under the 'ffmpeg' directory next to this executable.");
        return 0;
    }
}
