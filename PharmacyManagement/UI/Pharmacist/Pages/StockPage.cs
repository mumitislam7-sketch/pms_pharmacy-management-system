using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;

namespace PharmacyManagement.UI.Pharmacist.Pages
{
    public partial class StockPage : UserControl
    {
        private readonly InventoryService inventory = new InventoryService();
        private bool busy;

        public StockPage()
        {
            InitializeComponent();
            stockGrid.Columns.Add("medicine", "Medicine");
            stockGrid.Columns.Add("stock", "Stock");
            stockGrid.Columns.Add("status", "Status");
            stockGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            stockGrid.AllowUserToAddRows = false;
            stockGrid.ReadOnly = true;
            stockGrid.ColumnHeadersHeight = 36;
            stockGrid.ThemeStyle.HeaderStyle.BackColor = Theme.PrimaryTint;
            stockGrid.ThemeStyle.HeaderStyle.ForeColor = Theme.Text;
            stockGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.PrimaryTint;
            stockGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Text;
            addMedicineButton.Click += addMedicineButton_Click;
            restockButton.Click += restockButton_Click;
            Load += async (s, e) => await RefreshInventory();
        }

        public async Task RefreshInventory()
        {
            if (busy) return;
            busy = true;
            try
            {
                var medicines = await Task.Run(() => inventory.GetAll());
                if (IsDisposed) return;
                stockGrid.Rows.Clear();
                foreach (Medicine medicine in medicines)
                {
                    int index = stockGrid.Rows.Add(medicine.Name, medicine.StockQuantity, "");
                    var row = stockGrid.Rows[index];
                    row.Tag = medicine.MedicineId;
                    UpdateStatus(row, medicine);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed) MessageBox.Show(this, ex.Message, "Inventory");
            }
            finally { busy = false; }
        }

        private void UpdateStatus(DataGridViewRow row, Medicine medicine)
        {
            var status = row.Cells["status"];
            bool warning = medicine.IsExpired || !medicine.IsInStock || medicine.IsLowStock;
            status.Value = medicine.IsExpired ? "Expired" : !medicine.IsInStock ? "Out of stock" : medicine.IsLowStock ? "Low" : "OK";
            status.Style.BackColor = warning ? Theme.DangerTint : Theme.SuccessTint;
            status.Style.ForeColor = warning ? Theme.DangerText : Theme.SuccessText;
            status.Style.SelectionBackColor = status.Style.BackColor;
            status.Style.SelectionForeColor = status.Style.ForeColor;
        }

        private async void addMedicineButton_Click(object sender, EventArgs e)
        {
            if (busy) return;
            using (var popup = new Dialogs.MedicineForm())
            {
                if (popup.ShowDialog(this) != DialogResult.OK) return;
                var medicine = new Medicine
                {
                    Name = popup.MedicineName,
                    GenericName = popup.MedicineName,
                    Category = "Other",
                    StockQuantity = popup.Quantity,
                    ReorderLevel = 10,
                    UnitPrice = popup.UnitPrice,
                    ExpiryDate = popup.ExpiryDate,
                    IsAntibiotic = popup.IsAntibiotic,
                    IsActive = true
                };
                await ApplyChange(() => inventory.AddMedicine(medicine));
            }
        }

        private async void restockButton_Click(object sender, EventArgs e)
        {
            if (busy) return;
            var row = stockGrid.CurrentRow;
            if (row == null || !(row.Tag is int))
            {
                MessageBox.Show(this, "Choose a medicine first.");
                return;
            }
            int id = (int)row.Tag;
            using (var popup = new Dialogs.RestockForm())
            {
                if (popup.ShowDialog(this) == DialogResult.OK)
                {
                    int amount = popup.Amount;
                    await ApplyChange(() => inventory.Restock(id, amount));
                }
            }
        }

        private async Task ApplyChange(Func<ValidationResult> change)
        {
            busy = true;
            addMedicineButton.Enabled = restockButton.Enabled = false;
            try
            {
                var result = await Task.Run(change);
                if (!IsDisposed) MessageBox.Show(this, result.Message ?? "Done.", "Inventory");
            }
            catch (Exception ex)
            {
                if (!IsDisposed) MessageBox.Show(this, ex.Message, "Inventory");
            }
            finally
            {
                busy = false;
                addMedicineButton.Enabled = restockButton.Enabled = true;
            }
            if (!IsDisposed) await RefreshInventory();
        }

        void StockPage_Load(object sender, EventArgs e) { }
        void stockGrid_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
