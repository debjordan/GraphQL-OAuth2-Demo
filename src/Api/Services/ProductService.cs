using Api.Models;

namespace Api.Services;

public class ProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Notebook", Price = 3500 },
        new Product { Id = 2, Name = "Mouse", Price = 150 }
    };

    public IEnumerable<Product> GetAll()
    {
        return _products;
    }

    public Product? GetById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }
}
