# 🎯 5 ĐỀ LUYỆN TẬP THỰC HÀNH C# WINFORMS (BÁM SÁT CẤU TRÚC ĐỀ MẪU — KÈM HÌNH THIẾT KẾ)

Cả 5 đề giữ đúng chuẩn đề thi thực hành 75 phút (10 điểm): **Script SQL + Bảng mô tả cột → Form 1 (5đ) → Form 2 (2,5đ) → Báo cáo (2,5đ)** kèm **đầy đủ 3 hình ảnh thiết kế mẫu** (không kèm code đáp án) để bạn tự thực hành từ đầu.

| Đề | CSDL | Điểm nhấn nghiệp vụ & Control |
|---|---|---|
| **Đề Luyện 01** | `QLSinhVien` | Học bổng bậc thang, tuổi `>= 17`, điểm hệ 4 (`0..4`), tín chỉ (`1..30`), lọc học lực + từ khóa |
| **Đề Luyện 02** | `QLBanHang` | Giảm giá % + VAT từ bảng cha, `CheckBox` thanh toán, lọc khoảng ngày, tách Đã thu / Công nợ |
| **Đề Luyện 03** | `QLThuePhong` | `DATEDIFF` số ngày ở (`>= 1`), phụ thu vượt 2 khách, `CCCD` 12 số, số ngày ở trung bình |
| **Đề Luyện 04** | `QLThuVien` | `DateTimePicker` ngày `NULL` (`ShowCheckBox`), tiền phạt `5.000đ/ngày`, lọc `Chưa trả` / `Quá hạn` |
| **Đề Luyện 05** | `QLHoaHong` | `RadioButton` chữ (`Bán`/`Cho thuê`), quy tắc chéo thưởng, lọc khoảng giá trị |

---

## 📋 ĐỀ LUYỆN 01: HỆ THỐNG QUẢN LÝ SINH VIÊN & HỌC BỔNG (`QLSinhVien`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLSinhVien') IS NULL CREATE DATABASE QLSinhVien;
GO
USE QLSinhVien;
GO
IF OBJECT_ID(N'dbo.SinhVien', N'U') IS NOT NULL DROP TABLE dbo.SinhVien;
IF OBJECT_ID(N'dbo.Khoa', N'U') IS NOT NULL DROP TABLE dbo.Khoa;
GO

CREATE TABLE Khoa (
    MaKhoa NVARCHAR(10) PRIMARY KEY,
    TenKhoa NVARCHAR(100) NOT NULL
);

CREATE TABLE SinhVien (
    MaSV NVARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(60) NOT NULL,
    GioiTinh BIT NOT NULL,
    NgaySinh DATE NOT NULL,
    MaKhoa NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES Khoa(MaKhoa),
    DiemTB FLOAT NOT NULL,
    TinChi INT NOT NULL,
    NgayNhapHoc DATE NOT NULL
);
GO

INSERT INTO Khoa VALUES
(N'CNTT', N'Công nghệ thông tin'),
(N'KT',   N'Kinh tế'),
(N'NN',   N'Ngôn ngữ Anh'),
(N'CK',   N'Cơ khí');

INSERT INTO SinhVien VALUES
(N'SV0001', N'Nguyễn Minh Khôi', 1, '2005-03-15', N'CNTT', 3.72, 18, '2023-09-05'),
(N'SV0002', N'Trần Ngọc Diệp',   0, '2005-11-20', N'KT',   3.35, 16, '2023-09-05'),
(N'SV0003', N'Lê Hoàng Phúc',    1, '2004-07-08', N'CNTT', 2.85, 20, '2022-09-05'),
(N'SV0004', N'Phạm Thảo Vy',     0, '2006-01-12', N'NN',   3.81, 15, '2024-09-05'),
(N'SV0005', N'Vũ Quang Hải',     1, '2005-08-30', N'CK',   3.18, 18, '2023-09-05'),
(N'SV0006', N'Đỗ Bảo Châu',      0, '2006-05-02', N'KT',   3.60, 17, '2024-09-05');
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `Khoa` | `MaKhoa`, `TenKhoa` | `nvarchar(10/100)` | Mã khoa (PK) và Tên khoa |
| `SinhVien` | `MaSV`, `HoTen`, `GioiTinh`, `NgaySinh` | `nvarchar/bit/date` | Mã SV (PK), Họ tên, Giới tính (`1`: Nam, `0`: Nữ), Ngày sinh |
| | `MaKhoa`, `DiemTB`, `TinChi`, `NgayNhapHoc` | `nvarchar/float/int/date` | Khóa ngoại `Khoa`, Điểm TB hệ 4, Số tín chỉ, Ngày nhập học |

