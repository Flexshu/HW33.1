using ServerApp;

var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

var server = new HttpServer("http://localhost:8080/");
await server.StartAsync(cts.Token);