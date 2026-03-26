using ServerApp.Models;

namespace ServerApp.Data;

public class ProductRepository
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 19999.99m },
        new Product { Id = 2, Name = "Mouse", Price = 499.99m },
        new Product { Id = 3, Name = "Keyboard", Price = 899.99m }
    };

    private int _nextId = 4;
    private readonly object _lock = new();

    public List<Product> GetAll()
    {
        lock (_lock) return _products.ToList();
    }

    public Product? GetById(int id)
    {
        lock (_lock) return _products.FirstOrDefault(p => p.Id == id);
    }

    public Product Add(Product product)
    {
        lock (_lock)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return product;
        }
    }

    public Product? Update(int id, Product updated)
    {
        lock (_lock)
        {
            var existing = _products.FirstOrDefault(p => p.Id == id);
            if (existing is null) return null;
            existing.Name = updated.Name;
            existing.Price = updated.Price;
            return existing;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null) return false;
            _products.Remove(product);
            return true;
        }
    }
}