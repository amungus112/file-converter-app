using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace ConversionEngines;

public sealed class ConversionManager
{
    private readonly IReadOnlyCollection<IConversionEngine> _engines;
    private readonly Dictionary<string, IConversionEngine> _engineByInputExtension;
    private readonly IReadOnlyDictionary<string, IReadOnlyCollection<string>> _supportedOutputs;

    public ConversionManager(IEnumerable<ConversionManagerRegistration> registrations)
    {
        if (registrations is null)
        {
            throw new ArgumentNullException(nameof(registrations));
        }

        _engineByInputExtension = new Dictionary<string, IConversionEngine>(StringComparer.OrdinalIgnoreCase);
        var outputs = new Dictionary<string, IReadOnlyCollection<string>>(StringComparer.OrdinalIgnoreCase);
        var engines = new HashSet<IConversionEngine>();

        foreach (var registration in registrations)
        {
            if (registration.Engine is null)
            {
                throw new ArgumentException("A registration must define an engine.", nameof(registrations));
            }

            engines.Add(registration.Engine);

            foreach (var extension in registration.InputExtensions ?? Array.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(extension))
                {
                    continue;
                }

                var normalized = Normalize(extension);
                _engineByInputExtension[normalized] = registration.Engine;
                outputs[normalized] = new ReadOnlyCollection<string>(registration.Engine.SupportedOutputFormats.ToArray());
            }
        }

        _engines = new ReadOnlyCollection<IConversionEngine>(engines.ToList());
        _supportedOutputs = new ReadOnlyDictionary<string, IReadOnlyCollection<string>>(outputs);
    }

    public IReadOnlyCollection<IConversionEngine> Engines => _engines;

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (!_engineByInputExtension.TryGetValue(request.InputExtension, out var engine))
        {
            throw new ConversionException($"No conversion engine is registered to handle '{request.InputExtension}'. Supported inputs: {string.Join(", ", _engineByInputExtension.Keys.OrderBy(x => x))}.");
        }

        if (!engine.CanConvert(request.InputExtension, request.OutputExtension))
        {
            var supported = string.Join(", ", engine.SupportedOutputFormats);
            throw new ConversionException($"Conversion from '{request.InputExtension}' to '{request.OutputExtension}' is not supported by engine '{engine.Name}'. Supported outputs: {supported}.");
        }

        return await engine.ConvertAsync(request, cancellationToken).ConfigureAwait(false);
    }

    public bool TryGetEngine(string inputExtension, out IConversionEngine engine)
    {
        if (inputExtension is null)
        {
            engine = default!;
            return false;
        }

        return _engineByInputExtension.TryGetValue(Normalize(inputExtension), out engine!);
    }

    public IReadOnlyCollection<string> GetSupportedOutputs(string inputExtension)
    {
        return _supportedOutputs.TryGetValue(Normalize(inputExtension), out var outputs)
            ? outputs
            : Array.Empty<string>();
    }

    public static ConversionManager CreateDefault(string? ffmpegBinaryPath = null, bool deleteSourceAfterConversion = false)
    {
        var imageEngine = new ImageConversionEngine();
        var documentEngine = new DocumentConversionEngine();
        var resolvedFfmpegPath = ffmpegBinaryPath ?? ResolveBundledFfmpegBinary();
        var mediaEngine = new MediaConversionEngine(resolvedFfmpegPath, deleteSourceAfterConversion);

        return new ConversionManager(new[]
        {
            new ConversionManagerRegistration(imageEngine, imageEngine.SupportedInputFormats),
            new ConversionManagerRegistration(documentEngine, documentEngine.SupportedInputFormats),
            new ConversionManagerRegistration(mediaEngine, mediaEngine.SupportedInputFormats)
        });
    }

    private static string ResolveBundledFfmpegBinary()
    {
        var baseDirectory = AppContext.BaseDirectory;
        var potentialRoots = new[]
        {
            baseDirectory,
            Path.Combine(baseDirectory, ".."),
            Path.Combine(baseDirectory, "..", "..")
        };

        foreach (var root in potentialRoots)
        {
            var candidate = Path.Combine(Path.GetFullPath(root), "Assets", "ffmpeg", GetDefaultBinaryName());
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        var expected = Path.Combine(baseDirectory, "Assets", "ffmpeg", GetDefaultBinaryName());
        throw new FileNotFoundException($"Unable to locate bundled ffmpeg binary relative to '{baseDirectory}'. Provide an explicit path when constructing the conversion manager.", expected);
    }

    private static string GetDefaultBinaryName()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return Path.Combine("win-x64", "ffmpeg.exe");
        }

        return "ffmpeg";
    }

    private static string Normalize(string extension)
    {
        return extension?.Trim().TrimStart('.').ToLowerInvariant() ?? string.Empty;
    }
}

public readonly record struct ConversionManagerRegistration(IConversionEngine Engine, IReadOnlyCollection<string> InputExtensions);
