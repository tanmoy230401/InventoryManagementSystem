using InventoryManagementSystem.Models.Product;

namespace InventoryManagementSystem.Repository;

public class ProductRepository
{
    private static List<Product> _products = new List<Product>
    {
        new Product
        {
            Id = 1,
            Name = "Laptop",
            CategoryId = 1,
            Price = 100000,
            Description = "Apple", 
            Quantity = 5,
        },
        new Product
        {
            Id = 2,
            Name = "Mouse",
            CategoryId = 1,
            Price = 500,
            Description = "Computer mouse",
            Quantity = 4,
        },
        new Product
        {
            Id = 3,
            Name = "Keyboard",
            CategoryId = 2,
            Price = 250,
            Description = "Keyboard",
            Quantity = 10,
         
        }

    };
    
    public static List<Product> GetAll()
    {
        return _products;
    }

    public static Product GetById(int id)
    {
        return _products.FirstOrDefault(x => x.Id == id);
    }
    
    public static void Add(Product product)
    {
        _products.Add(product);
    }

    public static void Update(Product product)
    {
        var existingProduct = _products.FirstOrDefault(x => x.Id == product.Id);
        if (existingProduct != null)
        {
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
        }
    }
    public static void UpdateProductName(Product product)
    {
        var existingProduct = _products.FirstOrDefault(x  => x.Id == product.Id);
        if (existingProduct != null)
        {
            existingProduct.Name = product.Name;
        }
    }

    public static void Delete(int id)
    {   
        var existingProduct = GetById(id);
        if (existingProduct != null)
        {
            _products.Remove(existingProduct);
        }
        
        
    }
    
    

}