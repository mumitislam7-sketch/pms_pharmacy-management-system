using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;

namespace PharmacyApp.UI
{
    public partial class RegisterForm : Form
    {
        private readonly AuthService auth = new AuthService();

        public RegisterForm()
        {
            InitializeComponent();
            FormIcon.Apply(this);
            hintLabel.Visible = false;
            AcceptButton = createButton;
        }

        private async void createButton_Click(object sender, EventArgs e)
        {
            string fullName = fullNameBox.Text.Trim();
            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text;

            hintLabel.Visible = false;
            if (fullName.Length == 0) { ShowError("Enter your full name."); return; }
            if (username.Length == 0) { ShowError("Choose a username."); return; }
            if (password.Length < 6) { ShowError("Password needs at least 6 characters."); return; }
            if (password != confirmBox.Text) { ShowError("The passwords don't match."); return; }

            string caption = createButton.Text;
            createButton.Enabled = false;
            createButton.Text = "Creating account...";
            try
            {
                ValidationResult result = await Task.Run(() => auth.RegisterCustomer(username, password, fullName));
                if (IsDisposed) return;
                if (!result.IsValid)
                {
                    ShowError(result.Message);
                    return;
                }
                MessageBox.Show(this, result.Message, "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception)
            {
                if (!IsDisposed) ShowError(Ui.DbDown);
            }
            finally
            {
                if (!IsDisposed)
                {
                    createButton.Enabled = true;
                    createButton.Text = caption;
                }
            }
        }

        private void ShowError(string message)
        {
            hintLabel.Text = message;
            hintLabel.Visible = true;
            hintLabel.Left = (hintLabel.Parent.ClientSize.Width - hintLabel.PreferredWidth) / 2;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void fullNameCaption_Click(object sender, EventArgs e) { }

        private void passwordCaption_Click(object sender, EventArgs e) { }

        private void confirmBox_TextChanged(object sender, EventArgs e) { }
    }
}
