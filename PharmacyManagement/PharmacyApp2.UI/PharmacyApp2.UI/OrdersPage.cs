using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;

namespace PharmacyApp.UI
{
    public partial class OrdersPage : UserControl
    {
        private readonly OrderService orders = new OrderService();
        private readonly CustomerShell shell;
        private string noOrdersText;
        private bool busy;

        public OrdersPage()
        {
            InitializeComponent();
        }

        public OrdersPage(CustomerShell shell) : this()
        {
            this.shell = shell;
            noOrdersText = emptyLabel.Text;
            SetUpGrid();
            Load += async (s, e) => await LoadOrders();
        }

        private void SetUpGrid()
        {
            Ui.StyleGrid(ordersGrid);
            AddTextColumn("order", "ORDER", 9);
            AddTextColumn("date", "DATE", 14);
            AddTextColumn("items", "ITEMS", 30);
            AddTextColumn("total", "TOTAL", 13);
            AddTextColumn("status", "STATUS", 12);
            AddTextColumn("reason", "REASON", 18);
            ordersGrid.Columns.Add(Ui.ButtonColumn("cancel", "Cancel", Theme.DangerTint, Theme.DangerText, 10));
        }

        private void AddTextColumn(string name, string header, float weight)
        {
            ordersGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        private async Task LoadOrders()
        {
            emptyLabel.Text = "Loading orders...";
            emptyLabel.Visible = true;
            ordersGrid.Visible = false;
            try
            {
                int customerId = Session.CurrentUser.UserId;
                List<Order> list = await Task.Run(() => orders.GetOrdersByCustomer(customerId));
                if (IsDisposed) return;

                ordersGrid.Visible = list.Count > 0;
                emptyLabel.Visible = list.Count == 0;
                emptyLabel.Text = noOrdersText;
                Fill(list);
            }
            catch (Exception)
            {
                if (!IsDisposed) emptyLabel.Text = Ui.DbDown;
            }
        }

        private void Fill(List<Order> list)
        {
            ordersGrid.Rows.Clear();
            foreach (Order order in list)
            {
                string items = string.Join(", ", order.Items.Select(i => i.MedicineName + " x" + i.Quantity));
                int index = ordersGrid.Rows.Add("#" + order.OrderId, order.CreatedAt.ToString("dd MMM, HH:mm"),
                    items, Ui.Money(order.Total), order.Status.ToString(), order.RejectReason ?? "");

                DataGridViewRow row = ordersGrid.Rows[index];
                row.Tag = order.OrderId;
                Ui.ToneCell(row.Cells["status"], Ui.OrderTone(order.Status));
                if (order.Status != OrderStatus.Pending)
                    {
                        row.Cells["cancel"] = new DataGridViewTextBoxCell { Value = "" };
                        row.Cells["cancel"].Style.BackColor = row.Cells["cancel"].Style.SelectionBackColor = Color.White;
                    }
            }
            ordersGrid.ClearSelection();
        }

        private async void ordersGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (busy || e.RowIndex < 0 || e.ColumnIndex < 0 || ordersGrid.Columns[e.ColumnIndex].Name != "cancel") return;
            DataGridViewRow row = ordersGrid.Rows[e.RowIndex];
            if (!(row.Cells[e.ColumnIndex] is DataGridViewButtonCell)) return;
            if (!Confirm.Ask("Cancel this request?")) return;

            busy = true;
            ordersGrid.Enabled = false;
            try
            {
                int orderId = (int)row.Tag;
                ValidationResult result = await Task.Run(() => orders.Cancel(orderId));
                shell.ShowToast(result.Message);
                if (!IsDisposed) await LoadOrders();
            }
            catch (Exception)
            {
                shell.ShowToast(Ui.DbDown);
            }
            finally
            {
                busy = false;
                if (!IsDisposed) ordersGrid.Enabled = true;
            }
        }
    }
}
