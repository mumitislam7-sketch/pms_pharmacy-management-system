using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyApp.Core.Services;

namespace PharmacyManagement.UI.Pharmacist.Pages
{
    public partial class HistoryPage : UserControl
    {
        private readonly OrderService orders = new OrderService();
        private int requestVersion;

        public HistoryPage()
        {
            InitializeComponent();
            historyGrid.Columns.Add("date", "Date");
            historyGrid.Columns.Add("medicine", "Medicine");
            historyGrid.Columns.Add("channel", "Channel");
            historyGrid.Columns.Add("tracking", "Tracking number");
            historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            historyGrid.AllowUserToAddRows = false;
            historyGrid.ReadOnly = true;
            historyGrid.ColumnHeadersHeight = 36;
            historyGrid.ThemeStyle.HeaderStyle.BackColor = Theme.PrimaryTint;
            historyGrid.ThemeStyle.HeaderStyle.ForeColor = Theme.Text;
            periodBox.Items.AddRange(new object[] { "Today", "Last 7 days", "Last 30 days" });
            periodBox.SelectedIndex = 0;
            periodBox.SelectedIndexChanged += async (s, e) => await RefreshHistory();
            Load += async (s, e) => await RefreshHistory();
        }

        public async Task RefreshHistory()
        {
            int version = ++requestVersion;
            int days = periodBox.SelectedIndex == 1 ? 6 : periodBox.SelectedIndex == 2 ? 29 : 0;
            DateTime today = DateTime.Today;
            try
            {
                var sales = await Task.Run(() => orders.GetSalesHistory(today.AddDays(-days), today));
                if (IsDisposed || version != requestVersion) return;
                historyGrid.Rows.Clear();
                foreach (var sale in sales)
                {
                    string date = (sale.ProcessedAt ?? sale.CreatedAt).ToString("dd MMM yyyy");
                    string channel = sale.CustomerId.HasValue ? "Online" : "Counter";
                    foreach (var item in sale.Items)
                    {
                        int index = historyGrid.Rows.Add(date, item.MedicineName + " × " + item.Quantity,
                            channel, sale.TrackingNumber ?? "-");
                        historyGrid.Rows[index].Cells["channel"].Style.BackColor =
                            channel == "Online" ? Theme.InfoTint : Theme.SuccessTint;
                    }
                }
            }
            catch (Exception ex) { if (!IsDisposed && version == requestVersion) MessageBox.Show(this, ex.Message, "Sales history"); }
        }

        void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        void HistoryPage_Load(object sender, EventArgs e) { }
    }
}
