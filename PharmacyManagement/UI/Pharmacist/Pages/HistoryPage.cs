using System;
using System.Windows.Forms;

namespace PharmacyManagement.UI.Pharmacist.Pages
{
    public partial class HistoryPage : UserControl
    {
        public HistoryPage()
        {
            InitializeComponent();

            // Table columns
            historyGrid.Columns.Add("date", "Date");
            historyGrid.Columns.Add("medicine", "Medicine");
            historyGrid.Columns.Add("channel", "Channel");
            historyGrid.Columns.Add("tracking", "Tracking number");

            // Table look
            historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            historyGrid.AllowUserToAddRows = false;
            historyGrid.ReadOnly = true;
            historyGrid.ColumnHeadersHeight = 36;
            historyGrid.ThemeStyle.HeaderStyle.BackColor = Theme.PrimaryTint;
            historyGrid.ThemeStyle.HeaderStyle.ForeColor = Theme.Text;
            historyGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.PrimaryTint;
            historyGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Text;

            // Drop-down choices
            periodBox.Items.Add("Today");
            periodBox.Items.Add("Last 7 days");
            periodBox.Items.Add("Last 30 days");
            periodBox.SelectedIndexChanged += periodBox_SelectedIndexChanged;
            periodBox.SelectedIndex = 0;

            ShowSales();
        }

        void periodBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSales();
        }

        void ShowSales()
        {
            historyGrid.Rows.Clear();

            // How many days back to show
            int days = 0;
            if (periodBox.SelectedIndex == 1) days = 7;
            if (periodBox.SelectedIndex == 2) days = 30;

            // Sample sales: how many days ago, medicine, channel, tracking number
            AddSale(days, 0, "Paracetamol 500 mg", "Counter", "-");
            AddSale(days, 0, "Amoxicillin 250 mg", "Online", "RX-1001");
            AddSale(days, 3, "Cetirizine 10 mg", "Counter", "-");
            AddSale(days, 20, "Amoxicillin 250 mg", "Counter", "RX-1002");
        }

        // Adds the sale only if it is inside the chosen period
        void AddSale(int days, int daysAgo, string medicine, string channel, string tracking)
        {
            if (daysAgo > days)
            {
                return;
            }

            string date = DateTime.Today.AddDays(-daysAgo).ToString("dd MMM yyyy");
            int index = historyGrid.Rows.Add(date, medicine, channel, tracking);

            // Online and Counter get different colours
            DataGridViewCell cell = historyGrid.Rows[index].Cells["channel"];
            if (channel == "Online")
                cell.Style.BackColor = Theme.InfoTint;
            else
                cell.Style.BackColor = Theme.SuccessTint;
        }

        void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        // The designer may need this method
        void HistoryPage_Load(object sender, EventArgs e)
        {
        }
    }
}