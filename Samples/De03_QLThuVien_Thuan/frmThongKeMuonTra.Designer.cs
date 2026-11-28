using System.Drawing;
using System.Windows.Forms;

namespace De03_QLThuVien
{
    public partial class frmThongKeMuonTra
    {
        private ComboBox cboTheLoai, cboTinhTrang;
        private TextBox txtTuKhoa;
        private Button btnTimKiem, btnXuatBaoCao, btnDong;
        private DataGridView dgvKetQua;
        private Label lblTongPhieu, lblChuaTra, lblTongPhat;

        private void InitializeComponent()
        {
            Text = "Thống kê mượn trả thư viện - frmThongKeMuonTra";
            Size = new Size(960, 600);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5f);

            var grpFilter = new GroupBox { Text = "Điều kiện tìm kiếm", Location = new Point(12, 10), Size = new Size(920, 105), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblTL = new Label { Text = "Thể loại", Location = new Point(15, 32), AutoSize = true };
            cboTheLoai = new ComboBox { Name = "cboTheLoai", Location = new Point(80, 29), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblTT = new Label { Text = "Tình trạng", Location = new Point(270, 32), AutoSize = true };
            cboTinhTrang = new ComboBox { Name = "cboTinhTrang", Location = new Point(345, 29), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblKW = new Label { Text = "Từ khóa", Location = new Point(505, 32), AutoSize = true };
            txtTuKhoa = new TextBox { Name = "txtTuKhoa", Location = new Point(570, 29), Width = 220 };

            btnTimKiem = new Button { Name = "btnTimKiem", Text = "&Tìm kiếm", Location = new Point(450, 62), Size = new Size(130, 32) };
            btnXuatBaoCao = new Button { Name = "btnXuatBaoCao", Text = "&Xuất báo cáo", Location = new Point(595, 62), Size = new Size(145, 32) };
            btnDong = new Button { Name = "btnDong", Text = "Đó&ng", Location = new Point(755, 62), Size = new Size(125, 32) };

            grpFilter.Controls.AddRange(new Control[] { lblTL, cboTheLoai, lblTT, cboTinhTrang, lblKW, txtTuKhoa, btnTimKiem, btnXuatBaoCao, btnDong });

            var grpResult = new GroupBox { Text = "Kết quả", Location = new Point(12, 125), Size = new Size(920, 315), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            dgvKetQua = new DataGridView { Name = "dgvKetQua", Dock = DockStyle.Fill };
            grpResult.Controls.Add(dgvKetQua);

            var grpStats = new GroupBox { Text = "Thống kê", Location = new Point(12, 448), Size = new Size(920, 92), Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            var statFont = new Font("Segoe UI", 10f, FontStyle.Bold);
            var statColor = Color.FromArgb(0, 70, 173);
            lblTongPhieu = new Label { Name = "lblTongPhieu", Text = "Tổng phiếu mượn: 0", Location = new Point(25, 28), AutoSize = true, Font = statFont, ForeColor = statColor };
            lblChuaTra = new Label { Name = "lblChuaTra", Text = "Số phiếu chưa trả: 0", Location = new Point(460, 28), AutoSize = true, Font = statFont, ForeColor = statColor };
            lblTongPhat = new Label { Name = "lblTongPhat", Text = "Tổng tiền phạt: 0", Location = new Point(25, 58), AutoSize = true, Font = statFont, ForeColor = statColor };
            grpStats.Controls.AddRange(new Control[] { lblTongPhieu, lblChuaTra, lblTongPhat });

            Controls.AddRange(new Control[] { grpFilter, grpResult, grpStats });

            Load += frmThongKeMuonTra_Load;
            btnTimKiem.Click += btnTimKiem_Click;
            btnXuatBaoCao.Click += btnXuatBaoCao_Click;
            btnDong.Click += btnDong_Click;
        }
    }
}
