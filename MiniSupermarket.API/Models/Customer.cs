using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models {
    // Lớp biểu diễn thực thể Khách hàng thân thiết ánh xạ bảng Customers trong SQL Server
    [Table("Customers")]
    public class Customer {
        // Mã định danh khách hàng (Khóa chính, tự tăng Identity 1,1)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        // Họ và tên khách hàng (Bắt buộc, từ 2 đến 100 ký tự)
        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại liên hệ (Bắt buộc, 10 chữ số bắt đầu bằng số 0)
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [Column(TypeName = "varchar(15)")]
        [StringLength(15)]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ khách hàng (Tối đa 200 ký tự)
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
        public string? Address { get; set; }

        // Điểm tích lũy thành viên (Số nguyên không âm, mặc định là 0)
        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
        public int RewardPoints { get; set; } = 0;

        // Hạng thẻ thành viên (Chuẩn, Bạc, Vàng, Bạch Kim)
        [StringLength(50)]
        public string MembershipRank { get; set; } = "Chuẩn";

        // Quan hệ 1 - N: Một khách hàng có nhiều hóa đơn mua hàng
        [JsonIgnore]
        public virtual ICollection<Order>? Orders { get; set; }
    }
}
