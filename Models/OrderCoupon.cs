using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models
{
    [Table("OrderCoupons")]
    public class OrderCoupon : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderCouponID { get; set; }

        [Required]
        public int OrderID { get; set; }

        [Required]
        public int CouponID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountApplied { get; set; }

        // Navigation properties
        [ForeignKey("OrderID")]
        public virtual Order Order { get; set; } = null!;

        [ForeignKey("CouponID")]
        public virtual Coupon Coupon { get; set; } = null!;
    }
}
