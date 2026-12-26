using System;
using System.Windows.Forms;

namespace PharmacyManagement.UI.Pharmacist.Dialogs
{
    public partial class RestockForm : Form
    {
        // The Stock page reads the typed quantity from here
        public int Amount;

        public RestockForm()
        {
            InitializeComponent();

            amountBox.Minimum = 1;
            amountBox.Value = 1;

            saveButton.Click += saveButton_Click;
            cancelButton.Click += cancelButton_Click;
        }

        // The designer needs this method
        void RestockForm_Load(object sender, EventArgs e)
        {
        }

        void saveButton_Click(object sender, EventArgs e)
        {
            Amount = (int)amountBox.Value;
            DialogResult = DialogResult.OK;   // this also closes the popup
        }

        void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}