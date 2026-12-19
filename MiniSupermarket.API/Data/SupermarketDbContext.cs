using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    /// <summary>
    /// Ngữ cảnh cơ sở dữ liệu đại diện cho phiên làm việc với SQL Server của cửa hàng Beauty Mart.
    /// Quản lý 6 thực thể (Users, Categories, Products, Customers, Orders, OrderDetails)
    /// và cấu hình Data Seeding đầy đủ (mỗi bảng tối thiểu 15 dòng).
    /// </summary>
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo 6 bảng dữ liệu của hệ thống
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // SHA-256 của mật khẩu demo "123456" (chỉ dùng cho bài thực hành; hệ thống thật nên dùng BCrypt/PBKDF2 có salt)
        private const string PasswordDemoHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92";

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================================
            // A. CHỈ MỤC DUY NHẤT (UNIQUE INDEX)
            // =========================================================================
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            // =========================================================================
            // B. QUAN HỆ GIỮA CÁC BẢNG (khóa ngoại)
            // =========================================================================
            // Không cho xóa nhóm hàng khi vẫn còn sản phẩm thuộc nhóm đó
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Không cho xóa khách hàng đã có hóa đơn (giữ lịch sử bán hàng)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Xóa hóa đơn thì xóa luôn các dòng chi tiết của hóa đơn đó
            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Không cho xóa sản phẩm đã từng được bán
            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================================================================
            // C. DATA SEEDING CHO 6 BẢNG (MỖI BẢNG TỐI THIỂU 15 DÒNG)
            // =========================================================================

            // 1. BẢNG USERS (15 tài khoản: Admin, Cashier, Warehouse; mật khẩu demo 123456)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = PasswordDemoHash, FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "manager01", PasswordHash = PasswordDemoHash, FullName = "Trần Cửa Hàng Trưởng", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier", PasswordHash = PasswordDemoHash, FullName = "Lê Thu Ngân (tài khoản demo)", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier01", PasswordHash = PasswordDemoHash, FullName = "Phạm Thu Ngân 1", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier02", PasswordHash = PasswordDemoHash, FullName = "Hoàng Thu Ngân 2", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier03", PasswordHash = PasswordDemoHash, FullName = "Vũ Thu Ngân 3", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier04", PasswordHash = PasswordDemoHash, FullName = "Đỗ Thu Ngân 4", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier05", PasswordHash = PasswordDemoHash, FullName = "Ngô Thu Ngân 5", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier06", PasswordHash = PasswordDemoHash, FullName = "Bùi Thu Ngân 6", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "cashier07", PasswordHash = PasswordDemoHash, FullName = "Mai Thu Ngân 7", Role = "Cashier", IsActive = true },
                new User { UserId = 11, Username = "warehouse01", PasswordHash = PasswordDemoHash, FullName = "Đặng Thủ Kho 1", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "warehouse02", PasswordHash = PasswordDemoHash, FullName = "Trương Thủ Kho 2", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "warehouse03", PasswordHash = PasswordDemoHash, FullName = "Lý Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 14, Username = "cashier08", PasswordHash = PasswordDemoHash, FullName = "Dương Thu Ngân 8", Role = "Cashier", IsActive = true },
                new User { UserId = 15, Username = "staff_lock", PasswordHash = PasswordDemoHash, FullName = "Hồ Nhân Viên Nghỉ Việc", Role = "Cashier", IsActive = false }
            );

            // 2. BẢNG CATEGORIES (15 nhóm hàng mỹ phẩm & hóa phẩm)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Chăm sóc da mặt", Description = "Sữa rửa mặt, toner, serum, kem dưỡng" },
                new Category { CategoryId = 2, CategoryName = "Trang điểm", Description = "Son môi, kem nền, phấn phủ, mascara" },
                new Category { CategoryId = 3, CategoryName = "Chăm sóc tóc", Description = "Dầu gội, dầu xả, ủ tóc, tinh dầu dưỡng" },
                new Category { CategoryId = 4, CategoryName = "Chăm sóc cơ thể", Description = "Sữa tắm, sữa dưỡng thể, kem chống nắng" },
                new Category { CategoryId = 5, CategoryName = "Hóa phẩm gia dụng", Description = "Nước giặt, nước rửa chén, nước lau sàn" },
                new Category { CategoryId = 6, CategoryName = "Nước hoa & Xịt thơm", Description = "Nước hoa nam nữ, xịt thơm toàn thân, body mist" },
                new Category { CategoryId = 7, CategoryName = "Chăm sóc răng miệng", Description = "Kem đánh răng, nước súc miệng, bàn chải, chỉ nha khoa" },
                new Category { CategoryId = 8, CategoryName = "Chăm sóc móng", Description = "Sơn móng tay, nước rửa sơn, dụng cụ làm móng" },
                new Category { CategoryId = 9, CategoryName = "Dụng cụ làm đẹp", Description = "Cọ trang điểm, bông tẩy trang, kẹp mi, mút đánh nền" },
                new Category { CategoryId = 10, CategoryName = "Thực phẩm chức năng làm đẹp", Description = "Collagen, vitamin C, viên uống đẹp da" },
                new Category { CategoryId = 11, CategoryName = "Chăm sóc phụ nữ", Description = "Băng vệ sinh, dung dịch vệ sinh, khăn ướt" },
                new Category { CategoryId = 12, CategoryName = "Chăm sóc nam giới", Description = "Sữa rửa mặt nam, dao cạo, lăn khử mùi nam" },
                new Category { CategoryId = 13, CategoryName = "Chăm sóc mẹ và bé", Description = "Sữa tắm gội trẻ em, kem chống hăm, phấn rôm" },
                new Category { CategoryId = 14, CategoryName = "Hóa phẩm vệ sinh nhà tắm", Description = "Tẩy bồn cầu, xịt thơm phòng, nước tẩy rửa nhà tắm" },
                new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói & Quà tặng", Description = "Túi giấy, hộp quà, giấy gói, nơ trang trí" }
            );

            // 3. BẢNG PRODUCTS (52 sản phẩm phủ đủ 15 nhóm hàng)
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
                new Product { ProductId = 36, Barcode = "8936080020028", ProductName = "Nước rửa tay Lifebuoy bảo vệ vượt trội 500g", Price = 68000m, StockQuantity = 80, CategoryId = 5 },
                new Product { ProductId = 37, Barcode = "8936080030037", ProductName = "Xịt thơm toàn thân Bath & Body Works Warm Vanilla Sugar 236ml", Price = 450000m, StockQuantity = 20, CategoryId = 6 },
                new Product { ProductId = 38, Barcode = "8936080030038", ProductName = "Nước hoa nữ Gucci Bloom 50ml", Price = 2300000m, StockQuantity = 6, CategoryId = 6 },
                new Product { ProductId = 39, Barcode = "8936080030039", ProductName = "Kem đánh răng Sensodyne Repair & Protect 100g", Price = 95000m, StockQuantity = 85, CategoryId = 7 },
                new Product { ProductId = 40, Barcode = "8936080030040", ProductName = "Nước súc miệng Listerine Cool Mint 750ml", Price = 125000m, StockQuantity = 60, CategoryId = 7 },
                new Product { ProductId = 41, Barcode = "8936080030041", ProductName = "Sơn móng tay Essie Gel Couture 13.5ml", Price = 245000m, StockQuantity = 24, CategoryId = 8 },
                new Product { ProductId = 42, Barcode = "8936080030042", ProductName = "Bộ cọ trang điểm Vacosi 12 cây", Price = 360000m, StockQuantity = 17, CategoryId = 9 },
                new Product { ProductId = 43, Barcode = "8936080030043", ProductName = "Bông tẩy trang Silcot Premium hộp 82 miếng", Price = 38000m, StockQuantity = 120, CategoryId = 9 },
                new Product { ProductId = 44, Barcode = "8936080030044", ProductName = "Viên uống Collagen DHC 60 ngày", Price = 380000m, StockQuantity = 26, CategoryId = 10 },
                new Product { ProductId = 45, Barcode = "8936080030045", ProductName = "Viên uống Vitamin C Blackmores Bio C 1000mg 31 viên", Price = 295000m, StockQuantity = 34, CategoryId = 10 },
                new Product { ProductId = 46, Barcode = "8936080030046", ProductName = "Băng vệ sinh Diana Sensi Cool Fresh 8 miếng", Price = 28000m, StockQuantity = 150, CategoryId = 11 },
                new Product { ProductId = 47, Barcode = "8936080030047", ProductName = "Dung dịch vệ sinh phụ nữ Dạ Hương 150ml", Price = 55000m, StockQuantity = 70, CategoryId = 11 },
                new Product { ProductId = 48, Barcode = "8936080030048", ProductName = "Sữa rửa mặt nam Nivea Men Oil Control 100g", Price = 65000m, StockQuantity = 77, CategoryId = 12 },
                new Product { ProductId = 49, Barcode = "8936080030049", ProductName = "Dao cạo râu Gillette Blue3", Price = 95000m, StockQuantity = 58, CategoryId = 12 },
                new Product { ProductId = 50, Barcode = "8936080030050", ProductName = "Sữa tắm gội trẻ em Johnson's Baby 500ml", Price = 135000m, StockQuantity = 44, CategoryId = 13 },
                new Product { ProductId = 51, Barcode = "8936080030051", ProductName = "Chai xịt thơm phòng Glade Lavender 280ml", Price = 59000m, StockQuantity = 52, CategoryId = 14 },
                new Product { ProductId = 52, Barcode = "8936080030052", ProductName = "Túi giấy quà tặng Beauty Mart cuộn 50 chiếc", Price = 85000m, StockQuantity = 40, CategoryId = 15 }
            );

            // 4. BẢNG CUSTOMERS (15 khách hàng thân thiết)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Quận Gò Vấp, TPHCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Quận Phú Nhuận, TPHCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Quận 10, TPHCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Quận 7, TPHCM", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Quận Bình Tân, TPHCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Quận 4, TPHCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Quận 12, TPHCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Long Thuận, TP. Thủ Đức, TPHCM", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Quận Tân Phú, TPHCM", RewardPoints = 290, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Quận 8, TPHCM", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Quận 5, TPHCM", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );

            // 5. BẢNG ORDERS (15 hóa đơn; tổng tiền, tổng số lượng đã tính khớp với bảng chi tiết)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD20261201-001", CreatedDate = new DateTime(2026, 12, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 740000m, RewardPoints = 74 },
                new Order { OrderId = 2, OrderCode = "HD20261201-002", CreatedDate = new DateTime(2026, 12, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 485000m, RewardPoints = 48 },
                new Order { OrderId = 3, OrderCode = "HD20261201-003", CreatedDate = new DateTime(2026, 12, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 390000m, RewardPoints = 39 },
                new Order { OrderId = 4, OrderCode = "HD20261202-004", CreatedDate = new DateTime(2026, 12, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 505000m, RewardPoints = 50 },
                new Order { OrderId = 5, OrderCode = "HD20261202-005", CreatedDate = new DateTime(2026, 12, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 630000m, RewardPoints = 63 },
                new Order { OrderId = 6, OrderCode = "HD20261203-006", CreatedDate = new DateTime(2026, 12, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 630000m, RewardPoints = 63 },
                new Order { OrderId = 7, OrderCode = "HD20261203-007", CreatedDate = new DateTime(2026, 12, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 3, FinalAmount = 265000m, RewardPoints = 26 },
                new Order { OrderId = 8, OrderCode = "HD20261204-008", CreatedDate = new DateTime(2026, 12, 4, 9, 5, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 4, FinalAmount = 1190000m, RewardPoints = 119 },
                new Order { OrderId = 9, OrderCode = "HD20261204-009", CreatedDate = new DateTime(2026, 12, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 315000m, RewardPoints = 31 },
                new Order { OrderId = 10, OrderCode = "HD20261205-010", CreatedDate = new DateTime(2026, 12, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 1, FinalAmount = 2300000m, RewardPoints = 230 },
                new Order { OrderId = 11, OrderCode = "HD20261205-011", CreatedDate = new DateTime(2026, 12, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier06", TotalItems = 4, FinalAmount = 139000m, RewardPoints = 13 },
                new Order { OrderId = 12, OrderCode = "HD20261206-012", CreatedDate = new DateTime(2026, 12, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 3, FinalAmount = 435000m, RewardPoints = 43 },
                new Order { OrderId = 13, OrderCode = "HD20261206-013", CreatedDate = new DateTime(2026, 12, 6, 15, 0, 0), CustomerId = 13, CashierUsername = "cashier07", TotalItems = 3, FinalAmount = 255000m, RewardPoints = 25 },
                new Order { OrderId = 14, OrderCode = "HD20261207-014", CreatedDate = new DateTime(2026, 12, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier07", TotalItems = 2, FinalAmount = 675000m, RewardPoints = 67 },
                new Order { OrderId = 15, OrderCode = "HD20261207-015", CreatedDate = new DateTime(2026, 12, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier01", TotalItems = 4, FinalAmount = 296000m, RewardPoints = 29 }
            );

            // 6. BẢNG ORDERDETAILS (33 dòng chi tiết; đơn giá = giá sản phẩm, LineTotal = Quantity * UnitPrice)
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 285000m, LineTotal = 285000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 2, Quantity = 1, UnitPrice = 320000m, LineTotal = 320000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 1, ProductId = 12, Quantity = 1, UnitPrice = 135000m, LineTotal = 135000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 5, Quantity = 1, UnitPrice = 290000m, LineTotal = 290000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 2, ProductId = 6, Quantity = 1, UnitPrice = 195000m, LineTotal = 195000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 17, Quantity = 3, UnitPrice = 95000m, LineTotal = 285000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 3, ProductId = 18, Quantity = 1, UnitPrice = 105000m, LineTotal = 105000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 4, ProductId = 9, Quantity = 2, UnitPrice = 165000m, LineTotal = 330000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 4, ProductId = 10, Quantity = 1, UnitPrice = 175000m, LineTotal = 175000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 5, ProductId = 14, Quantity = 1, UnitPrice = 520000m, LineTotal = 520000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 5, ProductId = 13, Quantity = 1, UnitPrice = 110000m, LineTotal = 110000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 6, ProductId = 19, Quantity = 1, UnitPrice = 235000m, LineTotal = 235000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 6, ProductId = 22, Quantity = 1, UnitPrice = 395000m, LineTotal = 395000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 7, ProductId = 32, Quantity = 2, UnitPrice = 75000m, LineTotal = 150000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 7, ProductId = 30, Quantity = 1, UnitPrice = 115000m, LineTotal = 115000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 8, ProductId = 3, Quantity = 1, UnitPrice = 390000m, LineTotal = 390000m },
                new OrderDetail { OrderDetailId = 17, OrderId = 8, ProductId = 20, Quantity = 1, UnitPrice = 420000m, LineTotal = 420000m },
                new OrderDetail { OrderDetailId = 18, OrderId = 8, ProductId = 21, Quantity = 2, UnitPrice = 190000m, LineTotal = 380000m },
                new OrderDetail { OrderDetailId = 19, OrderId = 9, ProductId = 39, Quantity = 2, UnitPrice = 95000m, LineTotal = 190000m },
                new OrderDetail { OrderDetailId = 20, OrderId = 9, ProductId = 40, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
                new OrderDetail { OrderDetailId = 21, OrderId = 10, ProductId = 38, Quantity = 1, UnitPrice = 2300000m, LineTotal = 2300000m },
                new OrderDetail { OrderDetailId = 22, OrderId = 11, ProductId = 46, Quantity = 3, UnitPrice = 28000m, LineTotal = 84000m },
                new OrderDetail { OrderDetailId = 23, OrderId = 11, ProductId = 47, Quantity = 1, UnitPrice = 55000m, LineTotal = 55000m },
                new OrderDetail { OrderDetailId = 24, OrderId = 12, ProductId = 27, Quantity = 1, UnitPrice = 175000m, LineTotal = 175000m },
                new OrderDetail { OrderDetailId = 25, OrderId = 12, ProductId = 29, Quantity = 1, UnitPrice = 145000m, LineTotal = 145000m },
                new OrderDetail { OrderDetailId = 26, OrderId = 12, ProductId = 28, Quantity = 1, UnitPrice = 115000m, LineTotal = 115000m },
                new OrderDetail { OrderDetailId = 27, OrderId = 13, ProductId = 48, Quantity = 1, UnitPrice = 65000m, LineTotal = 65000m },
                new OrderDetail { OrderDetailId = 28, OrderId = 13, ProductId = 49, Quantity = 2, UnitPrice = 95000m, LineTotal = 190000m },
                new OrderDetail { OrderDetailId = 29, OrderId = 14, ProductId = 44, Quantity = 1, UnitPrice = 380000m, LineTotal = 380000m },
                new OrderDetail { OrderDetailId = 30, OrderId = 14, ProductId = 45, Quantity = 1, UnitPrice = 295000m, LineTotal = 295000m },
                new OrderDetail { OrderDetailId = 31, OrderId = 15, ProductId = 50, Quantity = 1, UnitPrice = 135000m, LineTotal = 135000m },
                new OrderDetail { OrderDetailId = 32, OrderId = 15, ProductId = 43, Quantity = 2, UnitPrice = 38000m, LineTotal = 76000m },
                new OrderDetail { OrderDetailId = 33, OrderId = 15, ProductId = 52, Quantity = 1, UnitPrice = 85000m, LineTotal = 85000m }
            );
        }
    }
}
