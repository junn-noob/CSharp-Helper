# HƯỚNG DẪN CHI TIẾT LÀM ĐỀ SỐ 01: QUẢN LÝ NHÂN SỰ (DÙNG THƯ MỤC `Helpers`)

> Hướng dẫn bám sát từng câu từ **Câu 1 -> Câu 5** đúng theo đề thi 60 phút, dùng sẵn bộ `Helpers/` (`DuLieu.cs`, `KiemTra.cs`, `frmBaoCao.cs`, `frmBaoCao.Designer.cs`, `rptMauChung.rdlc`) để làm nhanh và đủ điểm từng ý.

---

## CHUẨN BỊ: Tạo Project & Gắn `Helpers/` (3 phút)

1. Mở Visual Studio -> **Create a new project** -> chọn đúng **Windows Forms App (.NET Framework)** *(KHÔNG chọn bản `.NET 8/9/10`)* -> chọn **`.NET Framework 4.7.2`** -> nhấn **Create**.
2. Copy nguyên thư mục **`Helpers/`** dán vào thư mục chứa file `.csproj` của project vừa tạo.
3. Trong **Solution Explorer**, bấm biểu tượng **Show All Files** (hình chồng tờ giấy ở thanh trên cùng) -> chuột phải vào thư mục `Helpers` -> chọn **Include In Project**.
4. Chuột phải tên Project -> **Manage NuGet Packages...** -> chuyển sang tab **Browse** (bỏ tick *Include prerelease*) -> tìm và nhấn **Install** 2 gói:
   - `Microsoft.ReportingServices.ReportViewerControl.Winforms`
   - `Microsoft.SqlServer.Types`
5. Chuột phải tên Project -> **Properties** -> mục **Build** -> **bỏ tick ô `Prefer 32-bit`** (để khi bấm `F5` không vướng lỗi debugger 32-bit `PInvokeStackImbalance` lúc xuất PDF).

---

## CÂU 1 (1 điểm): Cơ sở dữ liệu `QLNhanSu`

Mở SQL Server Management Studio (hoặc trong Visual Studio: **View -> SQL Server Object Explorer -> `(localdb)\MSSQLLocalDB` -> New Query**), chạy đoạn script dưới đây để tạo đúng 2 bảng `PhongBan`, `NhanVien` và nhập sẵn dữ liệu khớp hình minh họa trong đề:

```sql
CREATE DATABASE QLNhanSu;
GO
USE QLNhanSu;
GO

CREATE TABLE PhongBan (
    MaPB NVARCHAR(10) PRIMARY KEY,
    TenPB NVARCHAR(100) NOT NULL
);

CREATE TABLE NhanVien (
    MaNV NVARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(50) NOT NULL,
    GioiTinh BIT NOT NULL,
    NgaySinh DATE NOT NULL,
    MaPB NVARCHAR(10) NOT NULL REFERENCES PhongBan(MaPB),
    HeSoLuong FLOAT NOT NULL,
    NgayVaoLam DATE NOT NULL
);

INSERT INTO PhongBan(MaPB, TenPB) VALUES
('PB01', N'Kinh doanh'),
('PB02', N'Kế toán');

INSERT INTO NhanVien(MaNV, HoTen, GioiTinh, NgaySinh, MaPB, HeSoLuong, NgayVaoLam) VALUES
('NV001', N'Trần Minh Đức', 1, '1990-03-12', 'PB01', 4.4,  '2015-07-01'),
('NV002', N'Lê Thu Hà',     0, '1995-11-25', 'PB02', 3.33, '2019-08-15'),
('NV003', N'Nguyễn Thị Lan',0, '1997-03-19', 'PB01', 2.34, '2021-03-10');
GO
```

*(Kiểm tra khớp số trong hình đề: `NV001` Lương `11.296.000`, `NV002` Lương `8.492.200`, `NV003` Lương `5.975.600`.)*

---

