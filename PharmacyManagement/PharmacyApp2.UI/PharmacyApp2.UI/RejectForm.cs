using System;
using System.Windows.Forms;

namespace PharmacyApp.UI
{
    public partial class RejectForm : Form
    {
        public RejectForm()
        {
            InitializeComponent();
            CancelButton = cancelButton;
            rejectButton.Enabled = false;
            reasonBox.TextChanged += (s, e) => rejectButton.Enabled = Reason.Length > 0;
            chip1.Click += (s, e) => reasonBox.Text = chip1.Text;
            chip2.Click += (s, e) => reasonBox.Text = chip2.Text;
            chip3.Click += (s, e) =>
            {
                reasonBox.Text = "";
                reasonBox.Focus();
            };
        }

        public string Reason
        {
            get { return reasonBox.Text.Trim(); }
        }

        private void rejectButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