### II. FORM 1 – `frmQuanLySinhVien`: QUẢN LÝ SINH VIÊN & HỌC BỔNG (5 điểm)
![Form 1 Đề Luyện 01](Images/LT01_Form1.png)

– Kết nối CSDL `QLSinhVien`. Hiển thị lưới như hình (`Học phí = TinChi × 450.000`; `Học bổng = 2.000.000` nếu `DiemTB >= 3.6`, `1.000.000` nếu `3.2 <= DiemTB < 3.6`, ngược lại `0`; `Thực đóng = Học phí - Học bổng`). Nạp `ComboBox` Khoa. **(1 điểm)**  
– Chọn dòng trên lưới: đổ dữ liệu lên điều khiển, khóa `txtMaSV`. **(0,5 điểm)**  
– Nút **Thêm (`&Thêm` – `Alt+T`)**: `MaSV` dạng `SV` + 4 chữ số (`SV0007`), không trùng; không trống họ tên; `DiemTB` số thực `0,0 – 4,0` (nhận `,`/`.`); `TinChi` nguyên `1 – 30`; đủ **17 tuổi trở lên** tính đến ngày nhập học. **(1,5 điểm)**  
– Nút **Sửa (`&Sửa` – `Alt+S`)** **(1 điểm)**; **Xóa (`&Xóa` – `Alt+X`)** hỏi xác nhận Yes/No **(0,5 điểm)**; **Làm mới (`&Làm mới` – `Alt+L`)**, **Thống kê (`Thống &kê` – `Alt+K`)**, **Thoát (`T&hoát` – `Alt+H`)** **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeSinhVien`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề Luyện 01](Images/LT01_Form2.png)

– Mở Form: `cboKhoa` có `"Tất cả"`, `cboHocLuc` (`Tất cả` / `Xuất sắc (>= 3.6)` / `Khá - Giỏi (3.2 - 3.59)` / `Khá/TB (< 3.2)`), `txtTuKhoa` trống. **(0,5 điểm)**  
– Nút **Tìm kiếm (`&Tìm kiếm` – `Alt+T`)**: lọc kết hợp `AND`; thông báo `"Không tìm thấy dữ liệu phù hợp"` nếu 0 dòng. **(1,25 điểm)**  
– Cập nhật **Thống kê**: *Tổng số sinh viên, Số SV đạt học bổng, Tổng tiền thực đóng, Điểm TB cao nhất*. Nút **Đóng (`Đó&ng` – `Alt+N`)**. **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề Luyện 01](Images/LT01_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; báo cáo `"DANH SÁCH THU HỌC PHÍ SINH VIÊN"` (đơn vị `"TRƯỜNG ĐẠI HỌC AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã SV, Họ tên, Điểm TB, Học bổng, Thực đóng*) gom nhóm theo `TenKhoa` kèm số bản ghi **(1 điểm)**; dòng tổng cộng Học bổng & Thực đóng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 📋 ĐỀ LUYỆN 02: HỆ THỐNG QUẢN LÝ BÁN HÀNG & THUẾ VAT (`QLBanHang`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLBanHang') IS NULL CREATE DATABASE QLBanHang;
GO
USE QLBanHang;
GO
IF OBJECT_ID(N'dbo.MatHang', N'U') IS NOT NULL DROP TABLE dbo.MatHang;
IF OBJECT_ID(N'dbo.LoaiHang', N'U') IS NOT NULL DROP TABLE dbo.LoaiHang;
GO

