namespace ServerApp.Services;

public class Logger
{
    private readonly string _logPath;
    private readonly object _lock = new();

    public Logger(string logPath = "log.txt")
    {
        _logPath = logPath;
    }

    public void Log(string method, string path)
    {
        var entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {method} {path}";
        Console.WriteLine(entry);
        lock (_lock)
            File.AppendAllText(_logPath, entry + Environment.NewLine);
    }
}