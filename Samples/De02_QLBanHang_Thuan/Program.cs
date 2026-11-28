using System;
using System.Windows.Forms;

namespace De02_QLBanHang
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmQuanLyBanHang());
        }
    }
}