CREATE TABLE LoaiHang (
    MaLoai NVARCHAR(10) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL,
    TyLeThueVAT FLOAT NOT NULL
);

CREATE TABLE MatHang (
    MaHang NVARCHAR(10) PRIMARY KEY,
    TenHang NVARCHAR(100) NOT NULL,
    MaLoai NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES LoaiHang(MaLoai),
    DonGia DECIMAL(18,0) NOT NULL,
    SoLuongBan INT NOT NULL,
    GiamGiaPhanTram FLOAT NOT NULL,
    NgayBan DATE NOT NULL,
    DaThanhToan BIT NOT NULL
);
GO

INSERT INTO LoaiHang VALUES
(N'L01', N'Thiết bị văn phòng', 10.0),
(N'L02', N'Điện gia dụng',       8.0),
(N'L03', N'Linh kiện máy tính', 10.0),
(N'L04', N'Nhu yếu phẩm',        5.0);

INSERT INTO MatHang VALUES
(N'MH001', N'Máy in Canon LBP2900',        N'L01', 3200000, 3,  5.0,  '2025-10-05', 1),
(N'MH002', N'Bàn phím cơ Keychron K2',     N'L03', 1850000, 5,  10.0, '2025-10-12', 1),
(N'MH003', N'Nồi cơm điện Sharp 1.8L',     N'L02', 1450000, 4,  0.0,  '2025-11-01', 0),
(N'MH004', N'Màn hình Dell 24 inch IPS',   N'L03', 3900000, 2,  7.5,  '2025-11-10', 1),
(N'MH005', N'Giấy in Double A A4 (Thùng)', N'L04',  420000, 10, 0.0,  '2025-11-18', 0);
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `LoaiHang` | `MaLoai`, `TenLoai`, `TyLeThueVAT` | `nvarchar` / `float` | Mã loại (PK), Tên loại hàng, Thuế VAT (%) |
| `MatHang` | `MaHang`, `TenHang`, `MaLoai` | `nvarchar` | Mã hàng (PK), Tên mặt hàng, Khóa ngoại `LoaiHang` |
| | `DonGia`, `SoLuongBan`, `GiamGiaPhanTram`, `NgayBan`, `DaThanhToan` | `decimal/int/float/date/bit` | Đơn giá, SL bán, Giảm giá (%), Ngày bán, Đã thanh toán (`1/0`) |

### II. FORM 1 – `frmQuanLyBanHang`: QUẢN LÝ BÁN HÀNG (5 điểm)
![Form 1 Đề Luyện 02](Images/LT02_Form1.png)

– Hiển thị lưới như hình (`Tổng TT = DonGia × SoLuongBan × (1 - GiamGiaPhanTram/100) × (1 + TyLeThueVAT/100)`). Nạp `ComboBox` Loại hàng. **(1 điểm)**  
– Chọn dòng đổ dữ liệu lên điều khiển (`chkDaThanhToan` là `CheckBox`), khóa `txtMaHang`. **(0,5 điểm)**  
– Nút **Thêm (`Alt+T`)**: `MaHang` dạng `MH` + 3 chữ số, không trùng; `DonGia` `10.000 – 500.000.000`; `SoLuongBan` nguyên `1 – 10.000`; `GiamGiaPhanTram` thực `0 – 50`; `NgayBan <= Ngày hiện tại`. **(1,5 điểm)**  
– Nút **Sửa (`Alt+S`)** **(1 điểm)**; **Xóa (`Alt+X`)** **(0,5 điểm)**; **Làm mới (`Alt+L`)**, **Thống kê (`Alt+K`)**, **Thoát (`Alt+H`)** **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeDoanhThu`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề Luyện 02](Images/LT02_Form2.png)

– Mở Form: `cboLoaiHang` (`Tất cả`), `cboThanhToan` (`Tất cả` / `Đã thanh toán` / `Công nợ`), `dtpTuNgay` & `dtpDenNgay` (bật `ShowCheckBox = true`). **(0,5 điểm)**  
– Lọc kết hợp `AND`; thông báo nếu 0 dòng. **(1,25 điểm)**  
– Cập nhật **Thống kê**: *Tổng đơn hàng, Doanh thu đã thu, Công nợ chưa thu*. Nút **Đóng (`Alt+N`)**. **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề Luyện 02](Images/LT02_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; báo cáo `"BÁO CÁO DOANH THU BÁN HÀNG"` (đơn vị `"CÔNG TY TNHH THƯƠNG MẠI AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã hàng, Tên mặt hàng, Ngày bán, Số lượng, Tổng thanh toán*) gom nhóm theo `TenLoai` kèm số bản ghi **(1 điểm)**; dòng tổng cộng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 📋 ĐỀ LUYỆN 03: HỆ THỐNG QUẢN LÝ THUÊ PHÒNG KHÁCH SẠN (`QLThuePhong`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLThuePhong') IS NULL CREATE DATABASE QLThuePhong;
GO
USE QLThuePhong;
GO
IF OBJECT_ID(N'dbo.PhieuThue', N'U') IS NOT NULL DROP TABLE dbo.PhieuThue;
IF OBJECT_ID(N'dbo.LoaiPhong', N'U') IS NOT NULL DROP TABLE dbo.LoaiPhong;
GO

