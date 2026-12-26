using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace PharmacyApp.UI
{
    public static class Confirm
    {
        public static bool Ask(string message)
        {
            using (var dialog = new Form
            {
                Text = "Please confirm",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Theme.Bg,
                ClientSize = new Size(380, 160),
                Font = Theme.Body
            })
            {
                var label = new Label
                {
                    Text = message,
                    Font = new Font("Segoe UI", 11F),
                    ForeColor = Theme.Text,
                    Location = new Point(24, 20),
                    Size = new Size(332, 64),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                Guna2Button yes = MakeButton("Yes", Theme.Primary, Color.White, new Point(196, 100), DialogResult.Yes);
                Guna2Button no = MakeButton("No", Theme.PrimaryTint, Theme.PrimaryDark, new Point(24, 100), DialogResult.No);

                dialog.Controls.Add(label);
                dialog.Controls.Add(no);
                dialog.Controls.Add(yes);
                dialog.CancelButton = no;
                return dialog.ShowDialog(Form.ActiveForm) == DialogResult.Yes;
            }
        }

        private static Guna2Button MakeButton(string text, Color fill, Color fore, Point location, DialogResult result)
        {
            return new Guna2Button
            {
                Text = text,
                FillColor = fill,
                ForeColor = fore,
                Font = Theme.Bold,
                BorderRadius = 12,
                Size = new Size(160, 42),
                Location = location,
                DialogResult = result
            };
        }
    }
}
