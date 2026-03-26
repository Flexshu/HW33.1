using System.Text;
using System.Text.Json;
using ClientApp.Models;

namespace ClientApp.Services;

public class ProductApiClient
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ProductApiClient(string baseUrl = "http://localhost:8080")
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _http = new HttpClient();
    }

    public async Task<List<Product>?> GetAllAsync()
    {
        var response = await _http.GetAsync($"{_baseUrl}/products");
        response.EnsureSuccessStatusCode();
        return JsonSerializer.Deserialize<List<Product>>(await response.Content.ReadAsStringAsync(), JsonOptions);
    }

    public async Task<Product?> CreateAsync(string name, decimal price)
    {
        var content = new StringContent(JsonSerializer.Serialize(new { name, price }, JsonOptions), Encoding.UTF8, "application/json");
        var response = await _http.PostAsync($"{_baseUrl}/products", content);
        response.EnsureSuccessStatusCode();
        return JsonSerializer.Deserialize<Product>(await response.Content.ReadAsStringAsync(), JsonOptions);
    }

    public async Task<Product?> UpdateAsync(int id, string name, decimal price)
    {
        var content = new StringContent(JsonSerializer.Serialize(new { name, price }, JsonOptions), Encoding.UTF8, "application/json");
        var response = await _http.PutAsync($"{_baseUrl}/products/{id}", content);
        if (!response.IsSuccessStatusCode) return null;
        return JsonSerializer.Deserialize<Product>(await response.Content.ReadAsStringAsync(), JsonOptions);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"{_baseUrl}/products/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<Dictionary<string, int>?> GetStatsAsync()
    {
        var response = await _http.GetAsync($"{_baseUrl}/stats");
        response.EnsureSuccessStatusCode();
        return JsonSerializer.Deserialize<Dictionary<string, int>>(await response.Content.ReadAsStringAsync());
    }
}