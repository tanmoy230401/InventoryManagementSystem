using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models.Product;
using InventoryManagementSystem.Services.Contacts;

namespace InventoryManagementSystem.Services.Implementation;

public class ProductService: IProduct
{
    ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public Product  GetProductById(int id)
    {
        var product =  _context.Product.Find(id);
        return product;
        
    }

  
}