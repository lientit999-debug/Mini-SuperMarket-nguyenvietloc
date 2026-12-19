using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Báo cáo doanh thu nhanh (Chỉ Admin) - bài tập mở rộng: phân quyền hai lớp
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            // Lớp bảo vệ thứ 2 ngay trong Form: chặn nếu không phải Admin
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            dtpReportDate.Value = DateTime.Today;
            await RunReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            await RunReportAsync();
        }

        private async Task RunReportAsync()
        {
            try
            {
                btnRunReport.Enabled = false;
                string date = dtpReportDate.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                var response = await ApiClientService.Client.GetAsync($"orders/quick-report?date={date}");

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.GetErrorMessageAsync(response, "Không lấy được báo cáo!"), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var report = await response.Content.ReadFromJsonAsync<QuickReportDto>();
                if (report == null) return;

                lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                lblBestSeller.Text = report.TotalOrders == 0
                    ? "Chưa có dữ liệu"
                    : $"{report.BestSellerName} (x{report.BestSellerQuantity})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }
    }
}
