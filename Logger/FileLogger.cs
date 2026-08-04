using System.IO;

namespace RGBSync.Logger;

public class FileLogger : IDisposable
{
    private readonly string _logDirectory;
    private readonly string _logFile;
    private StreamWriter? _writer;

    public FileLogger(string? directory = null)
    {
        _logDirectory = directory ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        Directory.CreateDirectory(_logDirectory);
        _logFile = Path.Combine(_logDirectory, $"rgb-sync-{DateTime.Now:yyyyMMdd}.log");
        _writer = new StreamWriter(_logFile, append: true) { AutoFlush = true };
    }

    public void Log(string message, string level = "INFO")
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        var logMessage = $"[{timestamp}] [{level}] {message}";
        Console.WriteLine(logMessage);
        _writer?.WriteLine(logMessage);
    }

    public void LogError(string message) => Log(message, "ERROR");
    public void LogWarning(string message) => Log(message, "WARN");
    public void LogInfo(string message) => Log(message, "INFO");
    public void LogDebug(string message) => Log(message, "DEBUG");

    public void Dispose()
    {
        _writer?.Dispose();
        _writer = null;
    }
}
