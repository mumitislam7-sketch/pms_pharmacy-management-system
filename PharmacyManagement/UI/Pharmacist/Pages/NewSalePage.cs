using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;
using PharmacyApp.UI;
using PharmacyManagement.Data;

namespace PharmacyManagement.UI.Pharmacist.Pages
{
    public partial class NewSalePage : UserControl
    {
        private readonly InventoryService inventory = new InventoryService();
        private readonly OrderService orders = new OrderService();
        private List<Medicine> medicines = new List<Medicine>();
        private List<Medicine> shown = new List<Medicine>();
        private bool busy;

        public NewSalePage()
        {
            InitializeComponent();
            trackingBox.Text = "";
            walkInBox.Text = "";
            trackingBox.PlaceholderText = "Tracking number (Rx)";
            walkInBox.PlaceholderText = "Walk-in name";
            saleGrid.Columns.Add("medicine", "Medicine");
            saleGrid.Columns.Add("quantity", "Quantity");
            saleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            saleGrid.AllowUserToAddRows = false;
            saleGrid.ReadOnly = true;
            saleGrid.ColumnHeadersHeight = 36;
            quantityBox.Minimum = 1;
            quantityBox.Value = 1;
            searchBox.TextChanged += searchBox_TextChanged;
            addButton.Click += addButton_Click;
            completeSaleButton.Click += completeSaleButton_Click;
            saleGrid.ThemeStyle.HeaderStyle.BackColor = Theme.PrimaryTint;
            saleGrid.ThemeStyle.HeaderStyle.ForeColor = Theme.Text;
            Load += async (s, e) => await RefreshMedicines();
        }

        public async Task RefreshMedicines()
        {
            try
            {
                var result = await Task.Run(() => inventory.GetAll());
                if (IsDisposed) return;
                medicines = result.Where(m => m.IsInStock && !m.IsExpired).ToList();
                ShowMedicines();
            }
            catch (Exception ex) { if (!IsDisposed) MessageBox.Show(this, ex.Message, "Medicines"); }
        }

        private void ShowMedicines()
        {
            shown = medicines.Where(m => m.Name.IndexOf(searchBox.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            medicineBox.Items.Clear();
            foreach (var medicine in shown) medicineBox.Items.Add(medicine.Name);
            if (shown.Count > 0) medicineBox.SelectedIndex = 0;
        }

        private void searchBox_TextChanged(object sender, EventArgs e) { ShowMedicines(); }

        private void addButton_Click(object sender, EventArgs e)
        {
            int index = medicineBox.SelectedIndex;
            if (index < 0 || index >= shown.Count) return;
            var medicine = shown[index];
            int row = saleGrid.Rows.Add(medicine.Name, (int)quantityBox.Value);
            saleGrid.Rows[row].Tag = medicine.MedicineId;
        }

        private async void completeSaleButton_Click(object sender, EventArgs e)
        {
            if (busy) return;
            if (saleGrid.Rows.Count == 0) { MessageBox.Show(this, "Add at least one medicine."); return; }
            var pharmacist = Session.CurrentUser;
            if (pharmacist == null || pharmacist.Role != Role.Pharmacist)
            {
                MessageBox.Show(this, "No pharmacist session is open.");
                return;
            }
            var lines = saleGrid.Rows.Cast<DataGridViewRow>()
                .Select(r => new CartLine((int)r.Tag, Convert.ToInt32(r.Cells["quantity"].Value))).ToList();
            string tracking = trackingBox.Text.Trim();
            string name = walkInBox.Text.Trim();
            int pharmacistId = pharmacist.UserId;
            if (!Confirm.Ask("Complete this sale?")) return;
            busy = true;
            completeSaleButton.Enabled = addButton.Enabled = false;
            try
            {
                var result = await Task.Run(() => new SqlCounterSaleRepository().Complete(lines));
                if (IsDisposed) return;
                MessageBox.Show(this, result.Message ?? "Sale processed.", "New sale");
                if (result.IsValid)
                {
                    saleGrid.Rows.Clear();
                    trackingBox.Clear();
                    walkInBox.Clear();
                    await RefreshMedicines();
                }
            }
            catch (Exception ex) { if (!IsDisposed) MessageBox.Show(this, ex.Message, "New sale"); }
            finally { busy = false; completeSaleButton.Enabled = addButton.Enabled = true; }
        }

        void saleGrid_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void NewSalePage_Load(object sender, EventArgs e) { }
    }
}

