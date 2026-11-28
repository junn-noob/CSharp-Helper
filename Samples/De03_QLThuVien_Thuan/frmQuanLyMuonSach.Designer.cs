using System.Drawing;
using System.Windows.Forms;

namespace De03_QLThuVien
{
    public partial class frmQuanLyMuonSach
    {
        private TextBox txtMaPM, txtTenDocGia, txtTenSach, txtGiaSach;
        private ComboBox cboTheLoai;
        private DateTimePicker dtpNgayMuon, dtpHanTra, dtpNgayThucTra;
        private DataGridView dgvDanhSach;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnThongKe, btnThoat;

        private void InitializeComponent()
        {
            Text = "Quản lý mượn trả thư viện - frmQuanLyMuonSach";
            Size = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            var grpInfo = new GroupBox { Text = "Thông tin phiếu mượn", Location = new Point(12, 10), Size = new Size(940, 235), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblMa = new Label { Text = "Mã phiếu", Location = new Point(20, 32), AutoSize = true };
            txtMaPM = new TextBox { Name = "txtMaPM", Location = new Point(135, 29), Width = 170 };
            var lblDG = new Label { Text = "Tên độc giả", Location = new Point(20, 68), AutoSize = true };
            txtTenDocGia = new TextBox { Name = "txtTenDocGia", Location = new Point(135, 65), Width = 250 };
            var lblSach = new Label { Text = "Tên sách", Location = new Point(20, 104), AutoSize = true };
            txtTenSach = new TextBox { Name = "txtTenSach", Location = new Point(135, 101), Width = 250 };
            var lblTL = new Label { Text = "Thể loại", Location = new Point(20, 140), AutoSize = true };
            cboTheLoai = new ComboBox { Name = "cboTheLoai", Location = new Point(135, 137), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblNM = new Label { Text = "Ngày mượn", Location = new Point(470, 32), AutoSize = true };
            dtpNgayMuon = new DateTimePicker { Name = "dtpNgayMuon", Location = new Point(595, 29), Width = 170, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
            var lblHT = new Label { Text = "Hạn trả", Location = new Point(470, 68), AutoSize = true };
            dtpHanTra = new DateTimePicker { Name = "dtpHanTra", Location = new Point(595, 65), Width = 170, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
            var lblNT = new Label { Text = "Ngày thực trả", Location = new Point(470, 104), AutoSize = true };
            dtpNgayThucTra = new DateTimePicker { Name = "dtpNgayThucTra", Location = new Point(595, 101), Width = 170, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true };
            var lblGS = new Label { Text = "Giá sách", Location = new Point(470, 140), AutoSize = true };
            txtGiaSach = new TextBox { Name = "txtGiaSach", Location = new Point(595, 137), Width = 170 };

            btnThem = new Button { Name = "btnThem", Text = "&Thêm", Location = new Point(55, 185), Size = new Size(125, 32) };
            btnSua = new Button { Name = "btnSua", Text = "&Sửa", Location = new Point(195, 185), Size = new Size(125, 32) };
            btnXoa = new Button { Name = "btnXoa", Text = "&Xóa", Location = new Point(335, 185), Size = new Size(125, 32) };
            btnLamMoi = new Button { Name = "btnLamMoi", Text = "&Làm mới", Location = new Point(475, 185), Size = new Size(125, 32) };
            btnThongKe = new Button { Name = "btnThongKe", Text = "Thống &kê", Location = new Point(615, 185), Size = new Size(125, 32) };
            btnThoat = new Button { Name = "btnThoat", Text = "T&hoát", Location = new Point(755, 185), Size = new Size(125, 32) };

            grpInfo.Controls.AddRange(new Control[]
            {
                lblMa, txtMaPM, lblDG, txtTenDocGia, lblSach, txtTenSach, lblTL, cboTheLoai,
                lblNM, dtpNgayMuon, lblHT, dtpHanTra, lblNT, dtpNgayThucTra, lblGS, txtGiaSach,
                btnThem, btnSua, btnXoa, btnLamMoi, btnThongKe, btnThoat
            });

            var grpList = new GroupBox { Text = "Danh sách phiếu mượn", Location = new Point(12, 255), Size = new Size(940, 315), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            dgvDanhSach = new DataGridView { Name = "dgvDanhSach", Dock = DockStyle.Fill };
            grpList.Controls.Add(dgvDanhSach);

            Controls.AddRange(new Control[] { grpInfo, grpList });

            Load += frmQuanLyMuonSach_Load;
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