## CÂU 2 (3,5 điểm) & CÂU 3 (2 điểm): Form 1 – `frmQuanLyNhanVien`

### 1. Tạo Form & Kéo giao diện theo hình minh họa
Đổi tên Form mặc định thành **`frmQuanLyNhanVien`** (`Text = Quản lý nhân viên - frmQuanLyNhanVien`), kéo các Control sau và chỉnh thuộc tính ở bảng **Properties (`F4`)**:

- **GroupBox trên (`Text = Thông tin nhân viên`):**
  - Cột trái:
    - `Label` `Mã NV` + `TextBox` đặt `(Name) = txtMaNV`
    - `Label` `Họ tên` + `TextBox` đặt `(Name) = txtHoTen`
    - `Label` `Giới tính` + 2 `RadioButton`: `rdoNam` (`Text = Nam`, **`Checked = True`**) và `rdoNu` (`Text = Nữ`)
    - `Label` `Ngày sinh` + `DateTimePicker` đặt `(Name) = dtpNgaySinh`, chỉnh **`Format = Custom`**, **`CustomFormat = dd/MM/yyyy`**
  - Cột phải:
    - `Label` `Phòng ban` + `ComboBox` đặt `(Name) = cboPhongBan`, chỉnh **`DropDownStyle = DropDownList`**
    - `Label` `Hệ số lương` + `TextBox` đặt `(Name) = txtHeSoLuong`
    - `Label` `Ngày vào làm` + `DateTimePicker` đặt `(Name) = dtpNgayVaoLam`, chỉnh **`Format = Custom`**, **`CustomFormat = dd/MM/yyyy`**
  - Hàng 4 nút (chú ý gán phím tắt `&` đúng theo đề trong thuộc tính `Text`):
    - `btnThem`: `Text = &Thêm` *(phím tắt `Alt+T`)*
    - `btnXoa`: `Text = &Xóa` *(phím tắt `Alt+X`)*
    - `btnThongKe`: `Text = Thống &kê` *(phím tắt `Alt+K`)*
    - `btnThoat`: `Text = T&hoát` *(phím tắt `Alt+H`)*
- **GroupBox dưới (`Text = Danh sách nhân viên`):**
  - Kéo `DataGridView` đặt `(Name) = dgvDanhSach`, chỉnh **`Dock = Fill`**.

### 2. Gắn sự kiện (Events)
1. Double-click vùng trống của Form -> tạo `frmQuanLyNhanVien_Load`.
2. Double-click lần lượt 4 nút `btnThem`, `btnXoa`, `btnThongKe`, `btnThoat`.
3. Chọn `dgvDanhSach` -> nhấn icon **Tia Sét (Events)** trong `F4` -> double-click dòng **`SelectionChanged`**.

### 3. Code đầy đủ cho `frmQuanLyNhanVien.cs` (gồm Câu 2 + Câu 3)

Mở `frmQuanLyNhanVien.cs`, thay toàn bộ nội dung class bằng đoạn code chuẩn dưới đây (nhớ giữ đúng `namespace` của project bạn):

