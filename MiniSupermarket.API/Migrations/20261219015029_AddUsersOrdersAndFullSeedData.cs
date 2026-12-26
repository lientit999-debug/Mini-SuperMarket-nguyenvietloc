using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersOrdersAndFullSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Xóa bảng do migration đầu tạo, để tạo lại theo cấu trúc mới
            migrationBuilder.DropTable(name: "Products");
            migrationBuilder.DropTable(name: "Categories");
            migrationBuilder.DropTable(name: "Customers");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Chăm sóc da mặt", "Sữa rửa mặt, toner, serum, kem dưỡng" },
                    { 2, "Trang điểm", "Son môi, kem nền, phấn phủ, mascara" },
                    { 3, "Chăm sóc tóc", "Dầu gội, dầu xả, ủ tóc, tinh dầu dưỡng" },
                    { 4, "Chăm sóc cơ thể", "Sữa tắm, sữa dưỡng thể, kem chống nắng" },
                    { 5, "Hóa phẩm gia dụng", "Nước giặt, nước rửa chén, nước lau sàn" },
                    { 6, "Nước hoa & Xịt thơm", "Nước hoa nam nữ, xịt thơm toàn thân, body mist" },
                    { 7, "Chăm sóc răng miệng", "Kem đánh răng, nước súc miệng, bàn chải, chỉ nha khoa" },
                    { 8, "Chăm sóc móng", "Sơn móng tay, nước rửa sơn, dụng cụ làm móng" },
                    { 9, "Dụng cụ làm đẹp", "Cọ trang điểm, bông tẩy trang, kẹp mi, mút đánh nền" },
                    { 10, "Thực phẩm chức năng làm đẹp", "Collagen, vitamin C, viên uống đẹp da" },
                    { 11, "Chăm sóc phụ nữ", "Băng vệ sinh, dung dịch vệ sinh, khăn ướt" },
                    { 12, "Chăm sóc nam giới", "Sữa rửa mặt nam, dao cạo, lăn khử mùi nam" },
                    { 13, "Chăm sóc mẹ và bé", "Sữa tắm gội trẻ em, kem chống hăm, phấn rôm" },
                    { 14, "Hóa phẩm vệ sinh nhà tắm", "Tẩy bồn cầu, xịt thơm phòng, nước tẩy rửa nhà tắm" },
                    { 15, "Vật tư đóng gói & Quà tặng", "Túi giấy, hộp quà, giấy gói, nơ trang trí" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "Quận 3, TP. HCM", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "Quận Gò Vấp, TP. HCM", "Lê Văn C", "Chuẩn", "0983344556", 10 },
                    { 4, "102 Quang Trung, Quận Gò Vấp, TPHCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Quận Phú Nhuận, TPHCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Quận 10, TPHCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "56 Nguyễn Thị Thập, Quận 7, TPHCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Quận Bình Tân, TPHCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Quận 4, TPHCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "405 Lê Văn Khương, Quận 12, TPHCM", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "123 Long Thuận, TP. Thủ Đức, TPHCM", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Quận Tân Phú, TPHCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Quận 8, TPHCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 },
                    { 15, "89 An Dương Vương, Quận 5, TPHCM", "Dương Gia Huy", "Chuẩn", "0977567890", 0 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Admin", "admin" },
                    { 2, "Trần Cửa Hàng Trưởng", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Admin", "manager01" },
                    { 3, "Lê Thu Ngân (tài khoản demo)", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier" },
                    { 4, "Phạm Thu Ngân 1", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier01" },
                    { 5, "Hoàng Thu Ngân 2", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier02" },
                    { 6, "Vũ Thu Ngân 3", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier03" },
                    { 7, "Đỗ Thu Ngân 4", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier04" },
                    { 8, "Ngô Thu Ngân 5", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier05" },
                    { 9, "Bùi Thu Ngân 6", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier06" },
                    { 10, "Mai Thu Ngân 7", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier07" },
                    { 11, "Đặng Thủ Kho 1", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Warehouse", "warehouse01" },
                    { 12, "Trương Thủ Kho 2", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Warehouse", "warehouse02" },
                    { 13, "Lý Kiểm Kê", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Warehouse", "warehouse03" },
                    { 14, "Dương Thu Ngân 8", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier08" },
                    { 15, "Hồ Nhân Viên Nghỉ Việc", false, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "staff_lock" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 740000m, "HD20261201-001", 74, 3 },
                    { 2, "cashier01", new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 485000m, "HD20261201-002", 48, 2 },
                    { 3, "cashier02", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 390000m, "HD20261201-003", 39, 4 },
                    { 4, "cashier02", new DateTime(2026, 12, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 505000m, "HD20261202-004", 50, 3 },
                    { 5, "cashier03", new DateTime(2026, 12, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 630000m, "HD20261202-005", 63, 2 },
                    { 6, "cashier03", new DateTime(2026, 12, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 630000m, "HD20261203-006", 63, 2 },
                    { 7, "cashier04", new DateTime(2026, 12, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 265000m, "HD20261203-007", 26, 3 },
                    { 8, "cashier04", new DateTime(2026, 12, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 1190000m, "HD20261204-008", 119, 4 },
                    { 9, "cashier05", new DateTime(2026, 12, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, 315000m, "HD20261204-009", 31, 3 },
                    { 10, "cashier05", new DateTime(2026, 12, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, 2300000m, "HD20261205-010", 230, 1 },
                    { 11, "cashier06", new DateTime(2026, 12, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 139000m, "HD20261205-011", 13, 4 },
                    { 12, "cashier06", new DateTime(2026, 12, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, 435000m, "HD20261206-012", 43, 3 },
                    { 13, "cashier07", new DateTime(2026, 12, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, 255000m, "HD20261206-013", 25, 3 },
                    { 14, "cashier07", new DateTime(2026, 12, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, 675000m, "HD20261207-014", 67, 2 },
                    { 15, "cashier01", new DateTime(2026, 12, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 296000m, "HD20261207-015", 29, 4 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8936080010011", 1, 285000m, "Sữa rửa mặt CeraVe Foaming Cleanser 236ml", 40 },
                    { 2, "8936080010028", 1, 320000m, "Toner Klairs Supple Preparation 180ml", 35 },
                    { 3, "8936080010035", 1, 390000m, "Serum Vitamin C The Ordinary 30ml", 25 },
                    { 4, "8936080010042", 1, 345000m, "Kem dưỡng ẩm Neutrogena Hydro Boost 50g", 30 },
                    { 5, "8936080010059", 2, 290000m, "Son kem lì 3CE Velvet Lip Tint", 50 },
                    { 6, "8936080010066", 2, 195000m, "Kem nền Maybelline Fit Me 30ml", 45 },
                    { 7, "8936080010073", 2, 125000m, "Phấn phủ Innisfree No-Sebum Mineral Powder 5g", 60 },
                    { 8, "8936080010080", 2, 210000m, "Mascara Maybelline Lash Sensational 10ml", 38 },
                    { 9, "8936080010097", 3, 165000m, "Dầu gội Dove Phục hồi hư tổn 640g", 70 },
                    { 10, "8936080010103", 3, 175000m, "Dầu xả TRESemmé Keratin Smooth 620g", 55 },
                    { 11, "8936080010110", 3, 790000m, "Tinh dầu dưỡng tóc Moroccanoil Treatment 100ml", 15 },
                    { 12, "8936080010127", 4, 135000m, "Sữa tắm Dove Deeply Nourishing 530g", 80 },
                    { 13, "8936080010134", 4, 110000m, "Sữa dưỡng thể Vaseline Healthy White 350ml", 65 },
                    { 14, "8936080010141", 4, 520000m, "Kem chống nắng Anessa Perfect UV SPF50+ 60ml", 28 },
                    { 15, "8936080010158", 4, 145000m, "Tẩy tế bào chết cơ thể Cocoon cà phê Đắk Lắk 200ml", 42 },
                    { 16, "8936080010165", 5, 215000m, "Nước giặt OMO Matic cửa trước 3.7kg", 50 },
                    { 17, "8936080010172", 5, 95000m, "Nước rửa chén Sunlight chanh 3.6kg", 60 },
                    { 18, "8936080010189", 5, 105000m, "Nước lau sàn Sunlight hương hoa 3.8kg", 48 },
                    { 19, "8936080020011", 1, 235000m, "Sữa rửa mặt Cetaphil Gentle Skin Cleanser 250ml", 44 },
                    { 20, "8936080020012", 1, 420000m, "Nước tẩy trang Bioderma Sensibio H2O 500ml", 33 },
                    { 21, "8936080020013", 1, 190000m, "Mặt nạ giấy Mediheal Tea Tree Essential hộp 10 miếng", 55 },
                    { 22, "8936080020014", 1, 395000m, "Gel chấm mụn La Roche-Posay Effaclar Duo+ 40ml", 27 },
                    { 23, "8936080020015", 2, 490000m, "Son thỏi MAC Retro Matte", 22 },
                    { 24, "8936080020016", 2, 380000m, "Bảng phấn mắt Etude House Play Color Eyes 10 màu", 18 },
                    { 25, "8936080020017", 2, 85000m, "Chì kẻ mày Innisfree Auto Eyebrow Pencil", 70 },
                    { 26, "8936080020018", 2, 180000m, "Phấn má hồng dạng kem Canmake Cream Cheek", 36 },
                    { 27, "8936080020019", 3, 175000m, "Dầu gội Head & Shoulders bạc hà 625ml", 62 },
                    { 28, "8936080020020", 3, 115000m, "Kem ủ tóc Pantene Miracles 12 phút 270ml", 48 },
                    { 29, "8936080020021", 3, 145000m, "Dầu gội Cocoon bưởi Pomelo 310ml", 52 },
                    { 30, "8936080020022", 4, 115000m, "Sữa tắm Lifebuoy bảo vệ vượt trội 800g", 66 },
                    { 31, "8936080020023", 4, 340000m, "Kem dưỡng tay L'Occitane Shea Butter 30ml", 20 },
                    { 32, "8936080020024", 4, 75000m, "Lăn khử mùi Nivea sạch thoáng 50ml", 90 },
                    { 33, "8936080020025", 4, 210000m, "Gel chống nắng cơ thể Skin Aqua UV Super Moisture 140g", 31 },
                    { 34, "8936080020026", 5, 165000m, "Nước xả vải Comfort hương thiên nhiên 3.1 lít", 54 },
                    { 35, "8936080020027", 5, 52000m, "Nước tẩy bồn cầu Vim 880ml", 75 },
                    { 36, "8936080020028", 5, 68000m, "Nước rửa tay Lifebuoy bảo vệ vượt trội 500g", 80 },
                    { 37, "8936080030037", 6, 450000m, "Xịt thơm toàn thân Bath & Body Works Warm Vanilla Sugar 236ml", 20 },
                    { 38, "8936080030038", 6, 2300000m, "Nước hoa nữ Gucci Bloom 50ml", 6 },
                    { 39, "8936080030039", 7, 95000m, "Kem đánh răng Sensodyne Repair & Protect 100g", 85 },
                    { 40, "8936080030040", 7, 125000m, "Nước súc miệng Listerine Cool Mint 750ml", 60 },
                    { 41, "8936080030041", 8, 245000m, "Sơn móng tay Essie Gel Couture 13.5ml", 24 },
                    { 42, "8936080030042", 9, 360000m, "Bộ cọ trang điểm Vacosi 12 cây", 17 },
                    { 43, "8936080030043", 9, 38000m, "Bông tẩy trang Silcot Premium hộp 82 miếng", 120 },
                    { 44, "8936080030044", 10, 380000m, "Viên uống Collagen DHC 60 ngày", 26 },
                    { 45, "8936080030045", 10, 295000m, "Viên uống Vitamin C Blackmores Bio C 1000mg 31 viên", 34 },
                    { 46, "8936080030046", 11, 28000m, "Băng vệ sinh Diana Sensi Cool Fresh 8 miếng", 150 },
                    { 47, "8936080030047", 11, 55000m, "Dung dịch vệ sinh phụ nữ Dạ Hương 150ml", 70 },
                    { 48, "8936080030048", 12, 65000m, "Sữa rửa mặt nam Nivea Men Oil Control 100g", 77 },
                    { 49, "8936080030049", 12, 95000m, "Dao cạo râu Gillette Blue3", 58 },
                    { 50, "8936080030050", 13, 135000m, "Sữa tắm gội trẻ em Johnson's Baby 500ml", 44 },
                    { 51, "8936080030051", 14, 59000m, "Chai xịt thơm phòng Glade Lavender 280ml", 52 },
                    { 52, "8936080030052", 15, 85000m, "Túi giấy quà tặng Beauty Mart cuộn 50 chiếc", 40 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 285000m, 1, 1, 1, 285000m },
                    { 2, 320000m, 1, 2, 1, 320000m },
                    { 3, 135000m, 1, 12, 1, 135000m },
                    { 4, 290000m, 2, 5, 1, 290000m },
                    { 5, 195000m, 2, 6, 1, 195000m },
                    { 6, 285000m, 3, 17, 3, 95000m },
                    { 7, 105000m, 3, 18, 1, 105000m },
                    { 8, 330000m, 4, 9, 2, 165000m },
                    { 9, 175000m, 4, 10, 1, 175000m },
                    { 10, 520000m, 5, 14, 1, 520000m },
                    { 11, 110000m, 5, 13, 1, 110000m },
                    { 12, 235000m, 6, 19, 1, 235000m },
                    { 13, 395000m, 6, 22, 1, 395000m },
                    { 14, 150000m, 7, 32, 2, 75000m },
                    { 15, 115000m, 7, 30, 1, 115000m },
                    { 16, 390000m, 8, 3, 1, 390000m },
                    { 17, 420000m, 8, 20, 1, 420000m },
                    { 18, 380000m, 8, 21, 2, 190000m },
                    { 19, 190000m, 9, 39, 2, 95000m },
                    { 20, 125000m, 9, 40, 1, 125000m },
                    { 21, 2300000m, 10, 38, 1, 2300000m },
                    { 22, 84000m, 11, 46, 3, 28000m },
                    { 23, 55000m, 11, 47, 1, 55000m },
                    { 24, 175000m, 12, 27, 1, 175000m },
                    { 25, 145000m, 12, 29, 1, 145000m },
                    { 26, 115000m, 12, 28, 1, 115000m },
                    { 27, 65000m, 13, 48, 1, 65000m },
                    { 28, 190000m, 13, 49, 2, 95000m },
                    { 29, 380000m, 14, 44, 1, 380000m },
                    { 30, 295000m, 14, 45, 1, 295000m },
                    { 31, 135000m, 15, 50, 1, 135000m },
                    { 32, 76000m, 15, 43, 2, 38000m },
                    { 33, 85000m, 15, 52, 1, 85000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
