using System;
using System.Windows.Forms;

namespace De03_QLThuVien
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmQuanLyMuonSach());
        }
    }
}
