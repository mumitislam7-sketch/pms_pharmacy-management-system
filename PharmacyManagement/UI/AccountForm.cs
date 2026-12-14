using System;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyManagement
{
    internal sealed class AccountForm : Form
    {
        private readonly string _role;
        private readonly TextBox _name = new TextBox();
        private readonly TextBox _email = new TextBox();
        private readonly TextBox _password = new TextBox();
        private readonly Label _message = new Label();

        public AccountForm(string role)
        {
            _role = role;
            Text = role == "Admin" ? "Initial administrator setup" : role == "Pharmacist" ? "Create pharmacist account" : "Create user account";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 440);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(248, 250, 251);

            var heading = new Label { Text = Text, Font = new Font("Segoe UI", 18, FontStyle.Bold), AutoSize = true, Location = new Point(35, 30) };
            Controls.Add(heading);
            AddField("FULL NAME", _name, 100, false);
            AddField("EMAIL ADDRESS", _email, 170, false);
            AddField("PASSWORD (8+ CHARACTERS)", _password, 240, true);

            var create = new Button { Text = "Create account", Location = new Point(38, 320), Size = new Size(350, 40), BackColor = Color.FromArgb(20, 113, 104), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            create.Click += CreateAccount;
            _message.AutoSize = true;
            _message.ForeColor = Color.Firebrick;
            _message.Location = new Point(38, 380);
            Controls.AddRange(new Control[] { create, _message });
            AcceptButton = create;
        }

        private void AddField(string label, TextBox box, int y, bool password)
        {
            Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(40, y), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.FromArgb(75, 90, 95) });
            box.Location = new Point(38, y + 22);
            box.Size = new Size(350, 32);
            box.Font = new Font("Segoe UI", 10);
            box.UseSystemPasswordChar = password;
            Controls.Add(box);
        }

        private void CreateAccount(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_name.Text) || !_email.Text.Contains("@") || _password.Text.Length < 8)
            {
                _message.Text = "Enter a name, valid email, and password of at least 8 characters.";
                return;
            }

            _message.Text = "Account storage is unavailable because the database classes were removed.";
        }
    }
}
