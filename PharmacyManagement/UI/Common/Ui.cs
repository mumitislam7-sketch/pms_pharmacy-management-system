using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using PharmacyApp.Core.Models;

namespace PharmacyApp.UI
{
    public enum Tone { Green, Amber, Red, Blue, Violet, Teal, Grey }

    public static class Ui
    {
        public const string DbDown = "Can't reach the database. Please try again.";

        public static string Money(decimal amount)
        {
            return "Tk " + amount.ToString("#,##0.00", CultureInfo.InvariantCulture);
        }

        public static void ShowBanner(Guna2Panel panel, Label label, bool ok, string text)
        {
            panel.FillColor = ok ? Theme.SuccessTint : Theme.DangerTint;
            label.ForeColor = ok ? Theme.SuccessText : Theme.DangerText;
            label.Text = text;
            panel.Visible = true;
            panel.BringToFront();
        }

        public static void ShowResult(Guna2Panel panel, Label label, ValidationResult result)
        {
            ShowBanner(panel, label, result.IsValid, result.Message);
        }

        public static Color ToneFill(Tone tone)
        {
            switch (tone)
            {
                case Tone.Green: return Theme.SuccessTint;
                case Tone.Amber: return Theme.AmberTint;
                case Tone.Red: return Theme.DangerTint;
                case Tone.Blue: return Theme.InfoTint;
                case Tone.Violet: return Theme.PrimaryTint;
                case Tone.Teal: return Theme.VioletTint;
                default: return Theme.GreyTint;
            }
        }

        public static Color ToneText(Tone tone)
        {
            switch (tone)
            {
                case Tone.Green: return Theme.SuccessText;
                case Tone.Amber: return Theme.AmberText;
                case Tone.Red: return Theme.DangerText;
                case Tone.Blue: return Theme.InfoText;
                case Tone.Violet: return Theme.PrimaryDark;
                case Tone.Teal: return Theme.VioletText;
                default: return Theme.GreyText;
            }
        }

        public static Guna2Panel MakeBadge(string text, Tone tone)
        {
            int width = TextRenderer.MeasureText(text, Theme.Badge).Width + 22;
            var panel = new Guna2Panel
            {
                BorderRadius = 11,
                FillColor = ToneFill(tone),
                BackColor = Color.Transparent,
                Size = new Size(width, 24),
                Margin = new Padding(0)
            };
            panel.Controls.Add(new Label
            {
                Text = text,
                Font = Theme.Badge,
                ForeColor = ToneText(tone),
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });
            return panel;
        }

        public static void ToneCell(DataGridViewCell cell, Tone tone)
        {
            cell.Style.BackColor = ToneFill(tone);
            cell.Style.ForeColor = ToneText(tone);
            cell.Style.SelectionBackColor = ToneFill(tone);
            cell.Style.SelectionForeColor = ToneText(tone);
            cell.Style.Font = Theme.Badge;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Theme.Line;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 42;
            DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = header.SelectionBackColor = Color.White;
            header.ForeColor = header.SelectionForeColor = Theme.Muted;
            header.Font = Theme.Badge;

            grid.RowTemplate.Height = 44;
            DataGridViewCellStyle cell = grid.DefaultCellStyle;
            cell.BackColor = Color.White;
            cell.ForeColor = Theme.Text;
            cell.Font = Theme.Body;
            cell.SelectionBackColor = Theme.PrimaryTint;
            cell.SelectionForeColor = Theme.Text;
        }

        public static DataGridViewButtonColumn ButtonColumn(string name, string text, Color back, Color fore, float weight)
        {
            var column = new DataGridViewButtonColumn
            {
                Name = name,
                HeaderText = "",
                Text = text,
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            column.DefaultCellStyle.BackColor = column.DefaultCellStyle.SelectionBackColor = back;
            column.DefaultCellStyle.ForeColor = column.DefaultCellStyle.SelectionForeColor = fore;
            column.DefaultCellStyle.Font = Theme.Badge;
            column.DefaultCellStyle.Padding = new Padding(6, 8, 6, 8);
            return column;
        }

        public static string StockText(Medicine m)
        {
            if (m.IsExpired) return "Expired";
            if (!m.IsInStock) return "Out of stock";
            return m.IsLowStock ? "Only " + m.StockQuantity + " left" : "In stock";
        }

        public static Tone StockTone(Medicine m)
        {
            if (m.IsExpired || !m.IsInStock) return Tone.Red;
            return m.IsLowStock ? Tone.Amber : Tone.Green;
        }

        public static Tone PrescriptionTone(PrescriptionStatus status)
        {
            switch (status)
            {
                case PrescriptionStatus.Active: return Tone.Blue;
                case PrescriptionStatus.PartiallyFilled: return Tone.Amber;
                case PrescriptionStatus.Completed: return Tone.Green;
                default: return Tone.Red;
            }
        }

        public static Tone OrderTone(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Pending: return Tone.Amber;
                case OrderStatus.Completed: return Tone.Green;
                case OrderStatus.Rejected: return Tone.Red;
                default: return Tone.Grey;
            }
        }

        /// <summary>Tile background (Item1) and icon colour (Item2) for a medicine category.</summary>
        public static Tuple<Color, Color> CategoryColors(string category)
        {
            switch (category)
            {
                case "Painkiller": return Tuple.Create(Color.FromArgb(255, 228, 230), Color.FromArgb(225, 29, 72));
                case "Antibiotic": return Tuple.Create(Theme.VioletTint, Theme.VioletText);
                case "Antihistamine": return Tuple.Create(Theme.InfoTint, Theme.InfoText);
                case "Hydration": return Tuple.Create(Color.FromArgb(207, 250, 254), Color.FromArgb(14, 116, 144));
                case "Vitamin": return Tuple.Create(Theme.AmberTint, Theme.Amber);
                case "Digestive": return Tuple.Create(Theme.SuccessTint, Theme.Success);
                default: return Tuple.Create(Theme.PrimaryTint, Theme.Primary);
            }
        }

        /// <summary>A tilted two-tone capsule.</summary>
        public static Bitmap MedicineIcon(Color color, int size = 40)
        {
            var bitmap = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TranslateTransform(size / 2f, size / 2f);
                g.RotateTransform(-45);

                float w = size * 0.94f, h = size * 0.44f;
                using (var capsule = new GraphicsPath())
                using (var solid = new SolidBrush(color))
                using (var light = new SolidBrush(Color.White))
                using (var pen = new Pen(color, Math.Max(2f, size / 18f)))
                {
                    capsule.AddArc(-w / 2, -h / 2, h, h, 90, 180);
                    capsule.AddArc(w / 2 - h, -h / 2, h, h, 270, 180);
                    capsule.CloseFigure();

                    g.FillPath(light, capsule);
                    g.SetClip(new RectangleF(-w / 2, -h / 2, w / 2, h));
                    g.FillPath(solid, capsule);
                    g.ResetClip();
                    g.DrawPath(pen, capsule);
                }
            }
            return bitmap;
        }
    }
}
