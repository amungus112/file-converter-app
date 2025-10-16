using System.IO;

namespace BatchConversion.App.Models;

public class ConversionItem
{
    public ConversionItem(string filePath)
    {
        FilePath = filePath;
        FileName = Path.GetFileName(filePath);
        Status = ConversionStatus.Queued;
    }

    public string FilePath { get; }

    public string FileName { get; }

    public string? SourceFormat { get; set; }

    public FormatOption? TargetFormat { get; set; }

    public string? OutputPath { get; set; }

    public ConversionStatus Status { get; set; }

    public double Progress { get; set; }

    public bool HasErrors => Status == ConversionStatus.Failed;
}
