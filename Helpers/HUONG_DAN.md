# HƯỚNG DẪN LÀM ĐỀ WINFORMS + SQL SERVER VỚI `Helpers` (TỪ A–Z)

> **Nguyên tắc:** Mọi đề chỉ khác nhau **tên bảng, câu SQL và vài ô nhập** — toàn bộ quy trình **4 bước dưới đây giống nhau 100%**. Đề mẫu đã làm sẵn để đối chiếu: [Đề 01 Nhân sự](../Samples/De01_QLNhanSu_Thuan/frmQuanLyNhanVien.cs) · [Đề 02 Bán hàng](../Samples/De02_QLBanHang_Thuan/frmQuanLyBanHang.cs) · [Đề 03 Thư viện](../Samples/De03_QLThuVien_Thuan/frmQuanLyMuonSach.cs).

---

## BƯỚC 1: Cài `Helpers` vào project (làm 1 lần — 1 phút)

1. Tạo project **Windows Forms App (.NET Framework 4.7.2)**. Chạy file `.sql` của đề trên SQL Server.
2. Copy thư mục **`Helpers/`** (gồm 5 file: `DuLieu.cs`, `KiemTra.cs`, `frmBaoCao.cs`, `frmBaoCao.Designer.cs`, `rptMauChung.rdlc`) dán vào cạnh file `.csproj`.
3. Trong **Solution Explorer**, bật nút **Show All Files** -> chuột phải `Helpers` -> **Include In Project**.
4. Chọn `Helpers\rptMauChung.rdlc` -> bấm `F4` -> chỉnh **Build Action = `Content`**, **Copy to Output Directory = `Copy if newer`**.
5. Vào **Manage NuGet Packages** (tab Browse, bỏ *Include prerelease*) cài 2 gói:
   - `Microsoft.ReportingServices.ReportViewerControl.Winforms`
   - `Microsoft.SqlServer.Types`
6. Trên đầu code `Form1.cs` & `Form2.cs`, thêm: **`using Helpers;`** *(không cần sửa gì bên trong `Helpers/`)*.

---

## BƯỚC 2: Kéo giao diện Form 1 & Form 2

### Quy đổi nhanh từ bảng `.sql` -> Control WinForms
| Cột trong SQL | Kéo Control | Đặt `(Name)` | Chỉnh thêm ở `F4 (Properties)` |
| :--- | :--- | :--- | :--- |
| Chữ / Số (`NVARCHAR`, `INT`, `DECIMAL`) | `TextBox` | `txtMa...`, `txtHoTen...` | Mặc định |
| Khóa ngoại (`MaPB`, `MaLoai`...) hoặc 3+ mục | `ComboBox` | `cboPhongBan...` | `DropDownStyle = DropDownList` |
| Cột 2 giá trị (`BIT`: Nam/Nữ, Đã thu/Chưa) | 2 `RadioButton` hoặc `CheckBox` | `rdoNam`/`rdoNu`, `chk...` | Bật 1 `RadioButton` `Checked = True` |
| Ngày (`DATE`) | `DateTimePicker` | `dtpNgay...` | `Format = Custom`, `CustomFormat = dd/MM/yyyy` (nếu cho `NULL` bật thêm `ShowCheckBox = True`) |
| Bảng danh sách | `DataGridView` | `dgvDanhSach` | Đặt trong `GroupBox` dưới, `Dock = Fill` |

- **Gắn sự kiện (Events):** Double-click nền Form (`Load`), double-click các nút (`Thêm`, `Sửa`, `Xóa`, `Làm mới`, `Thống kê`, `Thoát`, `Tìm kiếm`, `Xuất báo cáo`), và ở bảng Events (Tia Sét) của `dgvDanhSach` chọn **`SelectionChanged`**.

---

## BƯỚC 3: Code Form 1 (Copy khung, sửa phần in đậm theo đề)

