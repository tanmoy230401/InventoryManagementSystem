using InventoryManagementSystem.Models.Category;
using InventoryManagementSystem.Models.Product;
using InventoryManagementSystem.Models.Supplier;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Data;

public class ApplicationDbContext :DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        :base(options)
    {
           
    }
    public DbSet<Product> Product{ get; set; }
    public DbSet<Category> Category { get; set; }
    public DbSet<Supplier> Supplier { get; set; }
}