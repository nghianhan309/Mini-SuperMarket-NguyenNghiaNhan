using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models {
    [Table("Orders")]
    public class Order {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [StringLength(30)]
        [Column(TypeName = "varchar(30)")]
        public string OrderCode { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string CashierUsername { get; set; } = string.Empty;

        public int TotalItems { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; } = 0m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } = 0m;

        public int RewardPoints { get; set; } = 0;

        [StringLength(50)]
        public string PaymentMethod { get; set; } = "Tiền mặt"; // Tiền mặt, Chuyển khoản, Thẻ

        [StringLength(50)]
        public string Status { get; set; } = "Hoàn thành";

        // Khóa ngoại liên kết Nhân viên thu ngân lập hóa đơn (nullable để tương thích ADO.NET Checkout)
        public int? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        // Khóa ngoại liên kết Khách hàng (cho phép null với khách vãng lai)
        public int? CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        // Quan hệ 1 - N: Một hóa đơn gồm nhiều dòng chi tiết
        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