CREATE TABLE LoaiPhong (
    MaLP NVARCHAR(10) PRIMARY KEY,
    TenLP NVARCHAR(100) NOT NULL,
    DonGiaNgay DECIMAL(18,0) NOT NULL
);

CREATE TABLE PhieuThue (
    MaPhieu NVARCHAR(10) PRIMARY KEY,
    TenKhach NVARCHAR(60) NOT NULL,
    CCCD NVARCHAR(12) NOT NULL,
    MaLP NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES LoaiPhong(MaLP),
    NgayNhan DATE NOT NULL,
    NgayTra DATE NOT NULL,
    SoKhach INT NOT NULL,
    DaTraPhong BIT NOT NULL
);
GO

INSERT INTO LoaiPhong VALUES
(N'STD', N'Standard (Tiêu chuẩn)', 450000),
(N'DLX', N'Deluxe (Cao cấp)',      850000),
(N'VIP', N'VIP Suite',            1500000),
(N'FAM', N'Family (Gia đình)',    1200000);

INSERT INTO PhieuThue VALUES
(N'PT001', N'Nguyễn Văn An',   N'001090001234', N'STD', '2025-11-01', '2025-11-03', 2, 1),
(N'PT002', N'Lê Thị Bích',     N'079195005678', N'DLX', '2025-11-05', '2025-11-08', 3, 1),
(N'PT003', N'Trần Quốc Đạt',   N'048088009012', N'VIP', '2025-11-15', '2025-11-15', 2, 1),
(N'PT004', N'Phạm Hồng Nhung', N'001198003456', N'FAM', '2025-11-24', '2025-11-28', 5, 0),
(N'PT005', N'Đặng Minh Tuấn',  N'031092007890', N'DLX', '2025-11-26', '2025-11-29', 1, 0);
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `LoaiPhong` | `MaLP`, `TenLP`, `DonGiaNgay` | `nvarchar` / `decimal` | Mã loại (PK), Tên loại phòng, Giá thuê/ngày |
| `PhieuThue` | `MaPhieu`, `TenKhach`, `CCCD`, `MaLP`, `NgayNhan`, `NgayTra`, `SoKhach`, `DaTraPhong` | `nvarchar/date/int/bit` | Mã phiếu (PK), Khách hàng, CCCD 12 số, Ngày nhận/trả, Số khách, Đã trả phòng |

### II. FORM 1 – `frmQuanLyPhieuThue`: QUẢN LÝ THUÊ PHÒNG (5 điểm)
![Form 1 Đề Luyện 03](Images/LT03_Form1.png)

