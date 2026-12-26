using System;
using System.Windows.Forms;

namespace PharmacyManagement.UI.Pharmacist.Dialogs
{
    public partial class MedicineForm : Form
    {
        // The Stock page reads these after Save
        public string MedicineName;
        public int Quantity;

        public MedicineForm()
        {
            InitializeComponent();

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