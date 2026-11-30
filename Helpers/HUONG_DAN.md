# HƯỚNG DẪN CHI TIẾT LÀM ĐỀ WINFORMS + SQL SERVER VỚI `Helpers` (TỪ SỐ 0 ĐẾN 10 ĐIỂM)

> **Nguyên tắc:** Dù gặp bất kỳ đề nào (Nhân sự, Bán hàng, Thư viện, Tiền điện, Nước, Phòng trọ, Khách sạn, Bãi xe, Tín dụng, Phòng khám...), quy trình làm bài luôn theo **đúng 5 bước dưới đây** — chỉ thay tên Database, câu SQL và vài ô nhập liệu.
> Xem code hoàn chỉnh của 3 đề mẫu: [Đề 01 Nhân sự](../Samples/De01_QLNhanSu_Thuan/frmQuanLyNhanVien.cs) · [Đề 02 Bán hàng](../Samples/De02_QLBanHang_Thuan/frmQuanLyBanHang.cs) · [Đề 03 Thư viện](../Samples/De03_QLThuVien_Thuan/frmQuanLyMuonSach.cs).

---

## BƯỚC 1: Tạo Project & Gắn thư mục `Helpers/` (làm 1 lần — 3 phút)

Làm lần lượt từng thao tác sau:

1. **Chạy SQL tạo Database của đề:** Mở SQL Server Management Studio (hoặc trong Visual Studio: **View -> SQL Server Object Explorer -> `(localdb)\MSSQLLocalDB` -> New Query**), dán script `.sql` của đề và bấm **Execute (`F5`)**. Ghi lại **tên Database** ở dòng `CREATE DATABASE ...`.
2. **Tạo đúng loại Project:** Mở Visual Studio -> **Create a new project** -> gõ tìm **`Windows Forms App (.NET Framework)`** *(lưu ý chọn đúng dòng có chữ `.NET Framework`, KHÔNG chọn bản `.NET 8/9/10`)* -> chọn Framework **`.NET Framework 4.7.2`** -> nhấn **Create**.
3. **Copy thư mục `Helpers/`:** Copy toàn bộ thư mục **`Helpers/`** (`DuLieu.cs`, `KiemTra.cs`, `frmBaoCao.cs`, `frmBaoCao.Designer.cs`, `rptMauChung.rdlc`) dán vào **cùng thư mục chứa file `.csproj`** của project mới tạo.
4. **Thêm `Helpers/` vào Project:** Trong cửa sổ **Solution Explorer** bấm nút **Show All Files** (biểu tượng chồng tờ giấy ở thanh trên cùng) -> chuột phải vào thư mục `Helpers` -> chọn **Include In Project**.
5. **Cài 2 gói NuGet để xuất báo cáo:** Chuột phải tên Project -> **Manage NuGet Packages...** -> sang tab **Browse** (bỏ tick *Include prerelease*) -> tìm và bấm **Install** lần lượt 2 gói:
   - `Microsoft.ReportingServices.ReportViewerControl.Winforms`
   - `Microsoft.SqlServer.Types`
6. **Tắt chế độ chạy 32-bit (khuyên dùng):** Chuột phải tên Project -> **Properties** -> tab **Build** -> bỏ tick ô **Prefer 32-bit** (hoặc thêm `<Prefer32Bit>false</Prefer32Bit>` vào `.csproj`) để ứng dụng chạy thuần 64-bit trên Windows, tránh các cảnh báo debugger 32-bit khi xuất PDF.
   *(Nếu chỉ dùng `frmBaoCao.MoMau` thì không cần chỉnh gì thêm; còn nếu dùng file `.rdlc` tự vẽ riêng ở Cách 2 thì chọn file `.rdlc` -> `F4` -> đặt `Build Action = Content` và `Copy to Output Directory = Copy if newer`).*

---

## BƯỚC 2: Đọc bảng SQL -> Kéo giao diện Form 1 & Form 2

