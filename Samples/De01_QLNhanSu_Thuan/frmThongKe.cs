using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Helpers;

namespace De01_QLNhanSu
{
    public partial class frmThongKe : Form
    {
        private DataTable _dtKetQua;
        private string _dieuKienLoc = "Phòng ban: Tất cả; Giới tính: Tất cả";

        public frmThongKe() => InitializeComponent();

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            DuLieu.DoCombo(cboPhongBan, "SELECT MaPB, TenPB FROM PhongBan ORDER BY TenPB", coTatCa: true);
            DuLieu.DoCombo(cboGioiTinh, "Tất cả", "Nam", "Nữ");
            TimKiem(lanDau: true);
        }

        private void btnTimKiem_Click(object sender, EventArgs e) => TimKiem(lanDau: false);

        private void TimKiem(bool lanDau)
        {
            string sql = DuLieu.SqlGoc;
            var thamSo = new List<SqlParameter>();

            if (cboPhongBan.SelectedIndex > 0 && cboPhongBan.SelectedValue != null)
            {
                sql += " AND nv.MaPB = @pb";
                thamSo.Add(DuLieu.ThamSo("@pb", cboPhongBan.SelectedValue));
            }
            if (cboGioiTinh.SelectedIndex == 1) sql += " AND nv.GioiTinh = 1";
            else if (cboGioiTinh.SelectedIndex == 2) sql += " AND nv.GioiTinh = 0";
            sql += " ORDER BY pb.TenPB, nv.MaNV";

            _dtKetQua = DuLieu.LayBang(sql, thamSo.ToArray());
            _dieuKienLoc = $"Phòng ban: {cboPhongBan.Text}; Giới tính: {cboGioiTinh.Text}";

            DuLieu.DoLuoi(dgvKetQua, _dtKetQua);
            dgvKetQua.ClearSelection();
            dgvKetQua.CurrentCell = null;

            lblSoNV.Text = $"Số nhân viên: {_dtKetQua.Rows.Count}";
            lblTongLuong.Text = $"Tổng lương: {DuLieu.Tinh(_dtKetQua, "SUM", "Luong"):N0}";
            lblHeSoMax.Text = $"Hệ số lương cao nhất: {DuLieu.Tinh(_dtKetQua, "MAX", "HeSoLuong"):0.##}";

            if (!lanDau && _dtKetQua.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy dữ liệu phù hợp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
            => frmBaoCao.MoMau(
                "CÔNG TY TNHH AN PHÁT",
                "BẢNG LƯƠNG NHÂN VIÊN",
                _dieuKienLoc,
                _dtKetQua,
                "Phòng ban",
                "TenPB",
                new[] { "Mã NV", "Họ tên", "Ngày sinh", "Hệ số lương", "Lương" },
                new[] { "MaNV", "HoTen", "NgaySinh", "HeSoLuong", "Luong" },
                this);
        // Nếu dùng tệp .rdlc tự vẽ riêng (Cách 2): frmBaoCao.Mo("rptBangLuong.rdlc", "dsBangLuong", _dtKetQua, _dieuKienLoc, this);

        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
