using System.Drawing;

namespace PharmacyApp.UI
{
    public static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(139, 95, 191);
        public static readonly Color PrimaryDark = Color.FromArgb(107, 63, 160);
        public static readonly Color PrimaryTint = Color.FromArgb(237, 228, 247);
        public static readonly Color Bg = Color.FromArgb(250, 247, 253);
        public static readonly Color Line = Color.FromArgb(229, 222, 240);
        public static readonly Color Text = Color.FromArgb(30, 41, 59);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);

        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color SuccessText = Color.FromArgb(22, 101, 52);
        public static readonly Color SuccessTint = Color.FromArgb(220, 252, 231);

        public static readonly Color Amber = Color.FromArgb(217, 119, 6);
        public static readonly Color AmberText = Color.FromArgb(146, 64, 14);
        public static readonly Color AmberTint = Color.FromArgb(254, 243, 199);

        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerText = Color.FromArgb(185, 28, 28);
        public static readonly Color DangerTint = Color.FromArgb(254, 226, 226);

        public static readonly Color Info = Color.FromArgb(37, 99, 235);
        public static readonly Color InfoText = Color.FromArgb(29, 78, 216);
        public static readonly Color InfoTint = Color.FromArgb(219, 234, 254);

        public static readonly Color GreyText = Color.FromArgb(71, 85, 105);
        public static readonly Color GreyTint = Color.FromArgb(241, 245, 249);

        // Teal is used for prescription (Rx) items.
        public static readonly Color VioletText = Color.FromArgb(15, 118, 110);
        public static readonly Color VioletTint = Color.FromArgb(204, 251, 241);

        public static readonly Color Coral = Color.FromArgb(251, 113, 133);

        public static readonly Font Body = new Font("Segoe UI", 10F);
        public static readonly Font Bold = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Small = new Font("Segoe UI", 8.5F);
        public static readonly Font Badge = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        public static readonly Font H1 = new Font("Segoe UI", 20F, FontStyle.Bold);
        public static readonly Font H2 = new Font("Segoe UI", 16F, FontStyle.Bold);
    }
}