### 1. Quy đổi từng cột trong SQL sang Control WinForms
| Kiểu cột trong SQL | Kéo Control | Đặt `(Name)` gợi ý | Chỉnh thêm ở bảng Properties (`F4`) |
| :--- | :--- | :--- | :--- |
| Chữ / Số (`NVARCHAR`, `INT`, `DECIMAL`, `FLOAT`) | `TextBox` | `txtMa...`, `txtHoTen...`, `txtGia...` | (Mặc định) |
| Khóa ngoại (`MaPB`, `MaLoai`...) hoặc chọn cố định | `ComboBox` | `cboPhongBan...`, `cboLoai...` | `DropDownStyle = DropDownList` |
| Cột 2 trạng thái (`BIT`: Nam/Nữ, Có/Không) | 2 `RadioButton` **hoặc** 1 `CheckBox` | `rdoNam` + `rdoNu`, hoặc `chkDaThu` | Bật sẵn 1 `RadioButton` có `Checked = True` |
| Ngày bắt buộc (`DATE NOT NULL`) | `DateTimePicker` | `dtpNgaySinh...` | `Format = Custom`, `CustomFormat = dd/MM/yyyy` |
| Ngày được bỏ trống (`DATE NULL`, vd `NgayTra`) | `DateTimePicker` | `dtpNgayTra...` | Như trên + bật **`ShowCheckBox = True`** |
| Bảng hiển thị danh sách | `DataGridView` | `dgvDanhSach` | Đặt trong `GroupBox` dưới, `Dock = Fill` |

### 2. Bố cục & Gắn Event chuẩn
- **Form 1:** `GroupBox` trên chứa các ô nhập (`grpThongTin`) + hàng 6 nút: `btnThem` (`&Thêm`), `btnSua` (`&Sửa`), `btnXoa` (`&Xóa`), `btnLamMoi` (`&Làm mới`), `btnThongKe` (`Thống &kê`), `btnThoat` (`T&hoát`). Nếu có nhiều cụm `RadioButton`, bọc mỗi cụm trong 1 `Panel` riêng. `GroupBox` dưới chứa `dgvDanhSach`.
- **Form 2:** `GroupBox` trên chứa điều kiện lọc (`cbo...`, `txtTuKhoa`, `dtpTuNgay`/`dtpDenNgay` có `ShowCheckBox = True`, nút `btnTimKiem`); giữa chứa `dgvKetQua`; dưới chứa các `Label` thống kê + nút `btnXuatBaoCao` + nút `btnDong`.
- **Gắn sự kiện nhanh:**
  1. Double-click vùng trống của Form -> sinh hàm `Form_Load`.
  2. Double-click lần lượt từng nút trên Form.
  3. Bấm chọn `dgvDanhSach` -> bấm icon **Tia Sét (Events)** trong bảng Properties (`F4`) -> double-click dòng **`SelectionChanged`**.

---

## BƯỚC 3: Code Form 1 (Quản lý danh mục + Kiểm tra dữ liệu)

Mở `Form1.cs`, thêm `using System.Globalization;` và **`using Helpers;`** ở đầu tệp, rồi lắp 4 phần sau:

