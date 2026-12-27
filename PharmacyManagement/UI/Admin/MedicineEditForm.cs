using System;
using System.Drawing;
using System.Windows.Forms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;
using PharmacyApp.UI;

namespace PharmacyManagement.UI.Admin
{
    public class MedicineEditForm : Form
    {
        private readonly Medicine medicine;
        private readonly TextBox name = new TextBox();
        private readonly TextBox generic = new TextBox();
        private readonly TextBox category = new TextBox();
        private readonly NumericUpDown price = new NumericUpDown();
        private readonly NumericUpDown reorder = new NumericUpDown();
        private readonly DateTimePicker expiry = new DateTimePicker();
        private readonly CheckBox rx = new CheckBox();

        public MedicineEditForm(Medicine medicine)
        {
            FormIcon.Apply(this);
            this.medicine = medicine;
            Text = "Edit medicine";
            ClientSize = new Size(410, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            BackColor = Theme.Bg;
            Font = Theme.Body;
            AddField("Medicine name", name, 20);
            AddField("Generic name", generic, 75);
            AddField("Category", category, 130);
            AddField("Unit price", price, 185);
            AddField("Reorder level", reorder, 240);
            AddField("Expiry date", expiry, 295);
            price.DecimalPlaces = 2;
            price.Maximum = 1000000;
            reorder.Maximum = 1000000;
            name.Text = medicine.Name;
            generic.Text = medicine.GenericName;
            category.Text = medicine.Category;
            price.Value = Math.Min(price.Maximum, Math.Max(price.Minimum, medicine.UnitPrice));
            reorder.Value = Math.Min(reorder.Maximum, Math.Max(reorder.Minimum, medicine.ReorderLevel));
            expiry.Value = medicine.ExpiryDate;
            rx.Text = "Antibiotic (prescription required)";
            rx.Checked = medicine.IsAntibiotic;
            rx.Location = new Point(24, 350);
            Controls.Add(rx);
            var save = new Button { Text = "Save", Location = new Point(190, 390), Size = new Size(90, 34),
                BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var cancel = new Button { Text = "Cancel", Location = new Point(290, 390), Size = new Size(90, 34), DialogResult = DialogResult.Cancel };
            save.Click += Save;
            Controls.Add(save);
            Controls.Add(cancel);
            AcceptButton = save;
            CancelButton = cancel;
        }

        private void AddField(string caption, Control field, int top)
        {
            Controls.Add(new Label { Text = caption, Location = new Point(24, top), Size = new Size(125, 25), ForeColor = Theme.Text });
            field.SetBounds(155, top, 225, 28);
            Controls.Add(field);
        }

        private void Save(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name.Text)) { MessageBox.Show(this, "Enter a medicine name."); return; }
            medicine.Name = name.Text.Trim();
            medicine.GenericName = generic.Text.Trim();
            medicine.Category = category.Text.Trim();
            medicine.UnitPrice = price.Value;
            medicine.ReorderLevel = (int)reorder.Value;
            medicine.ExpiryDate = expiry.Value.Date;
            medicine.IsAntibiotic = rx.Checked;
            var result = new InventoryService().UpdateMedicine(medicine);
            if (!result.IsValid) { MessageBox.Show(this, result.Message); return; }
            DialogResult = DialogResult.OK;
        }
    }
}
