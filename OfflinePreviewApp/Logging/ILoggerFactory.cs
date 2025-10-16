namespace OfflinePreviewApp.Logging
{
    public interface ILoggerFactory
    {
        ILogger CreateLogger(string categoryName);

        string LogDirectory { get; }

        string LogFilePath { get; }

}
