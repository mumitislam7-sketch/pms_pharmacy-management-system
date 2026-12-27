using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;

namespace PharmacyApp.UI
{
    public partial class RequestsPage : UserControl
    {
        private readonly OrderService orders = new OrderService();
        private readonly InventoryService inventory = new InventoryService();
        private readonly PrescriptionService prescriptions = new PrescriptionService();
        private readonly PharmacyManagement.UI.Pharmacist.Forms.PharmacistShell shell;
        private Order selected;

        public RequestsPage()
        {
            InitializeComponent();
        }

        public RequestsPage(global::PharmacyManagement.UI.Pharmacist.Forms.PharmacistShell shell) : this()
        {
            this.shell = shell;
            SetUpGrid();
            detailCard.Visible = false;
            Load += async (s, e) => await LoadRequests();
        }

        private void SetUpGrid()
        {
            Ui.StyleGrid(itemsGrid);
            AddColumn("medicine", "MEDICINE", 36);
            AddColumn("wants", "WANTS", 13);
            AddColumn("left", "LEFT ON RX", 19);
            AddColumn("stock", "IN STOCK", 16);
            AddColumn("check", "CHECK", 16);
        }

        private void AddColumn(string name, string header, float weight)
        {
            itemsGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        private async Task LoadRequests()
        {
            selected = null;
            detailCard.Visible = false;
            emptyLabel.Text = "Loading requests...";
            emptyLabel.Visible = true;
            emptyLabel.BringToFront();
            foreach (Control c in listPanel.Controls.Cast<Control>().ToList()) c.Dispose();
            try
            {
                List<Order> pending = await Task.Run(() => orders.GetPendingRequests());
                if (IsDisposed) return;

                shell.UpdatePendingBadge(pending.Count);
                emptyLabel.Text = "All caught up. No pending requests.";
                emptyLabel.Visible = pending.Count == 0;
                foreach (Order order in pending)
                    listPanel.Controls.Add(MakeRequestCard(order));
                if (pending.Count > 0)
                    await Select(pending[0], (Guna2Panel)listPanel.Controls[0]);
            }
            catch (Exception)
            {
                if (!IsDisposed) emptyLabel.Text = Ui.DbDown;
            }
        }

        private Guna2Panel MakeRequestCard(Order order)
        {
            var card = new Guna2Panel
            {
                Size = new Size(310, 76),
                Margin = new Padding(0, 0, 0, 10),
                BorderRadius = 12,
                BorderColor = Theme.Line,
                BorderThickness = 1,
                FillColor = Color.White,
                Cursor = Cursors.Hand
            };
            string count = order.Items.Count == 1 ? "1 item" : order.Items.Count + " items";
            card.Controls.Add(MakeCardLabel(order.CustomerName, Theme.Bold, Theme.Text, 14));
            card.Controls.Add(MakeCardLabel(order.TrackingNumber + "  |  " + count, Theme.Small, Theme.Muted, 42));

            EventHandler click = async (s, e) =>
            {
                try { await Select(order, card); }
                catch (Exception)
                {
                    if (!IsDisposed) ShowCheck(false, Ui.DbDown);
                }
            };
            card.Click += click;
            foreach (Control child in card.Controls) child.Click += click;
            return card;
        }

        private static Label MakeCardLabel(string text, Font font, Color color, int top)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = color,
                BackColor = Color.Transparent,
                AutoEllipsis = true,
                Location = new Point(16, top),
                Size = new Size(278, 22)
            };
        }

        private async Task Select(Order order, Guna2Panel card)
        {
            selected = order;
            foreach (Guna2Panel other in listPanel.Controls.OfType<Guna2Panel>())
            {
                other.BorderColor = other == card ? Theme.Primary : Theme.Line;
                other.FillColor = other == card ? Theme.PrimaryTint : Color.White;
            }

            detailCard.Visible = true;
            titleLabel.Text = "Request #" + order.OrderId;
            infoLabel.Text = order.CustomerName + "  |  " + order.TrackingNumber + "  |  "
                + order.CreatedAt.ToString("dd MMM, HH:mm") + "  |  " + Ui.Money(order.Total);
            itemsGrid.Rows.Clear();
            checkPanel.Visible = false;
            SetButtons(false);

            List<Medicine> medicines = null;
            PrescriptionView view = null;
            await Task.Run(() =>
            {
                medicines = inventory.GetAll();
                view = prescriptions.Track(order.TrackingNumber);
            });
            // Another card may have been clicked while this one was loading.
            if (IsDisposed || selected != order) return;

            ShowItems(order, medicines, view);
            SetButtons(true);
        }

        private void ShowItems(Order order, List<Medicine> medicines, PrescriptionView view)
        {
            itemsGrid.Rows.Clear();
            var problems = new List<string>();
            bool rxUsable = view != null && view.ExpiryDate.Date >= DateTime.Today;

            foreach (OrderItem item in order.Items)
            {
                Medicine medicine = medicines.FirstOrDefault(m => m.MedicineId == item.MedicineId);
                bool ok = medicine != null && !medicine.IsExpired && item.Quantity <= medicine.StockQuantity;
                string left = "-";

                if (medicine != null && medicine.IsAntibiotic)
                {
                    PrescriptionLine line = view?.Lines.FirstOrDefault(l => l.MedicineName == item.MedicineName);
                    left = line == null ? "Not listed" : line.RemainingQty.ToString();
                    ok = ok && rxUsable && line != null && item.Quantity <= line.RemainingQty;
                }

                int index = itemsGrid.Rows.Add(item.MedicineName, item.Quantity, left,
                    medicine == null ? 0 : medicine.StockQuantity, ok ? "OK" : "Problem");
                Ui.ToneCell(itemsGrid.Rows[index].Cells["check"], ok ? Tone.Green : Tone.Red);
                if (!ok) problems.Add(item.MedicineName);
            }
            itemsGrid.ClearSelection();

            if (problems.Count == 0) ShowCheck(true, "All checks passed. Safe to approve.");
            else ShowCheck(false, "Please check: " + string.Join(", ", problems));
        }

        private void ShowCheck(bool ok, string text)
        {
            Ui.ShowBanner(checkPanel, checkLabel, ok, text);
        }

        private void SetButtons(bool enabled)
        {
            approveButton.Enabled = enabled;
            rejectButton.Enabled = enabled;
        }

        private async void approveButton_Click(object sender, EventArgs e)
        {
            if (selected == null) return;
            int orderId = selected.OrderId;
            int pharmacistId = Session.CurrentUser.UserId;
            await Process(() => orders.Approve(orderId, pharmacistId));
        }

        private async void rejectButton_Click(object sender, EventArgs e)
        {
            if (selected == null) return;
            int orderId = selected.OrderId;
            int pharmacistId = Session.CurrentUser.UserId;

            string reason;
            using (var dialog = new RejectForm())
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                reason = dialog.Reason;
            }
            await Process(() => orders.Reject(orderId, pharmacistId, reason));
        }

        private async Task Process(Func<ValidationResult> action)
        {
            SetButtons(false);
            listPanel.Enabled = false;
            try
            {
                ValidationResult result = await Task.Run(action);
                if (IsDisposed) return;
                if (result.IsValid)
                {
                    shell.ShowToast(result.Message);
                    await LoadRequests();
                }
                else
                {
                    ShowCheck(false, result.Message);
                }
            }
            catch (Exception)
            {
                if (!IsDisposed) ShowCheck(false, Ui.DbDown);
            }
            finally
            {
                if (!IsDisposed)
                {
                    listPanel.Enabled = true;
                    SetButtons(selected != null);
                }
            }
        }
    }
}
