# Hướng dẫn bổ sung Buổi 4 vào project `Mini-SuperMarket-nguyenvietloc`

Mình đã đối chiếu **bài giảng Buổi 4** với **project Buổi 3 (file .rar)**. Project hiện có sẵn: `FormLogin`, `FormMain`, `FormCategoryManagement`, `FormCustomerManagement`, API Categories/Customers/Auth/Products (cũ). Các phần **còn thiếu** đã được viết trong thư mục này.

## 1. Cần copy những gì, vào đâu

Cấu trúc thư mục ở đây trùng với solution của bạn, chỉ cần kéo thả vào đúng thư mục.

| File | Thao tác | Đích |
|---|---|---|
| `MiniSupermarket.API/Helpers/PasswordHelper.cs` | **Thêm mới** (tạo thư mục `Helpers`) | `MiniSupermarket.API/Helpers/` |
| `MiniSupermarket.API/Controllers/UsersController.cs` | **Thêm mới** | `MiniSupermarket.API/Controllers/` |
| `MiniSupermarket.API/Controllers/OrdersController.cs` | **Thêm mới** | `MiniSupermarket.API/Controllers/` |
| `MiniSupermarket.API/Controllers/AuthController.cs` | **Ghi đè** | `MiniSupermarket.API/Controllers/` |
| `MiniSupermarket.API/Controllers/ProductsController.cs` | **Ghi đè** | `MiniSupermarket.API/Controllers/` |
| `MiniSupermarket.API/Data/SupermarketDbContext.cs` | **Ghi đè** (chỉ thêm 3 dòng `DbSet<User>`, `DbSet<Order>`, `DbSet<OrderDetail>`) | `MiniSupermarket.API/Data/` |
| `MiniSupermarket.WinForms/SessionManager.cs` | **Ghi đè** (thêm `CurrentUsername`, `ApiClientService.Client`) | `MiniSupermarket.WinForms/` |
| `MiniSupermarket.WinForms/FormLogin.cs` | **Ghi đè** (chỉ đổi 1 dòng: mở `FormMainShell` thay cho `FormMain`) | `MiniSupermarket.WinForms/` |
| `MiniSupermarket.WinForms/Dtos.cs` | **Thêm mới** | `MiniSupermarket.WinForms/` |
| `FormMainShell.cs` + `.Designer.cs` | **Thêm mới** | `MiniSupermarket.WinForms/` |
| `FormPOS.cs` + `.Designer.cs` | **Thêm mới** | `MiniSupermarket.WinForms/` |
| `FormProductManagement.cs` + `.Designer.cs` | **Thêm mới** | `MiniSupermarket.WinForms/` |
| `FormUserManagement.cs` + `.Designer.cs` | **Thêm mới** | `MiniSupermarket.WinForms/` |
| `FormQuickReport.cs` + `.Designer.cs` | **Thêm mới** | `MiniSupermarket.WinForms/` |
| `SQL/Buoi4_SeedUsers.sql` | **Thêm mới**, chạy trong SSMS | `SQL/` |
| `README_Buoi4_append.md` | Dán nội dung vào cuối `README.md` | gốc solution |

Project dùng SDK-style nên file mới đặt đúng thư mục là Visual Studio tự nhận. Nếu chưa thấy: chuột phải project → **Add → Existing Item**.

## 2. Các bước chạy

1. Chạy `SQL/Buoi4_SeedUsers.sql` trong SSMS để có đủ 15 tài khoản của bài giảng (`admin01`, `cashier01`, `ware01`...). Mật khẩu `123456`.
2. Build lại solution, đặt **Multiple startup projects** (API + WinForms) như README cũ.
3. Đăng nhập thử:
   - `admin01` → thấy đủ 6 nút, mở sẵn màn hình Danh mục.
   - `cashier01` → chỉ thấy **POS** và **Khách hàng**, mở sẵn POS. Thử quét mã `8936080010011` rồi Enter.
   - `ware01` → chỉ thấy **Danh mục** và **Sản phẩm**, mở sẵn Sản phẩm.
