using System.Drawing;
using System.Windows.Forms;

namespace De02_QLBanHang
{
    public partial class frmQuanLyBanHang
    {
        private TextBox txtMaHang, txtTenHang, txtDonGia, txtSoLuongBan, txtGiamGia;
        private ComboBox cboLoaiHang;
        private DateTimePicker dtpNgayBan;
        private CheckBox chkDaThanhToan;
        private DataGridView dgvDanhSach;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnThongKe, btnThoat;

        private void InitializeComponent()
        {
            Text = "Quản lý bán hàng & Thuế VAT - frmQuanLyBanHang";
            Size = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            var grpInfo = new GroupBox { Text = "Thông tin mặt hàng", Location = new Point(12, 10), Size = new Size(940, 235), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblMa = new Label { Text = "Mã hàng", Location = new Point(20, 32), AutoSize = true };
            txtMaHang = new TextBox { Name = "txtMaHang", Location = new Point(135, 29), Width = 170 };
            var lblTen = new Label { Text = "Tên mặt hàng", Location = new Point(20, 68), AutoSize = true };
            txtTenHang = new TextBox { Name = "txtTenHang", Location = new Point(135, 65), Width = 250 };
            var lblLoai = new Label { Text = "Loại hàng", Location = new Point(20, 104), AutoSize = true };
            cboLoaiHang = new ComboBox { Name = "cboLoaiHang", Location = new Point(135, 101), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblNgay = new Label { Text = "Ngày bán", Location = new Point(20, 140), AutoSize = true };
            dtpNgayBan = new DateTimePicker { Name = "dtpNgayBan", Location = new Point(135, 137), Width = 170, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };

            var lblGia = new Label { Text = "Đơn giá", Location = new Point(470, 32), AutoSize = true };
            txtDonGia = new TextBox { Name = "txtDonGia", Location = new Point(595, 29), Width = 170 };
            var lblSL = new Label { Text = "Số lượng bán", Location = new Point(470, 68), AutoSize = true };
            txtSoLuongBan = new TextBox { Name = "txtSoLuongBan", Location = new Point(595, 65), Width = 170 };
            var lblGG = new Label { Text = "Giảm giá (%)", Location = new Point(470, 104), AutoSize = true };
            txtGiamGia = new TextBox { Name = "txtGiamGia", Location = new Point(595, 101), Width = 170 };
            chkDaThanhToan = new CheckBox { Name = "chkDaThanhToan", Text = "Đã thanh toán (bỏ tích = Công nợ)", Location = new Point(595, 139), AutoSize = true, Checked = true };

            btnThem = new Button { Name = "btnThem", Text = "&Thêm", Location = new Point(55, 185), Size = new Size(125, 32) };
            btnSua = new Button { Name = "btnSua", Text = "&Sửa", Location = new Point(195, 185), Size = new Size(125, 32) };
            btnXoa = new Button { Name = "btnXoa", Text = "&Xóa", Location = new Point(335, 185), Size = new Size(125, 32) };
            btnLamMoi = new Button { Name = "btnLamMoi", Text = "&Làm mới", Location = new Point(475, 185), Size = new Size(125, 32) };
            btnThongKe = new Button { Name = "btnThongKe", Text = "Thống &kê", Location = new Point(615, 185), Size = new Size(125, 32) };
            btnThoat = new Button { Name = "btnThoat", Text = "T&hoát", Location = new Point(755, 185), Size = new Size(125, 32) };

            grpInfo.Controls.AddRange(new Control[]
            {
                lblMa, txtMaHang, lblTen, txtTenHang, lblLoai, cboLoaiHang, lblNgay, dtpNgayBan,
                lblGia, txtDonGia, lblSL, txtSoLuongBan, lblGG, txtGiamGia, chkDaThanhToan,
                btnThem, btnSua, btnXoa, btnLamMoi, btnThongKe, btnThoat
            });

            var grpList = new GroupBox { Text = "Danh sách mặt hàng", Location = new Point(12, 255), Size = new Size(940, 315), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            dgvDanhSach = new DataGridView { Name = "dgvDanhSach", Dock = DockStyle.Fill };
            grpList.Controls.Add(dgvDanhSach);

            Controls.AddRange(new Control[] { grpInfo, grpList });

            Load += frmQuanLyBanHang_Load;
            dgvDanhSach.SelectionChanged += dgvDanhSach_SelectionChanged;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnThongKe.Click += btnThongKe_Click;
            btnThoat.Click += btnThoat_Click;
        }
    }
}
