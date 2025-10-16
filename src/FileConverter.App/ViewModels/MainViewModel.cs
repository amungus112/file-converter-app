using CommunityToolkit.Mvvm.ComponentModel;
using FileConverter.Core.Services;

namespace FileConverter.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IConversionService _conversionService;

    [ObservableProperty]
    private string _statusMessage = "Ready to convert files.";

    public MainViewModel(IConversionService conversionService)
    {
        _conversionService = conversionService;
    }
}
