namespace MiniSupermarket.WinForms
{
    // Khung điều khiển trung tâm (Single-Form Shell): Sidebar bên trái + Header trên + vùng nhúng Form con
    public partial class FormMainShell : Form
    {
        // Biến lưu trữ Form con đang được kích hoạt hiển thị
        private Form? _activeForm = null;
        private Button _btnInvoice = null!, _btnProductList = null!;

        public FormMainShell()
        {
            InitializeComponent();
            lblTitle.UseMnemonic = false; // hiển thị đúng dấu & trên tiêu đề
            _btnInvoice = AddMenuButton("🧾 Quản lý Hóa đơn", "QUẢN LÝ HÓA ĐƠN", () => new FormInvoiceManagement());
            _btnProductList = AddMenuButton("🏷 Danh sách Sản phẩm", "DANH SÁCH SẢN PHẨM", () => new FormProductList());
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            // 1. Hiển thị thông tin phiên người dùng đăng nhập
            lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";

            // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access)
            ApplyRolePermissions(SessionManager.CurrentRole);
            _btnInvoice.Visible = _btnProductList.Visible = SessionManager.CurrentRole is "Admin" or "Cashier";

            // 3. Mở màn hình mặc định tương ứng với vai trò
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        // Thêm nút vào cuối Sidebar cho 2 chức năng bán hàng (Admin & Cashier)
        private Button AddMenuButton(string text, string title, Func<Form> create)
        {
            var btn = new Button
            {
                Text = text, Dock = DockStyle.Top, Height = 45, FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
                Font = btnPOS.Font, Padding = btnPOS.Padding, TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (_, _) => { if (HasAnyRole("Admin", "Cashier")) OpenChildForm(create(), title, btn); };
            panelSidebar.Controls.Add(btn);
            panelSidebar.Controls.SetChildIndex(btn, 0);
            return btn;
        }

        /// <summary>
        /// Hàm nhúng động một Form con vào vùng panelMainContent
        /// </summary>
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            // Đóng form con cũ nếu đang mở để giải phóng bộ nhớ
            if (_activeForm != null)
            {
                _activeForm.Close();
            }

            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;                      // Bỏ thuộc tính cửa sổ độc lập cấp cao nhất
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền và thanh điều khiển Windows
            childForm.Dock = DockStyle.Fill;                 // Tràn toàn bộ vùng panelMainContent
            panelMainContent.Controls.Clear();               // Dọn dẹp màn hình cũ
            panelMainContent.Controls.Add(childForm);        // Thêm form mới vào vùng chứa
            panelMainContent.Tag = childForm;
            lblTitle.Text = screenTitle;                     // Đồng bộ tên màn hình trên Header
            UiHelper.Beautify(childForm);
            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Làm nổi bật nút menu bên Sidebar đang được chọn
        /// </summary>
        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                {
                    btn.BackColor = Color.FromArgb(24, 30, 48); // Màu gốc
                }
            }
            activeButton.BackColor = Color.FromArgb(41, 100, 180); // Màu xanh active
        }

        /// <summary>
        /// Phân định quyền truy cập hiển thị theo vai trò người dùng
        /// </summary>
        private void ApplyRolePermissions(string role)
        {
            switch (role.ToUpper())
            {
                case "ADMIN":
                    // Quản trị viên: Có toàn quyền sử dụng tất cả các nút
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;

                case "CASHIER":
                    // Thu ngân: Chỉ truy cập màn hình Bán hàng (POS) và Khách hàng
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                case "WAREHOUSE":
                    // Thủ kho: Chỉ quản lý Danh mục nhóm hàng và Sản phẩm tồn kho
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    // Vai trò không xác định: Khóa toàn bộ
                    MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                    break;
            }
        }

        /// <summary>
        /// Điều hướng ngay vào màn hình đúng chuyên môn của từng vai trò
        /// </summary>
        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpper())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        /// <summary>
        /// Lớp bảo vệ thứ 2 (cấp Action): chặn ngay trong sự kiện bấm nút, kể cả khi nút bị hiện nhầm
        /// </summary>
        private bool HasAnyRole(params string[] allowedRoles)
        {
            if (allowedRoles.Contains(SessionManager.CurrentRole, StringComparer.OrdinalIgnoreCase))
            {
                return true;
            }
            MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
        }

        // ===== Điều hướng các nút trên Sidebar =====

        // 1. Quản lý Danh mục (Admin & Warehouse)
        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin", "Warehouse", "Cashier")) return;
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        // 2. Bán hàng POS (Admin & Cashier)
        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin", "Cashier")) return;
            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        // 3. Quản lý Sản phẩm (Admin & Warehouse)
        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin", "Warehouse")) return;
            OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        // 4. Quản lý Khách hàng (Admin & Cashier)
        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin", "Cashier")) return;
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        // 5. Báo cáo Doanh thu (Chỉ Admin) - bảo vệ hai lớp cấp Action
        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", btnReports);
        }

        // 6. Quản trị Tài khoản Người dùng (Chỉ Admin)
        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin")) return;
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        // Sự kiện Đăng xuất phiên làm việc
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                // Đóng Form con đang mở và xóa sạch phiên đăng nhập (Token, Username, Role)
                _activeForm?.Close();
                SessionManager.Clear();

                // Trả kết quả Retry về FormLogin: FormLogin sẽ hiện lại với ô nhập trống
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }
    }
}
