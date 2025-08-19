using Api.Models;
using Api.Services;
using HotChocolate;

namespace Api.GraphQL;

public class ProductQuery
{
    public IEnumerable<Product> GetProducts([Service] ProductService service)
    {
        return service.GetAll();
    }

    public Product? GetProductById([Service] ProductService service, int id)
    {
        return service.GetById(id);
    }
}
