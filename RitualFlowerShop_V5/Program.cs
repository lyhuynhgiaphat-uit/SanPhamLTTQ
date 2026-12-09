using System;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    /*static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }*/
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => MessageBox.Show(e.Exception.ToString());

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new RitualFlowerShop_V5.Form1());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Startup error");
            }
        }
    }
}