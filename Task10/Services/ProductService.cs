using ProductApi.Models;
using System.Collections.Generic;
using System.Linq;

public class ProductService : IProductService
{
    private List<Product> products = new List<Product>();
    private int currentId = 1;

    public List<Product> GetAll()
    {
        return products;
    }

    public Product GetById(int id)
    {
        return products.FirstOrDefault(p => p.Id == id);
    }

    public void Add(Product product)
    {
        product.Id = currentId++;
        products.Add(product);
    }

    public void Update(int id, Product updatedProduct)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
        }
    }

    public void Delete(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            products.Remove(product);
        }
    }
}