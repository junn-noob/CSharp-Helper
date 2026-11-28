using System;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Helpers
{
    public static class KiemTra
    {
        public static bool BaoLoi(bool biSai, string thongBao, Control oNhap = null)
        {
            if (!biSai) return false;
            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oNhap?.Focus();
            return true;
        }

        public static bool Rong(Control oNhap, string tenTruong)
        {
            if (oNhap is ComboBox cbo)
            {
                bool thieu = cbo.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cbo.Text)
                             || (cbo.DataSource != null && (cbo.SelectedValue == null || cbo.SelectedValue == DBNull.Value
                                                            || string.IsNullOrWhiteSpace(cbo.SelectedValue.ToString())));
                return BaoLoi(thieu, $"Vui lòng chọn {tenTruong}!", cbo);
            }
            return BaoLoi(string.IsNullOrWhiteSpace(oNhap.Text), $"Vui lòng nhập {tenTruong}!", oNhap);
        }

        public static bool TheoMau(Control oNhap, string bieuThuc, string thongBao)
            => BaoLoi(!Regex.IsMatch(oNhap.Text.Trim(), bieuThuc), thongBao, oNhap);

        public static bool TrungMa(Control oMa, string bang, string cotMa, string tenTruong,
            string cotLoaiTru = null, string giaTriLoaiTru = null)
        {
            string sql = $"SELECT 1 FROM {bang} WHERE {cotMa} = @ma" + (cotLoaiTru != null ? $" AND {cotLoaiTru} <> @tru" : "");
            DataTable dt = cotLoaiTru != null
                ? DuLieu.LayBang(sql, DuLieu.ThamSo("@ma", oMa.Text.Trim()), DuLieu.ThamSo("@tru", giaTriLoaiTru))
                : DuLieu.LayBang(sql, DuLieu.ThamSo("@ma", oMa.Text.Trim()));
            return BaoLoi(dt.Rows.Count > 0, $"{tenTruong} đã tồn tại!", oMa);
        }

        public static bool KhoangSo(Control oNhap, string tenTruong, double nhoNhat, double lonNhat, string thongBao, out double ketQua)
        {
            ketQua = 0;
            if (Rong(oNhap, tenTruong)) return true;
            string chuoiSo = oNhap.Text.Trim().Replace(',', '.');
            return BaoLoi(!double.TryParse(chuoiSo, NumberStyles.Float, CultureInfo.InvariantCulture, out ketQua)
                          || !(ketQua >= nhoNhat && ketQua <= lonNhat), thongBao, oNhap);
        }

        public static bool SoNguyen(Control oNhap, string tenTruong, int nhoNhat, int lonNhat, string thongBao, out int ketQua)
        {
            ketQua = 0;
            if (Rong(oNhap, tenTruong)) return true;
            return BaoLoi(!int.TryParse(oNhap.Text.Trim(), out ketQua) || ketQua < nhoNhat || ketQua > lonNhat, thongBao, oNhap);
        }

        public static bool DuTuoi(DateTimePicker dtpNgaySinh, DateTimePicker dtpNgayMoc, int tuoiToiThieu, string thongBao)
            => BaoLoi(dtpNgayMoc.Value.Date < dtpNgaySinh.Value.Date.AddYears(tuoiToiThieu), thongBao, dtpNgaySinh);

        public static bool ChuaChon(TextBox txtMa, string thaoTac)
            => BaoLoi(!txtMa.ReadOnly || string.IsNullOrWhiteSpace(txtMa.Text), $"Vui lòng chọn một dòng để {thaoTac}!");

        public static bool Hoi(string cauHoi)
            => MessageBox.Show(cauHoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
