using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace PharmacyManagement.UI.Pharmacist.Forms
{
    public partial class PharmacistShell : Form
    {
        Guna2Button[] menu;
        Pages.DashboardPage dashboard = new Pages.DashboardPage();
        Pages.NewSalePage newSale = new Pages.NewSalePage(); 
        Pages.StockPage stock = new Pages.StockPage();

        Pages.HistoryPage history = new Pages.HistoryPage();
        private global::PharmacyApp.UI.RequestsPage requests;
        private readonly Label toast = new Label();
        private readonly System.Windows.Forms.Timer toastTimer = new System.Windows.Forms.Timer();

        public PharmacistShell()
        {
            InitializeComponent();
            global::PharmacyApp.UI.FormIcon.Apply(this);
            MakeGradientSidebar();

            var backButton = new Guna2Button
            {
                Text = "← Back",
                Size = new Size(180, 40),
                Location = new Point(20, 625),
                BorderRadius = 8,
                FillColor = Theme.PrimaryDark,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            backButton.Click += (s, e) => Close();
            sidebarPanel.Controls.Add(backButton);
            backButton.BringToFront();

            // Number on the Requests badge (sample)
            requestsBadge.Text = "3";
            requestsBadge.Size = new Size(30, 30);
            requestsBadge.Font = Theme.Badge;
            requestsBadge.ForeColor = Color.White;
            requestsBadge.TextAlign = HorizontalAlignment.Center;
            requestsBadge.BackColor = Color.Transparent;

            requests = new global::PharmacyApp.UI.RequestsPage(this);
            toast.Dock = DockStyle.Bottom;
            toast.Height = 38;
            toast.TextAlign = ContentAlignment.MiddleCenter;
            toast.BackColor = Theme.PrimaryDark;
            toast.ForeColor = Color.White;
            toast.Visible = false;
            toastTimer.Interval = 3000;
            toastTimer.Tick += (s, e) => { toastTimer.Stop(); toast.Visible = false; };
            Controls.Add(toast);
            toast.BringToFront();
            FormClosed += (s, e) => toastTimer.Dispose();

            AddPage(requests);
            AddPage(dashboard);
            AddPage(newSale);
            AddPage(stock);
            AddPage(history);

            menu = new Guna2Button[] { dashboardButton, requestsButton, newSaleButton, stockButton, historyButton };
            foreach (Guna2Button button in menu)
            {
                button.BackColor = Color.Transparent;
                button.Click += menuButton_Click;
            }

            // Start on the dashboard
            Highlight(dashboardButton);
            dashboard.BringToFront();
        }

        // Puts a gradient panel in the sidebar and moves everything onto it
        void MakeGradientSidebar()
        {

         
            Guna2GradientPanel gradient = new Guna2GradientPanel();
            gradient.Dock = DockStyle.Fill;
            gradient.FillColor = Theme.HeroStart;    // light lilac at the top
            gradient.FillColor2 = Theme.Primary;     // main lilac at the bottom
            gradient.GradientMode = LinearGradientMode.Vertical;

            Control[] items = new Control[sidebarPanel.Controls.Count];
            sidebarPanel.Controls.CopyTo(items, 0);
            gradient.Controls.AddRange(items);

            sidebarPanel.Controls.Add(gradient);

            gradient.FillColor = Theme.SidebarStart;
            gradient.FillColor2 = Theme.SidebarEnd;
        }

        // Puts a page in the content area and decorates it
        void AddPage(UserControl page)
        {
            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
            Fancy.Decorate(page);
        }

        async void menuButton_Click(object sender, EventArgs e)
        {
            Guna2Button clicked = (Guna2Button)sender;
            Highlight(clicked);

            if (clicked == requestsButton) requests.BringToFront();
            if (clicked == dashboardButton) { dashboard.BringToFront(); await dashboard.RefreshDashboard(); }
            if (clicked == newSaleButton) { newSale.BringToFront(); await newSale.RefreshMedicines(); }
            if (clicked == stockButton) { stock.BringToFront(); await stock.RefreshInventory(); }
            if (clicked == historyButton) { history.BringToFront(); await history.RefreshHistory(); }
        }

        public void UpdatePendingBadge(int count)
        {
            requestsBadge.Text = count.ToString();
        }

        public void ShowToast(string message)
        {
            if (IsDisposed) return;
            toastTimer.Stop();
            toast.Text = message;
            toast.Visible = true;
            toast.BringToFront();
            toastTimer.Start();
        }

        // The selected button is darker, the others are see-through
        void Highlight(Guna2Button selected)
        {
            foreach (Guna2Button button in menu)
            {
                if (button == selected)
                    button.FillColor = Theme.PrimaryDark;
                else
                    button.FillColor = Color.Transparent;
            }
        }

        // The designer needs this method
        void contentPanel_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
