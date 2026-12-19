using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    /// <summary>
    /// Thực thể quản lý khách hàng thân thiết và điểm thưởng tích lũy tại Beauty Mart
    /// Ánh xạ tương ứng với bảng [Customers] trong SQL Server
    /// </summary>
    [Table("Customers")]
    public class Customer
    {
        // 1. Khóa chính tự tăng IDENTITY(1,1)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        // 2. Họ và tên khách hàng (NVARCHAR(100), bắt buộc, 2-100 ký tự)
        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty;

        // 3. Số điện thoại (VARCHAR(15), bắt buộc, duy nhất, 10 chữ số bắt đầu bằng 0)
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        [Column(TypeName = "varchar(15)")]
        public string PhoneNumber { get; set; } = string.Empty;

        // 4. Địa chỉ (NVARCHAR(200), có thể để trống)
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
        public string? Address { get; set; }

        // 5. Điểm thưởng tích lũy (INT, mặc định 0, không âm)
        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
        public int RewardPoints { get; set; } = 0;

        // 6. Hạng thẻ thành viên (NVARCHAR(50), mặc định 'Chuẩn': Chuẩn, Bạc, Vàng, Bạch Kim)
        [StringLength(50)]
        public string MembershipRank { get; set; } = "Chuẩn";

        // Thuộc tính điều hướng: Một khách hàng có thể có nhiều hóa đơn mua hàng
        [JsonIgnore]
        public virtual ICollection<Order>? Orders { get; set; }
    }
}
