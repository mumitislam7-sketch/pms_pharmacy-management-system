using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;
using PharmacyApp.UI;
using Microsoft.Data.SqlClient;

namespace PharmacyManagement.UI.Admin
{
    // Admin interface preview backed by the same temporary store as the other screens.
    public class AdminShell : Form
    {
        private readonly Panel content = new Panel();
        private readonly FlowLayoutPanel navigation = new FlowLayoutPanel();
        private readonly InventoryService inventory = new InventoryService();
        private readonly OrderService orders = new OrderService();
        private readonly Label heading = new Label();

        public AdminShell()
        {
            FormIcon.Apply(this);
            Text = "Pharmacy Management — Admin";
            ClientSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Theme.Bg;
            Font = Theme.Body;

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(167, 139, 250) };
            sidebar.Paint += (s, e) =>
            {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(sidebar.ClientRectangle,
                    Color.FromArgb(167, 139, 250), Color.FromArgb(255, 128, 255),
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical))
                    e.Graphics.FillRectangle(brush, sidebar.ClientRectangle);
            };
            var brand = new Label { Text = "CarePoint\nAdmin", Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White, Location = new Point(22, 24), Size = new Size(180, 82), BackColor = Color.Transparent };
            sidebar.Controls.Add(brand);
            navigation.Location = new Point(12, 120);
            navigation.Size = new Size(196, 460);
            navigation.FlowDirection = FlowDirection.TopDown;
            navigation.WrapContents = false;
            navigation.BackColor = Color.Transparent;
            sidebar.Controls.Add(navigation);

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24), BackColor = Theme.Bg };
            heading.Font = Theme.H1;
            heading.ForeColor = Theme.Text;
            heading.Dock = DockStyle.Top;
            heading.Height = 55;
            content.Dock = DockStyle.Fill;
            body.Controls.Add(content);
            body.Controls.Add(heading);
            Controls.Add(body);
            Controls.Add(sidebar);

            AddNavigation("Dashboard", Dashboard);
            AddNavigation("Customers", () => Accounts(Role.Customer));
            AddNavigation("Pharmacists", () => Accounts(Role.Pharmacist));
            AddNavigation("Medicines", Medicines);
            AddNavigation("Inventory", Medicines);
            AddNavigation("Sales reports", Sales);
            AddNavigation("Back", Close);
            Dashboard();
        }

        private void AddNavigation(string text, Action action)
        {
            var button = new Button { Text = text, Width = 184, Height = 42, FlatStyle = FlatStyle.Flat,
                BackColor = Color.White, ForeColor = Theme.PrimaryDark, Font = Theme.Bold,
                Margin = new Padding(0, 0, 0, 8), Cursor = Cursors.Hand };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (s, e) => action();
            navigation.Controls.Add(button);
        }

        private void Page(string title)
        {
            heading.Text = title;
            foreach (Control child in content.Controls.Cast<Control>().ToArray()) child.Dispose();
            content.Controls.Clear();
        }

        private void Dashboard()
        {
            Page("Admin Dashboard");
            int customers, pharmacists, medicineCount, salesCount, lowStock;
            decimal revenue;
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT (SELECT COUNT(*) FROM dbo.Customers WHERE IsActive=1),
       (SELECT COUNT(*) FROM dbo.Pharmacists WHERE IsActive=1),
       (SELECT COUNT(*) FROM dbo.Medicines WHERE IsActive=1),
       (SELECT COUNT(*) FROM dbo.Sales WHERE Status IN ('Paid','Fulfilled')),
       (SELECT COALESCE(SUM(TotalAmount),0) FROM dbo.Sales WHERE Status IN ('Paid','Fulfilled')),
       (SELECT COUNT(*) FROM dbo.Medicines m WHERE m.IsActive=1 AND
           (SELECT COALESCE(SUM(b.QuantityOnHand),0) FROM dbo.MedicineBatches b
            WHERE b.MedicineId=m.MedicineId AND b.ExpiryDate>=CAST(GETDATE() AS date)) <= 10);";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    reader.Read();
                    customers = reader.GetInt32(0);
                    pharmacists = reader.GetInt32(1);
                    medicineCount = reader.GetInt32(2);
                    salesCount = reader.GetInt32(3);
                    revenue = reader.GetDecimal(4);
                    lowStock = reader.GetInt32(5);
                }
            }
            var cards = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 200, WrapContents = true };
            foreach (var pair in new[] {
                new { Title = "Total customers", Value = customers.ToString() },
                new { Title = "Total pharmacists", Value = pharmacists.ToString() },
                new { Title = "Total medicines", Value = medicineCount.ToString() },
                new { Title = "Total sales", Value = salesCount.ToString() },
                new { Title = "Total revenue", Value = revenue.ToString("N2") },
                new { Title = "Low stock", Value = lowStock.ToString() }
            })
            {
                var card = new Panel { Size = new Size(210, 84), BackColor = Color.White, Margin = new Padding(4) };
                card.Controls.Add(new Label { Text = pair.Title, Font = Theme.Small, ForeColor = Theme.Muted,
                    Location = new Point(12, 8), Size = new Size(190, 20) });
                card.Controls.Add(new Label { Text = pair.Value, Font = Theme.H2, ForeColor = Theme.PrimaryDark,
                    Location = new Point(12, 32), Size = new Size(190, 35) });
                cards.Controls.Add(card);
            }
            content.Controls.Add(cards);
            var grid = Grid();
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"SELECT TOP (10) SaleId, CreatedAt, TotalAmount, Status
FROM dbo.Sales ORDER BY CreatedAt DESC;";
                connection.Open();
                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new System.Data.DataTable();
                    adapter.Fill(table);
                    grid.DataSource = table;
                }
            }
            grid.Dock = DockStyle.Fill;
            content.Controls.Add(grid);
            grid.BringToFront();
        }

        private DataGridView Grid()
        {
            return new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None, Dock = DockStyle.Fill };
        }

        private void Accounts(Role role)
        {
            Page(role == Role.Customer ? "Customer Management" : "Pharmacist Management");
            var grid = Grid();
            var accountService = new AccountManagementService();
            try
            {
                grid.DataSource = accountService.GetAccounts(role)
                    .Select(u => new { Id = u.UserId, u.FullName, u.Username, u.IsActive }).ToList();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Accounts"); }
            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45 };
            var add = new Button { Text = "Add " + role, Width = 140, Height = 35, BackColor = Theme.Primary, ForeColor = Color.White };
            var delete = new Button { Text = "Delete selected", Width = 140, Height = 35 };
            add.Click += (s, e) =>
            {
                using (var form = new AccountForm(role))
                    if (form.ShowDialog(this) == DialogResult.OK) Accounts(role);
            };
            delete.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                if (MessageBox.Show(this, "Deactivate this account? Its history will be kept.", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                var result = accountService.Deactivate(id, role);
                MessageBox.Show(this, result.Message);
                Accounts(role);
            };
            actions.Controls.Add(add);
            actions.Controls.Add(delete);
            content.Controls.Add(grid);
            content.Controls.Add(actions);
        }

        private void Medicines()
        {
            Page("Medicine Inventory");
            var grid = Grid();
            var medicines = inventory.GetAll();
            grid.DataSource = medicines.Select(m => new {
                m.MedicineId, m.Name, m.Category, m.StockQuantity, m.UnitPrice, m.ExpiryDate
            }).ToList();
            var edit = new Button { Text = "Edit selected medicine", Dock = DockStyle.Top,
                Height = 40, BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            edit.FlatAppearance.BorderSize = 0;
            edit.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                int id = Convert.ToInt32(grid.CurrentRow.Cells["MedicineId"].Value);
                var medicine = medicines.First(m => m.MedicineId == id);
                using (var dialog = new MedicineEditForm(medicine))
                    if (dialog.ShowDialog(this) == DialogResult.OK) Medicines();
            };
            content.Controls.Add(grid);
            content.Controls.Add(edit);
        }

        private void Sales()
        {
            Page("Sales Reports");
            var grid = Grid();
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"SELECT s.SaleId, c.FullName AS Customer, s.CreatedAt,
s.TotalAmount, s.Status, p.Method, p.Status AS PaymentStatus
FROM dbo.Sales s JOIN dbo.Customers c ON c.CustomerId=s.CustomerId
LEFT JOIN dbo.Payments p ON p.SaleId=s.SaleId ORDER BY s.CreatedAt DESC;";
                connection.Open();
                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new System.Data.DataTable();
                    adapter.Fill(table);
                    grid.DataSource = table;
                }
            }
            content.Controls.Add(grid);
        }
    }
}
