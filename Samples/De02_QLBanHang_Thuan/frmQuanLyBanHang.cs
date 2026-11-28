using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using Helpers;

namespace De02_QLBanHang
{
    public partial class frmQuanLyBanHang : Form
    {
        public frmQuanLyBanHang() => InitializeComponent();

        private void frmQuanLyBanHang_Load(object sender, EventArgs e)
        {
            DuLieu.KetNoi("QLBanHang");
            DuLieu.SqlGoc = @"
                SELECT mh.MaHang, mh.TenHang, lh.TenLoai, mh.DonGia, mh.SoLuongBan,
                       mh.GiamGiaPhanTram, lh.TyLeThueVAT, mh.NgayBan,
                       CASE mh.DaThanhToan WHEN 1 THEN N'Đã thanh toán' ELSE N'Công nợ' END AS TrangThaiHT,
                       CAST(ROUND(mh.DonGia * mh.SoLuongBan * (1 - mh.GiamGiaPhanTram / 100.0) * (1 + lh.TyLeThueVAT / 100.0), 0) AS DECIMAL(18,0)) AS TongThanhToan,
                       mh.MaLoai, mh.DaThanhToan
                FROM MatHang mh JOIN LoaiHang lh ON mh.MaLoai = lh.MaLoai WHERE 1=1";
            DuLieu.TieuDeCot = new[]
                { "Mã hàng", "Tên mặt hàng", "Loại hàng", "Đơn giá", "SL bán", "Giảm (%)", "VAT (%)", "Ngày bán", "Trạng thái", "Tổng thanh toán" };

            DuLieu.DoCombo(cboLoaiHang, "SELECT MaLoai, TenLoai FROM LoaiHang ORDER BY TenLoai");
            NapDanhSach();
            LamMoi();
        }

        private void NapDanhSach()
            => DuLieu.DoLuoi(dgvDanhSach, DuLieu.LayBang(DuLieu.SqlGoc + " ORDER BY mh.MaHang"));

        private void LamMoi()
        {
            DuLieu.XoaTrang(this, dgvDanhSach, txtMaHang, chkDaThanhToan);
            txtGiamGia.Text = "0";
        }

        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            DataRowView dong = DuLieu.DongChon(dgvDanhSach);
            if (dong == null) return;

            txtMaHang.Text = dong["MaHang"].ToString();
            txtTenHang.Text = dong["TenHang"].ToString();
            cboLoaiHang.SelectedValue = dong["MaLoai"].ToString();
            txtDonGia.Text = Convert.ToDecimal(dong["DonGia"]).ToString("0");
            txtSoLuongBan.Text = dong["SoLuongBan"].ToString();
            txtGiamGia.Text = Convert.ToDouble(dong["GiamGiaPhanTram"]).ToString("0.##", CultureInfo.InvariantCulture);
            DuLieu.DatNgay(dtpNgayBan, dong["NgayBan"]);
            chkDaThanhToan.Checked = Convert.ToBoolean(dong["DaThanhToan"]);
            txtMaHang.ReadOnly = true;
        }

        private bool HopLe(bool kiemTraTrung, out double donGia, out int soLuong, out double giamGia)
        {
            donGia = 0; soLuong = 0; giamGia = 0;
            return !KiemTra.Rong(txtMaHang, "Mã mặt hàng")
                && !KiemTra.TheoMau(txtMaHang, @"^MH\d{3}$", "Mã hàng phải có dạng 'MH' + 3 chữ số (VD: MH006)!")
                && !(kiemTraTrung && KiemTra.TrungMa(txtMaHang, "MatHang", "MaHang", "Mã mặt hàng"))
                && !KiemTra.Rong(txtTenHang, "Tên mặt hàng")
                && !KiemTra.Rong(cboLoaiHang, "Loại hàng")
                && !KiemTra.KhoangSo(txtDonGia, "Đơn giá", 10000, 500000000, "Đơn giá phải từ 10.000 đến 500.000.000!", out donGia)
                && !KiemTra.SoNguyen(txtSoLuongBan, "Số lượng bán", 1, 10000, "Số lượng bán phải là số nguyên từ 1 đến 10.000!", out soLuong)
                && !KiemTra.KhoangSo(txtGiamGia, "Giảm giá (%)", 0, 50, "Giảm giá phải từ 0% đến 50%!", out giamGia)
                && !KiemTra.BaoLoi(dtpNgayBan.Value.Date > DateTime.Today, "Ngày bán không được vượt quá ngày hiện tại!", dtpNgayBan);
        }

        private SqlParameter[] LayThamSo(double donGia, int soLuong, double giamGia) => new[]
        {
            DuLieu.ThamSo("@m", txtMaHang.Text.Trim()),
            DuLieu.ThamSo("@th", txtTenHang.Text.Trim()),
            DuLieu.ThamSo("@ml", cboLoaiHang.SelectedValue),
            DuLieu.ThamSo("@dg", (decimal)donGia),
            DuLieu.ThamSo("@sl", soLuong),
            DuLieu.ThamSo("@gg", giamGia),
            DuLieu.ThamSo("@nb", DuLieu.LayNgay(dtpNgayBan)),
            DuLieu.ThamSo("@tt", chkDaThanhToan.Checked)
        };

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!HopLe(true, out double dg, out int sl, out double gg)) return;
            if (DuLieu.ThucThi("INSERT INTO MatHang VALUES (@m,@th,@ml,@dg,@sl,@gg,@nb,@tt)", LayThamSo(dg, sl, gg)) > 0)
            {
                MessageBox.Show("Thêm mặt hàng thành công!");
                NapDanhSach();
                LamMoi();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (KiemTra.ChuaChon(txtMaHang, "sửa") || !HopLe(false, out double dg, out int sl, out double gg)) return;
            if (DuLieu.ThucThi("UPDATE MatHang SET TenHang=@th,MaLoai=@ml,DonGia=@dg,SoLuongBan=@sl,GiamGiaPhanTram=@gg,NgayBan=@nb,DaThanhToan=@tt WHERE MaHang=@m", LayThamSo(dg, sl, gg)) > 0)
            {
                MessageBox.Show("Cập nhật thành công!");
                NapDanhSach();
                LamMoi();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaHang.Text.Trim();
            if (KiemTra.ChuaChon(txtMaHang, "xóa") || !KiemTra.Hoi($"Bạn có chắc chắn muốn xóa mặt hàng {ma} không?")) return;
            if (DuLieu.ThucThi("DELETE FROM MatHang WHERE MaHang=@m", DuLieu.ThamSo("@m", ma)) > 0)
            {
                MessageBox.Show("Xóa thành công!");
                NapDanhSach();
                LamMoi();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => LamMoi();

        private void btnThongKe_Click(object sender, EventArgs e) => new frmThongKeDoanhThu().ShowDialog(this);

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (KiemTra.Hoi("Bạn có muốn thoát không?")) Application.Exit();
        }
    }
}