```csharp
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using Helpers;

public partial class Form1 : Form
{
    public Form1() => InitializeComponent();

    private void Form1_Load(object sender, EventArgs e)
    {
        DuLieu.KetNoi("TenCSDL"); // Mặc định (localdb)\MSSQLLocalDB; nếu Express truyền thêm @".\SQLEXPRESS"
        DuLieu.SqlGoc = @"SELECT a.Ma, a.Ten, a.Ngay, b.TenLoai, a.GiaTri,
                                 CAST(ROUND(a.GiaTri * 1.1, 0) AS DECIMAL(18,0)) AS ThanhTien,
                                 a.MaLoai, a.GioiTinh
                          FROM BangChinh a JOIN BangLoai b ON a.MaLoai = b.MaLoai WHERE 1=1";
        // Cột ẩn (MaLoai, GioiTinh) để CUỐI câu SELECT và KHÔNG ghi vào TieuDeCot -> lưới tự ẩn!
        DuLieu.TieuDeCot = new[] { "Mã", "Tên", "Ngày", "Loại", "Giá trị", "Thành tiền" };

        DuLieu.DoCombo(cboLoai, "SELECT MaLoai, TenLoai FROM BangLoai ORDER BY TenLoai");
        NapDanhSach();
        LamMoi();
    }

    private void NapDanhSach() => DuLieu.DoLuoi(dgvDanhSach, DuLieu.LayBang(DuLieu.SqlGoc + " ORDER BY a.Ma"));

    private void LamMoi() => DuLieu.XoaTrang(this, dgvDanhSach, txtMa, rdoNam);
    // Nếu Form 1 có cả ô Tìm kiếm riêng bên ngoài thì truyền grpThongTin thay vì this

    private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
    {
        DataRowView r = DuLieu.DongChon(dgvDanhSach);
        if (r == null) return;

        txtMa.Text = r["Ma"].ToString();
        txtTen.Text = r["Ten"].ToString();
        cboLoai.SelectedValue = r["MaLoai"].ToString();
        DuLieu.DatNgay(dtpNgay, r["Ngay"]);
        DuLieu.ChonRadio(r["GioiTinh"], rdoNam, rdoNu); // Dùng r["Cot"], rdo1, rdo2, "GiaTri1" nếu là cột chữ
        txtGiaTri.Text = Convert.ToDouble(r["GiaTri"]).ToString("0.##", CultureInfo.InvariantCulture);
        txtMa.ReadOnly = true; // Bắt buộc để KiemTra.ChuaChon nhận biết đang chọn dòng
    }

    private bool HopLe(bool kiemTraTrung, out double giaTri)
    {
        giaTri = 0;
        return !KiemTra.Rong(txtMa, "Mã")
            && !KiemTra.TheoMau(txtMa, @"^MA\d{3}$", "Mã phải dạng MA001!")
            && !(kiemTraTrung && KiemTra.TrungMa(txtMa, "BangChinh", "Ma", "Mã"))
            && !KiemTra.Rong(txtTen, "Tên")
            && !KiemTra.Rong(cboLoai, "Loại")
            && !KiemTra.KhoangSo(txtGiaTri, "Giá trị", 1, 100000000, "Giá trị không hợp lệ!", out giaTri);
        // Thêm kiểm tra khác ghép && tiếp: SoNguyen, DuTuoi, BaoLoi(moi <= cu, ...),
        // hoặc chống trùng cột phụ khi sửa: !KiemTra.TrungMa(txtCCCD, "Bang", "CCCD", "CCCD", kiemTraTrung ? null : "Ma", txtMa.Text.Trim())
    }

    private SqlParameter[] LayThamSo(double giaTri) => new[]
    {
        DuLieu.ThamSo("@ma", txtMa.Text.Trim()), DuLieu.ThamSo("@ten", txtTen.Text.Trim()),
        DuLieu.ThamSo("@ngay", DuLieu.LayNgay(dtpNgay)), DuLieu.ThamSo("@loai", cboLoai.SelectedValue),
        DuLieu.ThamSo("@gia", (decimal)giaTri), DuLieu.ThamSo("@gt", rdoNam.Checked ? 1 : 0)
    };

    private void btnThem_Click(object sender, EventArgs e)
    {
        if (!HopLe(true, out double gia)) return;
        if (DuLieu.ThucThi("INSERT INTO BangChinh VALUES(@ma,@ten,@ngay,@loai,@gia,@gt)", LayThamSo(gia)) > 0)
        { MessageBox.Show("Thêm thành công!"); NapDanhSach(); LamMoi(); }
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        if (KiemTra.ChuaChon(txtMa, "sửa") || !HopLe(false, out double gia)) return;
        if (DuLieu.ThucThi("UPDATE BangChinh SET Ten=@ten,Ngay=@ngay,MaLoai=@loai,GiaTri=@gia,GioiTinh=@gt WHERE Ma=@ma", LayThamSo(gia)) > 0)
        { MessageBox.Show("Cập nhật thành công!"); NapDanhSach(); LamMoi(); }
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        string ma = txtMa.Text.Trim();
        if (KiemTra.ChuaChon(txtMa, "xóa") || !KiemTra.Hoi($"Xóa mã {ma}?")) return;
        if (DuLieu.ThucThi("DELETE FROM BangChinh WHERE Ma=@ma", DuLieu.ThamSo("@ma", ma)) > 0)
        { MessageBox.Show("Xóa thành công!"); NapDanhSach(); LamMoi(); }
    }

    private void btnLamMoi_Click(object sender, EventArgs e) => LamMoi();
    private void btnThongKe_Click(object sender, EventArgs e) => new Form2().ShowDialog(this);
    private void btnThoat_Click(object sender, EventArgs e) { if (KiemTra.Hoi("Thoát chương trình?")) Application.Exit(); }
}
```

