using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_API.Models
{
    public class LedgerEntry
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int TransactionId { get; set; }

        [Required]
        [MaxLength(20)]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string EntryType { get; set; } = string.Empty; // "DEBIT" hoặc "CREDIT"

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; } // Ghi số âm (-Amount) cho DEBIT và số dương (+Amount) cho CREDIT

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Transaction? Transaction { get; set; }
    }
}
