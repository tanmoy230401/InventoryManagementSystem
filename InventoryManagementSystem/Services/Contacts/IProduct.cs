using InventoryManagementSystem.Models.Product;

namespace InventoryManagementSystem.Services.Contacts;

public interface IProduct
{
    
    Product GetProductById(int id);
}