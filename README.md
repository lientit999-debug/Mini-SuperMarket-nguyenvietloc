# Mini-SuperMarket-hotensinhvien

Bài thực hành Buổi 1 – Lập trình Ứng dụng .NET Core: **Hệ thống Quản lý Siêu thị Mini** (Backend Web API + WinForms Client).

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API (.NET 8, Controllers + Swagger), dữ liệu In-Memory |
| `MiniSupermarket.WinForms` | Windows Forms App (.NET 8) gọi API bằng `HttpClient` + `System.Net.Http.Json` |

## Chức năng

- **Nhóm hàng (Categories):** `GET /api/categories`, `GET /api/categories/{id}`, `GET /api/categories/search?keyword=`, `POST`, `PUT /{id}`, `DELETE /{id}`
- **Khách hàng (Customers – bài tập mở rộng):** tương tự, tìm kiếm theo **Tên hoặc Số điện thoại**; thêm trùng SĐT trả về `409 Conflict`
- WinForms: `FormMain` (menu), `FormCategoryManagement`, `FormCustomerManagement` – đầy đủ Thêm / Sửa / Xóa / Tìm kiếm / Tải lại

## Yêu cầu

- Visual Studio 2022 (workload *ASP.NET and web development* và *.NET desktop development*)
- .NET 8 SDK, hệ điều hành Windows (WinForms)

## Cách chạy

1. Mở file `Mini-SuperMarket-hotensinhvien.sln` bằng Visual Studio 2022.
2. Chuột phải Solution → **Configure Startup Projects…** → chọn **Multiple startup projects**, đặt `MiniSupermarket.API` (Start) và `MiniSupermarket.WinForms` (Start), API ở trên WinForms.
   - Hoặc chạy lần lượt: đặt `MiniSupermarket.API` làm Startup → **F5** (mở Swagger UI), sau đó chạy `MiniSupermarket.WinForms`.
3. Kiểm thử trên Swagger UI: `https://localhost:7123/swagger`.
4. API chạy ở `https://localhost:7123`. Nếu Visual Studio cấp port khác, sửa `BaseAddress` trong `FormCategoryManagement.cs` và `FormCustomerManagement.cs`.

## Upload lên GitHub

```bash
git init
git add .
git commit -m "Buoi 1: Mini SuperMarket API + WinForms"
git branch -M main
git remote add origin https://github.com/<tai-khoan>/Mini-SuperMarket-hotensinhvien.git
git push -u origin main
```
