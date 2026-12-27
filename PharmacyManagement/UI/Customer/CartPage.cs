using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;

namespace PharmacyApp.UI
{
    public partial class CartPage : UserControl
    {
        private readonly OrderService orders = new OrderService();
        private readonly CustomerShell shell;

        public CartPage()
        {
            InitializeComponent();
        }

        public CartPage(CustomerShell shell) : this()
        {
            this.shell = shell;
            SetUpGrid();
            bannerPanel.Visible = false;
            RefreshCart();
        }

        private void SetUpGrid()
        {
            Ui.StyleGrid(cartGrid);
            cartGrid.EditMode = DataGridViewEditMode.EditOnEnter;
            AddTextColumn("name", "MEDICINE", 40, true);
            AddTextColumn("qty", "QTY (click to edit)", 24, false);
            AddTextColumn("price", "PRICE", 20, true);
            AddTextColumn("total", "TOTAL", 20, true);
            cartGrid.Columns.Add(Ui.ButtonColumn("remove", "Remove", Theme.DangerTint, Theme.DangerText, 18));
        }

        private void AddTextColumn(string name, string header, float weight, bool readOnly)
        {
            cartGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                FillWeight = weight,
                ReadOnly = readOnly,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        private void RefreshCart()
        {
            cartGrid.Rows.Clear();
            foreach (var line in CartState.Lines)
            {
                int i = cartGrid.Rows.Add(line.Med.Name, line.Qty, Ui.Money(line.Med.UnitPrice),
                    Ui.Money(line.Med.UnitPrice * line.Qty));
                cartGrid.Rows[i].Tag = line.Med.MedicineId;
            }
            cartGrid.ClearSelection();

            bool empty = CartState.Lines.Count == 0;
            emptyPanel.Visible = empty;
            contentPanel.Visible = !empty;

            bool rx = CartState.NeedsPrescription;
            rxPanel.Visible = rx;
            noteLabel.Visible = rx;
            checkoutButton.Text = rx ? "Send request to pharmacist" : "Buy now";
            totalLabel.Text = Ui.Money(CartState.Total);
        }

        private void cartGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || cartGrid.Columns[e.ColumnIndex].Name != "remove") return;
            CartState.Remove((int)cartGrid.Rows[e.RowIndex].Tag);
            AfterCartChange();
        }

        private void cartGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || cartGrid.Columns[e.ColumnIndex].Name != "qty") return;

            DataGridViewRow row = cartGrid.Rows[e.RowIndex];
            int qty;
            // Anything that is not a number keeps the old quantity; 0 removes the line.
            if (int.TryParse(Convert.ToString(row.Cells[e.ColumnIndex].Value), out qty) && qty >= 0)
                CartState.SetQty((int)row.Tag, Math.Min(qty, 9999));
            AfterCartChange();
        }

        private void AfterCartChange()
        {
            bannerPanel.Visible = false;
            shell.UpdateCartBadge();
            // Rows can't be rebuilt while the grid is still handling its own event.
            if (IsHandleCreated) BeginInvoke((Action)RefreshCart);
        }

        private async void checkoutButton_Click(object sender, EventArgs e)
        {
            cartGrid.EndEdit();
            if (CartState.Lines.Count == 0) return;

            int customerId = Session.CurrentUser.UserId;
            var addressRepository = new PharmacyManagement.Data.SqlCustomerAddressRepository();
            PharmacyManagement.Data.CustomerAddressInfo address;
            try { address = await Task.Run(() => addressRepository.GetLatest(customerId)); }
            catch (Exception) { Ui.ShowBanner(bannerPanel, bannerLabel, false, Ui.DbDown); return; }

            using (var checkout = new CheckoutForm(address))
            {
                if (checkout.ShowDialog(this) != DialogResult.OK) return;
                address = new PharmacyManagement.Data.CustomerAddressInfo { AddressId=address?.AddressId ?? 0, Phone=checkout.Phone, House=checkout.House,
                    Road=checkout.Road, District=checkout.District, UpazilaPourashava=checkout.UpazilaPourashava,
                    LocationDetails=checkout.LocationDetails };
            }
            using (var payment = new PaymentForm(CartState.Total, address.District))
            {
                if (payment.ShowDialog(this) != DialogResult.OK) return;
                checkoutButton.Enabled = false;
                cartGrid.Enabled = false;
                try
                {
                    ValidationResult result = await Task.Run(() => orders.Checkout(customerId, CartState.ToCartLines(),
                        trackingBox.Text.Trim().ToUpperInvariant(), address.AddressId == 0 ? (int?)null : address.AddressId, address.House, address.Phone, address.Road,
                        address.District, address.UpazilaPourashava, address.LocationDetails, payment.SelectedMethod,
                        payment.DeliveryCharge));
                    Ui.ShowResult(bannerPanel, bannerLabel, result);
                    if (result.IsValid) { CartState.Clear(); shell.UpdateCartBadge(); shell.ShowToast(result.Message); }
                }
                catch (Exception)
                {
                    Ui.ShowBanner(bannerPanel, bannerLabel, false, Ui.DbDown);
                }
                finally
                {
                    checkoutButton.Enabled = true;
                    cartGrid.Enabled = true;
                    RefreshCart();
                }
            }
        }
    }
}
