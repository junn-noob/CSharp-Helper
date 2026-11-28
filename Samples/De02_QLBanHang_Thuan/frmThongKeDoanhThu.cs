using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Helpers;

namespace De02_QLBanHang
{
    public partial class frmThongKeDoanhThu : Form
    {
        private DataTable _dtKetQua;
        private string _dieuKienLoc = "Loại hàng: Tất cả; Trạng thái: Tất cả";

        public frmThongKeDoanhThu() => InitializeComponent();

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            DuLieu.DoCombo(cboLoaiHang, "SELECT MaLoai, TenLoai FROM LoaiHang ORDER BY TenLoai", coTatCa: true);
            DuLieu.DoCombo(cboThanhToan, "Tất cả", "Đã thanh toán", "Công nợ");
            dtpTuNgay.Checked = false;
            dtpDenNgay.Checked = false;
            TimKiem(lanDau: true);
        }

        private void btnTimKiem_Click(object sender, EventArgs e) => TimKiem(lanDau: false);

        private void TimKiem(bool lanDau)
        {
            string sql = DuLieu.SqlGoc;
            var thamSo = new List<SqlParameter>();

            if (cboLoaiHang.SelectedIndex > 0 && cboLoaiHang.SelectedValue != null)
            {
                sql += " AND mh.MaLoai = @ml";
                thamSo.Add(DuLieu.ThamSo("@ml", cboLoaiHang.SelectedValue));
            }
            if (cboThanhToan.SelectedIndex == 1) sql += " AND mh.DaThanhToan = 1";
            else if (cboThanhToan.SelectedIndex == 2) sql += " AND mh.DaThanhToan = 0";
            if (dtpTuNgay.Checked)
            {
                sql += " AND mh.NgayBan >= @tu";
                thamSo.Add(DuLieu.ThamSo("@tu", DuLieu.LayNgay(dtpTuNgay)));
            }
            if (dtpDenNgay.Checked)
            {
                sql += " AND mh.NgayBan <= @den";
                thamSo.Add(DuLieu.ThamSo("@den", DuLieu.LayNgay(dtpDenNgay)));
            }
            sql += " ORDER BY lh.TenLoai, mh.MaHang";

            _dtKetQua = DuLieu.LayBang(sql, thamSo.ToArray());
            _dieuKienLoc = $"Loại hàng: {cboLoaiHang.Text}; Trạng thái: {cboThanhToan.Text}";

            DuLieu.DoLuoi(dgvKetQua, _dtKetQua);
            dgvKetQua.ClearSelection();
            dgvKetQua.CurrentCell = null;

            lblSoMatHang.Text = $"Tổng đơn hàng: {_dtKetQua.Rows.Count}";
            lblDaThu.Text = $"Doanh thu đã thu: {DuLieu.Tinh(_dtKetQua, "SUM", "TongThanhToan", "DaThanhToan = True"):N0}";
            lblCongNo.Text = $"Công nợ chưa thu: {DuLieu.Tinh(_dtKetQua, "SUM", "TongThanhToan", "DaThanhToan = False"):N0}";

            if (!lanDau && _dtKetQua.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy dữ liệu phù hợp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
            => frmBaoCao.MoMau(
                "SIÊU THỊ BÁN HÀNG ABC",
                "BÁO CÁO DOANH THU BÁN HÀNG",
                _dieuKienLoc,
                _dtKetQua,
                "Loại hàng",
                "TenLoai",
                DuLieu.TieuDeCot, // In đầy đủ 10 cột từ DuLieu.SqlGoc (tự xoay A4 ngang)
                null,
                this,
                "SoLuongBan", "TongThanhToan"); // Cộng tổng SL bán và Tổng thanh toán
        // Nếu dùng tệp .rdlc tự vẽ riêng (Cách 2): frmBaoCao.Mo("rptDoanhThu.rdlc", "dsDoanhThu", _dtKetQua, _dieuKienLoc, this);

        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
