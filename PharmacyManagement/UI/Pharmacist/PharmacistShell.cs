using System;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
using Guna.UI2.WinForms;

namespace PharmacyApp.UI
{
    // TEMPORARY STUB. Frontend 2 owns PharmacistShell: replace this file with theirs.
    // RequestsPage only needs ShowToast(string) and UpdatePendingBadge(int).
    public class PharmacistShell : Form
    {
        private readonly Label headerLabel;
        private readonly Label toastLabel;
        private readonly Timer toastTimer = new Timer { Interval = 3000 };

        public PharmacistShell()
        {
            Text = "PharmaCare - Pharmacist";
            ClientSize = new Size(1040, 800);
            MinimumSize = new Size(1040, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Bg;
            Font = Theme.Body;

            var header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White };
            headerLabel = new Label
            {
                AutoSize = true,
                Location = new Point(36, 19),
                Font = Theme.Bold,
                ForeColor = Theme.PrimaryDark
            };
            var logout = new Guna2Button
            {
                Text = "Log out",
                Size = new Size(100, 36),
                Location = new Point(904, 11),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 12,
                FillColor = Theme.PrimaryTint,
                ForeColor = Theme.PrimaryDark,
                Font = Theme.Bold
            };
            logout.Click += (s, e) => Close();
            header.Width = ClientSize.Width;
            header.Controls.Add(headerLabel);
            header.Controls.Add(logout);

            var pageHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(36, 28, 36, 28) };

            toastLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Theme.Text,
                ForeColor = Color.White,
                Font = Theme.Bold,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            toastTimer.Tick += (s, e) =>
            {
                toastTimer.Stop();
                toastLabel.Visible = false;
            };

            Controls.Add(pageHost);
            Controls.Add(toastLabel);
            Controls.Add(header);
            UpdatePendingBadge(0);

            Load += (s, e) => pageHost.Controls.Add(new RequestsPage(this) { Dock = DockStyle.Fill });
            FormClosed += (s, e) => toastTimer.Dispose();
        }

        public void ShowToast(string message)
        {
            if (IsDisposed) return;
            toastTimer.Stop();
            toastLabel.Text = message;
            toastLabel.Visible = true;
            toastTimer.Start();
        }

        public void UpdatePendingBadge(int count)
        {
            string name = Session.CurrentUser == null ? "Pharmacist" : Session.CurrentUser.FullName;
            headerLabel.Text = name + "  |  Pending requests: " + count;
        }
    }
}
