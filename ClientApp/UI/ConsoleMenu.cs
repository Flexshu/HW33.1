using ClientApp.Services;

namespace ClientApp.UI;

public class ConsoleMenu
{
    private readonly ProductApiClient _client;

    public ConsoleMenu(ProductApiClient client) => _client = client;

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine("\n=============================");
            Console.WriteLine("1. Show all products");
            Console.WriteLine("2. Add product");
            Console.WriteLine("3. Update product");
            Console.WriteLine("4. Delete product");
            Console.WriteLine("5. Show server stats");
            Console.WriteLine("6. Exit");
            Console.Write("Enter choice: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": await ShowAllAsync(); break;
                case "2": await AddAsync(); break;
                case "3": await UpdateAsync(); break;
                case "4": await DeleteAsync(); break;
                case "5": await ShowStatsAsync(); break;
                case "6": Console.WriteLine("Goodbye!"); return;
                default:  Console.WriteLine("Invalid option."); break;
            }
        }
    }

    private async Task ShowAllAsync()
    {
        try
        {
            var products = await _client.GetAllAsync();
            if (products is null || products.Count == 0) { Console.WriteLine("No products."); return; }
            foreach (var p in products) Console.WriteLine(p);
        }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
    }

    private async Task AddAsync()
    {
        Console.Write("Name: ");
        var name = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(name)) { Console.WriteLine("Name cannot be empty."); return; }

        Console.Write("Price: ");
        if (!decimal.TryParse(Console.ReadLine(), out var price)) { Console.WriteLine("Invalid price."); return; }

        try { Console.WriteLine($"Created: {await _client.CreateAsync(name, price)}"); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
    }

    private async Task UpdateAsync()
    {
        Console.Write("ID: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) { Console.WriteLine("Invalid ID."); return; }

        Console.Write("New name: ");
        var name = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(name)) { Console.WriteLine("Name cannot be empty."); return; }

        Console.Write("New price: ");
        if (!decimal.TryParse(Console.ReadLine(), out var price)) { Console.WriteLine("Invalid price."); return; }

        try
        {
            var result = await _client.UpdateAsync(id, name, price);
            Console.WriteLine(result is null ? $"Product {id} not found." : $"Updated: {result}");
        }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
    }

    private async Task DeleteAsync()
    {
        Console.Write("ID: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) { Console.WriteLine("Invalid ID."); return; }

        try { Console.WriteLine((await _client.DeleteAsync(id)) ? $"Deleted {id}." : $"Product {id} not found."); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
    }

    private async Task ShowStatsAsync()
    {
        try
        {
            var stats = await _client.GetStatsAsync();
            if (stats is null) { Console.WriteLine("No stats."); return; }
            foreach (var (k, v) in stats) Console.WriteLine($"  {k}: {v}");
        }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
    }
}