using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;

namespace PharmacyApp.UI
{
    public partial class LoginForm : Form
    {
        private readonly AuthService auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
            FormIcon.Apply(this);
            var logo = new PictureBox
            {
                Name = "pharmacyLogoPicture",
                Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "pharmacy-logo.png")),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Location = new Point(8, 8),
                Size = new Size(48, 48)
            };
            logoTile.Controls.Add(logo);
            logo.BringToFront();
            errorPanel.Visible = false;
            AcceptButton = signInButton;
        }

        private async void signInButton_Click(object sender, EventArgs e)
        {
            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text;
            string selectedRole = roleBox.SelectedItem == null ? "" : roleBox.SelectedItem.ToString();
            errorPanel.Visible = false;
            if (username.Length == 0 || password.Length == 0)
            {
                ShowError("Enter your username and password.");
                return;
            }

            string caption = signInButton.Text;
            signInButton.Enabled = false;
            signInButton.Text = "Signing in...";
            try
            {
                User user = await Task.Run(() => auth.Login(username, password));
                if (user == null) ShowError("Wrong username or password");
                else if (!string.Equals(user.Role.ToString(), selectedRole, StringComparison.OrdinalIgnoreCase))
                    ShowError("Choose the account role that matches this login.");
                else OpenShell(user);
            }
            catch (Exception)
            {
                ShowError(Ui.DbDown);
            }
            finally
            {
                signInButton.Enabled = true;
                signInButton.Text = caption;
            }
        }

        private void ShowError(string message)
        {
            errorLabel.Text = message;
            errorPanel.Visible = true;
        }

        private void OpenShell(User user)
        {
            Session.CurrentUser = user;
            CartState.Clear();

            Form shell = user.Role == Role.Customer ? (Form)new CustomerShell()
                : user.Role == Role.Pharmacist ? (Form)new PharmacyManagement.UI.Pharmacist.Forms.PharmacistShell()
                : new PharmacyManagement.UI.Admin.AdminShell();
            shell.FormClosed += (s, args) =>
            {
                Session.CurrentUser = null;
                CartState.Clear();
                passwordBox.Text = "";
                errorPanel.Visible = false;
                Show();
            };
            Hide();
            shell.Show();
        }

        private void registerLabel_Click(object sender, EventArgs e)
        {
            errorPanel.Visible = false;
            using (var form = new RegisterForm())
                form.ShowDialog(this);
        }

        private void subLabel_Click(object sender, EventArgs e) { }

        private void leftPanel_Paint(object sender, PaintEventArgs e) { }
    }
}
