using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SimulationBilet10.Contexts;
using SimulationBilet10.ViewModels.ProductViewModels;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace SimulationBilet10.Areas.Admin.Controllers;

[Area("Admin")]
 
public class ProductController(AppDbContext _context): Controller
    {
    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.Select(product => new ProductGetVM()
        {
            Id=product.Id,
            Title=product.Title,
            Description=product.Description,
            CategoryName=product.Category.Name,
            ImagePath=product.ImagePath,
            Rating=product.Rating,
            Price=product.Price,

        }).ToListAsync();
        return View(products);
    }
         public async Task<IActionResult> Create()
    {
        var categories = await _context.Categories.Select(c=>new SelectListItem() { Text = c.Name, Value = c.Id.ToString() }).ToListAsync();
        ViewBag.Categories = categories;
        return View(); 
    }
    }