– Hiển thị lưới như hình (`Số ngày`: trong ngày vẫn tính tối thiểu `1` ngày; `Phụ thu`: nếu `> 2` khách mỗi khách vượt thêm `150.000 đ`; `Thành tiền = Số ngày × DonGiaNgay + Phụ thu`). **(1 điểm)**  
– Chọn dòng đổ lên điều khiển (`chkDaTraPhong`), khóa `txtMaPhieu`. **(0,5 điểm)**  
– Nút **Thêm (`Alt+T`)**: `MaPhieu` dạng `PT` + 3 chữ số, không trùng; `CCCD` đúng 12 chữ số (`^\d{12}$`); `NgayTra >= NgayNhan`; `SoKhach` nguyên `1 – 6`. **(1,5 điểm)**  
– Nút **Sửa (`Alt+S`)** **(1 điểm)**; **Xóa (`Alt+X`)** **(0,5 điểm)**; **Làm mới (`Alt+L`)**, **Thống kê (`Alt+K`)**, **Thoát (`Alt+H`)** **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeKhachSan`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề Luyện 03](Images/LT03_Form2.png)

– Bộ lọc `cboLoaiPhong` (`Tất cả`), `cboTrangThai` (`Tất cả` / `Đã trả phòng` / `Đang ở`), `txtTimKhach` (tìm theo Tên khách hoặc CCCD). **(1,75 điểm)**  
– Thống kê: *Tổng số phiếu, Số phiếu đang ở, Số ngày ở TB, Tổng doanh thu*. Nút **Đóng (`Alt+N`)**. **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề Luyện 03](Images/LT03_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; báo cáo `"BẢNG KÊ DOANH THU THUÊ PHÒNG"` (đơn vị `"KHÁCH SẠN AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã phiếu, Tên khách, Số ngày, Phụ thu, Thành tiền*) gom nhóm theo `TenLP` kèm số bản ghi **(1 điểm)**; dòng tổng cộng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 📋 ĐỀ LUYỆN 04: HỆ THỐNG QUẢN LÝ MƯỢN TRẢ THƯ VIỆN (`QLThuVien`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLThuVien') IS NULL CREATE DATABASE QLThuVien;
GO
USE QLThuVien;
GO
IF OBJECT_ID(N'dbo.PhieuMuon', N'U') IS NOT NULL DROP TABLE dbo.PhieuMuon;
IF OBJECT_ID(N'dbo.TheLoai', N'U') IS NOT NULL DROP TABLE dbo.TheLoai;
GO

CREATE TABLE TheLoai (
    MaTL NVARCHAR(10) PRIMARY KEY,
    TenTL NVARCHAR(100) NOT NULL
);

CREATE TABLE PhieuMuon (
    MaPM NVARCHAR(10) PRIMARY KEY,
    TenDocGia NVARCHAR(60) NOT NULL,
    TenSach NVARCHAR(120) NOT NULL,
    MaTL NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES TheLoai(MaTL),
    NgayMuon DATE NOT NULL,
    HanTra DATE NOT NULL,
    NgayThucTra DATE NULL,
    GiaSach DECIMAL(18,0) NOT NULL
);
GO

INSERT INTO TheLoai VALUES
(N'TL01', N'Lập trình & CNTT'),
(N'TL02', N'Kinh tế - Quản trị'),
(N'TL03', N'Văn học'),
(N'TL04', N'Ngoại ngữ');

INSERT INTO PhieuMuon VALUES
(N'PM001', N'Hoàng Gia Bảo',  N'Clean Code',                    N'TL01', '2025-10-10', '2025-10-24', '2025-10-28', 250000),
(N'PM002', N'Nguyễn Mai Anh', N'Nhà giả kim',                   N'TL03', '2025-11-01', '2025-11-15', '2025-11-12', 110000),
(N'PM003', N'Trần Đức Thịnh', N'Cấu trúc dữ liệu & Giải thuật', N'TL01', '2025-11-05', '2025-11-19', NULL,         195000),
(N'PM004', N'Lê Phương Thảo', N'Ngữ pháp tiếng Anh thực hành',  N'TL04', '2025-11-20', '2025-12-05', NULL,         160000),
(N'PM005', N'Phạm Quốc Việt', N'Nguyên lý Marketing',           N'TL02', '2025-10-20', '2025-11-03', NULL,         220000);
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `TheLoai` | `MaTL`, `TenTL` | `nvarchar(10/100)` | Mã thể loại (PK) và Tên thể loại |
| `PhieuMuon` | `MaPM`, `TenDocGia`, `TenSach`, `MaTL` | `nvarchar` | Mã phiếu mượn (PK), Độc giả, Tên sách, Thể loại |
| | `NgayMuon`, `HanTra`, `NgayThucTra`, `GiaSach` | `date` (`NULL`) / `decimal` | Ngày mượn, Hạn trả, Ngày thực trả (`NULL` nếu chưa trả), Giá sách |

