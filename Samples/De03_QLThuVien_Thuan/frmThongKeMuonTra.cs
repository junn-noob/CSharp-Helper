using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Helpers;

namespace De03_QLThuVien
{
    public partial class frmThongKeMuonTra : Form
    {
        private DataTable _dtKetQua;
        private string _dieuKienLoc = "Thể loại: Tất cả; Tình trạng: Tất cả";

        public frmThongKeMuonTra() => InitializeComponent();

        private void frmThongKeMuonTra_Load(object sender, EventArgs e)
        {
            DuLieu.DoCombo(cboTheLoai, "SELECT MaTL, TenTL FROM TheLoai ORDER BY TenTL", coTatCa: true);
            DuLieu.DoCombo(cboTinhTrang, "Tất cả", "Đã trả", "Chưa trả", "Đang quá hạn");
            TimKiem(lanDau: true);
        }

        private void btnTimKiem_Click(object sender, EventArgs e) => TimKiem(lanDau: false);

        private void TimKiem(bool lanDau)
        {
            string sql = DuLieu.SqlGoc;
            var thamSo = new List<SqlParameter>();

            if (cboTheLoai.SelectedIndex > 0 && cboTheLoai.SelectedValue != null)
            {
                sql += " AND pm.MaTL = @tl";
                thamSo.Add(DuLieu.ThamSo("@tl", cboTheLoai.SelectedValue));
            }
            if (cboTinhTrang.SelectedIndex == 1) sql += " AND pm.NgayThucTra IS NOT NULL";
            else if (cboTinhTrang.SelectedIndex == 2) sql += " AND pm.NgayThucTra IS NULL";
            else if (cboTinhTrang.SelectedIndex == 3) sql += " AND pm.NgayThucTra IS NULL AND CAST(GETDATE() AS DATE) > pm.HanTra";

            if (!string.IsNullOrWhiteSpace(txtTuKhoa.Text))
            {
                sql += " AND (pm.TenDocGia LIKE @kw OR pm.TenSach LIKE @kw)";
                thamSo.Add(DuLieu.ThamSo("@kw", "%" + txtTuKhoa.Text.Trim() + "%"));
            }
            sql += " ORDER BY tl.TenTL, pm.MaPM";

            _dtKetQua = DuLieu.LayBang(sql, thamSo.ToArray());
            _dieuKienLoc = $"Thể loại: {cboTheLoai.Text}; Tình trạng: {cboTinhTrang.Text}";

            DuLieu.DoLuoi(dgvKetQua, _dtKetQua);
            dgvKetQua.ClearSelection();
            dgvKetQua.CurrentCell = null;

            lblTongPhieu.Text = $"Tổng phiếu mượn: {_dtKetQua.Rows.Count}";
            lblChuaTra.Text = $"Số phiếu chưa trả: {DuLieu.Tinh(_dtKetQua, "COUNT", "MaPM", "TinhTrang <> 'Đã trả'"):N0}";
            lblTongPhat.Text = $"Tổng tiền phạt: {DuLieu.Tinh(_dtKetQua, "SUM", "TienPhat"):N0}";

            if (!lanDau && _dtKetQua.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy dữ liệu phù hợp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
            => frmBaoCao.MoMau(
                "THƯ VIỆN TRUNG TÂM",
                "THỐNG KÊ MƯỢN TRẢ SÁCH",
                _dieuKienLoc,
                _dtKetQua,
                "Thể loại",
                "TenTL",
                new[] { "Mã PM", "Độc giả", "Tình trạng", "Giá sách", "Tiền phạt" },
                new[] { "MaPM", "TenDocGia", "TinhTrang", "GiaSach", "TienPhat" },
                this,
                tongCot4: true); // Cộng tổng cả Giá sách (cột 4) và Tiền phạt (cột 5)
        // Nếu dùng tệp .rdlc tự vẽ riêng (Cách 2): frmBaoCao.Mo("rptMuonTra.rdlc", "dsMuonTra", _dtKetQua, _dieuKienLoc, this);

        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
