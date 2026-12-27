using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PharmacyApp.UI
{
    public partial class CustomerShell : Form
    {
        public CustomerShell()
        {
            InitializeComponent();
            FormIcon.Apply(this);
            Load += CustomerShell_Load;
        }

        private void CustomerShell_Load(object sender, EventArgs e)
        {
            var user = Session.CurrentUser;
            if (user != null)
            {
                nameLabel.Text = user.FullName;
                roleLabel.Text = user.Role.ToString();
                initialLabel.Text = user.FullName.Substring(0, 1).ToUpperInvariant();
            }
            UpdateCartBadge();
            navShopButton.Checked = true;
            ShowPage(new ShopPage(this));
        }

        public void ShowToast(string message)
        {
            if (IsDisposed) return;
            toastTimer.Stop();
            toastLabel.Text = message;
            toastPanel.Location = new Point(
                pageHost.Left + (pageHost.Width - toastPanel.Width) / 2,
                ClientSize.Height - toastPanel.Height - 20);
            toastPanel.Visible = true;
            toastPanel.BringToFront();
            toastTimer.Start();
        }

        public void UpdateCartBadge()
        {
            if (IsDisposed) return;
            cartBadge.Visible = CartState.Lines.Count > 0;
            cartBadgeLabel.Text = CartState.Lines.Sum(l => l.Qty).ToString();
            cartBadge.BringToFront();
        }

        public void ShowPage(UserControl page)
        {
            foreach (Control old in pageHost.Controls.Cast<Control>().ToList())
            {
                pageHost.Controls.Remove(old);
                old.Dispose();
            }
            page.Dock = DockStyle.Fill;
            pageHost.Controls.Add(page);
        }

        private void navShopButton_Click(object s, EventArgs e) { ShowPage(new ShopPage(this)); }
        private void navCartButton_Click(object s, EventArgs e) { ShowPage(new CartPage(this)); }
        private void navTrackerButton_Click(object s, EventArgs e) { ShowPage(new TrackerPage(this)); }
        private void navOrdersButton_Click(object s, EventArgs e) { ShowPage(new OrdersPage(this)); }

        private void logoutButton_Click(object sender, EventArgs e) { Close(); }

        private void toastTimer_Tick(object sender, EventArgs e)
        {
            toastTimer.Stop();
            toastPanel.Visible = false;
        }

        private void pageHost_Paint(object sender, PaintEventArgs e) { }
    }
}
