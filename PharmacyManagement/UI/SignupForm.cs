using System;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyManagement.UI
{
    public partial class SignupForm : Form
    {
        public SignupForm()
        {
            InitializeComponent();
            AcceptButton = btnCreateAccount;
            btnCreateAccount.Click += CreateAccount;
            chkShowPassword.CheckedChanged += TogglePasswordVisibility;
            linkSignIn.LinkClicked += ReturnToSignIn;
        }

        private void CreateAccount(object sender, EventArgs e)
        {
            lblMessage.ForeColor = Color.FromArgb(169, 68, 66);
            lblMessage.Text = string.Empty;

            var fullName = txtFullName.Text.Trim();
            var email = txtEmail.Text.Trim();
            var password = txtPassword.Text;

            if (fullName.Length == 0 || email.Length == 0 || password.Length == 0 || txtConfirmPassword.Text.Length == 0)
            {
                lblMessage.Text = "Complete all fields to create your account.";
                return;
            }
            if (!email.Contains("@") || !email.Contains("."))
            {
                lblMessage.Text = "Enter a valid email address.";
                return;
            }
            if (password.Length < 8)
            {
                lblMessage.Text = "Use a password with at least 8 characters.";
                return;
            }
            if (!string.Equals(password, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                lblMessage.Text = "The passwords do not match.";
                return;
            }

            lblMessage.ForeColor = Color.FromArgb(169, 68, 66);
            lblMessage.Text = "Account creation is unavailable because the database code was removed.";
        }

        private void TogglePasswordVisibility(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void ReturnToSignIn(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        
    }
}
