using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Helpers;

namespace De03_QLThuVien
{
    public partial class frmQuanLyMuonSach : Form
    {
        public frmQuanLyMuonSach() => InitializeComponent();

        private void frmQuanLyMuonSach_Load(object sender, EventArgs e)
        {
            DuLieu.KetNoi("QLThuVien");
            DuLieu.SqlGoc = @"
                SELECT pm.MaPM, pm.TenDocGia, pm.TenSach, tl.TenTL, pm.NgayMuon, pm.HanTra, pm.NgayThucTra, pm.GiaSach,
                       CASE WHEN pm.NgayThucTra IS NOT NULL THEN N'Đã trả'
                            WHEN CAST(GETDATE() AS DATE) > pm.HanTra THEN N'Quá hạn'
                            ELSE N'Đang mượn' END AS TinhTrang,
                       CAST(5000 * CASE WHEN pm.NgayThucTra IS NOT NULL AND pm.NgayThucTra > pm.HanTra THEN DATEDIFF(DAY, pm.HanTra, pm.NgayThucTra)
                                        WHEN pm.NgayThucTra IS NULL AND CAST(GETDATE() AS DATE) > pm.HanTra THEN DATEDIFF(DAY, pm.HanTra, CAST(GETDATE() AS DATE))
                                        ELSE 0 END AS DECIMAL(18,0)) AS TienPhat,
                       pm.MaTL
                FROM PhieuMuon pm JOIN TheLoai tl ON pm.MaTL = tl.MaTL WHERE 1=1";
            DuLieu.TieuDeCot = new[]
                { "Mã PM", "Độc giả", "Tên sách", "Thể loại", "Ngày mượn", "Hạn trả", "Ngày thực trả", "Giá sách", "Tình trạng", "Tiền phạt" };

            DuLieu.DoCombo(cboTheLoai, "SELECT MaTL, TenTL FROM TheLoai ORDER BY TenTL");
            NapDanhSach();
            LamMoi();
        }

        private void NapDanhSach()
            => DuLieu.DoLuoi(dgvDanhSach, DuLieu.LayBang(DuLieu.SqlGoc + " ORDER BY pm.MaPM"));

        private void LamMoi()
        {
            DuLieu.XoaTrang(this, dgvDanhSach, txtMaPM);
            dtpHanTra.Value = DateTime.Today.AddDays(14);
        }

        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            DataRowView dong = DuLieu.DongChon(dgvDanhSach);
            if (dong == null) return;

            txtMaPM.Text = dong["MaPM"].ToString();
            txtTenDocGia.Text = dong["TenDocGia"].ToString();
            txtTenSach.Text = dong["TenSach"].ToString();
            cboTheLoai.SelectedValue = dong["MaTL"].ToString();
            DuLieu.DatNgay(dtpNgayMuon, dong["NgayMuon"]);
            DuLieu.DatNgay(dtpHanTra, dong["HanTra"]);
            DuLieu.DatNgay(dtpNgayThucTra, dong["NgayThucTra"]); // Cột DATE NULL: tự bỏ tick nếu chưa trả
            txtGiaSach.Text = Convert.ToDecimal(dong["GiaSach"]).ToString("0");
            txtMaPM.ReadOnly = true;
        }

        private bool HopLe(bool kiemTraTrung, out double giaSach)
        {
            giaSach = 0;
            return !KiemTra.Rong(txtMaPM, "Mã phiếu mượn")
                && !KiemTra.TheoMau(txtMaPM, @"^PM\d{3}$", "Mã phiếu mượn phải có dạng 'PM' + 3 chữ số (VD: PM006)!")
                && !(kiemTraTrung && KiemTra.TrungMa(txtMaPM, "PhieuMuon", "MaPM", "Mã phiếu mượn"))
                && !KiemTra.Rong(txtTenDocGia, "Tên độc giả")
                && !KiemTra.Rong(txtTenSach, "Tên sách")
                && !KiemTra.Rong(cboTheLoai, "Thể loại")
                && !KiemTra.BaoLoi(dtpHanTra.Value.Date < dtpNgayMuon.Value.Date, "Hạn trả phải lớn hơn hoặc bằng ngày mượn!", dtpHanTra)
                && !KiemTra.BaoLoi(dtpNgayThucTra.Checked && dtpNgayThucTra.Value.Date < dtpNgayMuon.Value.Date, "Ngày thực trả không được trước ngày mượn!", dtpNgayThucTra)
                && !KiemTra.KhoangSo(txtGiaSach, "Giá sách", 10000, 5000000, "Giá sách phải từ 10.000 đến 5.000.000!", out giaSach);
        }

        private SqlParameter[] LayThamSo(double giaSach) => new[]
        {
            DuLieu.ThamSo("@m", txtMaPM.Text.Trim()),
            DuLieu.ThamSo("@dg", txtTenDocGia.Text.Trim()),
            DuLieu.ThamSo("@ts", txtTenSach.Text.Trim()),
            DuLieu.ThamSo("@tl", cboTheLoai.SelectedValue),
            DuLieu.ThamSo("@nm", DuLieu.LayNgay(dtpNgayMuon)),
            DuLieu.ThamSo("@ht", DuLieu.LayNgay(dtpHanTra)),
            DuLieu.ThamSo("@nt", DuLieu.LayNgay(dtpNgayThucTra)), // Trả về null -> DBNull.Value khi chưa tick
            DuLieu.ThamSo("@gs", (decimal)giaSach)
        };

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!HopLe(true, out double gs)) return;
            if (DuLieu.ThucThi("INSERT INTO PhieuMuon VALUES (@m,@dg,@ts,@tl,@nm,@ht,@nt,@gs)", LayThamSo(gs)) > 0)
            {
                MessageBox.Show("Thêm phiếu mượn thành công!");
                NapDanhSach();
                LamMoi();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (KiemTra.ChuaChon(txtMaPM, "sửa") || !HopLe(false, out double gs)) return;
            if (DuLieu.ThucThi("UPDATE PhieuMuon SET TenDocGia=@dg,TenSach=@ts,MaTL=@tl,NgayMuon=@nm,HanTra=@ht,NgayThucTra=@nt,GiaSach=@gs WHERE MaPM=@m", LayThamSo(gs)) > 0)
            {
                MessageBox.Show("Cập nhật thành công!");
                NapDanhSach();
                LamMoi();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaPM.Text.Trim();
            if (KiemTra.ChuaChon(txtMaPM, "xóa") || !KiemTra.Hoi($"Bạn có chắc chắn muốn xóa phiếu mượn {ma} không?")) return;
            if (DuLieu.ThucThi("DELETE FROM PhieuMuon WHERE MaPM=@m", DuLieu.ThamSo("@m", ma)) > 0)
            {
                MessageBox.Show("Xóa thành công!");
                NapDanhSach();
                LamMoi();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => LamMoi();

        private void btnThongKe_Click(object sender, EventArgs e) => new frmThongKeMuonTra().ShowDialog(this);

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (KiemTra.Hoi("Bạn có muốn thoát không?")) Application.Exit();
        }
    }
}
