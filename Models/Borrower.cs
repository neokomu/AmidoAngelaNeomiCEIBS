using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models
{
    public class Borrower
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string IdNumber { get; set; } = string.Empty;

        public List<BorrowRecord> BorrowRecords { get; set; } = new();
    }
}