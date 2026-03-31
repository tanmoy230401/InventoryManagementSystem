using InventoryManagementSystem.Models.Product;

namespace InventoryManagementSystem.Services.Contacts;

public interface ICategory
{
    Product GetProduct(int id);
    
}