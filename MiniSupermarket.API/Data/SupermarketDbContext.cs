using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server của Beauty Mart
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // Cấu hình ràng buộc và dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Không cho xóa nhóm hàng khi vẫn còn sản phẩm thuộc nhóm đó (tránh mất dữ liệu sản phẩm dây chuyền)
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Mã vạch sản phẩm và số điện thoại khách hàng không được trùng nhau
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();

            // Nạp sẵn 5 nhóm hàng mỹ phẩm & hóa phẩm vào SQL Server ngay khi tạo bảng
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Chăm sóc da mặt", Description = "Sữa rửa mặt, toner, serum, kem dưỡng" },
                new Category { CategoryId = 2, CategoryName = "Trang điểm", Description = "Son môi, kem nền, phấn phủ, mascara" },
                new Category { CategoryId = 3, CategoryName = "Chăm sóc tóc", Description = "Dầu gội, dầu xả, ủ tóc, tinh dầu dưỡng" },
                new Category { CategoryId = 4, CategoryName = "Chăm sóc cơ thể", Description = "Sữa tắm, sữa dưỡng thể, kem chống nắng" },
                new Category { CategoryId = 5, CategoryName = "Hóa phẩm gia dụng", Description = "Nước giặt, nước rửa chén, nước lau sàn" }
            );

            // Nạp sẵn 36 sản phẩm mỹ phẩm & hóa phẩm mẫu (khóa ngoại CategoryId trỏ tới 5 nhóm hàng ở trên)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8936080010011", ProductName = "Sữa rửa mặt CeraVe Foaming Cleanser 236ml", Price = 285000m, StockQuantity = 40, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8936080010028", ProductName = "Toner Klairs Supple Preparation 180ml", Price = 320000m, StockQuantity = 35, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "8936080010035", ProductName = "Serum Vitamin C The Ordinary 30ml", Price = 390000m, StockQuantity = 25, CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "8936080010042", ProductName = "Kem dưỡng ẩm Neutrogena Hydro Boost 50g", Price = 345000m, StockQuantity = 30, CategoryId = 1 },
                new Product { ProductId = 5, Barcode = "8936080010059", ProductName = "Son kem lì 3CE Velvet Lip Tint", Price = 290000m, StockQuantity = 50, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "8936080010066", ProductName = "Kem nền Maybelline Fit Me 30ml", Price = 195000m, StockQuantity = 45, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "8936080010073", ProductName = "Phấn phủ Innisfree No-Sebum Mineral Powder 5g", Price = 125000m, StockQuantity = 60, CategoryId = 2 },
                new Product { ProductId = 8, Barcode = "8936080010080", ProductName = "Mascara Maybelline Lash Sensational 10ml", Price = 210000m, StockQuantity = 38, CategoryId = 2 },
                new Product { ProductId = 9, Barcode = "8936080010097", ProductName = "Dầu gội Dove Phục hồi hư tổn 640g", Price = 165000m, StockQuantity = 70, CategoryId = 3 },
                new Product { ProductId = 10, Barcode = "8936080010103", ProductName = "Dầu xả TRESemmé Keratin Smooth 620g", Price = 175000m, StockQuantity = 55, CategoryId = 3 },
                new Product { ProductId = 11, Barcode = "8936080010110", ProductName = "Tinh dầu dưỡng tóc Moroccanoil Treatment 100ml", Price = 790000m, StockQuantity = 15, CategoryId = 3 },
                new Product { ProductId = 12, Barcode = "8936080010127", ProductName = "Sữa tắm Dove Deeply Nourishing 530g", Price = 135000m, StockQuantity = 80, CategoryId = 4 },
                new Product { ProductId = 13, Barcode = "8936080010134", ProductName = "Sữa dưỡng thể Vaseline Healthy White 350ml", Price = 110000m, StockQuantity = 65, CategoryId = 4 },
                new Product { ProductId = 14, Barcode = "8936080010141", ProductName = "Kem chống nắng Anessa Perfect UV SPF50+ 60ml", Price = 520000m, StockQuantity = 28, CategoryId = 4 },
                new Product { ProductId = 15, Barcode = "8936080010158", ProductName = "Tẩy tế bào chết cơ thể Cocoon cà phê Đắk Lắk 200ml", Price = 145000m, StockQuantity = 42, CategoryId = 4 },
                new Product { ProductId = 16, Barcode = "8936080010165", ProductName = "Nước giặt OMO Matic cửa trước 3.7kg", Price = 215000m, StockQuantity = 50, CategoryId = 5 },
                new Product { ProductId = 17, Barcode = "8936080010172", ProductName = "Nước rửa chén Sunlight chanh 3.6kg", Price = 95000m, StockQuantity = 60, CategoryId = 5 },
                new Product { ProductId = 18, Barcode = "8936080010189", ProductName = "Nước lau sàn Sunlight hương hoa 3.8kg", Price = 105000m, StockQuantity = 48, CategoryId = 5 },
                new Product { ProductId = 19, Barcode = "8936080020011", ProductName = "Sữa rửa mặt Cetaphil Gentle Skin Cleanser 250ml", Price = 235000m, StockQuantity = 44, CategoryId = 1 },
                new Product { ProductId = 20, Barcode = "8936080020012", ProductName = "Nước tẩy trang Bioderma Sensibio H2O 500ml", Price = 420000m, StockQuantity = 33, CategoryId = 1 },
                new Product { ProductId = 21, Barcode = "8936080020013", ProductName = "Mặt nạ giấy Mediheal Tea Tree Essential hộp 10 miếng", Price = 190000m, StockQuantity = 55, CategoryId = 1 },
                new Product { ProductId = 22, Barcode = "8936080020014", ProductName = "Gel chấm mụn La Roche-Posay Effaclar Duo+ 40ml", Price = 395000m, StockQuantity = 27, CategoryId = 1 },
                new Product { ProductId = 23, Barcode = "8936080020015", ProductName = "Son thỏi MAC Retro Matte", Price = 490000m, StockQuantity = 22, CategoryId = 2 },
                new Product { ProductId = 24, Barcode = "8936080020016", ProductName = "Bảng phấn mắt Etude House Play Color Eyes 10 màu", Price = 380000m, StockQuantity = 18, CategoryId = 2 },
                new Product { ProductId = 25, Barcode = "8936080020017", ProductName = "Chì kẻ mày Innisfree Auto Eyebrow Pencil", Price = 85000m, StockQuantity = 70, CategoryId = 2 },
                new Product { ProductId = 26, Barcode = "8936080020018", ProductName = "Phấn má hồng dạng kem Canmake Cream Cheek", Price = 180000m, StockQuantity = 36, CategoryId = 2 },
                new Product { ProductId = 27, Barcode = "8936080020019", ProductName = "Dầu gội Head & Shoulders bạc hà 625ml", Price = 175000m, StockQuantity = 62, CategoryId = 3 },
                new Product { ProductId = 28, Barcode = "8936080020020", ProductName = "Kem ủ tóc Pantene Miracles 12 phút 270ml", Price = 115000m, StockQuantity = 48, CategoryId = 3 },
                new Product { ProductId = 29, Barcode = "8936080020021", ProductName = "Dầu gội Cocoon bưởi Pomelo 310ml", Price = 145000m, StockQuantity = 52, CategoryId = 3 },
                new Product { ProductId = 30, Barcode = "8936080020022", ProductName = "Sữa tắm Lifebuoy bảo vệ vượt trội 800g", Price = 115000m, StockQuantity = 66, CategoryId = 4 },
                new Product { ProductId = 31, Barcode = "8936080020023", ProductName = "Kem dưỡng tay L'Occitane Shea Butter 30ml", Price = 340000m, StockQuantity = 20, CategoryId = 4 },
                new Product { ProductId = 32, Barcode = "8936080020024", ProductName = "Lăn khử mùi Nivea sạch thoáng 50ml", Price = 75000m, StockQuantity = 90, CategoryId = 4 },
                new Product { ProductId = 33, Barcode = "8936080020025", ProductName = "Gel chống nắng cơ thể Skin Aqua UV Super Moisture 140g", Price = 210000m, StockQuantity = 31, CategoryId = 4 },
                new Product { ProductId = 34, Barcode = "8936080020026", ProductName = "Nước xả vải Comfort hương thiên nhiên 3.1 lít", Price = 165000m, StockQuantity = 54, CategoryId = 5 },
                new Product { ProductId = 35, Barcode = "8936080020027", ProductName = "Nước tẩy bồn cầu Vim 880ml", Price = 52000m, StockQuantity = 75, CategoryId = 5 },
                new Product { ProductId = 36, Barcode = "8936080020028", ProductName = "Nước rửa tay Lifebuoy bảo vệ vượt trội 500g", Price = 68000m, StockQuantity = 80, CategoryId = 5 }
            );

            // Nạp sẵn 3 khách hàng thân thiết mẫu
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" }
            );
        }
    }
}
