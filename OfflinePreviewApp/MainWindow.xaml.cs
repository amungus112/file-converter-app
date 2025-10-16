using System.Windows;
using OfflinePreviewApp.Diagnostics;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Services;
using OfflinePreviewApp.ViewModels;

namespace OfflinePreviewApp
{
    public partial class MainWindow : Window
    {
        public MainWindow(ILoggerFactory loggerFactory, PreviewManager previewManager, DiagnosticsManager diagnosticsManager)
        {
            InitializeComponent();
            DataContext = new MainViewModel(loggerFactory, previewManager, diagnosticsManager);
        }
    }
}
