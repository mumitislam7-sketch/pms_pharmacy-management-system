using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using PharmacyApp.Core.Models;
using PharmacyApp.Core.Services;

namespace PharmacyApp.UI
{
    public partial class TrackerPage : UserControl
    {
        private readonly PrescriptionService prescriptions = new PrescriptionService();
        private readonly CustomerShell shell;

        public TrackerPage()
        {
            InitializeComponent();
        }

        public TrackerPage(CustomerShell shell) : this()
        {
            this.shell = shell;
            resultCard.Visible = false;
            bannerPanel.Visible = false;
            trackBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter || !checkButton.Enabled) return;
                e.SuppressKeyPress = true;
                checkButton_Click(checkButton, EventArgs.Empty);
            };
        }

        private async void checkButton_Click(object sender, EventArgs e)
        {
            string code = trackBox.Text.Trim().ToUpperInvariant();
            bannerPanel.Visible = false;
            resultCard.Visible = false;
            if (code.Length == 0)
            {
                Ui.ShowBanner(bannerPanel, bannerLabel, false, "Enter your tracking number.");
                return;
            }

            string caption = checkButton.Text;
            checkButton.Enabled = false;
            checkButton.Text = "Checking...";
            try
            {
                PrescriptionView view = await Task.Run(() => prescriptions.Track(code));
                if (IsDisposed) return;
                if (view == null)
                    Ui.ShowBanner(bannerPanel, bannerLabel, false, "Invalid tracking number (fake or mistyped).");
                else
                    ShowPrescription(view);
            }
            catch (Exception)
            {
                if (!IsDisposed) Ui.ShowBanner(bannerPanel, bannerLabel, false, Ui.DbDown);
            }
            finally
            {
                if (!IsDisposed)
                {
                    checkButton.Enabled = true;
                    checkButton.Text = caption;
                }
            }
        }

        private void ShowPrescription(PrescriptionView view)
        {
            int days = (view.ExpiryDate.Date - DateTime.Today).Days;

            patientLabel.Text = view.PatientName;
            validLabel.Text = view.ExpiryDate.ToString("dd MMM yyyy");
            daysLabel.Text = days < 0 ? "Expired" : days == 1 ? "1 day" : days + " days";
            countLabel.Text = view.Lines.Count == 1 ? "1 item" : view.Lines.Count + " items";

            Clear(statusHost);
            string status = view.Status == PrescriptionStatus.PartiallyFilled ? "Partly filled" : view.Status.ToString();
            statusHost.Controls.Add(Ui.MakeBadge(status, Ui.PrescriptionTone(view.Status)));

            resultCard.Visible = true;
            Clear(linesPanel);
            foreach (PrescriptionLine line in view.Lines)
                linesPanel.Controls.Add(MakeLine(line));

            if (days < 0)
                Ui.ShowBanner(bannerPanel, bannerLabel, false, "This prescription has expired.");
        }

        private static void Clear(Control host)
        {
            foreach (Control c in host.Controls.Cast<Control>().ToList()) c.Dispose();
        }

        private Control MakeLine(PrescriptionLine line)
        {
            var row = new Panel
            {
                Size = new Size(Math.Max(860, linesPanel.ClientSize.Width - 24), 52),
                Margin = new Padding(0, 0, 0, 4),
                BackColor = Color.White
            };
            var name = new Label
            {
                Text = line.MedicineName,
                Font = Theme.Bold,
                ForeColor = Theme.Text,
                AutoEllipsis = true,
                Location = new Point(0, 14),
                Size = new Size(230, 22)
            };
            var bar = new Guna2ProgressBar
            {
                Location = new Point(244, 20),
                Size = new Size(280, 12),
                BorderRadius = 6,
                FillColor = Theme.PrimaryTint,
                ProgressColor = Theme.Primary,
                ProgressColor2 = Theme.Primary,
                Maximum = Math.Max(1, line.PrescribedQty),
                Value = Math.Min(line.DispensedQty, Math.Max(1, line.PrescribedQty))
            };
            var count = new Label
            {
                Text = line.DispensedQty + " of " + line.PrescribedQty + " bought",
                ForeColor = Theme.Muted,
                Location = new Point(540, 14),
                Size = new Size(150, 22)
            };

            Guna2Panel badge;
            if (line.DispensedQty == 0) badge = Ui.MakeBadge("Not bought", Tone.Blue);
            else if (line.RemainingQty > 0) badge = Ui.MakeBadge("Partly bought: " + line.RemainingQty + " left", Tone.Amber);
            else badge = Ui.MakeBadge("Fully bought", Tone.Green);
            badge.Location = new Point(700, 13);

            row.Controls.Add(name);
            row.Controls.Add(bar);
            row.Controls.Add(count);
            row.Controls.Add(badge);
            return row;
        }
    }
}