```csharp
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Helpers;

namespace TenProjectCuaBan
{
    public partial class frmQuanLyNhanVien : Form
    {
        public frmQuanLyNhanVien() => InitializeComponent();

        // Câu 3 (1,25 điểm): Phương thức C# tính "Lương" (KHÔNG lưu trong CSDL)
        public static decimal TinhLuong(double heSo)
        {
            decimal phuCap = heSo >= 4.0 ? 1000000m : (heSo >= 3.0 ? 700000m : 500000m);
            return Math.Round((decimal)heSo * 2340000m + phuCap, 0);
        }

        // Câu 3 (0,75 điểm): Thêm cột "Luong" vào DataTable dùng chung cho Form 1 & Form 2
        public static void ThemCotLuong(DataTable dt)
            => DuLieu.ThemCot(dt, "Luong", typeof(decimal), r => TinhLuong(Convert.ToDouble(r["HeSoLuong"])));

        // Câu 2 (1 điểm): Tải danh sách JOIN Phòng ban & đổ ComboBox
        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            DuLieu.KetNoi("QLNhanSu");
            DuLieu.SqlGoc = @"
                SELECT nv.MaNV, nv.HoTen,
                       CASE nv.GioiTinh WHEN 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhHT,
                       nv.NgaySinh, pb.TenPB, nv.HeSoLuong, nv.NgayVaoLam,
                       nv.GioiTinh, nv.MaPB
                FROM NhanVien nv
                JOIN PhongBan pb ON nv.MaPB = pb.MaPB
                WHERE 1=1";
            // 2 cột cuối (nv.GioiTinh, nv.MaPB) không ghi vào TieuDeCot -> lưới tự ẩn nhưng lúc click dòng vẫn lấy được!
            DuLieu.TieuDeCot = new[]
                { "Mã NV", "Họ tên", "Giới tính", "Ngày sinh", "Phòng ban", "Hệ số lương", "Ngày vào làm", "Lương" };

            DuLieu.DoCombo(cboPhongBan, "SELECT MaPB, TenPB FROM PhongBan ORDER BY TenPB");
            NapDanhSach();
            LamMoiNhap();
        }

        private void NapDanhSach()
        {
            DataTable dt = DuLieu.LayBang(DuLieu.SqlGoc + " ORDER BY nv.MaNV");
            ThemCotLuong(dt); // Tính cột "Luong" bằng phương thức C# & đặt đúng vị trí
            DuLieu.DoLuoi(dgvDanhSach, dt); // Tự đặt tiêu đề, format "N0" & căn phải cột Lương
        }

        private void LamMoiNhap()
        {
            DuLieu.XoaTrang(this, dgvDanhSach, txtMaNV, rdoNam);
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
        }

        // Câu 2 (1 điểm): Click một dòng trên DataGridView -> đổ dữ liệu lên các ô nhập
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
        }

        // Câu 2 (1,5 điểm): Kiểm tra hợp lệ khi nhấn "Thêm" (Alt+T)
        private bool HopLeKhiThem(out double heSo)
        {
            heSo = 0;
            return !KiemTra.Rong(txtMaNV, "Mã nhân viên")
                && !KiemTra.TheoMau(txtMaNV, @"^NV\d{3}$", "Mã NV phải có dạng 'NV' + 3 chữ số (VD: NV004)!")
                && !KiemTra.TrungMa(txtMaNV, "NhanVien", "MaNV", "Mã nhân viên")
                && !KiemTra.Rong(txtHoTen, "Họ tên")
                && !KiemTra.Rong(cboPhongBan, "Phòng ban")
                && !KiemTra.KhoangSo(txtHeSoLuong, "Hệ số lương", 2.34, 8.0, "Hệ số lương phải từ 2,34 – 8,0!", out heSo);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!HopLeKhiThem(out double heSo)) return;

            int kq = DuLieu.ThucThi(
                "INSERT INTO NhanVien(MaNV, HoTen, GioiTinh, NgaySinh, MaPB, HeSoLuong, NgayVaoLam) VALUES(@m, @ht, @gt, @ns, @pb, @hs, @nvl)",
                DuLieu.ThamSo("@m", txtMaNV.Text.Trim()),
                DuLieu.ThamSo("@ht", txtHoTen.Text.Trim()),
                DuLieu.ThamSo("@gt", rdoNam.Checked ? 1 : 0),
                DuLieu.ThamSo("@ns", DuLieu.LayNgay(dtpNgaySinh)),
                DuLieu.ThamSo("@pb", cboPhongBan.SelectedValue),
                DuLieu.ThamSo("@hs", heSo),
                DuLieu.ThamSo("@nvl", DuLieu.LayNgay(dtpNgayVaoLam)));

            if (kq > 0)
            {
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDanhSach();
                LamMoiNhap();
            }
        }

        // Câu 2 (1 điểm): Nút "Xóa" (Alt+X) - yêu cầu chọn dòng & hỏi Yes/No
        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRowView dong = DuLieu.DongChon(dgvDanhSach);
            if (KiemTra.BaoLoi(dong == null, "Vui lòng chọn một dòng để xóa!")) return;

            string ma = dong["MaNV"].ToString();
            if (!KiemTra.Hoi($"Bạn có chắc chắn muốn xóa nhân viên {ma} không?")) return;

            if (DuLieu.ThucThi("DELETE FROM NhanVien WHERE MaNV = @m", DuLieu.ThamSo("@m", ma)) > 0)
            {
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDanhSach();
                LamMoiNhap();
            }
        }

        // Câu 2 (1 điểm): Nút "Thống kê" (Alt+K) mở Form 2 bằng ShowDialog
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            using (var f = new frmThongKe())
                f.ShowDialog(this);
        }

        // Câu 2 (1 điểm): Nút "Thoát" (Alt+H) hỏi Yes/No đúng câu của đề
        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (KiemTra.Hoi("Bạn có muốn thoát không?"))
                Application.Exit();
        }
    }
}
```

