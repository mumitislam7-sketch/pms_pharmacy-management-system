using System;
using System.Windows.Forms;

namespace PharmacyManagement.UI.Pharmacist.Pages
{
    public partial class StockPage : UserControl
    {
        public StockPage()
        {
            InitializeComponent();

            // Make the table columns
            stockGrid.Columns.Add("medicine", "Medicine");
            stockGrid.Columns.Add("stock", "Stock");
            stockGrid.Columns.Add("status", "Status");

            // Table look
            stockGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            stockGrid.AllowUserToAddRows = false;
            stockGrid.ReadOnly = true;
            stockGrid.ColumnHeadersHeight = 36;
            stockGrid.ThemeStyle.HeaderStyle.BackColor = Theme.PrimaryTint;
            stockGrid.ThemeStyle.HeaderStyle.ForeColor = Theme.Text;
            stockGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.PrimaryTint;
            stockGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Text;

            // Sample medicines. The backend will give real ones later.
            AddMedicine("Paracetamol 500 mg", 8);
            AddMedicine("Amoxicillin 250 mg", 40);
            AddMedicine("Cetirizine 10 mg", 65);

            restockButton.Click += restockButton_Click;
            addMedicineButton.Click += addMedicineButton_Click;
        }

        // Adds one row to the table
        void AddMedicine(string name, int quantity)
        {
            int index = stockGrid.Rows.Add(name, quantity, "");
            UpdateStatus(stockGrid.Rows[index]);
        }

        // Less than 10 in stock means "Low"
        void UpdateStatus(DataGridViewRow row)
        {
            int quantity = (int)row.Cells["stock"].Value;
            DataGridViewCell status = row.Cells["status"];

            if (quantity < 10)
            {
                status.Value = "Low";
                status.Style.BackColor = Theme.DangerTint;
                status.Style.ForeColor = Theme.DangerText;
            }
            else
            {
                status.Value = "OK";
                status.Style.BackColor = Theme.SuccessTint;
                status.Style.ForeColor = Theme.SuccessText;
            }

            // Keep the same colours when the row is selected
            status.Style.SelectionBackColor = status.Style.BackColor;
            status.Style.SelectionForeColor = status.Style.ForeColor;
        }

        // The designer needs this method
        void StockPage_Load(object sender, EventArgs e)
        {
        }

        void addMedicineButton_Click(object sender, EventArgs e)
        {
            Dialogs.MedicineForm popup = new Dialogs.MedicineForm();

            if (popup.ShowDialog() == DialogResult.OK)
            {
                AddMedicine(popup.MedicineName, popup.Quantity);
            }
        }
        void restockButton_Click(object sender, EventArgs e)
        {
            // The row the user clicked on
            DataGridViewRow row = stockGrid.CurrentRow;

            if (row == null)
            {
                MessageBox.Show("Choose a medicine first.");
                return;
            }

            Dialogs.RestockForm popup = new Dialogs.RestockForm();

            if (popup.ShowDialog() == DialogResult.OK)
            {
                row.Cells["stock"].Value = (int)row.Cells["stock"].Value + popup.Amount;
                UpdateStatus(row);
            }
        }

        // The designer needs this method, so keep it even though it is empty
        void stockGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}