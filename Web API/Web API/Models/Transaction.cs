using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_API.Models
{
    public enum TransactionStatus
    {
        Success = 1,
        Failed  = 2,
        Conflict = 3
    }

    public class Transaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string SenderAccountNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string ReceiverAccountNumber { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Required]
        public TransactionStatus Status { get; set; } = TransactionStatus.Success;

        [MaxLength(255)]
        public string? Note { get; set; }

        [MaxLength(100)]
        public string? IdempotencyKey { get; set; }

        public ICollection<LedgerEntry> LedgerEntries { get; set; } = new List<LedgerEntry>();
    }
}