### II. FORM 1 – `frmQuanLyMuonSach`: QUẢN LÝ MƯỢN TRẢ SÁCH (5 điểm)
![Form 1 Đề Luyện 04](Images/LT04_Form1.png)

– Hiển thị lưới như hình (`Tình trạng`: `"Đã trả"` nếu có `NgayThucTra`, `"Quá hạn"` nếu chưa trả & hôm nay `> HanTra`, ngược lại `"Đang mượn"`; `Tiền phạt = Số ngày trễ × 5.000 đ`). **(1 điểm)**  
– `dtpNgayThucTra` bật `ShowCheckBox = true` (bỏ tích nếu `NgayThucTra IS NULL`), khóa `txtMaPM`. **(0,5 điểm)**  
– Nút **Thêm (`Alt+T`)**: `MaPM` mẫu `PM` + 3 chữ số, không trùng; `GiaSach` từ `10.000 – 5.000.000`; `HanTra >= NgayMuon`; nếu tích `NgayThucTra` thì `NgayThucTra >= NgayMuon`. **(1,5 điểm)**  
– Nút **Sửa (`Alt+S`)** **(1 điểm)**; **Xóa (`Alt+X`)** **(0,5 điểm)**; **Làm mới (`Alt+L`)**, **Thống kê (`Alt+K`)**, **Thoát (`Alt+H`)** **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeMuonTra`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề Luyện 04](Images/LT04_Form2.png)

– Bộ lọc `cboTheLoai` (`Tất cả`), `cboTinhTrang` (`Tất cả` / `Đã trả` / `Chưa trả` / `Đang quá hạn`), `txtTuKhoa` (tìm theo `TenDocGia` hoặc `TenSach`). **(1,75 điểm)**  
– Thống kê: *Tổng phiếu mượn, Số phiếu chưa trả, Tiền phạt cao nhất, Tổng tiền phạt*. Nút **Đóng (`Alt+N`)**. **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề Luyện 04](Images/LT04_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; báo cáo `"BẢNG KÊ MƯỢN TRẢ & PHẠT QUÁ HẠN"` (đơn vị `"THƯ VIỆN TRƯỜNG ĐẠI HỌC AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã PM, Độc giả, Hạn trả, Tình trạng, Tiền phạt*) gom nhóm theo `TenTL` kèm số bản ghi **(1 điểm)**; dòng tổng cộng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 📋 ĐỀ LUYỆN 05: HỆ THỐNG QUẢN LÝ HOA HỒNG MÔI GIỚI BĐS (`QLHoaHong`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLHoaHong') IS NULL CREATE DATABASE QLHoaHong;
GO
USE QLHoaHong;
GO
IF OBJECT_ID(N'dbo.NhanVienMG', N'U') IS NOT NULL DROP TABLE dbo.NhanVienMG;
IF OBJECT_ID(N'dbo.DuAn', N'U') IS NOT NULL DROP TABLE dbo.DuAn;
GO

CREATE TABLE DuAn (
    MaDA NVARCHAR(10) PRIMARY KEY,
    TenDA NVARCHAR(100) NOT NULL,
    KhuVuc NVARCHAR(50) NOT NULL
);

CREATE TABLE NhanVienMG (
    MaGD NVARCHAR(10) PRIMARY KEY,
    TenNV NVARCHAR(60) NOT NULL,
    MaDA NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES DuAn(MaDA),
    LoaiGiaoDich NVARCHAR(20) NOT NULL,
    GiaTriGD DECIMAL(18,0) NOT NULL,
    ThuongThem DECIMAL(18,0) NOT NULL,
    NgayGD DATE NOT NULL
);
GO

