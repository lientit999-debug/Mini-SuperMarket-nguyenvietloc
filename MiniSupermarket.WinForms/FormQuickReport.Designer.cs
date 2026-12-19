#nullable disable
namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            panelFilter = new Panel();
            lblDate = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            tblKpi = new TableLayoutPanel();
            panelOrders = new Panel();
            lblTotalOrders = new Label();
            lblOrdersCaption = new Label();
            panelRevenue = new Panel();
            lblTotalRevenue = new Label();
            lblRevenueCaption = new Label();
            panelBest = new Panel();
            lblBestSeller = new Label();
            lblBestCaption = new Label();
            panelFilter.SuspendLayout();
            tblKpi.SuspendLayout();
            panelOrders.SuspendLayout();
            panelRevenue.SuspendLayout();
            panelBest.SuspendLayout();
            SuspendLayout();

            // panelFilter (chọn ngày + nút Xem báo cáo)
            panelFilter.BackColor = Color.White;
            panelFilter.Controls.Add(lblDate);
            panelFilter.Controls.Add(dtpReportDate);
            panelFilter.Controls.Add(btnRunReport);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Name = "panelFilter";
            panelFilter.Size = new Size(1050, 60);
            panelFilter.TabIndex = 1;

            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDate.Location = new Point(15, 21);
            lblDate.Name = "lblDate";
            lblDate.Text = "Ngày báo cáo:";

            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Font = new Font("Segoe UI", 10F);
            dtpReportDate.Location = new Point(125, 17);
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(150, 25);
            dtpReportDate.TabIndex = 0;

            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(295, 14);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(140, 32);
            btnRunReport.TabIndex = 1;
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;

            // tblKpi: 3 thẻ KPI chia đều chiều ngang
            tblKpi.ColumnCount = 3;
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tblKpi.Controls.Add(panelOrders, 0, 0);
            tblKpi.Controls.Add(panelRevenue, 1, 0);
            tblKpi.Controls.Add(panelBest, 2, 0);
            tblKpi.Dock = DockStyle.Top;
            tblKpi.Name = "tblKpi";
            tblKpi.Padding = new Padding(10);
            tblKpi.RowCount = 1;
            tblKpi.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tblKpi.Size = new Size(1050, 190);
            tblKpi.TabIndex = 0;

            // Thẻ 1: Tổng số hóa đơn
            panelOrders.BackColor = Color.FromArgb(41, 100, 180);
            panelOrders.Controls.Add(lblTotalOrders);
            panelOrders.Controls.Add(lblOrdersCaption);
            panelOrders.Dock = DockStyle.Fill;
            panelOrders.Name = "panelOrders";
            panelOrders.TabIndex = 0;

            lblTotalOrders.Dock = DockStyle.Fill;
            lblTotalOrders.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Text = "0";
            lblTotalOrders.TextAlign = ContentAlignment.MiddleCenter;

            lblOrdersCaption.Dock = DockStyle.Top;
            lblOrdersCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOrdersCaption.ForeColor = Color.White;
            lblOrdersCaption.Name = "lblOrdersCaption";
            lblOrdersCaption.Size = new Size(300, 40);
            lblOrdersCaption.Text = "TỔNG SỐ HÓA ĐƠN";
            lblOrdersCaption.TextAlign = ContentAlignment.MiddleCenter;

            // Thẻ 2: Tổng doanh thu
            panelRevenue.BackColor = Color.FromArgb(30, 130, 76);
            panelRevenue.Controls.Add(lblTotalRevenue);
            panelRevenue.Controls.Add(lblRevenueCaption);
            panelRevenue.Dock = DockStyle.Fill;
            panelRevenue.Name = "panelRevenue";
            panelRevenue.TabIndex = 1;

            lblTotalRevenue.Dock = DockStyle.Fill;
            lblTotalRevenue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Text = "0 đ";
            lblTotalRevenue.TextAlign = ContentAlignment.MiddleCenter;

            lblRevenueCaption.Dock = DockStyle.Top;
            lblRevenueCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRevenueCaption.ForeColor = Color.White;
            lblRevenueCaption.Name = "lblRevenueCaption";
            lblRevenueCaption.Size = new Size(300, 40);
            lblRevenueCaption.Text = "TỔNG DOANH THU";
            lblRevenueCaption.TextAlign = ContentAlignment.MiddleCenter;

            // Thẻ 3: Mặt hàng bán chạy nhất
            panelBest.BackColor = Color.FromArgb(214, 116, 20);
            panelBest.Controls.Add(lblBestSeller);
            panelBest.Controls.Add(lblBestCaption);
            panelBest.Dock = DockStyle.Fill;
            panelBest.Name = "panelBest";
            panelBest.TabIndex = 2;

            lblBestSeller.Dock = DockStyle.Fill;
            lblBestSeller.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Padding = new Padding(10, 0, 10, 0);
            lblBestSeller.Text = "Chưa có dữ liệu";
            lblBestSeller.TextAlign = ContentAlignment.MiddleCenter;

            lblBestCaption.Dock = DockStyle.Top;
            lblBestCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBestCaption.ForeColor = Color.White;
            lblBestCaption.Name = "lblBestCaption";
            lblBestCaption.Size = new Size(300, 40);
            lblBestCaption.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
            lblBestCaption.TextAlign = ContentAlignment.MiddleCenter;

            // FormQuickReport
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 660);
            Controls.Add(tblKpi);
            Controls.Add(panelFilter);
            Name = "FormQuickReport";
            Text = "FormQuickReport";
            Load += FormQuickReport_Load;
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            tblKpi.ResumeLayout(false);
            panelOrders.ResumeLayout(false);
            panelRevenue.ResumeLayout(false);
            panelBest.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel panelFilter;
        private Label lblDate;
        private DateTimePicker dtpReportDate;
        private Button btnRunReport;
        private TableLayoutPanel tblKpi;
        private Panel panelOrders;
        private Label lblTotalOrders;
        private Label lblOrdersCaption;
        private Panel panelRevenue;
        private Label lblTotalRevenue;
        private Label lblRevenueCaption;
        private Panel panelBest;
        private Label lblBestSeller;
        private Label lblBestCaption;
    }
}
