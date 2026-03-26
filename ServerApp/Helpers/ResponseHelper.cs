using System.Net;
using System.Text;
using System.Text.Json;

namespace ServerApp.Helpers;

public static class ResponseHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public static async Task WriteJsonAsync(HttpListenerResponse response, int statusCode, object data)
    {
        var json = JsonSerializer.Serialize(data, JsonOptions);
        var buffer = Encoding.UTF8.GetBytes(json);
        response.StatusCode = statusCode;
        response.ContentType = "application/json; charset=utf-8";
        response.ContentLength64 = buffer.Length;
        await response.OutputStream.WriteAsync(buffer);
        response.OutputStream.Close();
    }

    public static async Task WriteErrorAsync(HttpListenerResponse response, int statusCode, string message)
    {
        await WriteJsonAsync(response, statusCode, new { error = message });
    }
}