```csharp
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using Helpers;

namespace TenProject
{
    public partial class Form1 : Form
    {
        public Form1() => InitializeComponent();

        // 1. Cấu hình đầu Form + Tải Combo & Lưới
        private void Form1_Load(object sender, EventArgs e)
        {
            DuLieu.KetNoi("TenCSDL"); // Mặc định máy chủ (localdb)\MSSQLLocalDB; máy trường dùng SQLEXPRESS thì thêm tham số thứ 2: @".\SQLEXPRESS"
            DuLieu.SqlGoc = @"
                SELECT a.Ma, a.Ten, a.Ngay, b.TenLoai, a.GiaTri,
                       CAST(ROUND(a.GiaTri * 1.1, 0) AS DECIMAL(18,0)) AS ThanhTien,
                       a.MaLoai, a.GioiTinh
                FROM BangChinh a JOIN BangLoai b ON a.MaLoai = b.MaLoai WHERE 1=1";
            // MẸO CỘT ẨN: Các cột phụ (MaLoai, GioiTinh...) để CUỐI câu SELECT và KHÔNG ghi vào TieuDeCot -> lưới tự ẩn nhưng lúc click vẫn lấy được!
            DuLieu.TieuDeCot = new[] { "Mã", "Tên", "Ngày", "Loại", "Giá trị", "Thành tiền" };

            DuLieu.DoCombo(cboLoai, "SELECT MaLoai, TenLoai FROM BangLoai ORDER BY TenLoai");
            // Nếu có ComboBox chọn cố định: DuLieu.DoCombo(cboHinhThuc, "Tiền mặt", "Chuyển khoản");

            NapDanhSach();
            LamMoi();
        }

        private void NapDanhSach() => DuLieu.DoLuoi(dgvDanhSach, DuLieu.LayBang(DuLieu.SqlGoc + " ORDER BY a.Ma"));

        private void LamMoi()
        {
            // Nếu Form 1 có cả khung Tìm kiếm riêng bên ngoài thì truyền grpThongTin thay vì this để không xóa nhầm ô tìm kiếm
            DuLieu.XoaTrang(this, dgvDanhSach, txtMa, rdoNam);
        }

        // 2. Click dòng trên lưới -> Đổ ngược lên ô nhập
        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            DataRowView r = DuLieu.DongChon(dgvDanhSach);
            if (r == null) return;

            txtMa.Text = r["Ma"].ToString();
            txtTen.Text = r["Ten"].ToString();
            cboLoai.SelectedValue = r["MaLoai"].ToString();
            DuLieu.DatNgay(dtpNgay, r["Ngay"]);
            DuLieu.ChonRadio(r["GioiTinh"], rdoNam, rdoNu); // Dùng r["Cot"], rdo1, rdo2, "GiaTri1" nếu là cột chữ
            txtGiaTri.Text = Convert.ToDouble(r["GiaTri"]).ToString("0.##", CultureInfo.InvariantCulture); // Số nguyên/tiền dùng .ToString("0")
            txtMa.ReadOnly = true; // BẮT BUỘC: đánh dấu đang chọn dòng cho KiemTra.ChuaChon & khóa sửa khóa chính
        }

        // 3. Kiểm tra dữ liệu hợp lệ (mọi hàm KiemTra trả true nếu CÓ LỖI nên luôn ghép !KiemTra... bằng &&)
        private bool HopLe(bool kiemTraTrung, out double giaTri)
        {
            giaTri = 0;
            return !KiemTra.Rong(txtMa, "Mã")
                && !KiemTra.TheoMau(txtMa, @"^MA\d{3}$", "Mã phải đúng dạng MA001!")
                && !(kiemTraTrung && KiemTra.TrungMa(txtMa, "BangChinh", "Ma", "Mã"))
                && !KiemTra.Rong(txtTen, "Tên")
                && !KiemTra.Rong(cboLoai, "Loại")
                && !KiemTra.KhoangSo(txtGiaTri, "Giá trị", 1, 100000000, "Giá trị phải từ 1 đến 100.000.000!", out giaTri);
        }

        private SqlParameter[] LayThamSo(double giaTri) => new[]
        {
            DuLieu.ThamSo("@ma", txtMa.Text.Trim()),
            DuLieu.ThamSo("@ten", txtTen.Text.Trim()),
            DuLieu.ThamSo("@ngay", DuLieu.LayNgay(dtpNgay)), // Tự trả DBNull.Value nếu bật ShowCheckBox mà chưa tick
            DuLieu.ThamSo("@loai", cboLoai.SelectedValue),
            DuLieu.ThamSo("@gia", (decimal)giaTri),
            DuLieu.ThamSo("@gt", rdoNam.Checked ? 1 : 0)
        };

        // 4. Các nút CRUD & Điều hướng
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
            if (KiemTra.ChuaChon(txtMa, "xóa") || !KiemTra.Hoi($"Bạn có chắc muốn xóa mã {ma}?")) return;
            if (DuLieu.ThucThi("DELETE FROM BangChinh WHERE Ma=@ma", DuLieu.ThamSo("@ma", ma)) > 0)
            { MessageBox.Show("Xóa thành công!"); NapDanhSach(); LamMoi(); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => LamMoi();
        private void btnThongKe_Click(object sender, EventArgs e) => new Form2().ShowDialog(this);
        private void btnThoat_Click(object sender, EventArgs e) { if (KiemTra.Hoi("Bạn có muốn thoát không?")) Application.Exit(); }
    }
}
```

