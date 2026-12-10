using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string AssetTag { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [Required, StringLength(60)]
        public string Brand { get; set; } = string.Empty;

        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Range(0, 500000)]
        public decimal UnitCost { get; set; }

        [Range(1, 500)]
        public int TotalQuantity { get; set; }

        [Range(0, 500)]
        public int AvailableStock { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateAcquired { get; set; } = DateTime.Today;

        public bool IsOperational { get; set; } = true;

        public List<BorrowRecord> BorrowRecords { get; set; } = new();
    }
}