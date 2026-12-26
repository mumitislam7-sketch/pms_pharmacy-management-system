using System.Drawing;
using System.Windows.Forms;

namespace PharmacyManagement.UI.Pharmacist
{
    public static class Fancy
    {
        // Draws small yellow sparkles near the top of a page
        public static void Decorate(UserControl page)
        {
            page.Paint += Page_Paint;
        }

        static void Page_Paint(object sender, PaintEventArgs e)
        {
            // x position, y position
            DrawSparkle(e.Graphics, 240, 22);
            DrawSparkle(e.Graphics, 262, 46);
            DrawSparkle(e.Graphics, 320, 30);
            DrawSparkle(e.Graphics, 440, 48);
            DrawSparkle(e.Graphics, 520, 18);
        }

        static void DrawSparkle(Graphics graphics, int x, int y)
        {
            using (Font font = new Font("Segoe UI Symbol", 9F))
            using (SolidBrush brush = new SolidBrush(Theme.Sparkle))
            {
                graphics.DrawString("✦", font, brush, x, y);
            }
        }
    }
}