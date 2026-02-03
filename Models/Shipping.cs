using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models
{
    [Table("Shippings")]
    public class Shipping : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ShippingID { get; set; }

        [Required]
        public int OrderID { get; set; }

        [StringLength(100)]
        public string? Carrier { get; set; }

        [StringLength(100)]
        public string? TrackingNumber { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime? EstimatedDelivery { get; set; }

        public DateTime? DeliveredAt { get; set; }

        // Navigation properties
        [ForeignKey("OrderID")]
        public virtual Order Order { get; set; } = null!;
    }
}