---

## BƯỚC 4: Code Form 2 — Lọc, Thống kê & In Báo cáo

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Helpers;

public partial class Form2 : Form
{
    private DataTable _dt;
    private string _dkLoc = "Tất cả";

    public Form2() => InitializeComponent();

    private void Form2_Load(object sender, EventArgs e)
    {
        DuLieu.DoCombo(cboLoai, "SELECT MaLoai, TenLoai FROM BangLoai ORDER BY TenLoai", coTatCa: true);
        DuLieu.DoCombo(cboTrangThai, "Tất cả", "Nam", "Nữ"); // ComboBox lọc cố định
        TimKiem(true);
    }

    private void btnTimKiem_Click(object sender, EventArgs e) => TimKiem(false);

    private void TimKiem(bool lanDau)
    {
        string sql = DuLieu.SqlGoc;
        var ts = new List<SqlParameter>();

        if (cboLoai.SelectedIndex > 0 && cboLoai.SelectedValue != null)
        { sql += " AND a.MaLoai = @ml"; ts.Add(DuLieu.ThamSo("@ml", cboLoai.SelectedValue)); }
        if (cboTrangThai.SelectedIndex == 1) sql += " AND a.GioiTinh = 1";
        else if (cboTrangThai.SelectedIndex == 2) sql += " AND a.GioiTinh = 0";
        if (!string.IsNullOrWhiteSpace(txtTuKhoa.Text))
        { sql += " AND (a.Ma LIKE @kw OR a.Ten LIKE @kw)"; ts.Add(DuLieu.ThamSo("@kw", "%" + txtTuKhoa.Text.Trim() + "%")); }
        if (dtpTuNgay.Checked) { sql += " AND a.Ngay >= @tu"; ts.Add(DuLieu.ThamSo("@tu", DuLieu.LayNgay(dtpTuNgay))); }
        if (dtpDenNgay.Checked) { sql += " AND a.Ngay <= @den"; ts.Add(DuLieu.ThamSo("@den", DuLieu.LayNgay(dtpDenNgay))); }

        sql += " ORDER BY b.TenLoai, a.Ma"; // Nhớ ORDER BY theo cột nhóm nếu báo cáo có nhóm
        _dt = DuLieu.LayBang(sql, ts.ToArray());
        _dkLoc = $"Loại: {cboLoai.Text}; Trạng thái: {cboTrangThai.Text}";

        DuLieu.DoLuoi(dgvKetQua, _dt);
        dgvKetQua.ClearSelection(); dgvKetQua.CurrentCell = null;

        lblTong.Text = $"Số bản ghi: {_dt.Rows.Count}";
        lblTien.Text = $"Tổng tiền: {DuLieu.Tinh(_dt, "SUM", "ThanhTien"):N0}";
        if (!lanDau && _dt.Rows.Count == 0) MessageBox.Show("Không tìm thấy dữ liệu phù hợp!");
    }

