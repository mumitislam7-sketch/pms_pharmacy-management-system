using System;
using System.Drawing;
using System.Windows.Forms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;
using PharmacyApp.UI;

namespace PharmacyManagement.UI.Admin
{
    public class AccountForm : Form
    {
        private readonly TextBox fullName = new TextBox();
        private readonly TextBox username = new TextBox();
        private readonly TextBox password = new TextBox();
        private readonly Role role;

        public AccountForm(Role role)
        {
            FormIcon.Apply(this);
            this.role = role;
            Text = "Add " + role;
            ClientSize = new Size(400, 270);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            BackColor = Theme.Bg;
            Font = Theme.Body;
            AddField("Full name", fullName, 20);
            AddField("Username", username, 75);
            AddField("Password", password, 130);
            password.UseSystemPasswordChar = true;
            var save = new Button { Text = "Add account", Location = new Point(165, 208), Size = new Size(110, 35),
                BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var cancel = new Button { Text = "Cancel", Location = new Point(285, 208), Size = new Size(90, 35), DialogResult = DialogResult.Cancel };
            save.Click += (s, e) =>
            {
                var result = new AccountManagementService().Add(role, username.Text, password.Text, fullName.Text);
                if (!result.IsValid) { MessageBox.Show(this, result.Message); return; }
                DialogResult = DialogResult.OK;
            };
            Controls.Add(save);
            Controls.Add(cancel);
            AcceptButton = save;
            CancelButton = cancel;
        }

        private void AddField(string caption, TextBox field, int top)
        {
            Controls.Add(new Label { Text = caption, Location = new Point(24, top), AutoSize = true, ForeColor = Theme.Text });
            field.SetBounds(24, top + 22, 350, 26);
            Controls.Add(field);
        }
    }
}
