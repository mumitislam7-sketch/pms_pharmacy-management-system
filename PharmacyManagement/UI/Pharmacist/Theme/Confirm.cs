using System.Windows.Forms;

namespace PharmacyManagement.UI.Pharmacist
{
    public static class Confirm
    {
        public static bool Ask(string question)
        {
            return MessageBox.Show(question, "Please confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes;
        }
    }
}