    private void btnXuatBaoCao_Click(object sender, EventArgs e)
        => frmBaoCao.MoMau("ĐƠN VỊ ABC", "BÁO CÁO THỐNG KÊ", _dkLoc, _dt,
            "Loại", "TenLoai", // Đổi null nếu KHÔNG chia nhóm
            DuLieu.TieuDeCot, null, // Tự in đúng các cột theo DuLieu.TieuDeCot (nhiều hay ít cột đều được, >=6 cột tự xoay A4 ngang); hoặc tự truyền string[] mới
            this, "ThanhTien");     // Truyền tên các cột muốn cộng ở dòng TỔNG CỘNG (bỏ trống nếu không cần tổng)
}
```

> **Linh hoạt khi đề yêu cầu xuất nhiều cột / nhiều định dạng / logic riêng:**
> - **Nhiều hơn 5 cột** (6, 8, 10... cột) hay ít hơn (3, 4 cột): truyền mảng tiêu đề + tên cột dài bao nhiêu cũng được (hoặc truyền `DuLieu.TieuDeCot, null` để tự lấy theo lưới); form tự chia độ rộng và xoay ngang A4 khi `>= 6` cột.
> - **Xuất tệp:** Trên form báo cáo có sẵn **Xuất PDF**, **Xuất Excel**, **Xuất Word**.
> - **Tự vẽ `.rdlc` riêng theo đề:** tạo `DataSet (.xsd)` -> `.rdlc` (`Copy if newer`), thêm tham số `pDieuKienLoc` -> gọi **`frmBaoCao.Mo("rptCuaDe.rdlc", "dsTen", _dt, _dkLoc, this);`** (hoặc truyền mảng `ReportParameter[]` khi có nhiều tham số).
> - **Mở rộng tự do:** Bạn luôn có thể viết thêm code C# / truy vấn SQL trực tiếp trong Form bên cạnh `Helpers` khi gặp nghiệp vụ lạ.

---

## Gặp đề khác? Chỉ thay 4 chỗ theo bảng sau

| Dạng bài | Khóa chính + Regex | Cột tính ngay trong `DuLieu.SqlGoc` | Lưu ý riêng (`HopLe` / `MoMau`) |
| :--- | :--- | :--- | :--- |
| **Tiền điện / Nước** | `MaHD` (`^HD\d{3}$`) | `CASE` bậc thang `* heSo` theo `(ChiSoMoi - ChiSoCu)` | `SoNguyen` chỉ số `>= 0` + `BaoLoi(moi <= cu, ...)` |
| **Phòng trọ / KS** | `MaPT` (`^PT\d{3}$`) | `DATEDIFF(DAY, NgayNhan, ISNULL(NgayTra, GETDATE())) * DonGia` | `dtpNgayTra` bật `ShowCheckBox = True` (`DatNgay`/`LayNgay`) |
| **Bãi xe** | `MaVe` (`^VX\d{4}$`) | `CEILING(DATEDIFF(MINUTE, Vao, Ra)/60.0) * DonGia` | Check trùng `BienSo`, có thể `cotNhom: "TenLoaiXe"` |
| **Tín dụng** | `MaHD` (`^TD\d{3}$`) | `SoTienVay * (1 + Lai/100.0 * KyHan/12.0)` | Check trùng `CCCD` (truyền `cotLoaiTru: "MaHD"`), `tongCot4: true` |
| **Phòng khám** | `MaPK` (`^PK\d{3}$`) | `TienKham + TienThuoc` (hoặc giảm BHYT 80%) | SĐT `^0\d{9}$`, `tongCot4: true` cộng cả Tiền khám & Tổng |

---

## Tra cứu nhanh toàn bộ hàm trong `Helpers`

- **`DuLieu`**: `KetNoi(tenDB)`, `LayBang(sql, ts...)`, `ThucThi(sql, ts...)`, `ThamSo(ten, giaTri)`, `Tinh(bang, "SUM/COUNT/MAX", cot, dk)`, `DoCombo(cbo, sql, coTatCa)`, `DoCombo(cbo, muc1, muc2...)`, `DoLuoi(dgv, bang, tieuDe...)`, `DongChon(dgv)`, `ChonRadio(giaTri, rdo1, rdo2, giaTri1)`, `DatNgay(dtp, giaTri)`, `LayNgay(dtp)`, `XoaTrang(vungNhap, dgv, txtMa, macDinhBat...)`.
- **`KiemTra`** *(trả `true` nếu có lỗi -> luôn viết `!KiemTra....`)*: `Rong(ctrl, ten)`, `TheoMau(txt, regex, tb)`, `TrungMa(txt, bang, cot, ten, cotLoaiTru, giaTriTru)`, `KhoangSo(txt, ten, min, max, tb, out double)`, `SoNguyen(txt, ten, min, max, tb, out int)`, `DuTuoi(dtpSinh, dtpMoc, tuoi, tb)`, `BaoLoi(dieuKienSai, tb, ctrl)`, `ChuaChon(txtMa, thaoTac)`, `Hoi(cauHoi)`.
- **`frmBaoCao`**: `MoMau(...)` *(tự sinh báo cáo bất kỳ số cột, tự xoay A4 ngang khi `>= 6` cột, hỗ trợ `cotNhom: null`, chọn cột cộng tổng tùy ý `cotTong` hoặc `tongCot4`, sẵn nút Xuất PDF / Excel / Word)* và `Mo(rdlc, tenDS, dt, dkLoc/thamSo, this)`.
