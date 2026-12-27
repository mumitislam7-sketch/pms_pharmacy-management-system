using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PharmacyApp.UI
{
    public static class FormIcon
    {
        private static readonly Lazy<Icon> AppIcon = new Lazy<Icon>(() => new Icon(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "pharmacy.ico")));
        public static void Apply(Form form) { form.Icon = AppIcon.Value; }
    }
}
