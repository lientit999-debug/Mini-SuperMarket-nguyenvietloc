using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Danh sách sản phẩm chỉ xem (thu ngân tra giá, tồn kho)
    public class FormProductList : Form
    {
        private readonly DataGridView _grid = UiHelper.Grid();
        private readonly TextBox _search = new() { Dock = DockStyle.Top, PlaceholderText = "Tìm theo tên hoặc mã vạch..." };
        private List<ProductDto> _all = new();

        public FormProductList()
        {
            Controls.Add(_grid);
            Controls.Add(_search);
            _search.TextChanged += (_, _) => Bind();
            Load += async (_, _) =>
            {
                try
                {
                    _all = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products") ?? new();
                    Bind();
                }
                catch (Exception ex) { MessageBox.Show("Không tải được sản phẩm: " + ex.Message); }
            };
        }

        private void Bind()
        {
            var key = _search.Text.Trim();
            _grid.DataSource = _all.Where(p => p.ProductName.Contains(key, StringComparison.CurrentCultureIgnoreCase)
                || p.Barcode.Contains(key)).ToList();
            UiHelper.Headers(_grid, ("ProductId", "Mã SP"), ("Barcode", "Mã vạch"), ("ProductName", "Tên sản phẩm"),
                ("Price", "Giá bán"), ("StockQuantity", "Tồn kho"), ("CategoryName", "Danh mục"));
            if (_grid.Columns["CategoryId"] is { } c) c.Visible = false;
        }
    }
}
