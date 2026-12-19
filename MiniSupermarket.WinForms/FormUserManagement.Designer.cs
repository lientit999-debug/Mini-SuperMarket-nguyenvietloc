#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvUsers = new DataGridView();
            panelRight = new Panel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            lblHint = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            panelRight.SuspendLayout();
            SuspendLayout();

            // dgvUsers
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.TabIndex = 0;
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;

            // panelRight
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(lblUsername);
            panelRight.Controls.Add(txtUsername);
            panelRight.Controls.Add(lblFullName);
            panelRight.Controls.Add(txtFullName);
            panelRight.Controls.Add(lblPassword);
            panelRight.Controls.Add(txtPassword);
            panelRight.Controls.Add(lblRole);
            panelRight.Controls.Add(cboRole);
            panelRight.Controls.Add(btnAddUser);
            panelRight.Controls.Add(btnResetPassword);
            panelRight.Controls.Add(btnToggleLock);
            panelRight.Controls.Add(lblHint);
            panelRight.Dock = DockStyle.Right;
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(340, 660);
            panelRight.TabIndex = 1;

            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(15, 15);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Tên đăng nhập:";

            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Location = new Point(15, 36);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(310, 23);
            txtUsername.TabIndex = 0;

            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(15, 72);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Họ và tên:";

            txtFullName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFullName.Location = new Point(15, 93);
            txtFullName.MaxLength = 100;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(310, 23);
            txtFullName.TabIndex = 1;

            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(15, 129);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Mật khẩu:";

            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(15, 150);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(310, 23);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;

            lblRole.AutoSize = true;
            lblRole.Location = new Point(15, 186);
            lblRole.Name = "lblRole";
            lblRole.Text = "Vai trò:";

            cboRole.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(15, 207);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(310, 23);
            cboRole.TabIndex = 3;

            btnAddUser.BackColor = Color.FromArgb(30, 130, 76);
            btnAddUser.Cursor = Cursors.Hand;
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(15, 250);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(310, 38);
            btnAddUser.TabIndex = 4;
            btnAddUser.Text = "➕ Tạo tài khoản mới";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;

            btnResetPassword.BackColor = Color.FromArgb(41, 100, 180);
            btnResetPassword.Cursor = Cursors.Hand;
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(15, 298);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(310, 38);
            btnResetPassword.TabIndex = 5;
            btnResetPassword.Text = "🔑 Đặt lại mật khẩu";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;

            btnToggleLock.BackColor = Color.FromArgb(192, 57, 43);
            btnToggleLock.Cursor = Cursors.Hand;
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.ForeColor = Color.White;
            btnToggleLock.Location = new Point(15, 346);
            btnToggleLock.Name = "btnToggleLock";
            btnToggleLock.Size = new Size(310, 38);
            btnToggleLock.TabIndex = 6;
            btnToggleLock.Text = "🔒 Khóa tài khoản";
            btnToggleLock.UseVisualStyleBackColor = false;
            btnToggleLock.Click += btnToggleLock_Click;

            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHint.ForeColor = Color.Gray;
            lblHint.Location = new Point(15, 400);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(310, 60);
            lblHint.Text = "Chọn một dòng trong bảng rồi bấm Đặt lại mật khẩu / Khóa. Để trống ô Mật khẩu khi đặt lại sẽ dùng mật khẩu mặc định 123456.";

            // FormUserManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 660);
            Controls.Add(dgvUsers);
            Controls.Add(panelRight);
            Name = "FormUserManagement";
            Text = "FormUserManagement";
            Load += FormUserManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        private DataGridView dgvUsers;
        private Panel panelRight;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cboRole;
        private Button btnAddUser;
        private Button btnResetPassword;
        private Button btnToggleLock;
        private Label lblHint;
    }
}