---

## CÂU 4 (1,5 điểm) & CÂU 5 (2 điểm): Form 2 – `frmThongKe` & Báo cáo

### 1. Tạo Form 2 & Kéo giao diện theo hình minh họa
Chuột phải project -> **Add -> Form (Windows Form)...** -> đặt tên **`frmThongKe.cs`** (`Text = Thống kê nhân viên - frmThongKe`), kéo các Control sau:

- **GroupBox trên (`Text = Điều kiện tìm kiếm`):**
  - `Label` `Phòng ban` + `ComboBox` đặt `(Name) = cboPhongBan`, chỉnh **`DropDownStyle = DropDownList`**
  - 3 nút thẳng hàng đúng phím tắt `&` theo đề:
    - `btnTimKiem`: `Text = &Tìm kiếm` *(phím tắt `Alt+T`)*
    - `btnXuatBaoCao`: `Text = &Xuất báo cáo` *(phím tắt `Alt+X`)*
    - `btnDong`: `Text = Đó&ng` *(phím tắt `Alt+N`)*
- **GroupBox giữa (`Text = Kết quả`):**
  - `DataGridView` đặt `(Name) = dgvKetQua`, chỉnh **`Dock = Fill`**.
- **2 Label dưới cùng (bên trái & bên phải dưới lưới):**
  - `lblSoNV`: `Text = Số nhân viên: 0`
  - `lblTongLuong`: `Text = Tổng lương: 0`

### 2. Gắn sự kiện (Events)
Double-click nền `frmThongKe` (`Load`) và double-click lần lượt 3 nút `btnTimKiem`, `btnXuatBaoCao`, `btnDong`.

### 3. Code đầy đủ cho `frmThongKe.cs` (gồm Câu 3, Câu 4 & Câu 5)

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Helpers;

namespace TenProjectCuaBan
{
    public partial class frmThongKe : Form
    {
        private DataTable _dtKetQua;

        public frmThongKe() => InitializeComponent();

        // Câu 4 (0,5 điểm): ComboBox "Phòng ban" thêm "Tất cả" ở đầu, chọn sẵn & hiện toàn bộ nhân viên
        private void frmThongKe_Load(object sender, EventArgs e)
        {
            DuLieu.DoCombo(cboPhongBan, "SELECT MaPB, TenPB FROM PhongBan ORDER BY TenPB", coTatCa: true);
            TimKiem(lanDau: true);
        }

        // Câu 4 (0,5 điểm): Nút "Tìm kiếm" (Alt+T)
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
            sql += " ORDER BY nv.MaNV";

            _dtKetQua = DuLieu.LayBang(sql, thamSo.ToArray());
            frmQuanLyNhanVien.ThemCotLuong(_dtKetQua); // Câu 3: thêm cột "Luong" trên Form 2 bằng phương thức C#

