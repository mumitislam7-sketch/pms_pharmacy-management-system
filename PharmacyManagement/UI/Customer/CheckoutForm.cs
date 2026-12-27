using System;
using System.Windows.Forms;

namespace PharmacyApp.UI
{
    public partial class CheckoutForm : Form
    {
        public string House => ReadValue(house, "House number or name");
        public string Phone => ReadValue(phone, "e.g. 01XXXXXXXXX");
        public string Road => ReadValue(road, "Road name or number");
        public string District => ReadValue(district, "District");
        public string UpazilaPourashava => ReadValue(upazila, "Upazila or pourashava");
        public string LocationDetails => ReadValue(location, "Area, landmark, or delivery note");

        public CheckoutForm(PharmacyManagement.Data.CustomerAddressInfo existing = null)
        {
            InitializeComponent();
            FormIcon.Apply(this);
            if (existing != null)
            {
                SetValue(phone, existing.Phone, "e.g. 01XXXXXXXXX"); SetValue(house, existing.House, "House number or name");
                SetValue(road, existing.Road, "Road name or number"); SetValue(upazila, existing.UpazilaPourashava, "Upazila or pourashava");
                SetValue(district, existing.District, "District"); SetValue(location, existing.LocationDetails, "Area, landmark, or delivery note");
            }
            saveAddressButton.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(House) || string.IsNullOrWhiteSpace(Phone) || string.IsNullOrWhiteSpace(Road) ||
                    string.IsNullOrWhiteSpace(District) || string.IsNullOrWhiteSpace(UpazilaPourashava) || string.IsNullOrWhiteSpace(LocationDetails))
                { MessageBox.Show(this, "Complete all address fields.", "Address required"); return; }
                DialogResult = DialogResult.OK;
            };
        }

        private static string ReadValue(TextBox box, string hint) => box.Text == hint ? "" : box.Text.Trim();
        private static void SetValue(TextBox box, string value, string hint) { box.Text = string.IsNullOrWhiteSpace(value) ? hint : value; }
    }
}
