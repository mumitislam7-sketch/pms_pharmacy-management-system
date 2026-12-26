using System.Drawing;

namespace PharmacyManagement.UI.Pharmacist
{
    // Every colour and font of the app lives here. Never type a colour in a form.
    public static class Theme
    {
        private static Color C(string hex) => ColorTranslator.FromHtml(hex);

        // Brand (lilac theme. Violet/VioletText/VioletTint now hold TEAL, used for Rx)
        public static readonly Color Primary = C("#8B5FBF");
        public static readonly Color PrimaryDark = C("#6B3FA0");
        public static readonly Color PrimaryTint = C("#EDE4F7");
        public static readonly Color Violet = C("#0D9488");
        public static readonly Color VioletText = C("#0F766E");
        public static readonly Color VioletTint = C("#CCFBF1");
        public static readonly Color Coral = C("#FB7185");

        // Status (strong, dark text, pale tint)
        public static readonly Color Success = C("#16A34A");
        public static readonly Color SuccessText = C("#166534");
        public static readonly Color SuccessTint = C("#DCFCE7");
        public static readonly Color Amber = C("#F59E0B");
        public static readonly Color AmberText = C("#92400E");
        public static readonly Color AmberTint = C("#FEF3C7");
        public static readonly Color Danger = C("#EF4444");
        public static readonly Color DangerText = C("#B91C1C");
        public static readonly Color DangerTint = C("#FEE2E2");
        public static readonly Color Info = C("#3B82F6");
        public static readonly Color InfoText = C("#1D4ED8");
        public static readonly Color InfoTint = C("#DBEAFE");
        public static readonly Color GreyText = C("#475569");
        public static readonly Color GreyTint = C("#F1F5F9");

        // Neutrals
        public static readonly Color Bg = C("#FAF7FD");
        public static readonly Color Text = C("#1E293B");
        public static readonly Color Muted = C("#64748B");
        public static readonly Color Line = C("#E5DEF0");

        // Gradients (use as FillColor and FillColor2 of Guna2GradientPanel)
        public static readonly Color HeroStart = C("#A78BFA");
        public static readonly Color HeroEnd = C("#6366F1");
        public static readonly Color SidebarStart = C("#C8A2C8");   // soft lilac
        public static readonly Color SidebarEnd = C("#9B72B0");     // deeper lilac
        public static readonly Color Sparkle = C("#FACC15");

        // Fonts (points). Keep the whole app on Segoe UI.
        public static Font Body => new Font("Segoe UI", 10F);
        public static Font Bold => new Font("Segoe UI", 10F, FontStyle.Bold);
        public static Font Small => new Font("Segoe UI", 9F);
        public static Font H2 => new Font("Segoe UI Semibold", 13F);
        public static Font H1 => new Font("Segoe UI", 20F, FontStyle.Bold);
        public static Font Hero => new Font("Segoe UI", 32F, FontStyle.Bold);
        public static Font Badge => new Font("Segoe UI", 8.5F, FontStyle.Bold);
        public static Font Big => new Font("Segoe UI", 22F, FontStyle.Bold);
    }
}