using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace PharmacyManagement.UI.Pharmacist
{
    public enum Tone { Green, Amber, Red, Blue, Violet, Teal, Grey }

    public static class Ui
    {
        // ---------- colour pairs (background, text) ----------
        public static (Color bg, Color fg) ToneColors(Tone t)
        {
            switch (t)
            {
                case Tone.Green: return (Theme.SuccessTint, Theme.SuccessText);
                case Tone.Amber: return (Theme.AmberTint, Theme.AmberText);
                case Tone.Red: return (Theme.DangerTint, Theme.DangerText);
                case Tone.Blue: return (Theme.InfoTint, Theme.InfoText);
                case Tone.Violet: return (Theme.VioletTint, Theme.VioletText);
                case Tone.Teal: return (Theme.PrimaryTint, Theme.PrimaryDark);
                default: return (Theme.GreyTint, Theme.GreyText);
            }
        }

        // ---------- a rounded badge made at run time ----------
        public static Guna2Panel MakeBadge(string text, Tone tone)
        {
            var (bg, fg) = ToneColors(tone);
            var lbl = new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = fg,
                BackColor = Color.Transparent,
                Font = Theme.Badge
            };
            var panel = new Guna2Panel
            {
                BorderRadius = 12,
                FillColor = bg,
                Height = 26,
                Width = lbl.PreferredWidth + 22,
                BackColor = Color.Transparent
            };
            lbl.Location = new Point(11, 4);
            panel.Controls.Add(lbl);
            return panel;
        }

        // Colour a grid cell like a badge (cells cannot hold controls)
        public static void ToneCell(DataGridViewCell cell, Tone tone)
        {
            var (bg, fg) = ToneColors(tone);
            cell.Style.BackColor = bg; cell.Style.ForeColor = fg;
            cell.Style.SelectionBackColor = bg; cell.Style.SelectionForeColor = fg;
            cell.Style.Font = Theme.Badge;
            cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        // ---------- green / red result banner ----------
        // The label inside the banner should have AutoSize = true and a MaximumSize width.
        public static void ShowBanner(Guna2Panel banner, Label label, bool success, string text)
        {
            banner.FillColor = success ? Theme.SuccessTint : Theme.DangerTint;
            label.ForeColor = success ? Theme.SuccessText : Theme.DangerText;
            label.Text = text;
            int h = label.GetPreferredSize(new Size(label.MaximumSize.Width, 0)).Height;
            banner.Height = Math.Max(44, h + 24);
            banner.Visible = true;
        }

        public const string DbDown = "Cannot reach the database. Check that SQL Server is running.";

        public static string Money(decimal v) => "Tk " + v.ToString("0.##");

        // ---------- pastel tile colours per medicine category ----------
        public static (Color bg, Color fg) CategoryColors(string category)
        {
            switch (category)
            {
                case "Painkiller": return (ColorTranslator.FromHtml("#CCFBF1"), ColorTranslator.FromHtml("#0D9488"));
                case "Antibiotic": return (ColorTranslator.FromHtml("#EDE9FE"), ColorTranslator.FromHtml("#7C3AED"));
                case "Antihistamine": return (ColorTranslator.FromHtml("#FEF3C7"), ColorTranslator.FromHtml("#D97706"));
                case "Hydration": return (ColorTranslator.FromHtml("#DBEAFE"), ColorTranslator.FromHtml("#2563EB"));
                case "Vitamin": return (ColorTranslator.FromHtml("#FFE4E6"), ColorTranslator.FromHtml("#E11D48"));
                case "Digestive": return (ColorTranslator.FromHtml("#DCFCE7"), ColorTranslator.FromHtml("#16A34A"));
                default: return (ColorTranslator.FromHtml("#F1F5F9"), ColorTranslator.FromHtml("#475569"));
            }
        }

        // ---------- filter chip ----------
        public static Guna2Button MakeChip(string text, bool active)
        {
            var chip = new Guna2Button
            {
                Text = text,
                Height = 36,
                Width = 28 + text.Length * 9,
                BorderRadius = 18,
                Font = Theme.Bold,
                Animated = true,
                BorderThickness = 1,
                Margin = new Padding(0, 0, 8, 0)
            };
            SetChip(chip, active);
            return chip;
        }
        public static void SetChip(Guna2Button chip, bool active)
        {
            chip.FillColor = active ? Theme.Primary : Color.White;
            chip.ForeColor = active ? Color.White : Theme.Muted;
            chip.BorderColor = active ? Theme.Primary : Theme.Line;
        }

        // ---------- a flat, coloured button for a grid column ----------
        public static DataGridViewButtonColumn ButtonColumn(string name, string text, Color back, Color fore, float weight)
        {
            var col = new DataGridViewButtonColumn
            {
                Name = name,
                HeaderText = "",
                Text = text,
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                FillWeight = weight
            };
            col.DefaultCellStyle.BackColor = back;
            col.DefaultCellStyle.ForeColor = fore;
            col.DefaultCellStyle.SelectionBackColor = back;
            col.DefaultCellStyle.SelectionForeColor = fore;
            col.DefaultCellStyle.Font = Theme.Bold;
            return col;
        }

        // ---------- make a plain DataGridView look modern ----------
        public static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            var h = g.ColumnHeadersDefaultCellStyle;
            h.BackColor = Color.White; h.ForeColor = Theme.Muted;
            h.SelectionBackColor = Color.White; h.SelectionForeColor = Theme.Muted;
            h.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            h.Padding = new Padding(8, 0, 8, 0);
            var d = g.DefaultCellStyle;
            d.Font = Theme.Body; d.ForeColor = Theme.Text; d.BackColor = Color.White;
            d.SelectionBackColor = Theme.PrimaryTint; d.SelectionForeColor = Theme.Text;
            d.Padding = new Padding(8, 0, 8, 0);
            g.GridColor = Color.FromArgb(241, 245, 249);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.RowHeadersVisible = false;
            g.RowTemplate.Height = 46;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }

    // ---------- icons drawn with code, so no image files are needed ----------
    public static class Icons
    {
        public static Bitmap Pill(Color color, int size)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TranslateTransform(size / 2f, size / 2f);
                g.RotateTransform(-45);
                float w = size * 0.86f, h = size * 0.42f;
                var r = new RectangleF(-w / 2, -h / 2, w, h);
                using (var path = new GraphicsPath())
                using (var pen = new Pen(color, Math.Max(1.5f, size * 0.07f)))
                {
                    path.AddArc(r.X, r.Y, h, h, 90, 180);
                    path.AddArc(r.Right - h, r.Y, h, h, 270, 180);
                    path.CloseFigure();
                    g.DrawPath(pen, path);
                    g.DrawLine(pen, 0, -h / 2, 0, h / 2);
                }
            }
            return bmp;
        }
    }
}