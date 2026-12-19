## Buổi 4 – Kiến trúc Single-Form Shell (Sidebar & Main Workspace) và điều hướng phân quyền Admin / Cashier / Warehouse

### Kiến trúc `FormMainShell`

```
┌────────────────────┬────────────────────────────────────────────┐
│  panelSidebar      │  panelTopHeader (tiêu đề màn hình + user)  │
│  (Width = 230)     ├────────────────────────────────────────────┤
│  🛒 MiniMart POS   │                                            │
│  btnPOS            │  panelMainContent (Dock = Fill)            │
│  btnCategory       │  Nhúng động Form con:                      │
│  btnProduct        │  TopLevel = false, FormBorderStyle = None, │
│  btnCustomer       │  Dock = Fill                               │
│  btnReports        │                                            │
│  btnUserManage     │                                            │
│  ────────────────  │                                            │
│  btnLogout         │                                            │
└────────────────────┴────────────────────────────────────────────┘
```

- Ứng dụng chỉ có **một cửa sổ** `FormMainShell`; mọi nghiệp vụ chạy trong `panelMainContent` qua hàm `OpenChildForm(...)` (đóng Form cũ trước khi mở Form mới).
- `HighlightActiveButton` đổi màu nút menu đang chọn; `lblTitle` đồng bộ tên màn hình.
- Sau đăng nhập, `ApplyRolePermissions` ẩn/hiện nút theo vai trò và `OpenDefaultScreenByRole` mở màn hình mặc định.
- **Bảo vệ hai lớp (Defense-in-Depth):** (1) ẩn nút trên Sidebar; (2) kiểm tra `SessionManager.CurrentRole` ngay trong sự kiện bấm nút và trong `Load` của Form nhạy cảm; (3) phía API vẫn có `[Authorize(Roles = ...)]`.

### Danh sách Form con nhúng động

| Form | Chức năng | Vai trò được dùng |
|---|---|---|
| `FormPOS` | Bán hàng: quét mã vạch, giỏ hàng, tích điểm theo SĐT, tính tiền thừa, thanh toán (F9) | Admin, Cashier |
| `FormCategoryManagement` | Quản lý nhóm hàng (Xóa chỉ Admin) | Admin, Warehouse |
| `FormProductManagement` | Quản lý sản phẩm & tồn kho, lọc theo mã vạch / nhóm hàng, cảnh báo tồn ≤ 20 | Admin, Warehouse |
| `FormCustomerManagement` | Quản lý khách hàng & tích điểm (Xóa chỉ Admin) | Admin, Cashier |
| `FormQuickReport` | Báo cáo nhanh theo ngày: số hóa đơn, doanh thu, mặt hàng bán chạy nhất | Chỉ Admin |
| `FormUserManagement` | Tạo tài khoản, đặt lại mật khẩu, khóa / mở khóa | Chỉ Admin |

### Bảng phân quyền 3 vai trò (RBAC)

| Vai trò | Form mặc định | Được mở | Bị chặn |
|---|---|---|---|
| **Admin** | `FormCategoryManagement` | Cả 6 Form | Không bị chặn |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Kho, sửa giá sản phẩm, báo cáo doanh thu, quản lý tài khoản |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, doanh thu, tạo tài khoản, quản lý khách hàng |

### API bổ sung ở Buổi 4

| Endpoint | Quyền | Mô tả |
|---|---|---|
| `POST /api/auth/login` | Công khai | Đăng nhập bằng bảng `Users` (SHA-256), tài khoản khóa bị từ chối, trả thêm `username`, `fullName` |
| `GET /api/products/barcode/{barcode}` | Admin, Cashier, Warehouse | Tra cứu sản phẩm theo mã vạch cho POS |
| `POST/PUT/DELETE /api/products` | Admin, Warehouse | Thêm / sửa / xóa sản phẩm (trùng mã vạch trả `409`) |
| `POST /api/orders/checkout` | Admin, Cashier | Lập hóa đơn trong 1 transaction: kiểm tồn kho, trừ kho, cộng điểm (10.000đ = 1 điểm) |
| `GET /api/orders/quick-report?date=` | Admin | Số hóa đơn, doanh thu, mặt hàng bán chạy nhất trong ngày |
| `GET/POST /api/users`, `PUT /api/users/{id}/reset-password`, `PUT /api/users/{id}/toggle-lock` | Admin | Quản trị tài khoản |

### Tài khoản kiểm thử (mật khẩu `123456`)

| Tài khoản | Vai trò | Sidebar mong đợi |
|---|---|---|
| `admin01` | Admin | Đủ 6 nút chức năng |
| `cashier01` | Cashier | Chỉ **Bán hàng (POS)** và **Khách hàng** |
| `ware01` | Warehouse | Chỉ **Danh mục** và **Sản phẩm** |

Chạy file `SQL/Buoi4_SeedUsers.sql` trong SSMS để nạp đủ 15 tài khoản kiểm thử của bài giảng.
