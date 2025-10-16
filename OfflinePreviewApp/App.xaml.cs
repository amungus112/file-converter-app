using System;
using System.Windows;
using OfflinePreviewApp.Diagnostics;
using OfflinePreviewApp.Logging;
using OfflinePreviewApp.Services;

namespace OfflinePreviewApp
{
    public partial class App : Application
    {
        private PreviewCache? _previewCache;
        private ILoggerFactory? _loggerFactory;
        private DiagnosticsManager? _diagnosticsManager;
        private ILogger? _logger;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var logDirectory = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            _loggerFactory = LoggerFactoryBuilder.Create(logDirectory);
            _logger = _loggerFactory.CreateLogger(nameof(App));
            _logger.Info("Application startup initiated.");

            DispatcherUnhandledException += OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            _previewCache = new PreviewCache(_logger);
            var previewManager = new PreviewManager(_previewCache, _logger);
            var diagnosticsManager = new DiagnosticsManager(logDirectory, _loggerFactory.LogFilePath, _previewCache, _logger);
            _diagnosticsManager = diagnosticsManager;

            var mainWindow = new MainWindow(_loggerFactory, previewManager, diagnosticsManager);
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _logger?.Info("Application exit initiated.");
            _previewCache?.Dispose();
            (_loggerFactory as IDisposable)?.Dispose();
            base.OnExit(e);
        }

        private void OnDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            HandleFatalException(e.Exception, "UI thread");
            e.Handled = true;
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception exception)
            {
                Current.Dispatcher.Invoke(() => HandleFatalException(exception, "Background thread"));
            }
        }

        private void HandleFatalException(Exception exception, string context)
        {
            _logger?.Error($"Unhandled exception on {context}", exception);
            var logAttachment = _loggerFactory?.LogFilePath;
            var message = $"An unexpected error occurred. Details have been recorded in:\n{logAttachment}\n\n{exception.Message}";
            MessageBox.Show(message, "Unexpected Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
