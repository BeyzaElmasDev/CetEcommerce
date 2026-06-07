using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CetECommerce.Data;
using CetECommerce.Models;
using System.Security.Claims;

namespace CetECommerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index() => View(await _context.Products.Include(p => p.Category).ToListAsync());

        public async Task<IActionResult> Category(int id)
        {
            var products = await _context.Products.Where(p => p.CategoryId == id).Include(p => p.Category).ToListAsync();
            var category = await _context.Categories.FindAsync(id);
            ViewBag.CategoryName = category?.Name ?? "Kategori";
            return View("Index", products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products.Include(p => p.Category).Include(p => p.Comments).FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int productId, string content, int rating)
        {
            if (!string.IsNullOrEmpty(content))
            {
                var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value ?? User.Identity.Name;
                var comment = new Comment
                {
                    ProductId = productId,
                    Content = content,
                    Rating = rating,
                    UserEmail = userEmail ?? "Müşteri",
                    CreatedDate = DateTime.Now
                };
                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Details", new { id = productId });
        }
    }
}