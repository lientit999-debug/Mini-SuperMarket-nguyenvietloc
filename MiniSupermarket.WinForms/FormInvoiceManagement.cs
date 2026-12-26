using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Quản lý hóa đơn: tìm kiếm, xem chi tiết, hủy (Admin). Danh sách hóa đơn (trên) và chi tiết hóa đơn đang chọn (dưới)
    public class FormInvoiceManagement : Form
    {
        private readonly DataGridView _orders = UiHelper.Grid();
        private readonly DataGridView _details = UiHelper.Grid();
        private readonly TextBox _search = new() { Dock = DockStyle.Top, PlaceholderText = "Tìm theo mã hóa đơn, thu ngân hoặc khách hàng..." };
        private List<SaleDto> _all = new();

        public FormInvoiceManagement()
        {
            var reload = new Button { Text = "Tải lại danh sách hóa đơn", Dock = DockStyle.Top, Height = 40 };
            _details.Dock = DockStyle.Bottom;
            _details.Height = 220;
            var cancel = new Button
            {
                Text = "Hủy hóa đơn đang chọn (hoàn kho)", Dock = DockStyle.Bottom, Height = 40,
                Visible = SessionManager.CurrentRole == "Admin"
            };
            Controls.AddRange(new Control[] { _orders, _details, cancel, _search, reload });
            _search.TextChanged += (_, _) => Bind();
            cancel.Click += async (_, _) => await CancelAsync();
            reload.Click += async (_, _) => await LoadOrdersAsync();
            _orders.SelectionChanged += async (_, _) => await LoadDetailsAsync();
            Load += async (_, _) => await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                _all = await ApiClientService.Client.GetFromJsonAsync<List<SaleDto>>("sales") ?? new();
                Bind();
            }
            catch (Exception ex) { MessageBox.Show("Không tải được hóa đơn: " + ex.Message); }
        }

        private void Bind()
        {
            var key = _search.Text.Trim();
            bool Has(string text) => text.Contains(key, StringComparison.CurrentCultureIgnoreCase);
            _details.DataSource = null;
            _orders.DataSource = _all.Where(o => Has(o.OrderCode) || Has(o.CashierUsername) || Has(o.CustomerName)).ToList();
            UiHelper.Headers(_orders, ("OrderId", "ID"), ("OrderCode", "Mã hóa đơn"), ("CreatedDate", "Ngày lập"),
                ("CashierUsername", "Thu ngân"), ("CustomerName", "Khách hàng"), ("TotalItems", "Số lượng"), ("FinalAmount", "Tổng tiền"));
        }

        private async Task CancelAsync()
        {
            if (_orders.CurrentRow?.DataBoundItem is not SaleDto sale) return;
            if (MessageBox.Show($"Hủy hóa đơn {sale.OrderCode}?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                var res = await ApiClientService.Client.DeleteAsync($"checkout/cancel/{sale.OrderId}");
                MessageBox.Show(res.IsSuccessStatusCode ? "Đã hủy hóa đơn và hoàn kho."
                    : await ApiClientService.GetErrorMessageAsync(res, "Không hủy được hóa đơn!"));
                await LoadOrdersAsync();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message); }
        }

        private async Task LoadDetailsAsync()
        {
            if (_orders.CurrentRow?.DataBoundItem is not SaleDto sale) return;
            try
            {
                var lines = await ApiClientService.Client.GetFromJsonAsync<List<SaleLineDto>>($"sales/{sale.OrderId}");
                if ((_orders.CurrentRow?.DataBoundItem as SaleDto)?.OrderId != sale.OrderId) return;
                _details.DataSource = lines;
                UiHelper.Headers(_details, ("ProductId", "Mã SP"), ("ProductName", "Tên sản phẩm"), ("Quantity", "SL"),
                    ("UnitPrice", "Đơn giá"), ("LineTotal", "Thành tiền"));
            }
            catch (Exception ex) { MessageBox.Show("Không tải được chi tiết: " + ex.Message); }
        }
    }

    public class SaleDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = "";
        public DateTime CreatedDate { get; set; }
        public string CashierUsername { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
    }

    public class SaleLineDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
