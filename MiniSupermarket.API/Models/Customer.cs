using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thân thiết của Beauty Mart (ánh xạ bảng Customers trong SQL Server)
    [Table("Customers")]
    public class Customer
    {
        // Mã định danh khách hàng (Khóa chính, tự động tăng Identity 1,1)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        // Họ và tên khách hàng (NVARCHAR(100), bắt buộc, 2-100 ký tự)
        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại (VARCHAR(15), bắt buộc, 10 chữ số bắt đầu bằng 0)
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        [Column(TypeName = "varchar(15)")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ (NVARCHAR(200), có thể để trống)
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
        public string? Address { get; set; }

        // Điểm tích lũy thành viên (INT, mặc định 0, không âm)
        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
        public int RewardPoints { get; set; } = 0;

        // Hạng thẻ thành viên (NVARCHAR(50), mặc định 'Chuẩn': Chuẩn, Bạc, Vàng, Bạch Kim)
        [StringLength(50)]
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
