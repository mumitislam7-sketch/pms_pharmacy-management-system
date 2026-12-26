using System;
using System.Windows.Forms;

namespace PharmacyManagement.UI.Pharmacist.Pages
{
    public partial class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            InitializeComponent();
            pendingGrid.Columns.Add("customer", "Customer");
            pendingGrid.Columns.Add("medicine", "Medicine");
            pendingGrid.Columns.Add("status", "Status");
            pendingGrid.Rows.Add("Sample Customer A", "Paracetamol 500 mg", "Pending");
            pendingGrid.Rows.Add("Sample Customer B", "Amoxicillin 250 mg", "Pending");
            pendingGrid.Rows.Add("Sample Customer C", "Cetirizine 10 mg", "Pending");
            pendingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            pendingGrid.ThemeStyle.HeaderStyle.BackColor = Theme.PrimaryTint;
            pendingGrid.ThemeStyle.HeaderStyle.ForeColor = Theme.Text;
            pendingGrid.ColumnHeadersHeight = 36;
            pendingGrid.ReadOnly = true;
            pendingGrid.AllowUserToAddRows = false;
            pendingGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.PrimaryTint;
            pendingGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Text;
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e) { }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e) { }
    }
}