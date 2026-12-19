#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            tblRoot = new TableLayoutPanel();
            panelLeft = new Panel();
            dgvCart = new DataGridView();
            panelScan = new Panel();
            txtBarcode = new TextBox();
            lblBarcode = new Label();
            panelRight = new Panel();
            tblPayment = new TableLayoutPanel();
            lblPhoneCaption = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerName = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblCashCaption = new Label();
            txtCashReceived = new TextBox();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();
            tblRoot.SuspendLayout();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelScan.SuspendLayout();
            panelRight.SuspendLayout();
            tblPayment.SuspendLayout();
            SuspendLayout();

            // tblRoot: chia 65% (giỏ hàng) / 35% (thanh toán)
            tblRoot.ColumnCount = 2;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tblRoot.Controls.Add(panelLeft, 0, 0);
            tblRoot.Controls.Add(panelRight, 1, 0);
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Name = "tblRoot";
            tblRoot.RowCount = 1;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.TabIndex = 0;

            // panelLeft
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelScan);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(10);
            panelLeft.TabIndex = 0;

            // panelScan
            panelScan.BackColor = Color.White;
            panelScan.Controls.Add(txtBarcode);
            panelScan.Controls.Add(lblBarcode);
            panelScan.Dock = DockStyle.Top;
            panelScan.Name = "panelScan";
            panelScan.Size = new Size(600, 60);
            panelScan.TabIndex = 1;

            // lblBarcode
            lblBarcode.AutoSize = true;
            lblBarcode.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBarcode.Location = new Point(12, 19);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Text = "Quét mã vạch:";

            // txtBarcode
            txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.Font = new Font("Segoe UI", 13F);
            txtBarcode.Location = new Point(145, 13);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(440, 32);
            txtBarcode.TabIndex = 0;
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            // dgvCart
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Font = new Font("Segoe UI", 10.5F);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowTemplate.Height = 32;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.TabIndex = 0;
            dgvCart.KeyDown += dgvCart_KeyDown;

            // panelRight
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(tblPayment);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(15);
            panelRight.TabIndex = 1;

            // tblPayment: mỗi dòng 1 điều khiển, chiều cao cố định
            tblPayment.ColumnCount = 1;
            tblPayment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPayment.Controls.Add(lblPhoneCaption, 0, 0);
            tblPayment.Controls.Add(txtCustomerPhone, 0, 1);
            tblPayment.Controls.Add(lblCustomerName, 0, 2);
            tblPayment.Controls.Add(lblTotalCaption, 0, 3);
            tblPayment.Controls.Add(lblTotalAmount, 0, 4);
            tblPayment.Controls.Add(lblCashCaption, 0, 5);
            tblPayment.Controls.Add(txtCashReceived, 0, 6);
            tblPayment.Controls.Add(lblChangeCaption, 0, 7);
            tblPayment.Controls.Add(lblChange, 0, 8);
            tblPayment.Controls.Add(btnCheckout, 0, 9);
            tblPayment.Controls.Add(btnClearCart, 0, 10);
            tblPayment.Dock = DockStyle.Fill;
            tblPayment.Name = "tblPayment";
            tblPayment.RowCount = 12;
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tblPayment.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPayment.TabIndex = 0;

            // lblPhoneCaption
            lblPhoneCaption.Dock = DockStyle.Fill;
            lblPhoneCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhoneCaption.Name = "lblPhoneCaption";
            lblPhoneCaption.Text = "SĐT khách hàng thân thiết (Enter để tra cứu):";
            lblPhoneCaption.TextAlign = ContentAlignment.BottomLeft;

            // txtCustomerPhone
            txtCustomerPhone.Dock = DockStyle.Fill;
            txtCustomerPhone.Font = new Font("Segoe UI", 12F);
            txtCustomerPhone.MaxLength = 15;
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.TabIndex = 1;
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            txtCustomerPhone.Leave += txtCustomerPhone_Leave;

            // lblCustomerName
            lblCustomerName.Dock = DockStyle.Fill;
            lblCustomerName.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.TextAlign = ContentAlignment.MiddleLeft;

            // lblTotalCaption
            lblTotalCaption.Dock = DockStyle.Fill;
            lblTotalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";
            lblTotalCaption.TextAlign = ContentAlignment.BottomLeft;

            // lblTotalAmount
            lblTotalAmount.Dock = DockStyle.Fill;
            lblTotalAmount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(192, 57, 43);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;

            // lblCashCaption
            lblCashCaption.Dock = DockStyle.Fill;
            lblCashCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCashCaption.Name = "lblCashCaption";
            lblCashCaption.Text = "Tiền khách đưa:";
            lblCashCaption.TextAlign = ContentAlignment.BottomLeft;

            // txtCashReceived
            txtCashReceived.Dock = DockStyle.Fill;
            txtCashReceived.Font = new Font("Segoe UI", 12F);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.TabIndex = 2;
            txtCashReceived.TextAlign = HorizontalAlignment.Right;
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            // lblChangeCaption
            lblChangeCaption.Dock = DockStyle.Fill;
            lblChangeCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeCaption.Name = "lblChangeCaption";
            lblChangeCaption.Text = "Tiền thừa trả lại khách:";
            lblChangeCaption.TextAlign = ContentAlignment.BottomLeft;

            // lblChange
            lblChange.Dock = DockStyle.Fill;
            lblChange.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblChange.Name = "lblChange";
            lblChange.Text = "0 đ";
            lblChange.TextAlign = ContentAlignment.MiddleRight;

            // btnCheckout
            btnCheckout.BackColor = Color.FromArgb(30, 130, 76);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Dock = DockStyle.Fill;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Margin = new Padding(3, 8, 3, 3);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.TabIndex = 3;
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            // btnClearCart
            btnClearCart.BackColor = Color.FromArgb(192, 57, 43);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.Dock = DockStyle.Fill;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Margin = new Padding(3, 8, 3, 3);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.TabIndex = 4;
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;

            // FormPOS
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 660);
            Controls.Add(tblRoot);
            Name = "FormPOS";
            Text = "FormPOS";
            Load += FormPOS_Load;
            KeyDown += FormPOS_KeyDown;
            tblRoot.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelScan.ResumeLayout(false);
            panelScan.PerformLayout();
            panelRight.ResumeLayout(false);
            tblPayment.ResumeLayout(false);
            tblPayment.PerformLayout();
            ResumeLayout(false);
        }

        private TableLayoutPanel tblRoot;
        private Panel panelLeft;
        private DataGridView dgvCart;
        private Panel panelScan;
        private TextBox txtBarcode;
        private Label lblBarcode;
        private Panel panelRight;
        private TableLayoutPanel tblPayment;
        private Label lblPhoneCaption;
        private TextBox txtCustomerPhone;
        private Label lblCustomerName;
        private Label lblTotalCaption;
        private Label lblTotalAmount;
        private Label lblCashCaption;
        private TextBox txtCashReceived;
        private Label lblChangeCaption;
        private Label lblChange;
        private Button btnCheckout;
        private Button btnClearCart;
    }
}
