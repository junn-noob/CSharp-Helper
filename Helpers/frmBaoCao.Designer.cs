using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Helpers
{
    public partial class frmBaoCao
    {
        private System.ComponentModel.IContainer components = null;
        private ReportViewer reportViewer1;
        private Button btnXuatPDF, btnXuatExcel, btnXuatWord;
        private FlowLayoutPanel pnlTop;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.FlowLayoutPanel();
            this.btnXuatWord = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnXuatPDF = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();

            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlTop.Height = 38;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.pnlTop.Controls.Add(this.btnXuatWord);
            this.pnlTop.Controls.Add(this.btnXuatExcel);
            this.pnlTop.Controls.Add(this.btnXuatPDF);

            this.btnXuatWord.Name = "btnXuatWord";
            this.btnXuatWord.Text = "Xuất &Word";
            this.btnXuatWord.Width = 100;
            this.btnXuatWord.Height = 28;
            this.btnXuatWord.Click += new System.EventHandler(this.btnXuatWord_Click);

            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Text = "Xuất &Excel";
            this.btnXuatExcel.Width = 100;
            this.btnXuatExcel.Height = 28;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);

            this.btnXuatPDF.Name = "btnXuatPDF";
            this.btnXuatPDF.Text = "Xuất &PDF";
            this.btnXuatPDF.Width = 100;
            this.btnXuatPDF.Height = 28;
            this.btnXuatPDF.Click += new System.EventHandler(this.btnXuatPDF_Click);

            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ReportExport += new Microsoft.Reporting.WinForms.ExportEventHandler(this.reportViewer1_ReportExport);

            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmBaoCao";
            this.Size = new System.Drawing.Size(1020, 680);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo cáo thống kê";
            this.Load += new System.EventHandler(this.frmBaoCao_Load);
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
