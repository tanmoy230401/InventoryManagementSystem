using System.Collections;
using System.Diagnostics;
using InventoryManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.Category;
using InventoryManagementSystem.Models.Product;
using InventoryManagementSystem.Models.Supplier;
using InventoryManagementSystem.Repository;
using InventoryManagementSystem.Services.Contacts;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManagementSystem;

public class   ProductController : Controller
{
    ApplicationDbContext _context;
    IProduct  _product;

    public ProductController(ApplicationDbContext context,IProduct product)
    {
        _context = context;
        _product = product;
    }
 
    public IActionResult Index()
    {
        var products = _context.Product.ToList();
        return View(products);
    }

    public Task<IActionResult> Details(int id)
    {
        var product =  _context.Product.Find(id);
        
        return Task.FromResult<IActionResult>(View(product));
    }
  
    public IActionResult Create()
    {
        PopulateDropdowns();
        return View();
        // ProductRepository.Add(product:);
        // return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {

        _context.Add(product);
        _context.SaveChanges();
        PopulateDropdowns();
        return RedirectToAction("Index");
    }

    public Product GetProduct(int id)
    {
        var product = _product.GetProductById(id);
        return product;
    } 
    

    public async Task<IActionResult> Edit(int? id)
    {
        var product = await _context.Product.FindAsync(id);
        PopulateDropdowns();
        return View(product); 
    
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }
        _context.Update(product);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    
    
    
    public async Task<IActionResult> Delete(int? id)
    {
        var product = await _context.Product.FindAsync(id);
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Product.FindAsync(id);
        if (product != null)
        {
            _context.Product.Remove(product);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
        
    }
    private void PopulateDropdowns()
    {
        
        var suppliers = _context.Supplier.ToList();
        var categories = _context.Category.ToList();    
        var categoryIdList = new SelectList(categories, "Id", "Name");
        var supplierIdList = new SelectList(suppliers, "Id", "Country");
        
        ViewBag.Categories = categoryIdList;
        ViewBag.Suppliers = supplierIdList;
    }
    
    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}