### Bảng ghép nhanh mọi yêu cầu kiểm tra vào hàm `HopLe(...)`
| Yêu cầu của đề | Code ghép thêm vào chuỗi `&&` trong `HopLe` |
| :--- | :--- |
| Regex phổ biến (SĐT 10 số / CCCD 12 số) | `!KiemTra.TheoMau(txtSDT, @"^0\d{9}$", "...")` · `!KiemTra.TheoMau(txtCCCD, @"^\d{12}$", "...")` |
| Trùng cột phụ (`CCCD`/`SoDT`) khi **cả Thêm & Sửa** | `!KiemTra.TrungMa(txtCCCD, "Bang", "CCCD", "CCCD", kiemTraTrung ? null : "Ma", txtMa.Text.Trim())` |
| Số nguyên `[min, max]` | `!KiemTra.SoNguyen(txtSL, "Số lượng", 1, 10000, "...", out int sl)` |
| Số sau lớn hơn số trước (`ChiSoMoi > ChiSoCu`) | Đặt `!KiemTra.SoNguyen(...)` lấy `soCu`, `soMoi` **trước**, rồi `!KiemTra.BaoLoi(soMoi <= soCu, "Chỉ số mới phải > cũ!", txtChiSoMoi)` |
| Đủ tuổi / So sánh 2 ngày | `!KiemTra.DuTuoi(dtpSinh, dtpMoc, 18, "...")` · `!KiemTra.BaoLoi(dtpDen.Value.Date < dtpTu.Value.Date, "...", dtpDen)` |
| Kiểm tra ngày có `ShowCheckBox = True` | `!KiemTra.BaoLoi(dtpNgayTra.Checked && dtpNgayTra.Value.Date < dtpMuon.Value.Date, "...", dtpNgayTra)` |

---

## BƯỚC 4: Code Form 2 (Tìm kiếm, Thống kê & Xuất Báo cáo)

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Helpers;

namespace TenProject
{
    public partial class Form2 : Form
    {
        private DataTable _dt;
        private string _dkLoc = "Tất cả";

        public Form2() => InitializeComponent();