INSERT INTO DuAn VALUES
(N'DA01', N'Vinhomes Smart City', N'Hà Nội'),
(N'DA02', N'Vinhomes Grand Park', N'TP.HCM'),
(N'DA03', N'Sun Grand Marina',    N'Quảng Ninh'),
(N'DA04', N'Ecopark SwanLake',    N'Hưng Yên');

INSERT INTO NhanVienMG VALUES
(N'MG001', N'Nguyễn Tiến Đạt', N'DA01', N'Bán',      6500000000, 15000000, '2025-10-08'),
(N'MG002', N'Trần Lan Hương',  N'DA02', N'Bán',      3200000000,  5000000, '2025-10-19'),
(N'MG003', N'Lê Đức Mạnh',     N'DA01', N'Cho thuê',  240000000,  2000000, '2025-11-03'),
(N'MG004', N'Phạm Ngọc Bích',  N'DA03', N'Bán',      8000000000, 20000000, '2025-11-11'),
(N'MG005', N'Vũ Hoàng Sơn',    N'DA04', N'Cho thuê',  180000000,  1500000, '2025-11-22');
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `DuAn` | `MaDA`, `TenDA`, `KhuVuc` | `nvarchar` | Mã dự án (PK), Tên dự án, Khu vực |
| `NhanVienMG` | `MaGD`, `TenNV`, `MaDA`, `LoaiGiaoDich`, `GiaTriGD`, `ThuongThem`, `NgayGD` | `nvarchar/decimal/date` | Mã GD (PK), Nhân viên, Dự án, Loại GD (`Bán` / `Cho thuê`), Giá trị GD, Thưởng thêm, Ngày GD |

### II. FORM 1 – `frmQuanLyHoaHong`: QUẢN LÝ HOA HỒNG MÔI GIỚI (5 điểm)
![Form 1 Đề Luyện 05](Images/LT05_Form1.png)

– Hiển thị lưới như hình (`Hoa hồng`: `"Bán"` `>= 5 tỷ` tính `2%`, `"Bán"` `< 5 tỷ` tính `1,5%`, `"Cho thuê"` tính `5%`; `Thực nhận = (Hoa hồng + ThuongThem) × 0,9`). **(1 điểm)**  
– Chọn dòng đổ lên điều khiển (`rdoBan`, `rdoThue` tương ứng `"Bán"` / `"Cho thuê"`), khóa `txtMaGD`. **(0,5 điểm)**  
– Nút **Thêm (`Alt+T`)**: `MaGD` mẫu `MG` + 3 chữ số, không trùng; `GiaTriGD` `50.000.000 – 500.000.000.000`; `ThuongThem >= 0`; nếu `"Cho thuê"` thì `ThuongThem <= 10.000.000 đ`. **(1,5 điểm)**  
– Nút **Sửa (`Alt+S`)** **(1 điểm)**; **Xóa (`Alt+X`)** **(0,5 điểm)**; **Làm mới (`Alt+L`)**, **Thống kê (`Alt+K`)**, **Thoát (`Alt+H`)** **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeHoaHong`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề Luyện 05](Images/LT05_Form2.png)

– Bộ lọc `cboDuAn` (`Tất cả`), `cboLoaiGD` (`Tất cả` / `Bán` / `Cho thuê`), `txtGiaTu` (lọc `GiaTriGD >=`), `txtTuKhoa` (tìm theo Tên NV hoặc Khu vực). **(1,75 điểm)**  
– Thống kê: *Tổng số giao dịch, Hoa hồng TB, Thực nhận cao nhất, Tổng giá trị GD*. Nút **Đóng (`Alt+N`)**. **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề Luyện 05](Images/LT05_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; báo cáo `"BẢNG TỔNG HỢP HOA HỒNG MÔI GIỚI"` (đơn vị `"SÀN BẤT ĐỘNG SẢN AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã GD, Nhân viên, Loại GD, Hoa hồng, Thực nhận*) gom nhóm theo `KhuVuc` kèm số bản ghi **(1 điểm)**; dòng tổng cộng Hoa hồng & Thực nhận, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.
