using System.Drawing;
using System.Windows.Forms;

namespace De02_QLBanHang
{
    public partial class frmThongKeDoanhThu
    {
        private ComboBox cboLoaiHang, cboThanhToan;
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private Button btnTimKiem, btnXuatBaoCao, btnDong;
        private DataGridView dgvKetQua;
        private Label lblSoMatHang, lblDaThu, lblCongNo;

        private void InitializeComponent()
        {
            Text = "Thống kê doanh thu bán hàng - frmThongKeDoanhThu";
            Size = new Size(960, 600);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5f);

            var grpFilter = new GroupBox { Text = "Điều kiện tìm kiếm", Location = new Point(12, 10), Size = new Size(920, 105), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblLoai = new Label { Text = "Loại hàng", Location = new Point(15, 32), AutoSize = true };
            cboLoaiHang = new ComboBox { Name = "cboLoaiHang", Location = new Point(90, 29), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblTT = new Label { Text = "Trạng thái", Location = new Point(280, 32), AutoSize = true };
            cboThanhToan = new ComboBox { Name = "cboThanhToan", Location = new Point(355, 29), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblTu = new Label { Text = "Từ ngày", Location = new Point(510, 32), AutoSize = true };
            dtpTuNgay = new DateTimePicker { Name = "dtpTuNgay", Location = new Point(570, 29), Width = 135, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true };
            var lblDen = new Label { Text = "Đến", Location = new Point(715, 32), AutoSize = true };
            dtpDenNgay = new DateTimePicker { Name = "dtpDenNgay", Location = new Point(755, 29), Width = 135, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true };

            btnTimKiem = new Button { Name = "btnTimKiem", Text = "&Tìm kiếm", Location = new Point(450, 62), Size = new Size(130, 32) };
            btnXuatBaoCao = new Button { Name = "btnXuatBaoCao", Text = "&Xuất báo cáo", Location = new Point(595, 62), Size = new Size(145, 32) };
            btnDong = new Button { Name = "btnDong", Text = "Đó&ng", Location = new Point(755, 62), Size = new Size(125, 32) };

            grpFilter.Controls.AddRange(new Control[] { lblLoai, cboLoaiHang, lblTT, cboThanhToan, lblTu, dtpTuNgay, lblDen, dtpDenNgay, btnTimKiem, btnXuatBaoCao, btnDong });

            var grpResult = new GroupBox { Text = "Kết quả", Location = new Point(12, 125), Size = new Size(920, 315), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            dgvKetQua = new DataGridView { Name = "dgvKetQua", Dock = DockStyle.Fill };
            grpResult.Controls.Add(dgvKetQua);

            var grpStats = new GroupBox { Text = "Thống kê", Location = new Point(12, 448), Size = new Size(920, 92), Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            var statFont = new Font("Segoe UI", 10f, FontStyle.Bold);
            var statColor = Color.FromArgb(0, 70, 173);
            lblSoMatHang = new Label { Name = "lblSoMatHang", Text = "Tổng đơn hàng: 0", Location = new Point(25, 28), AutoSize = true, Font = statFont, ForeColor = statColor };
            lblDaThu = new Label { Name = "lblDaThu", Text = "Doanh thu đã thu: 0", Location = new Point(460, 28), AutoSize = true, Font = statFont, ForeColor = statColor };
            lblCongNo = new Label { Name = "lblCongNo", Text = "Công nợ chưa thu: 0", Location = new Point(25, 58), AutoSize = true, Font = statFont, ForeColor = statColor };
            grpStats.Controls.AddRange(new Control[] { lblSoMatHang, lblDaThu, lblCongNo });

            Controls.AddRange(new Control[] { grpFilter, grpResult, grpStats });

            Load += frmThongKeDoanhThu_Load;
            btnTimKiem.Click += btnTimKiem_Click;
            btnXuatBaoCao.Click += btnXuatBaoCao_Click;
            btnDong.Click += btnDong_Click;
        }
    }
}
