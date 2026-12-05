namespace MiniSupermarket.WinForms
{
    // Form menu chính: mở 2 phân hệ Nhóm hàng và Khách hàng
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.Text = $"Mini SuperMarket - Quyền hiện tại: {SessionManager.CurrentRole}";
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            new FormCategoryManagement().Show();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new FormCustomerManagement().Show();
        }
    }
}
