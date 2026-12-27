using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyApp.Core.Services;

namespace PharmacyManagement.UI.Pharmacist.Pages
{
    public partial class DashboardPage : UserControl
    {
        private readonly InventoryService inventory = new InventoryService();
        private readonly OrderService orders = new OrderService();

        public DashboardPage()
        {
            InitializeComponent();
            pendingGrid.Columns.Add("customer", "Customer");
            pendingGrid.Columns.Add("medicine", "Medicine");
            pendingGrid.Columns.Add("status", "Status");
            pendingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            pendingGrid.ReadOnly = true;
            pendingGrid.AllowUserToAddRows = false;
            pendingGrid.ThemeStyle.HeaderStyle.BackColor = Theme.PrimaryTint;
            pendingGrid.ThemeStyle.HeaderStyle.ForeColor = Theme.Text;
            Load += async (s, e) => await RefreshDashboard();
        }

        public async Task RefreshDashboard()
        {
            try
            {
                var medicines = await Task.Run(() => inventory.GetAll());
                var pending = await Task.Run(() => orders.GetPendingRequests());
                var sales = await Task.Run(() => orders.GetSalesHistory(DateTime.Today, DateTime.Today));
                if (IsDisposed) return;
                var low = medicines.Where(m => m.IsLowStock || !m.IsInStock).ToList();
                var expiring = medicines.Where(m => !m.IsExpired && m.ExpiryDate.Date <= DateTime.Today.AddDays(30)).ToList();
                pendingValueLabel.Text = pending.Count.ToString();
                lowStockValueLabel.Text = low.Count.ToString();
                guna2HtmlLabel2.Text = expiring.Count.ToString();
                salesValueLabel.Text = sales.Count.ToString();
                guna2HtmlLabel1.Text = low.Count == 0 ? "No low-stock medicines" : "Low stock: " + low[0].Name;
                guna2HtmlLabel4.Text = expiring.Count == 0 ? "No medicines expiring in 30 days" : "Expiring soon: " + expiring[0].Name;
                pendingGrid.Rows.Clear();
                foreach (var order in pending)
                    pendingGrid.Rows.Add(order.CustomerName, string.Join(", ", order.Items.Select(i => i.MedicineName)), "Pending");
            }
            catch (Exception ex) { if (!IsDisposed) MessageBox.Show(this, ex.Message, "Dashboard"); }
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e) { }
        private void guna2HtmlLabel3_Click(object sender, EventArgs e) { }
    }
}
