using System;
using System.IO;
using BatchConversion.App.Models;

namespace BatchConversion.App.ViewModels;

public class ConversionItemViewModel : ViewModelBase
{
    public ConversionItemViewModel(ConversionItem model)
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
    }

    public ConversionItem Model { get; }

    public string FileName => Model.FileName;

    public string FilePath => Model.FilePath;

    public string? SourceFormat
    {
        get => Model.SourceFormat;
        set
        {
            if (Model.SourceFormat != value)
            {
                Model.SourceFormat = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SourceFormatDisplay));
            }
        }
    }

    public string SourceFormatDisplay => string.IsNullOrWhiteSpace(SourceFormat) ? "Unknown" : SourceFormat;

    public FormatOption? TargetFormat
    {
        get => Model.TargetFormat;
        set
        {
            if (Model.TargetFormat != value)
            {
                Model.TargetFormat = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TargetFormatName));
            }
        }
    }

    public string TargetFormatName => TargetFormat?.Name ?? "Not set";

    public ConversionStatus Status
    {
        get => Model.Status;
        set
        {
            if (Model.Status != value)
            {
                Model.Status = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(IsCompleted));
                OnPropertyChanged(nameof(IsInProgress));
                OnPropertyChanged(nameof(IsFailed));
            }
        }
    }

    public string StatusText => Status.ToString();

    public double Progress
    {
        get => Model.Progress;
        set
        {
            if (Math.Abs(Model.Progress - value) > 0.0001)
            {
                Model.Progress = value;
                OnPropertyChanged();
            }
        }
    }

    public string? OutputPath
    {
        get => Model.OutputPath;
        set
        {
            if (Model.OutputPath != value)
            {
                Model.OutputPath = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsCompleted => Status == ConversionStatus.Completed;

    public bool IsInProgress => Status == ConversionStatus.Processing;

    public bool IsFailed => Status == ConversionStatus.Failed;

    public bool IsPreviewAvailable => File.Exists(FilePath);

    public void Refresh()
    {
        OnPropertyChanged(nameof(FileName));
        OnPropertyChanged(nameof(SourceFormat));
        OnPropertyChanged(nameof(SourceFormatDisplay));
        OnPropertyChanged(nameof(TargetFormat));
        OnPropertyChanged(nameof(TargetFormatName));
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(StatusText));
        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(OutputPath));
        OnPropertyChanged(nameof(IsCompleted));
        OnPropertyChanged(nameof(IsInProgress));
        OnPropertyChanged(nameof(IsFailed));
        OnPropertyChanged(nameof(IsPreviewAvailable));
    }
}
