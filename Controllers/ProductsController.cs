using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PiceTimeFullMVC.Data;
using PiceTimeFullMVC.Models;

namespace PiceTimeFullMVC.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Products
    public async Task<IActionResult> Index()
    {
        return View(await _context.Product.ToListAsync());
    }
}