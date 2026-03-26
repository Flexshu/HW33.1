namespace ServerApp.Services;

public class StatsTracker
{
    private readonly Dictionary<string, int> _counts = new()
    {
        { "GET", 0 }, { "POST", 0 }, { "PUT", 0 }, { "DELETE", 0 }
    };

    private readonly object _lock = new();

    public void Record(string method)
    {
        lock (_lock)
        {
            var key = method.ToUpperInvariant();
            if (_counts.ContainsKey(key)) _counts[key]++;
        }
    }

    public Dictionary<string, int> GetStats()
    {
        lock (_lock) return new Dictionary<string, int>(_counts);
    }
}