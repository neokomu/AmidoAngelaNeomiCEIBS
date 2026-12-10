using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers
{
    public class EquipmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EquipmentsController(ApplicationDbContext context) { _context = context; }

        // READ + SEARCH/FILTER
        public async Task<IActionResult> Index(string? searchString, int? categoryId)
        {
            var query = _context.Equipments.Include(e => e.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(e => e.ItemName.Contains(searchString)
                                      || e.AssetTag.Contains(searchString));
            }
            if (categoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == categoryId.Value);
            }

            ViewBag.Categories = new SelectList(
                await _context.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", categoryId);
            ViewBag.SearchString = searchString;

            return View(await query.OrderBy(e => e.ItemName).ToListAsync());
        }

        // CREATE
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AssetTag,ItemName,Brand,CategoryId,UnitCost,TotalQuantity,DateAcquired,IsOperational")] Equipment equipment)
        {
            if (await _context.Equipments.AnyAsync(e => e.AssetTag == equipment.AssetTag))
            {
                ModelState.AddModelError("AssetTag", "This Asset Tag already exists.");
            }

            if (ModelState.IsValid)
            {
                equipment.AvailableStock = equipment.TotalQuantity; // starts fully available
                _context.Add(equipment);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Equipment added successfully.";
                return RedirectToAction(nameof(Index));
            }

            await LoadCategories(equipment.CategoryId);
            return View(equipment);
        }

        // UPDATE
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var equipment = await _context.Equipments.FindAsync(id);
            if (equipment == null) return NotFound();

            await LoadCategories(equipment.CategoryId);
            return View(equipment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AssetTag,ItemName,Brand,CategoryId,UnitCost,TotalQuantity,AvailableStock,DateAcquired,IsOperational")] Equipment equipment)
        {
            if (id != equipment.Id) return NotFound();

            if (await _context.Equipments.AnyAsync(e => e.AssetTag == equipment.AssetTag && e.Id != equipment.Id))
            {
                ModelState.AddModelError("AssetTag", "This Asset Tag already exists.");
            }
            if (equipment.AvailableStock > equipment.TotalQuantity)
            {
                ModelState.AddModelError("AvailableStock", "Available stock cannot be more than total quantity.");
            }

            if (ModelState.IsValid)
            {
                _context.Update(equipment);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Equipment updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            await LoadCategories(equipment.CategoryId);
            return View(equipment);
        }

        // DELETE
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var equipment = await _context.Equipments
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (equipment == null) return NotFound();
            return View(equipment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);
            if (equipment != null)
            {
                if (await _context.BorrowRecords.AnyAsync(b => b.EquipmentId == id))
                {
                    TempData["Error"] = "Cannot delete: this equipment has borrow records.";
                    return RedirectToAction(nameof(Index));
                }
                _context.Equipments.Remove(equipment);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Equipment deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCategories(int? selected = null)
        {
            ViewBag.CategoryId = new SelectList(
                await _context.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", selected);
        }
    }
}