namespace MiniSupermarket.WinForms
{
    internal static class UiHelper
    {
        public static DataGridView Grid() => Style(new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White
        });

        public static DataGridView Style(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(230, 232, 236);
            g.RowHeadersVisible = false;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 48);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(24, 30, 48);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            g.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 230, 250);
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 251);
            g.RowTemplate.Height = 32;
            return g;
        }

        // Áp dụng cùng một kiểu cho mọi bảng và ô nhập trên Form
        public static void Beautify(Control root)
        {
            foreach (Control c in root.Controls)
            {
                if (c is DataGridView grid) Style(grid);
                else if (c is TextBox box) box.BorderStyle = BorderStyle.FixedSingle;
                else Beautify(c);
            }
        }

        public static void Headers(DataGridView grid, params (string Name, string Text)[] columns)
        {
            foreach (var (name, text) in columns)
                if (grid.Columns[name] is { } col)
                {
                    col.HeaderText = text;
                    if (name is "Price" or "UnitPrice" or "LineTotal" or "FinalAmount") col.DefaultCellStyle.Format = "N0";
                }
        }
    }
}
