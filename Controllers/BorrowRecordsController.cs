using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BorrowRecordsController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var records = await _context.BorrowRecords
                .Include(b => b.Borrower)
                .Include(b => b.Equipment)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();
            return View(records);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BorrowerId,EquipmentId,Quantity")] BorrowRecord record)
        {
            var equipment = await _context.Equipments.FindAsync(record.EquipmentId);

            if (record.Quantity < 1)
            {
                ModelState.AddModelError("Quantity", "Quantity must be at least 1.");
            }
            else if (equipment == null)
            {
                ModelState.AddModelError("EquipmentId", "Please select equipment.");
            }
            else if (!equipment.IsOperational)
            {
                ModelState.AddModelError("EquipmentId", "This equipment is under repair and cannot be borrowed.");
            }
            else if (equipment.AvailableStock < record.Quantity)
            {
                ModelState.AddModelError("Quantity",
                    $"Not enough stock. Only {equipment.AvailableStock} unit(s) available.");
            }

            if (ModelState.IsValid && equipment != null)
            {
                equipment.AvailableStock -= record.Quantity;   // deduct stock
                record.BorrowDate = DateTime.Now;
                record.IsReturned = false;
                _context.Add(record);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Item borrowed successfully. Stock updated.";
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(record.BorrowerId, record.EquipmentId);
            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowRecords
                .Include(b => b.Equipment)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (record != null && !record.IsReturned && record.Equipment != null)
            {
                record.Equipment.AvailableStock += record.Quantity;  // restore stock
                record.IsReturned = true;
                await _context.SaveChangesAsync();
                TempData["Message"] = "Item returned. Stock restored.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns(int? borrowerId = null, int? equipmentId = null)
        {
            ViewBag.BorrowerId = new SelectList(
                await _context.Borrowers.OrderBy(b => b.FullName).ToListAsync(), "Id", "FullName", borrowerId);

            var equipments = await _context.Equipments.OrderBy(e => e.ItemName).ToListAsync();
            var items = equipments.Select(e => new
            {
                e.Id,
                Label = $"{e.AssetTag} - {e.ItemName} (Stock: {e.AvailableStock})"
                        + (e.IsOperational ? "" : " [Under Repair]")
            });
            ViewBag.EquipmentId = new SelectList(items, "Id", "Label", equipmentId);
        }
    }
}