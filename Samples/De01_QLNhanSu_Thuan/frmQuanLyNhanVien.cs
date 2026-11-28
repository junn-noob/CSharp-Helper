using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using Helpers;

namespace De01_QLNhanSu
{
    public partial class frmQuanLyNhanVien : Form
    {
        public frmQuanLyNhanVien() => InitializeComponent();

        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            DuLieu.KetNoi("QLNhanSu");
            DuLieu.SqlGoc = @"
                SELECT nv.MaNV, nv.HoTen, CASE nv.GioiTinh WHEN 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhHT,
                       nv.NgaySinh, pb.TenPB, nv.HeSoLuong, nv.NgayVaoLam,
                       CAST(ROUND(nv.HeSoLuong * 2340000, 0) AS DECIMAL(18,0)) AS Luong,
                       nv.GioiTinh, nv.MaPB
                FROM NhanVien nv JOIN PhongBan pb ON nv.MaPB = pb.MaPB WHERE 1=1";
            DuLieu.TieuDeCot = new[]
                { "Mã NV", "Họ tên", "Giới tính", "Ngày sinh", "Phòng ban", "Hệ số lương", "Ngày vào làm", "Lương" };

            DuLieu.DoCombo(cboPhongBan, "SELECT MaPB, TenPB FROM PhongBan ORDER BY TenPB");
            NapDanhSach();
            LamMoi();
        }

        private void NapDanhSach()
            => DuLieu.DoLuoi(dgvDanhSach, DuLieu.LayBang(DuLieu.SqlGoc + " ORDER BY nv.MaNV"));

        private void LamMoi()
        {
            DuLieu.XoaTrang(this, dgvDanhSach, txtMaNV, rdoNam);
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
        }

        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            DataRowView dong = DuLieu.DongChon(dgvDanhSach);
            if (dong == null) return;

            txtMaNV.Text = dong["MaNV"].ToString();
            txtHoTen.Text = dong["HoTen"].ToString();
            DuLieu.ChonRadio(dong["GioiTinh"], rdoNam, rdoNu);
            DuLieu.DatNgay(dtpNgaySinh, dong["NgaySinh"]);
            cboPhongBan.SelectedValue = dong["MaPB"].ToString();
            txtHeSoLuong.Text = Convert.ToDouble(dong["HeSoLuong"]).ToString("0.##", CultureInfo.InvariantCulture);
            DuLieu.DatNgay(dtpNgayVaoLam, dong["NgayVaoLam"]);
            txtMaNV.ReadOnly = true;
        }

        private bool HopLe(bool kiemTraTrung, out double heSo)
        {
            heSo = 0;
            return !KiemTra.Rong(txtMaNV, "Mã nhân viên")
                && !KiemTra.TheoMau(txtMaNV, @"^NV\d{3}$", "Mã NV phải có dạng 'NV' + 3 chữ số (VD: NV008)!")
                && !(kiemTraTrung && KiemTra.TrungMa(txtMaNV, "NhanVien", "MaNV", "Mã nhân viên"))
                && !KiemTra.Rong(txtHoTen, "Họ tên")
                && !KiemTra.Rong(cboPhongBan, "Phòng ban")
                && !KiemTra.KhoangSo(txtHeSoLuong, "Hệ số lương", 2.34, 8.0, "Hệ số lương phải từ 2,34 – 8,0!", out heSo)
                && !KiemTra.DuTuoi(dtpNgaySinh, dtpNgayVaoLam, 18, "Nhân viên phải đủ 18 tuổi tính đến ngày vào làm!");
        }

        private SqlParameter[] LayThamSo(double heSo) => new[]
        {
            DuLieu.ThamSo("@m", txtMaNV.Text.Trim()),
            DuLieu.ThamSo("@ht", txtHoTen.Text.Trim()),
            DuLieu.ThamSo("@gt", rdoNam.Checked ? 1 : 0),
            DuLieu.ThamSo("@ns", DuLieu.LayNgay(dtpNgaySinh)),
            DuLieu.ThamSo("@pb", cboPhongBan.SelectedValue),
            DuLieu.ThamSo("@hs", heSo),
            DuLieu.ThamSo("@nvl", DuLieu.LayNgay(dtpNgayVaoLam))
        };

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!HopLe(true, out double hs)) return;
            if (DuLieu.ThucThi("INSERT INTO NhanVien VALUES (@m,@ht,@gt,@ns,@pb,@hs,@nvl)", LayThamSo(hs)) > 0)
            {
                MessageBox.Show("Thêm nhân viên thành công!");
                NapDanhSach();
                LamMoi();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (KiemTra.ChuaChon(txtMaNV, "sửa") || !HopLe(false, out double hs)) return;
            if (DuLieu.ThucThi("UPDATE NhanVien SET HoTen=@ht,GioiTinh=@gt,NgaySinh=@ns,MaPB=@pb,HeSoLuong=@hs,NgayVaoLam=@nvl WHERE MaNV=@m", LayThamSo(hs)) > 0)
            {
                MessageBox.Show("Cập nhật thành công!");
                NapDanhSach();
                LamMoi();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaNV.Text.Trim();
            if (KiemTra.ChuaChon(txtMaNV, "xóa") || !KiemTra.Hoi($"Bạn có chắc chắn muốn xóa nhân viên {ma} không?")) return;
            if (DuLieu.ThucThi("DELETE FROM NhanVien WHERE MaNV=@m", DuLieu.ThamSo("@m", ma)) > 0)
            {
                MessageBox.Show("Xóa thành công!");
                NapDanhSach();
                LamMoi();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => LamMoi();

        private void btnThongKe_Click(object sender, EventArgs e) => new frmThongKe().ShowDialog(this);

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (KiemTra.Hoi("Bạn có muốn thoát không?")) Application.Exit();
        }
    }
}
