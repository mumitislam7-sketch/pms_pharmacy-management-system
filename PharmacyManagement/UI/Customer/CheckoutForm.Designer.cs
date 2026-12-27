using System.Drawing;
using System.Windows.Forms;

namespace PharmacyApp.UI
{
    partial class CheckoutForm
    {
        private TextBox house = new TextBox();
        private TextBox phone = new TextBox();
        private TextBox road = new TextBox();
        private TextBox district = new TextBox();
        private TextBox upazila = new TextBox();
        private TextBox location = new TextBox();
        private Button saveAddressButton = new Button();
        private Button cancelButton = new Button();

        private void InitializeComponent()
        {
            Text = "Shipping address";
            ClientSize = new Size(500, 590);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            BackColor = Color.FromArgb(250, 247, 253);
            Font = new Font("Segoe UI", 10F);

            var card = new Panel { BackColor = Color.White, Location = new Point(20, 18), Size = new Size(460, 552) };
            Controls.Add(card);
            var title = new Label { Text = "Shipping address", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(36,54,75), Location = new Point(22,18), AutoSize = true };
            var subtitle = new Label { Text = "Where should we send your order?", Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(100,116,139), Location = new Point(24,52), AutoSize = true };
            card.Controls.Add(title); card.Controls.Add(subtitle);
            AddField(card, "Phone number", phone, 88, "e.g. 01XXXXXXXXX");
            AddField(card, "House", house, 154, "House number or name");
            AddField(card, "Road", road, 220, "Road name or number");
            AddField(card, "Upazila / Pourashava", upazila, 286, "Upazila or pourashava");
            AddField(card, "District", district, 352, "District");
            AddField(card, "Location", location, 418, "Area, landmark, or delivery note");
            saveAddressButton.Text = "Save address  →";
            saveAddressButton.SetBounds(22, 488, 270, 42);
            saveAddressButton.BackColor = Color.FromArgb(139,95,191);
            saveAddressButton.ForeColor = Color.White;
            saveAddressButton.FlatStyle = FlatStyle.Flat;
            saveAddressButton.FlatAppearance.BorderSize = 0;
            cancelButton.Text = "Cancel";
            cancelButton.SetBounds(305, 488, 130, 42);
            cancelButton.DialogResult = DialogResult.Cancel;
            card.Controls.Add(saveAddressButton); card.Controls.Add(cancelButton);
            AcceptButton = saveAddressButton; CancelButton = cancelButton;
        }

        private static void AddField(Control parent, string caption, TextBox field, int top, string hint)
        {
            parent.Controls.Add(new Label { Text = caption, Location = new Point(24, top), Size = new Size(410, 19), ForeColor = Color.FromArgb(71,85,105) });
            field.Text = hint;
            field.ForeColor = Color.FromArgb(100,116,139);
            field.BackColor = Color.FromArgb(246,247,250);
            field.BorderStyle = BorderStyle.FixedSingle;
            field.Font = new Font("Segoe UI", 10F);
            field.SetBounds(22, top + 22, 413, 36);
            field.Enter += (s,e) => { if (field.Text == hint) { field.Text = ""; field.ForeColor = Color.FromArgb(30,41,59); } };
            field.Leave += (s,e) => { if (string.IsNullOrWhiteSpace(field.Text)) { field.Text = hint; field.ForeColor = Color.FromArgb(100,116,139); } };
            parent.Controls.Add(field);
        }
    }
}
