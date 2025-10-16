using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using Xceed.Words.NET;

namespace ConversionEngines;

public sealed class DocumentConversionEngine : IConversionEngine
{
    private static readonly HashSet<string> Supported = new(StringComparer.OrdinalIgnoreCase)
    {
        "docx",
        "pdf",
        "txt"
    };

    public string Name => "Document Conversion";

    public IReadOnlyCollection<string> SupportedInputFormats => Supported;

    public IReadOnlyCollection<string> SupportedOutputFormats => Supported;

    public bool CanConvert(string inputExtension, string outputExtension)
    {
        return Supported.Contains(inputExtension) && Supported.Contains(outputExtension) && !string.IsNullOrWhiteSpace(outputExtension);
    }

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(request.InputPath))
        {
            throw new FileNotFoundException($"Document input file '{request.InputPath}' was not found.", request.InputPath);
        }

        if (!CanConvert(request.InputExtension, request.OutputExtension))
        {
            throw new ConversionException($"Document conversion from '{request.InputExtension}' to '{request.OutputExtension}' is not supported.");
        }

        var directory = Path.GetDirectoryName(request.OutputPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var stopwatch = Stopwatch.StartNew();
        try
        {
            switch ((request.InputExtension, request.OutputExtension))
            {
                case ("docx", "txt"):
                    await ConvertDocxToTxtAsync(request.InputPath, request.OutputPath, cancellationToken);
                    break;
                case ("txt", "docx"):
                    await ConvertTxtToDocxAsync(request.InputPath, request.OutputPath, cancellationToken);
                    break;
                case ("docx", "pdf"):
                    await ConvertDocxToPdfAsync(request.InputPath, request.OutputPath, cancellationToken);
                    break;
                case ("pdf", "docx"):
                    await ConvertPdfToDocxAsync(request.InputPath, request.OutputPath, cancellationToken);
                    break;
                case ("pdf", "txt"):
                    await ConvertPdfToTxtAsync(request.InputPath, request.OutputPath, cancellationToken);
                    break;
                case var same when same.InputExtension.Equals(same.OutputExtension, StringComparison.OrdinalIgnoreCase):
                    await CopyAsync(request.InputPath, request.OutputPath, cancellationToken);
                    break;
                default:
                    throw new ConversionException($"Unsupported document conversion path: '{request.InputExtension}' -> '{request.OutputExtension}'.");
            }

            stopwatch.Stop();

            var metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["InputFormat"] = request.InputExtension,
                ["OutputFormat"] = request.OutputExtension,
                ["InputSizeBytes"] = new FileInfo(request.InputPath).Length.ToString(),
                ["OutputSizeBytes"] = new FileInfo(request.OutputPath).Length.ToString()
            };

            return new ConversionResult(Name, true, stopwatch.Elapsed, "Document conversion completed.", null, metadata);
        }
        catch (Exception ex) when (ex is not ConversionException && ex is not OperationCanceledException)
        {
            stopwatch.Stop();
            throw new ConversionException($"Failed to convert document '{Path.GetFileName(request.InputPath)}' to '{request.OutputExtension}'.", ex);
        }
    }

    private static Task CopyAsync(string source, string destination, CancellationToken cancellationToken)
    {
        return Task.Run(() => File.Copy(source, destination, overwrite: true), cancellationToken);
    }

    private static Task ConvertDocxToTxtAsync(string inputPath, string outputPath, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            using var document = DocX.Load(inputPath);
            var text = document.Text ?? string.Empty;
            File.WriteAllText(outputPath, text, Encoding.UTF8);
        }, cancellationToken);
    }

    private static Task ConvertTxtToDocxAsync(string inputPath, string outputPath, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            var text = File.ReadAllText(inputPath, Encoding.UTF8);
            using var document = DocX.Create(outputPath);
            document.InsertParagraph(text);
            document.Save();
        }, cancellationToken);
    }

    private static Task ConvertDocxToPdfAsync(string inputPath, string outputPath, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            using var document = DocX.Load(inputPath);
            var text = document.Text ?? string.Empty;

            using var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None);
            using var pdfDocument = new Document(PageSize.A4);
            PdfWriter.GetInstance(pdfDocument, fileStream);
            pdfDocument.Open();
            pdfDocument.Add(new Paragraph(text));
            pdfDocument.Close();
        }, cancellationToken);
    }

    private static Task ConvertPdfToTxtAsync(string inputPath, string outputPath, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            using var reader = new PdfReader(inputPath);
            var builder = new StringBuilder();
            for (var page = 1; page <= reader.NumberOfPages; page++)
            {
                var content = PdfTextExtractor.GetTextFromPage(reader, page, new LocationTextExtractionStrategy());
                builder.AppendLine(content.Trim());
            }

            File.WriteAllText(outputPath, builder.ToString(), Encoding.UTF8);
        }, cancellationToken);
    }

    private static Task ConvertPdfToDocxAsync(string inputPath, string outputPath, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            using var reader = new PdfReader(inputPath);
            var builder = new StringBuilder();
            for (var page = 1; page <= reader.NumberOfPages; page++)
            {
                var content = PdfTextExtractor.GetTextFromPage(reader, page, new LocationTextExtractionStrategy());
                builder.AppendLine(content.Trim());
            }

            using var document = DocX.Create(outputPath);
            document.InsertParagraph(builder.ToString());
            document.Save();
        }, cancellationToken);
    }
}
