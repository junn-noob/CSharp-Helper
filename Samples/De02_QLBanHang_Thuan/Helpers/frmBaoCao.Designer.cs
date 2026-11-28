using System.Drawing;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Helpers
{
    public partial class frmBaoCao
    {
        private ReportViewer reportViewer1;
        private Button btnXuatPDF, btnXuatExcel, btnXuatWord;

        private void InitializeComponent()
        {
            Text = "Báo cáo thống kê";
            Size = new Size(1020, 680);
            StartPosition = FormStartPosition.CenterParent;

            var pnlTop = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 38,
                Padding = new Padding(8, 4, 8, 4),
                FlowDirection = FlowDirection.RightToLeft
            };
            btnXuatWord = new Button { Text = "Xuất &Word", Width = 100, Height = 28 };
            btnXuatExcel = new Button { Text = "Xuất &Excel", Width = 100, Height = 28 };
            btnXuatPDF = new Button { Text = "Xuất &PDF", Width = 100, Height = 28 };
            btnXuatPDF.Click += (s, e) => XuatTep("PDF", "PDF (*.pdf)|*.pdf", "BaoCao.pdf");
            btnXuatExcel.Click += (s, e) => XuatTep("EXCELOPENXML", "Excel (*.xlsx)|*.xlsx", "BaoCao.xlsx");
            btnXuatWord.Click += (s, e) => XuatTep("WORDOPENXML", "Word (*.docx)|*.docx", "BaoCao.docx");
            pnlTop.Controls.AddRange(new Control[] { btnXuatWord, btnXuatExcel, btnXuatPDF });

            reportViewer1 = new ReportViewer { Name = "reportViewer1", Dock = DockStyle.Fill };
            Controls.Add(reportViewer1);
            Controls.Add(pnlTop);

            Load += frmBaoCao_Load;
        }
    }
}
