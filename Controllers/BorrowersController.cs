using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers
{
    public class BorrowersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BorrowersController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Borrowers.OrderBy(b => b.FullName).ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,IdNumber")] Borrower borrower)
        {
            if (ModelState.IsValid)
            {
                _context.Add(borrower);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(borrower);
        }
    }
}