            DuLieu.DoLuoi(dgvKetQua, _dtKetQua);
            dgvKetQua.ClearSelection();
            dgvKetQua.CurrentCell = null;

            // Câu 4 (0,5 điểm): Hiển thị số nhân viên & tổng "Lương" theo kết quả đang hiển thị
            lblSoNV.Text = $"Số nhân viên: {_dtKetQua.Rows.Count}";
            lblTongLuong.Text = $"Tổng lương: {DuLieu.Tinh(_dtKetQua, "SUM", "Luong"):N0}";

            if (!lanDau && _dtKetQua.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Câu 5 (2 điểm): Nút "Xuất báo cáo" (Alt+X)
        // - Tự kiểm tra rỗng; hiện tiêu đề "BẢNG LƯƠNG NHÂN VIÊN", ngày lập, phòng ban đang lọc
        // - Đủ 8 cột đúng hình: STT, Mã NV, Họ tên, Giới tính, Ngày sinh, Hệ số lương, Ngày vào làm, Lương
        // - Dòng cuối TỔNG CỘNG cột "Lương" & sẵn nút Xuất PDF / Xuất Excel trên cửa sổ xem trước
        private void btnXuatBaoCao_Click(object sender, EventArgs e)
            => frmBaoCao.MoMau(
                tenDonVi: "CÔNG TY TNHH AN PHÁT",
                tieuDe: "BẢNG LƯƠNG NHÂN VIÊN",
                dieuKienLoc: $"Phòng ban: {cboPhongBan.Text}",
                nguon: _dtKetQua,
                nhanNhom: "",
                cotNhom: null, // Bảng phẳng giống hình minh họa trong đề
                tieuDeCot: new[] { "Mã NV", "Họ tên", "Giới tính", "Ngày sinh", "Hệ số lương", "Ngày vào làm", "Lương" },
                tenCot:    new[] { "MaNV", "HoTen", "GioiTinhHT", "NgaySinh", "HeSoLuong", "NgayVaoLam", "Luong" },
                chu: this,
                cotTong: new[] { "Luong" });

        // Câu 4 (0,5 điểm): Nút "Đóng" (Alt+N)
        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
```

---

## KIỂM TRA NHANH TRƯỚC KHI NỘP (2 phút)

1. Nhấn `F5` chạy thử: lưới Form 1 hiện đủ **3 dòng mẫu** với Lương `11.296.000`, `8.492.200`, `5.975.600` (căn phải, có dấu phân cách hàng nghìn).
2. Click thử 1 dòng -> các ô nhập đổ lên đúng; nhập sai mã (`123`), mã trùng (`NV001`), bỏ trống họ tên hoặc nhập hệ số `9.0` rồi bấm `Alt+T` -> báo lỗi đúng.
3. Nhập hợp lệ `NV004`, hệ số `3.5` -> bấm **Thêm (`Alt+T`)** -> thêm vào SQL, lưới hiện ngay dòng mới (`8.890.000`).
4. Không chọn dòng nào bấm **Xóa (`Alt+X`)** -> cảnh báo chọn dòng; chọn `NV004` bấm **Xóa** -> chọn `Yes` -> xóa khỏi DB.
5. Bấm **Thống kê (`Alt+K`)** -> `cboPhongBan` chọn sẵn `Tất cả`; chọn `Kinh doanh` -> bấm **Tìm kiếm (`Alt+T`)** -> hiện `Số nhân viên: 2` và `Tổng lương: 17.271.600`; chọn phòng ban không có nhân viên -> báo `"Không tìm thấy dữ liệu!"`.
6. Bấm **Xuất báo cáo (`Alt+X`)** -> mở báo cáo đủ 8 cột đúng hình (`STT`, `Mã NV`, `Họ tên`, `Giới tính`, `Ngày sinh`, `Hệ số lương`, `Ngày vào làm`, `Lương`), tổng cộng `17.271.600`, bấm thử **Xuất PDF** và **Xuất Excel** lưu thành công.
