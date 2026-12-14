using System;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyManagement.UI
{
    public partial class UserHomeForm : Form
    {
        private readonly Panel[] _medicineCards;
        private readonly Label[] _medicineNames;
        private readonly Label[] _medicinePrices;
        private readonly Button[] _medicineButtons;
        private readonly string[] _sampleCategories = { "Tablets", "Capsules", "Syrups", "Other" };

        public UserHomeForm()
        {
            InitializeComponent();
            _medicineCards = new[] { pnlMedicine1, pnlMedicine2, pnlMedicine3, pnlMedicine4 };
            _medicineNames = new[] { lblMedicine1Name, lblMedicine2Name, lblMedicine3Name, lblMedicine4Name };
            _medicinePrices = new[] { lblMedicine1Price, lblMedicine2Price, lblMedicine3Price, lblMedicine4Price };
            _medicineButtons = new[] { btnMedicine1, btnMedicine2, btnMedicine3, btnMedicine4 };

            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new object[] { "All categories", "Tablets", "Capsules", "Syrups", "Other" });
            cmbCategory.SelectedIndex = 0;
            AcceptButton = btnSearch;
            btnSearch.Click += (_, __) => FilterSampleCards();
            cmbCategory.SelectedIndexChanged += (_, __) => FilterSampleCards();
            foreach (var button in _medicineButtons)
            {
                button.Tag = Array.IndexOf(_medicineButtons, button);
                button.Click += ShowMedicineDetails;
            }
            Load += (_, __) => FilterSampleCards();
            btnSignOut.Click += (_, __) => Close();
        }

        internal UserHomeForm(string fullName) : this()
        {
            var displayName = fullName == null ? string.Empty : fullName.Trim();
            var firstName = displayName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (firstName.Length > 0)
                lblHeroDescription.Text = "Welcome, " + firstName[0] + ". Find trusted medicines and manage your pharmacy needs here.";

            if (displayName.Length > 0) Text = "CarePoint Pharmacy — " + displayName;
        }

        private void FilterSampleCards()
        {
            var search = txtMedicineSearch.Text.Trim();
            var category = cmbCategory.SelectedItem as string;
            var shown = 0;
            for (var i = 0; i < _medicineCards.Length; i++)
            {
                var matchesSearch = string.IsNullOrWhiteSpace(search) || _medicineNames[i].Text.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
                var matchesCategory = string.IsNullOrWhiteSpace(category) || category == "All categories" || category == _sampleCategories[i];
                _medicineCards[i].Visible = matchesSearch && matchesCategory;
                if (_medicineCards[i].Visible) shown++;
            }
            lblFeaturedHeading.Text = shown == 0 ? "No matching sample medicines found" : "Sample Medicines";
        }

        private void ShowMedicineDetails(object sender, EventArgs e)
        {
            var button = sender as Button;
            var index = button == null || button.Tag == null ? -1 : (int)button.Tag;
            if (index < 0 || index >= _medicineNames.Length) return;
            MessageBox.Show(this,
                _medicineNames[index].Text + "\nPrice: " + _medicinePrices[index].Text + "\nSample catalog item. Inventory details will be connected later.",
                "Medicine details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
    }
}
