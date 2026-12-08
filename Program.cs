using System;
using System.Windows.Forms;

namespace FoodMenuApp
{
    internal static class Program
    {
        // يبدأ تشغيل التطبيق ويفتح النافذة الرئيسية.
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
