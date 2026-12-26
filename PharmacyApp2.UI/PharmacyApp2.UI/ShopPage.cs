using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;

namespace PharmacyApp.UI
{
    public partial class ShopPage : UserControl
    {
        private const string AllCategories = "All";

        private readonly InventoryService inventory = new InventoryService();
        private readonly CustomerShell shell;
        private string category = AllCategories;

        public ShopPage()
        {
            InitializeComponent();
        }

        public ShopPage(CustomerShell shell) : this()
        {
            this.shell = shell;
            Load += ShopPage_Load;
        }

        private async void ShopPage_Load(object sender, EventArgs e)
        {
            SetGreeting();
            emptyLabel.Visible = false;
            loadingLabel.Visible = true;
            loadingLabel.BringToFront();
            try
            {
                List<Medicine> medicines = await Task.Run(() => inventory.GetAll());
                if (IsDisposed) return;
                BuildChips(medicines);
                BuildCards(medicines);
                ApplyFilter();
            }
            catch (Exception)
            {
                if (IsDisposed) return;
                emptyLabel.Text = Ui.DbDown;
                emptyLabel.Visible = true;
                emptyLabel.BringToFront();
            }
            finally
            {
                if (!IsDisposed) loadingLabel.Visible = false;
            }
        }

        private void SetGreeting()
        {
            int hour = DateTime.Now.Hour;
            string hello = hour < 12 ? "Good morning" : hour < 17 ? "Good afternoon" : "Good evening";
            string name = Session.CurrentUser == null ? "there" : Session.CurrentUser.FullName.Split(' ')[0];
            greetingLabel.Text = hello + ", " + name;
        }

        private void BuildChips(List<Medicine> medicines)
        {
            var names = new List<string> { AllCategories };
            names.AddRange(medicines.Select(m => m.Category).Distinct());

            var font = new Font("Segoe UI", 8F, FontStyle.Bold);
            foreach (string name in names)
            {
                var chip = new Guna2Button
                {
                    Text = name,
                    Font = font,
                    Size = new Size(TextRenderer.MeasureText(name, font).Width + 20, 32),
                    Margin = new Padding(0, 0, 4, 0),
                    BorderRadius = 15,
                    ButtonMode = ButtonMode.RadioButton,
                    FillColor = Theme.PrimaryTint,
                    ForeColor = Theme.PrimaryDark,
                    Checked = name == category
                };
                chip.CheckedState.FillColor = Theme.Primary;
                chip.CheckedState.ForeColor = Color.White;
                chip.Click += (s, e) =>
                {
                    category = chip.Text;
                    ApplyFilter();
                };
                chipPanel.Controls.Add(chip);
            }
        }

        private void BuildCards(List<Medicine> medicines)
        {
            flow.SuspendLayout();
            foreach (Medicine medicine in medicines)
            {
                var card = new MedicineCard { Margin = Padding.Empty };
                card.FitFourAcross();
                card.Bind(medicine, OnAdded);
                flow.Controls.Add(card);
            }
            flow.ResumeLayout();
        }

        private void OnAdded(Medicine medicine)
        {
            shell.UpdateCartBadge();
            shell.ShowToast("Added to cart");
        }

        private void ApplyFilter()
        {
            string search = searchBox.Text.Trim();
            int shown = 0;
            flow.SuspendLayout();
            foreach (MedicineCard card in flow.Controls.OfType<MedicineCard>())
            {
                Medicine m = card.Medicine;
                bool match = (category == AllCategories || m.Category == category)
                    && (Contains(m.Name, search) || Contains(m.GenericName, search));
                card.Visible = match;
                if (match) shown++;
            }
            flow.ResumeLayout();

            emptyLabel.Visible = shown == 0 && flow.Controls.Count > 0;
            if (emptyLabel.Visible) emptyLabel.BringToFront();
        }

        private static bool Contains(string text, string search)
        {
            return search.Length == 0 || (text ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void searchBox_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }
    }
}
