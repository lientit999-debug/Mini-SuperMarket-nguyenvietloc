#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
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
            panelTop = new Panel();
            lblSearch = new Label();
            txtSearchBarcode = new TextBox();
            lblFilter = new Label();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            panelDetail = new Panel();
            lblId = new Label();
            txtId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnLoad = new Button();
            dgvProducts = new DataGridView();
            panelTop.SuspendLayout();
            panelDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // panelTop (thanh tìm kiếm / lọc)
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(lblSearch);
            panelTop.Controls.Add(txtSearchBarcode);
            panelTop.Controls.Add(lblFilter);
            panelTop.Controls.Add(cboFilterCategory);
            panelTop.Controls.Add(btnSearch);
            panelTop.Dock = DockStyle.Top;
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1050, 56);
            panelTop.TabIndex = 2;

            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(15, 19);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Mã vạch:";

            txtSearchBarcode.Location = new Point(80, 15);
            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.Size = new Size(200, 23);
            txtSearchBarcode.TabIndex = 0;
            txtSearchBarcode.KeyDown += txtSearchBarcode_KeyDown;

            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(300, 19);
            lblFilter.Name = "lblFilter";
            lblFilter.Text = "Nhóm hàng:";

            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Location = new Point(378, 15);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(220, 23);
            cboFilterCategory.TabIndex = 1;
            cboFilterCategory.SelectionChangeCommitted += cboFilterCategory_SelectionChangeCommitted;

            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(615, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 30);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "🔍 Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // panelDetail (khu vực chi tiết bên phải)
            panelDetail.BackColor = Color.White;
            panelDetail.Controls.Add(lblId);
            panelDetail.Controls.Add(txtId);
            panelDetail.Controls.Add(lblBarcode);
            panelDetail.Controls.Add(txtBarcode);
            panelDetail.Controls.Add(lblProductName);
            panelDetail.Controls.Add(txtProductName);
            panelDetail.Controls.Add(lblPrice);
            panelDetail.Controls.Add(nudPrice);
            panelDetail.Controls.Add(lblStock);
            panelDetail.Controls.Add(nudStock);
            panelDetail.Controls.Add(lblCategory);
            panelDetail.Controls.Add(cboCategory);
            panelDetail.Controls.Add(btnAdd);
            panelDetail.Controls.Add(btnUpdate);
            panelDetail.Controls.Add(btnDelete);
            panelDetail.Controls.Add(btnClear);
            panelDetail.Controls.Add(btnLoad);
            panelDetail.Dock = DockStyle.Right;
            panelDetail.Name = "panelDetail";
            panelDetail.Size = new Size(360, 604);
            panelDetail.TabIndex = 1;

            lblId.AutoSize = true;
            lblId.Location = new Point(15, 15);
            lblId.Name = "lblId";
            lblId.Text = "Mã SP:";

            txtId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtId.Location = new Point(15, 36);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(330, 23);
            txtId.TabStop = false;

            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(15, 72);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Text = "Mã vạch:";

            txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.Location = new Point(15, 93);
            txtBarcode.MaxLength = 50;
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(330, 23);
            txtBarcode.TabIndex = 3;

            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(15, 129);
            lblProductName.Name = "lblProductName";
            lblProductName.Text = "Tên sản phẩm:";

            txtProductName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtProductName.Location = new Point(15, 150);
            txtProductName.MaxLength = 150;
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(330, 23);
            txtProductName.TabIndex = 4;

            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(15, 186);
            lblPrice.Name = "lblPrice";
            lblPrice.Text = "Đơn giá (đ):";

            nudPrice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nudPrice.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudPrice.Location = new Point(15, 207);
            nudPrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(330, 23);
            nudPrice.TabIndex = 5;
            nudPrice.ThousandsSeparator = true;

            lblStock.AutoSize = true;
            lblStock.Location = new Point(15, 243);
            lblStock.Name = "lblStock";
            lblStock.Text = "Tồn kho:";

            nudStock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nudStock.Location = new Point(15, 264);
            nudStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(330, 23);
            nudStock.TabIndex = 6;
            nudStock.ThousandsSeparator = true;

            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(15, 300);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Nhóm hàng:";

            cboCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(15, 321);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(330, 23);
            cboCategory.TabIndex = 7;

            btnAdd.BackColor = Color.FromArgb(30, 130, 76);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(15, 365);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(160, 38);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "➕ Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.BackColor = Color.FromArgb(41, 100, 180);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(185, 365);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(160, 38);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "✏ Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(15, 413);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(160, 38);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "🗑 Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            btnClear.BackColor = Color.FromArgb(120, 130, 145);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(185, 413);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(160, 38);
            btnClear.TabIndex = 11;
            btnClear.Text = "Làm mới ô nhập";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;

            btnLoad.BackColor = Color.FromArgb(24, 30, 48);
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(15, 461);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(330, 38);
            btnLoad.TabIndex = 12;
            btnLoad.Text = "🔄 Tải lại danh sách";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;

            // dgvProducts (khu vực trung tâm)
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.DataBindingComplete += dgvProducts_DataBindingComplete;

            // FormProductManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 660);
            Controls.Add(dgvProducts);
            Controls.Add(panelDetail);
            Controls.Add(panelTop);
            Name = "FormProductManagement";
            Text = "FormProductManagement";
            Load += FormProductManagement_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelDetail.ResumeLayout(false);
            panelDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        private Panel panelTop;
        private Label lblSearch;
        private TextBox txtSearchBarcode;
        private Label lblFilter;
        private ComboBox cboFilterCategory;
        private Button btnSearch;
        private Panel panelDetail;
        private Label lblId;
        private TextBox txtId;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblStock;
        private NumericUpDown nudStock;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnLoad;
        private DataGridView dgvProducts;
    }
}
