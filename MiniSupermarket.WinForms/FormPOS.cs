using System.Net;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Màn hình bán hàng quầy POS (Dành cho: Cashier, Admin)
    public partial class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private string _lastLookedUpPhone = string.Empty;

        public FormPOS()
        {
            InitializeComponent();
            SetupCartGrid();
            this.KeyPreview = true; // để bắt phím tắt F9 ở mức Form
        }

        private void FormPOS_Load(object? sender, EventArgs e)
        {
            lblCustomerName.Text = "Khách vãng lai";
            UpdateCartDisplay();
            txtBarcode.Focus();
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductId", DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "UnitPrice", DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", DataPropertyName = "Quantity", HeaderText = "SL", Width = 70, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "TotalPrice", DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
        }

        // ===== Quét mã vạch (nhấn Enter) =====
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true; // tránh tiếng "bíp" của Windows
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
                txtBarcode.Focus();
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                // Gọi API tra cứu sản phẩm theo Barcode
                var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.GetErrorMessageAsync(response, "Không tra cứu được sản phẩm."), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null) return;

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                int newQty = (existingItem?.Quantity ?? 0) + 1;

                // Không cho bán vượt quá tồn kho
                if (newQty > product.StockQuantity)
                {
                    MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!", "Hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }
                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart;
            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        // ===== Khách hàng thân thiết (tra cứu theo SĐT) =====
        private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LookupCustomerAsync();
            }
        }

        private async void txtCustomerPhone_Leave(object? sender, EventArgs e)
        {
            await LookupCustomerAsync();
        }

        private async Task LookupCustomerAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();

            if (phone == _lastLookedUpPhone) return;
            _lastLookedUpPhone = phone;

            if (string.IsNullOrEmpty(phone))
            {
                lblCustomerName.Text = "Khách vãng lai";
                lblCustomerName.ForeColor = Color.Black;
                return;
            }

            try
            {
                var list = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(phone)}");
                var customer = list?.FirstOrDefault(c => c.PhoneNumber == phone);

                if (customer == null)
                {
                    lblCustomerName.Text = "Không tìm thấy khách hàng";
                    lblCustomerName.ForeColor = Color.Red;
                }
                else
                {
                    lblCustomerName.Text = $"{customer.CustomerName} - Hạng {customer.MembershipRank} ({customer.RewardPoints} điểm)";
                    lblCustomerName.ForeColor = Color.FromArgb(30, 130, 76);
                }
            }
            catch (Exception ex)
            {
                lblCustomerName.Text = "Lỗi tra cứu khách hàng";
                lblCustomerName.ForeColor = Color.Red;
                MessageBox.Show("Không tra cứu được khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== Tiền khách đưa / tiền thừa =====
        private void txtCashReceived_TextChanged(object? sender, EventArgs e)
        {
            CalculateChange();
        }

        private bool TryGetCashReceived(out decimal cash)
        {
            // Cho phép gõ 500000, 500.000 hoặc 500,000
            string raw = txtCashReceived.Text.Replace(".", "").Replace(",", "").Trim();
            return decimal.TryParse(raw, out cash);
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (TryGetCashReceived(out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        // ===== Thanh toán =====
        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu đã nhập tiền khách đưa thì phải đủ tiền
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (TryGetCashReceived(out decimal cash) && cash < total)
            {
                MessageBox.Show("Tiền khách đưa chưa đủ để thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            var orderRequest = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            btnCheckout.Enabled = false;
            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<CheckoutResultDto>();
                    string msg = "Thanh toán thành công và đã in hóa đơn!";
                    if (result != null)
                    {
                        msg += $"\nMã hóa đơn: {result.OrderCode}\nTổng tiền: {result.FinalAmount:N0} đ";
                        if (result.RewardPoints > 0) msg += $"\nĐiểm tích lũy: +{result.RewardPoints}";
                    }
                    MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetOrder();
                }
                else
                {
                    string error = await ApiClientService.GetErrorMessageAsync(response, "Thanh toán thất bại từ máy chủ!");
                    MessageBox.Show(error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
            }
        }

        private void ResetOrder()
        {
            _cart.Clear();
            UpdateCartDisplay();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            _lastLookedUpPhone = string.Empty;
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.ForeColor = Color.Black;
            txtBarcode.Focus();
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cart.Count > 0)
            {
                var confirm = MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;
            }
            ResetOrder();
        }

        // Phím Delete: xóa dòng hàng đang chọn khỏi giỏ
        private void dgvCart_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvCart.CurrentRow != null && dgvCart.CurrentRow.Index < _cart.Count)
            {
                _cart.RemoveAt(dgvCart.CurrentRow.Index);
                UpdateCartDisplay();
                e.Handled = true;
            }
        }

        // Phím tắt F9 = Thanh toán
        private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                btnCheckout.PerformClick();
                e.Handled = true;
            }
        }
    }
}
