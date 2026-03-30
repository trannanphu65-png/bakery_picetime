using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PiceTimeFullMVC.Data;
using PiceTimeFullMVC.Models;

namespace PiceTimeFullMVC.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public CartController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Redirect("/Identity/Account/Login");

        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == user.Id)
            .ToListAsync();

        return View(cartItems);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Redirect("/Identity/Account/Login");

        var product = await _context.Product.FindAsync(productId);
        if (product == null) return NotFound();

        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == user.Id);

        if (cartItem != null)
        {
            cartItem.Quantity += quantity;
        }
        else
        {
            cartItem = new CartItem
            {
                ProductId = productId,
                Quantity = quantity,
                UserId = user.Id
            };
            _context.CartItems.Add(cartItem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(int id, int quantity)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Redirect("/Identity/Account/Login");

        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == user.Id);

        if (cartItem != null)
        {
            if (quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = quantity;
            }
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> RemoveFromCart(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Redirect("/Identity/Account/Login");

        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == user.Id);

        if (cartItem != null)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Checkout()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Redirect("/Identity/Account/Login");

        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == user.Id)
            .ToListAsync();

        if (!cartItems.Any()) return RedirectToAction("Index");

        return View(cartItems);
    }

    [HttpPost]
    public async Task<IActionResult> CompleteOrder()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Redirect("/Identity/Account/Login");

        var cartItems = await _context.CartItems
            .Where(c => c.UserId == user.Id)
            .ToListAsync();

        if (cartItems.Any())
        {
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("OrderSuccess");
    }

    public IActionResult OrderSuccess()
    {
        return View();
    }
}