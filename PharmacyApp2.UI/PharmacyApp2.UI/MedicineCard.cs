using System;
using System.Windows.Forms;
using PharmacyApp.Core.Models;

namespace PharmacyApp.UI
{
    public partial class MedicineCard : UserControl
    {
        private Action<Medicine> onAdd;

        public MedicineCard()
        {
            InitializeComponent();
        }

        public Medicine Medicine { get; private set; }

        // Trims the outer margin so four cards fit in the 968px Shop page beside the scrollbar.
        public void FitFourAcross()
        {
            Width = 236;
            card.Left = 3;
        }

        public void Bind(Medicine medicine, Action<Medicine> added)
        {
            Medicine = medicine;
            onAdd = added;

            nameLabel.Text = medicine.Name;
            categoryLabel.Text = medicine.Category;
            priceLabel.Text = Ui.Money(medicine.UnitPrice);

            rxPanel.Visible = medicine.RequiresPrescription;
            rxLabel.Visible = true;   // the designer saved the label itself as hidden
            rxPanel.BringToFront();

            var colors = Ui.CategoryColors(medicine.Category);
            tile.FillColor = colors.Item1;
            iconBox.Image = Ui.MedicineIcon(colors.Item2);

            Tone tone = Ui.StockTone(medicine);
            stockPanel.FillColor = Ui.ToneFill(tone);
            stockLabel.ForeColor = Ui.ToneText(tone);
            stockLabel.Text = Ui.StockText(medicine);
            stockPanel.BringToFront();

            addButton.Enabled = medicine.IsInStock && !medicine.IsExpired;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (Medicine == null) return;
            CartState.Add(Medicine, 1);
            onAdd?.Invoke(Medicine);
        }
    }
}
