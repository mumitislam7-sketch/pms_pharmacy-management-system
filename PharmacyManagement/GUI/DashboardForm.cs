using System.Drawing;
using System.Windows.Forms;

namespace PharmacyManagement
{
    internal sealed class DashboardForm : Form
    {
        public DashboardForm(string role)
        {
            Text = "Pharmacy Management — " + role;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1000, 650);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(240, 248, 251);

            var header = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Color.FromArgb(24, 38, 59) };
            header.Controls.Add(new Label { Text = role + " dashboard", Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(25, 20) });
            Controls.Add(header);

            var message = new Label
            {
                Text = "The database and model code has been removed. This dashboard is currently a visual placeholder.",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(36, 54, 75),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(120, 230),
                Size = new Size(760, 120)
            };
            Controls.Add(message);

            var signOut = new Button { Text = "Sign out", Size = new Size(120, 40), Location = new Point(24, 580), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(47, 143, 104), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            signOut.Click += (_, __) => Close();
            Controls.Add(signOut);
        }
    }
}
