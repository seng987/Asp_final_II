using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models
{
    [Table("InventoryLogs")]
    public class InventoryLog : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LogID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int ChangeAmount { get; set; }

        [Required]
        [StringLength(50)]
        public string Reason { get; set; } = string.Empty; // Sale, Restock, Adjustment, Return

        public string? ReferenceID { get; set; } // OrderID, ReturnID, etc.

        public int? UpdatedBy { get; set; } // UserID

        // Navigation properties
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; } = null!;

        [ForeignKey("UpdatedBy")]
        public virtual User? Modifier { get; set; }
    }
}
