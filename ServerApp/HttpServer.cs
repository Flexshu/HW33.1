using System.Net;
using ServerApp.Data;
using ServerApp.Routing;
using ServerApp.Services;

namespace ServerApp;

public class HttpServer
{
    private readonly HttpListener _listener;
    private readonly Router _router;
    private readonly Logger _logger;
    private readonly string _prefix;

    public HttpServer(string prefix = "http://localhost:8080/")
    {
        _prefix = prefix;
        _listener = new HttpListener();
        _listener.Prefixes.Add(prefix);

        var repository = new ProductRepository();
        var stats = new StatsTracker();
        _router = new Router(repository, stats);
        _logger = new Logger("log.txt");
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        _listener.Start();
        Console.WriteLine($"Server is running at {_prefix}");
        Console.WriteLine("Press Ctrl+C to stop.");

        while (!cancellationToken.IsCancellationRequested)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (HttpListenerException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            _ = Task.Run(async () =>
            {
                var method = context.Request.HttpMethod;
                var path = context.Request.Url?.AbsolutePath ?? "/";
                _logger.Log(method, path);
                await _router.HandleAsync(context);
            }, cancellationToken);
        }

        _listener.Stop();
    }
}