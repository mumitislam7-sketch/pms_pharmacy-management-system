using System;
using System.Windows.Forms;

namespace PharmacyManagement.UI.Pharmacist.Pages
{
    public partial class NewSalePage : UserControl
    {
        // Sample medicines. The backend will give real ones later.
        string[] medicines = { "Paracetamol 500 mg", "Amoxicillin 250 mg", "Cetirizine 10 mg" };

        public NewSalePage()
        {
            InitializeComponent();

            // Start with empty boxes, and show grey hints only
            trackingBox.Text = "";
            trackingBox.PlaceholderText = "Tracking number (Rx)";
            walkInBox.Text = "";
            walkInBox.PlaceholderText = "Walk-in name";

            // Make the table columns
            saleGrid.Columns.Add("medicine", "Medicine");
            saleGrid.Columns.Add("quantity", "Quantity");
            saleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            saleGrid.AllowUserToAddRows = false;
            saleGrid.ColumnHeadersHeight = 36;

            quantityBox.Minimum = 1;
            quantityBox.Value = 1;

            // Connect the controls to the methods below
            searchBox.TextChanged += searchBox_TextChanged;
            addButton.Click += addButton_Click;
            completeSaleButton.Click += completeSaleButton_Click;

            ShowMedicines();
            medicineBox.StartIndex = 0;   // show the first medicine at the start
            saleGrid.ThemeStyle.HeaderStyle.BackColor = Theme.PrimaryTint;
            saleGrid.ThemeStyle.HeaderStyle.ForeColor = Theme.Text;
            saleGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.PrimaryTint;
            saleGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Text;
        }

        // Show only the medicines that match the search
        void ShowMedicines()
        {
            medicineBox.Items.Clear();

            foreach (string medicine in medicines)
            {
                if (medicine.ToLower().Contains(searchBox.Text.ToLower()))
                {
                    medicineBox.Items.Add(medicine);
                }
            }

            if (medicineBox.Items.Count > 0)
            {
                medicineBox.SelectedIndex = 0;
            }
        }

        void searchBox_TextChanged(object sender, EventArgs e)
        {
            ShowMedicines();
        }

        void addButton_Click(object sender, EventArgs e)
        {
            if (medicineBox.SelectedItem == null)
            {
                MessageBox.Show("Choose a medicine first.");
                return;
            }

            saleGrid.Rows.Add(medicineBox.SelectedItem.ToString(), quantityBox.Value);
        }

        void completeSaleButton_Click(object sender, EventArgs e)
        {
            if (saleGrid.Rows.Count == 0)
            {
                MessageBox.Show("Add at least one medicine.");
                return;
            }

            // Amoxicillin is a prescription (Rx) medicine
            foreach (DataGridViewRow row in saleGrid.Rows)
            {
                if (row.Cells["medicine"].Value.ToString() == "Amoxicillin 250 mg" && trackingBox.Text == "")
                {
                    MessageBox.Show("Enter the tracking number for the Rx medicine.");
                    return;
                }
            }
            if (!Confirm.Ask("Complete this sale?"))
            {
                return;
            }

            MessageBox.Show("Sale completed.");
            saleGrid.Rows.Clear();
            walkInBox.PlaceholderText = "Walk-in name";
            trackingBox.PlaceholderText = "Tracking number (Rx)";
        }

        // The designer needs this method, so keep it even though it is empty
        void saleGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void NewSalePage_Load(object sender, EventArgs e)
        {

        }
    }
}