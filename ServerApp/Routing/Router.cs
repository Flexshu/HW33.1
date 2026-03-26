using System.Net;
using System.Text;
using System.Text.Json;
using ServerApp.Data;
using ServerApp.Helpers;
using ServerApp.Models;
using ServerApp.Services;

namespace ServerApp.Routing;

public class Router
{
    private readonly ProductRepository _repository;
    private readonly StatsTracker _stats;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public Router(ProductRepository repository, StatsTracker stats)
    {
        _repository = repository;
        _stats = stats;
    }

    public async Task HandleAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;
        var method = request.HttpMethod.ToUpperInvariant();
        var rawPath = request.Url?.AbsolutePath.TrimEnd('/') ?? "/";

        _stats.Record(method);

        try
        {
            if (rawPath == "/products" && method == "GET")
                await HandleGetAll(response);
            else if (rawPath == "/stats" && method == "GET")
                await HandleGetStats(response);
            else if (rawPath == "/products" && method == "POST")
                await HandleCreate(request, response);
            else if (TryParseProductId(rawPath, out int id))
            {
                switch (method)
                {
                    case "GET":    await HandleGetById(response, id); break;
                    case "PUT":    await HandleUpdate(request, response, id); break;
                    case "DELETE": await HandleDelete(response, id); break;
                    default:       await ResponseHelper.WriteErrorAsync(response, 405, "Method not allowed"); break;
                }
            }
            else
                await ResponseHelper.WriteErrorAsync(response, 404, "Route not found");
        }
        catch (Exception ex)
        {
            await ResponseHelper.WriteErrorAsync(response, 500, $"Internal server error: {ex.Message}");
        }
    }

    private async Task HandleGetAll(HttpListenerResponse response)
    {
        await ResponseHelper.WriteJsonAsync(response, 200, _repository.GetAll());
    }

    private async Task HandleGetStats(HttpListenerResponse response)
    {
        await ResponseHelper.WriteJsonAsync(response, 200, _stats.GetStats());
    }

    private async Task HandleGetById(HttpListenerResponse response, int id)
    {
        var product = _repository.GetById(id);
        if (product is null) { await ResponseHelper.WriteErrorAsync(response, 404, $"Product {id} not found"); return; }
        await ResponseHelper.WriteJsonAsync(response, 200, product);
    }

    private async Task HandleCreate(HttpListenerRequest request, HttpListenerResponse response)
    {
        var product = await DeserializeBodyAsync<Product>(request);
        if (product is null) { await ResponseHelper.WriteErrorAsync(response, 400, "Invalid JSON body"); return; }
        await ResponseHelper.WriteJsonAsync(response, 201, _repository.Add(product));
    }

    private async Task HandleUpdate(HttpListenerRequest request, HttpListenerResponse response, int id)
    {
        var updated = await DeserializeBodyAsync<Product>(request);
        if (updated is null) { await ResponseHelper.WriteErrorAsync(response, 400, "Invalid JSON body"); return; }
        var result = _repository.Update(id, updated);
        if (result is null) { await ResponseHelper.WriteErrorAsync(response, 404, $"Product {id} not found"); return; }
        await ResponseHelper.WriteJsonAsync(response, 200, result);
    }

    private async Task HandleDelete(HttpListenerResponse response, int id)
    {
        if (!_repository.Delete(id)) { await ResponseHelper.WriteErrorAsync(response, 404, $"Product {id} not found"); return; }
        await ResponseHelper.WriteJsonAsync(response, 200, new { message = $"Product {id} deleted" });
    }

    private static async Task<T?> DeserializeBodyAsync<T>(HttpListenerRequest request)
    {
        try
        {
            using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
            var body = await reader.ReadToEndAsync();
            return JsonSerializer.Deserialize<T>(body, JsonOptions);
        }
        catch { return default; }
    }

    private static bool TryParseProductId(string path, out int id)
    {
        id = 0;
        if (!path.StartsWith("/products/")) return false;
        return int.TryParse(path["/products/".Length..], out id);
    }
}