        private void Form2_Load(object sender, EventArgs e)
        {
            DuLieu.DoCombo(cboLoai, "SELECT MaLoai, TenLoai FROM BangLoai ORDER BY TenLoai", coTatCa: true);
            DuLieu.DoCombo(cboTrangThai, "Tất cả", "Nam", "Nữ");
            dtpTuNgay.Checked = false;
            dtpDenNgay.Checked = false;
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

            sql += " ORDER BY b.TenLoai, a.Ma"; // Nhớ ORDER BY theo cột nhóm nếu báo cáo có chia nhóm
            _dt = DuLieu.LayBang(sql, ts.ToArray());
            _dkLoc = $"Loại: {cboLoai.Text}; Trạng thái: {cboTrangThai.Text}";

            DuLieu.DoLuoi(dgvKetQua, _dt);
            dgvKetQua.ClearSelection(); dgvKetQua.CurrentCell = null;

            lblTong.Text = $"Số bản ghi: {_dt.Rows.Count}";
            lblTien.Text = $"Tổng tiền: {DuLieu.Tinh(_dt, "SUM", "ThanhTien"):N0}";
            if (!lanDau && _dt.Rows.Count == 0) MessageBox.Show("Không tìm thấy dữ liệu phù hợp!");
        }

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
            => frmBaoCao.MoMau(
                tenDonVi: "ĐƠN VỊ ABC",
                tieuDe: "BÁO CÁO THỐNG KÊ",
                dieuKienLoc: _dkLoc,
                nguon: _dt,
                nhanNhom: "Loại",
                cotNhom: "TenLoai",     // Truyền null nếu KHÔNG muốn chia nhóm
                tieuDeCot: DuLieu.TieuDeCot, // Hoặc truyền mảng string[] các cột muốn in (3, 4, 5, 6, 8, 10... cột đều được)
                tenCot: null,           // null = tự lấy đúng số cột đầu khớp với tieuDeCot; hoặc truyền string[] tên cột cụ thể
                chu: this,
                "ThanhTien");           // Truyền tên các cột muốn cộng ở dòng TỔNG CỘNG (bỏ trống nếu không cần dòng tổng)

        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
```

### Tùy chọn xuất báo cáo linh hoạt
- **Nhiều cột / Ít cột:** `MoMau` tự canh lề, định dạng ngày `dd/MM/yyyy` / số `#,##0` và tự động xoay **A4 ngang** khi từ **6 cột dữ liệu trở lên** (<= 5 cột dùng **A4 đứng**).
- **Tổng nhiều cột:** Truyền bao nhiêu tên cột ở cuối cũng được (vd `this, "SoLuongBan", "TongThanhToan"`), hoặc dùng `tongCot4: true` để cộng 2 cột cuối.
- **Xuất file:** Cửa sổ xem trước có sẵn 3 nút **Xuất PDF**, **Xuất Excel (`.xlsx`)**, **Xuất Word (`.docx`)** (đã tắt subset font khi xuất PDF để không gặp lỗi `PInvokeStackImbalance` trên máy 32-bit/VS Debug).
- **Cách 2 (nếu đề bắt buộc tự vẽ tệp `.rdlc` riêng):** Add **DataSet (`.xsd`)** -> Add **Report (`.rdlc`)**, chỉnh `.rdlc` thành `Content` + `Copy if newer`, trong *Report Data* tạo DataSet trùng tên + tạo Parameter tên `pDieuKienLoc`, rồi gọi:
  `frmBaoCao.Mo("rptCuaDe.rdlc", "dsTen", _dt, _dkLoc, this);` *(hoặc truyền `ReportParameter[]` khi có nhiều tham số)*.

---

## BƯỚC 5: Theo sát đề cấu trúc 5 Câu (60 phút) & Chuyển đổi đề lạ

### 1. Mẫu chuẩn theo đề thi 5 Câu (Câu 1 CSDL · Câu 2 Form 1 · Câu 3 Phương thức C# · Câu 4 Form 2 · Câu 5 Báo cáo)

- **Câu 1 (1đ — CSDL):** Tạo đúng tên DB, kiểu dữ liệu, khóa chính/ngoại trong SSMS/VS và thêm dữ liệu mẫu giống hình minh họa để dễ đối chiếu kết quả.
- **Câu 2 (3,5đ — Form 1):** Kéo đúng số nút theo đề (vd chỉ gồm `&Thêm`, `&Xóa`, `Thống &kê`, `T&hoát`, nhớ gán phím tắt `&` đúng chữ cái đề yêu cầu như `Alt+T` -> `&Thêm`, `Alt+K` -> `Thống &kê`, `Alt+H` -> `T&hoát`, `Alt+N` -> `Đó&ng`). Code `Form1` theo đúng Bước 3.
- **Câu 3 (2đ — Viết phương thức C# tính cột dẫn xuất, KHÔNG lưu trong CSDL):**
  1. Câu `DuLieu.SqlGoc` chỉ `SELECT` các cột từ bảng CSDL (không tính sẵn cột này trong SQL; vẫn để các cột ẩn `GioiTinh`, `MaPB`... ở cuối).
  2. Ghi thêm tên cột mới (vd `"Lương"`, `"Học bổng"`) vào cuối mảng `DuLieu.TieuDeCot`.
  3. Viết phương thức C# `public static decimal Tinh...(..)` ngay trong Form 1, rồi gọi `DuLieu.ThemCot(...)` ở cả `NapDanhSach()` (Form 1) lẫn `TimKiem()` (Form 2):
  ```csharp
  // Ví dụ Câu 3 đề Nhân sự: Lương = Hệ số * 2.340.000 + Phụ cấp (1tr / 700k / 500k)
  public static decimal TinhLuong(double heSo)
  {
      decimal phuCap = heSo >= 4.0 ? 1000000m : (heSo >= 3.0 ? 700000m : 500000m);
      return Math.Round((decimal)heSo * 2340000m + phuCap, 0);
  }

  // Dùng chung ở cả NapDanhSach() (Form 1) và TimKiem() (Form 2) trước DuLieu.DoLuoi(...)
  DuLieu.ThemCot(dt, "Luong", typeof(decimal), r => TinhLuong(Convert.ToDouble(r["HeSoLuong"])));
  DuLieu.DoLuoi(dgv, dt); // Tự chèn trước cột ẩn, tự format hàng nghìn N0 và căn phải!
  ```
- **Câu 4 (1,5đ — Form 2):** Đổ `DuLieu.DoCombo(cboLoc, ..., coTatCa: true)`, `TimKiem` nhớ gọi lại `DuLieu.ThemCot(...)` trước `DoLuoi` và `DuLieu.Tinh(_dt, "SUM", "Luong")`; nếu `0` dòng thông báo `"Không tìm thấy dữ liệu!"`.
- **Câu 5 (2đ — Báo cáo):** Nếu đề in bảng phẳng (không cần dòng chia nhóm xám bên trong) và muốn hiện tên cột cụ thể (vd 7 cột dữ liệu + `STT` = 8 cột: `Mã NV, Họ tên, Giới tính, Ngày sinh, Hệ số lương, Ngày vào làm, Lương`), truyền `cotNhom: null` và liệt kê mảng tiêu đề/tên cột vào `frmBaoCao.MoMau(...)`:
  ```csharp
  frmBaoCao.MoMau("CÔNG TY TNHH AN PHÁT", "BẢNG LƯƠNG NHÂN VIÊN",
      $"Phòng ban: {cboPhongBan.Text}", _dt, "", null,
      new[] { "Mã NV", "Họ tên", "Giới tính", "Ngày sinh", "Hệ số lương", "Ngày vào làm", "Lương" },
      new[] { "MaNV", "HoTen", "GioiTinhHT", "NgaySinh", "HeSoLuong", "NgayVaoLam", "Luong" },
      this, "Luong");
  ```

### 2. Gặp đề khác? Chỉ thay 4 chỗ theo bảng sau
| Bài toán | Khóa chính + Regex | Công thức (trong `DuLieu.SqlGoc` hoặc `DuLieu.ThemCot`) | Lưu ý riêng (`HopLe` / `MoMau`) |
| :--- | :--- | :--- | :--- |
| **Tiền điện / Nước** | `MaHD` (`^HD\d{3}$`) | `CASE` bậc thang / hàm C# theo `(ChiSoMoi - ChiSoCu)` | `SoNguyen` chỉ số `>= 0` + `BaoLoi(moi <= cu, ...)` |
| **Phòng trọ / KS** | `MaPT` (`^PT\d{3}$`) | `DATEDIFF(DAY, NgayNhan, ISNULL(NgayTra, GETDATE())) * DonGia` | `dtpNgayTra` bật `ShowCheckBox = True` (`DatNgay`/`LayNgay`) |
| **Bãi giữ xe** | `MaVe` (`^VX\d{4}$`) | `CEILING(DATEDIFF(MINUTE, Vao, Ra)/60.0) * DonGia` | Check trùng `BienSo`, có thể nhóm theo `TenLoaiXe` |
| **Tín dụng** | `MaHD` (`^TD\d{3}$`) | `SoTienVay * (1 + Lai/100.0 * KyHan/12.0)` | Check trùng `CCCD` (`cotLoaiTru: "MaHD"`), cộng tổng `SoTienVay`, `TongPhaiTra` |
| **Phòng khám** | `MaPK` (`^PK\d{3}$`) | `TienKham + TienThuoc` (hoặc giảm BHYT 80%) | SĐT `^0\d{9}$`, cộng tổng `TienKham`, `TongChiPhi` |

### 3. Checklist tự bấm test (`F5`) trước khi nộp bài
1. Mở Form 1: bảng hiện đủ (gồm cả cột tính bằng C# định dạng `N0` căn phải), không lộ cột khóa ngoại ẩn ở cuối, `txtMa` đang mở sẵn để thêm mới.
2. Mới mở Form mà bấm ngay **Sửa / Xóa** -> phải cảnh báo *"Vui lòng chọn một dòng..."*, không crash.
3. Nhập sai định dạng mã, bỏ trống ô/ComboBox, hoặc nhập trùng mã lúc **Thêm** -> cảnh báo đúng ô và Focus lại.
4. Thêm mới thành công -> SQL lưu đúng, lưới cập nhật và Form tự xóa trắng chuẩn bị dòng tiếp.
5. Click chọn 1 dòng -> các ô nhập + Combo + Radio/CheckBox + ngày (`NULL` bỏ tick) đổ lên khớp và `txtMa.ReadOnly = true`.
6. Sửa thông tin (thử cả số lẻ dùng dấu `.` hoặc `,`) -> cập nhật thành công, không báo trùng chính mình.
7. Bấm **Làm mới** -> bỏ chọn lưới, mở khóa `txtMa`. Bấm **Xóa** -> chọn *No* không xóa, chọn *Yes* xóa sạch.
8. Mở Form 2 -> lọc *"Tất cả"*, lọc kết hợp, và thử lọc 0 kết quả -> không crash `DuLieu.Tinh`.
9. Bấm **Xuất báo cáo** -> mở `frmBaoCao` bình thường, tổng cộng trong báo cáo khớp đúng với Label ngoài Form 2.
10. Bấm **Xuất PDF / Xuất Excel / Xuất Word** -> lưu file ra Desktop và mở kiểm tra hiển thị tốt.

### 4. Tra cứu nhanh toàn bộ hàm trong `Helpers`
- **`DuLieu`**: `KetNoi(tenDB, mayChu)`, `LayBang(sql, ts...)`, `ThucThi(sql, ts...)`, `ThamSo(ten, giaTri)`, `ThemCot(bang, tenCot, kieu, tinhGiaTri, viTri)`, `Tinh(bang, "SUM/COUNT/MAX", cot, dk)`, `DoCombo(cbo, sql, coTatCa)`, `DoCombo(cbo, muc1, muc2...)`, `DoLuoi(dgv, bang, tieuDe...)`, `DongChon(dgv)`, `ChonRadio(giaTri, rdo1, rdo2, giaTri1)`, `DatNgay(dtp, giaTri)`, `LayNgay(dtp)`, `XoaTrang(vungNhap, dgv, txtMa, macDinhBat...)`.
- **`KiemTra`** *(trả `true` nếu lỗi)*: `Rong(ctrl, ten)`, `TheoMau(txt, regex, tb)`, `TrungMa(txt, bang, cot, ten, cotLoaiTru, giaTriTru)`, `KhoangSo(txt, ten, min, max, tb, out double)`, `SoNguyen(txt, ten, min, max, tb, out int)`, `DuTuoi(dtpSinh, dtpMoc, tuoi, tb)`, `BaoLoi(sai, tb, ctrl)`, `ChuaChon(txtMa, thaoTac)`, `Hoi(cauHoi)`.
- **`frmBaoCao`**: `MoMau(...)`, `Mo(tepRdlc, tenDS, duLieu, dkLoc/thamSo, chu)`, `XuatTep(dinhDang, boLoc, tenGoiY)`.