4. Bài tập mở rộng: vào **Báo cáo Doanh thu** bằng `admin01`, chọn ngày **01/12/2026** (từ 01/12 đến 07/12/2026 có hóa đơn mẫu). Đăng nhập `cashier01` / `ware01` thì không thấy nút, nếu bấm thẳng vào Form sẽ bị chặn.
5. Mỗi lần đăng xuất, kiểm tra quay lại `FormLogin` với ô nhập trống.

## 3. Điều cần biết (quan trọng)

- **Mình chưa build được** vì môi trường của mình không có Visual Studio / .NET dành cho Windows. Mình đã kiểm tra cú pháp toàn bộ file C# và đối chiếu tên control, sự kiện giữa Designer và code, nhưng nếu bạn build ra lỗi thì gửi lại thông báo lỗi, mình sửa ngay.
- **Project trong file .rar chưa nhất quán:** migration đã có bảng `Users`, `Orders`, `OrderDetails` nhưng `SupermarketDbContext` và `ModelSnapshot` chưa khai báo chúng. Mình đã thêm 3 `DbSet` vào `DbContext`. **Không cần tạo migration mới.** Nếu lỡ chạy `Add-Migration` mà thấy nó tạo lại bảng `Users`/`Orders` thì chạy `Remove-Migration`.
- **Tài khoản trong bài giảng khác DB hiện tại:** bài giảng dùng `admin01`, `ware01`... còn DB cũ có `admin`, `warehouse01`... File SQL chỉ thêm / cập nhật đúng 15 tài khoản của bài giảng, các tài khoản cũ (`admin`, `cashier`) vẫn đăng nhập được.
- **`AuthController` cũ chỉ chấp nhận cứng `admin`/`cashier`**, nên bắt buộc ghi đè mới đăng nhập được `ware01`. Bản mới kiểm tra bảng `Users` và từ chối tài khoản đã khóa.
- **`ProductsController` cũ chỉ cho Admin, Cashier** nên Warehouse bị `403`. Bản mới cho Warehouse và bổ sung `barcode/{barcode}`, thêm / sửa / xóa.

### Chỗ mình làm khác code mẫu trong bài giảng (có lý do)

| Mục | Bài giảng | Bản này |
|---|---|---|
| Đăng xuất | `Hide()` rồi mở `FormLogin` mới | Trả `DialogResult.Retry` về `FormLogin` cũ (vì `FormLogin` là form khởi chạy, mở thêm cái mới sẽ lỗi vòng đời) |
| DTO (`CartItemDto`, `ProductDto`, `UserDto`) | Nằm cuối từng form | Gom vào `Dtos.cs`. Nếu dán thêm code mẫu của thầy thì nhớ xóa class trùng |
| `using ...WinForms.Models` | Có trong mẫu | Bỏ, vì `CategoryDto` của bạn nằm sẵn trong namespace `MiniSupermarket.WinForms` |
| Chống bấm nhầm | Chỉ `btnReports` | Mọi nút Sidebar đều kiểm tra role trong sự kiện click (bảo vệ hai lớp) |
| POS | Tin giá do Client gửi | Server lấy giá và kiểm tồn kho từ DB, thanh toán nằm trong 1 transaction |
| Tích điểm | Không nêu quy tắc | 10.000đ = 1 điểm (khớp cột `RewardPoints` của hóa đơn mẫu); khách để trống SĐT là "Khách vãng lai" (tự tạo SĐT quy ước `0000000000`) và không tích điểm. Hạng thẻ **không** tự đổi vì dữ liệu mẫu của bạn không theo một ngưỡng cố định |

## 4. Phần nộp bài còn lại (làm tay)

- Dán `README_Buoi4_append.md` vào `README.md` (bài giảng yêu cầu cập nhật README: kiến trúc `FormMainShell`, danh sách Form con, bảng phân quyền).
- Chụp màn hình 3 vai trò + màn hình báo cáo + thông báo "Từ chối" khi bị chặn để đưa vào báo cáo.
- Commit & Push lên GitHub bằng Visual Studio theo hướng dẫn của giảng viên.
