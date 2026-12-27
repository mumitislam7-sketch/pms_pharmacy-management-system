using System;
using System.Windows.Forms;

namespace PharmacyManagement.UI.Pharmacist.Dialogs
{
    public partial class MedicineForm : Form
    {
        // The Stock page reads these after Save
        public string MedicineName;
        public int Quantity;
        public decimal UnitPrice => priceBox.Value;
        public DateTime ExpiryDate => expiryBox.Value.Date;
        public bool IsAntibiotic => rxBox.Checked;
        private readonly NumericUpDown priceBox = new NumericUpDown();
        private readonly DateTimePicker expiryBox = new DateTimePicker();
        private readonly CheckBox rxBox = new CheckBox();

        public MedicineForm()
        {
            InitializeComponent();
            ClientSize = new System.Drawing.Size(384, 385);
            var priceLabel = new Label { Text = "Unit price", Left = 40, Top = 160, AutoSize = true };
            priceBox.SetBounds(40, 182, 140, 30);
            priceBox.DecimalPlaces = 2;
            priceBox.Maximum = 1000000;
            var expiryLabel = new Label { Text = "Expiry date", Left = 200, Top = 160, AutoSize = true };
            expiryBox.SetBounds(200, 182, 150, 30);
            rxBox.Text = "Antibiotic (prescription required)";
            rxBox.SetBounds(40, 230, 260, 28);
            Controls.AddRange(new Control[] { priceLabel, priceBox, expiryLabel, expiryBox, rxBox });
            saveButton.Top = cancelButton.Top = 295;

            quantityBox.Maximum = 1000;
            saveButton.Click += saveButton_Click;
            cancelButton.Click += cancelButton_Click;
        }

        // The designer needs this method
        void MedicineForm_Load(object sender, EventArgs e)
        {
        }

        void saveButton_Click(object sender, EventArgs e)
        {
            if (nameBox.Text.Trim() == "")
            {
                MessageBox.Show("Enter the medicine name.");
                return;
            }

            MedicineName = nameBox.Text.Trim();
            Quantity = (int)quantityBox.Value;
            DialogResult = DialogResult.OK;   // this also closes the popup
        }

        void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
