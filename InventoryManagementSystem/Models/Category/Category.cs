using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.Models.Category;

public class Category
{
    public int  Id { get; set; }
    [Required]
    public string Name { get; set; }
}