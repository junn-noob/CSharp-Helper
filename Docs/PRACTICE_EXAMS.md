# 🎯 3 BỘ ĐỀ THI MẪU LUYỆN TẬP BỔ SUNG (BÁM SÁT CẤU TRÚC ĐỀ MẪU — KÈM HÌNH THIẾT KẾ)

Ba bộ đề thi thực hành WinForms & SQL Server dưới đây trình bày theo **đúng chuẩn đề thi 75 phút (10 điểm)** kèm **Bảng mô tả CSDL + Hình thiết kế Form 1, Form 2 và Báo cáo mẫu** (không kèm code đáp án) để bạn tự luyện làm bài.

---

## 📋 ĐỀ SỐ 02: HỆ THỐNG QUẢN LÝ PHÒNG KHÁM & BÁC SĨ (`QLPhongKham`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLPhongKham') IS NULL CREATE DATABASE QLPhongKham;
GO
USE QLPhongKham;
GO
IF OBJECT_ID(N'dbo.BacSi', N'U') IS NOT NULL DROP TABLE dbo.BacSi;
IF OBJECT_ID(N'dbo.ChuyenKhoa', N'U') IS NOT NULL DROP TABLE dbo.ChuyenKhoa;
GO

CREATE TABLE ChuyenKhoa (
    MaCK NVARCHAR(10) PRIMARY KEY,
    TenCK NVARCHAR(100) NOT NULL
);

CREATE TABLE BacSi (
    MaBS NVARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(50) NOT NULL,
    GioiTinh BIT NOT NULL,
    NgaySinh DATE NOT NULL,
    MaCK NVARCHAR(10) FOREIGN KEY REFERENCES ChuyenKhoa(MaCK),
    DonGiaKham DECIMAL(18,0) NOT NULL,
    NgayVaoLam DATE NOT NULL
);

INSERT INTO ChuyenKhoa VALUES 
(N'CK01', N'Nội tổng quát'), 
(N'CK02', N'Răng Hàm Mặt'), 
(N'CK03', N'Tai Mũi Họng'),
(N'CK04', N'Nhi khoa');

INSERT INTO BacSi VALUES
(N'BS001', N'Nguyễn Hoài Nam', 1, '1985-04-12', N'CK01', 150000, '2015-01-10'),
(N'BS002', N'Trần Thu Hà',     0, '1992-08-20', N'CK02', 200000, '2019-06-01'),
(N'BS003', N'Lê Quốc Anh',     1, '1988-11-05', N'CK03', 180000, '2016-09-15'),
(N'BS004', N'Phạm Mỹ Linh',    0, '1995-02-14', N'CK04', 250000, '2021-03-01'),
(N'BS005', N'Đỗ Minh Trí',     1, '1990-10-30', N'CK01', 160000, '2018-05-20');
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `ChuyenKhoa` | `MaCK`, `TenCK` | `nvarchar(10/100)` | Mã chuyên khoa (PK) và Tên chuyên khoa |
| `BacSi` | `MaBS`, `HoTen`, `GioiTinh`, `NgaySinh`, `MaCK`, `DonGiaKham`, `NgayVaoLam` | `nvarchar/bit/date/decimal` | Mã BS (PK), Họ tên, Giới tính (`1/0`), Ngày sinh, Chuyên khoa, Đơn giá khám, Ngày vào làm |

### II. FORM 1 – `frmQuanLyBacSi`: QUẢN LÝ BÁC SĨ (5 điểm)
![Form 1 Đề 02 Phòng khám](Images/BS02_Form1.png)

– Kết nối CSDL `QLPhongKham`. Hiển thị lưới như hình (`Phụ cấp ngoài giờ = DonGiaKham × 1,5`). Nạp `ComboBox` Chuyên khoa (`TenCK`/`MaCK`). **(1 điểm)**  
– Chọn một dòng đổ thông tin lên điều khiển (`rdoNam`, `rdoNu`), khóa `txtMaBS`. **(0,5 điểm)**  
– Nút **Thêm (`&Thêm` – `Alt+T`)**: `MaBS` dạng `BS` + 3 chữ số (`BS006`), không trùng; không trống họ tên; đủ **24 tuổi trở lên** tính đến ngày vào làm; `DonGiaKham` từ `100.000 – 2.000.000 đ`. **(1,5 điểm)**  
– Nút **Sửa (`&Sửa` – `Alt+S`)** **(1 điểm)**; **Xóa (`&Xóa` – `Alt+X`)** hỏi `"Bạn có chắc chắn muốn xóa bác sĩ … không?"` **(0,5 điểm)**; **Làm mới (`&Làm mới` – `Alt+L`)**, **Thống kê (`Thống &kê` – `Alt+K`)**, **Thoát (`T&hoát` – `Alt+H`)** **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeBacSi`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề 02 Phòng khám](Images/BS02_Form2.png)

– Mở Form: `cboChuyenKhoa` có `"Tất cả"` ở đầu danh sách, `cboGioiTinh` gồm `Tất cả`, `Nam`, `Nữ`. **(0,5 điểm)**  
– Nút **Tìm kiếm (`&Tìm kiếm` – `Alt+T`)**: lọc kết hợp `AND`; thông báo `"Không tìm thấy dữ liệu phù hợp"` nếu 0 kết quả. **(1,25 điểm)**  
– Cập nhật **Thống kê**: *Số lượng bác sĩ, Tổng đơn giá khám, Đơn giá khám cao nhất*. Nút **Đóng (`Đó&ng` – `Alt+N`)**. **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề 02 Phòng khám](Images/BS02_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; báo cáo `"BẢNG KÊ ĐƠN GIÁ KHÁM BÁC SĨ"` (đơn vị `"PHÒNG KHÁM ĐA KHOA AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã BS, Họ tên, Ngày sinh, Đơn giá khám, Phụ cấp ngoài giờ*) gom nhóm theo `TenCK` kèm số bản ghi **(1 điểm)**; dòng tổng cộng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 📋 ĐỀ SỐ 03: HỆ THỐNG QUẢN LÝ SẢN PHẨM ĐIỆN MÁY (`QLDienMay`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLDienMay') IS NULL CREATE DATABASE QLDienMay;
GO
USE QLDienMay;
GO
IF OBJECT_ID(N'dbo.SanPham', N'U') IS NOT NULL DROP TABLE dbo.SanPham;
IF OBJECT_ID(N'dbo.NhomHang', N'U') IS NOT NULL DROP TABLE dbo.NhomHang;
GO

CREATE TABLE NhomHang (
    MaNhom NVARCHAR(10) PRIMARY KEY,
    TenNhom NVARCHAR(100) NOT NULL
);

CREATE TABLE SanPham (
    MaSP NVARCHAR(10) PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    MaNhom NVARCHAR(10) FOREIGN KEY REFERENCES NhomHang(MaNhom),
    DonGiaNhap DECIMAL(18,0) NOT NULL,
    TiLeLai FLOAT NOT NULL,
    SoLuongTon INT NOT NULL,
    NgayNhap DATE NOT NULL
);

INSERT INTO NhomHang VALUES 
(N'NH01', N'Tivi - Âm thanh'), 
(N'NH02', N'Tủ lạnh - Tủ đông'), 
(N'NH03', N'Máy giặt - Máy sấy'),
(N'NH04', N'Gia dụng');

INSERT INTO SanPham VALUES
(N'SP001', N'Smart Tivi Samsung 4K 55 inch',   N'NH01',  8500000, 15.0, 12, '2024-01-15'),
(N'SP002', N'Tủ lạnh Panasonic Inverter 322L', N'NH02', 11200000, 12.5,  8, '2024-02-10'),
(N'SP003', N'Máy giặt Electrolux 10kg',        N'NH03',  9400000, 18.0, 15, '2024-01-20'),
(N'SP004', N'Nồi chiên không dầu Philips 6.2L',N'NH04',  1850000, 25.0, 30, '2024-03-05'),
(N'SP005', N'Loa thanh Sony Soundbar 2.1',     N'NH01',  2900000, 20.0, 20, '2024-02-28');
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `NhomHang` | `MaNhom`, `TenNhom` | `nvarchar(10/100)` | Mã nhóm (PK) và Tên nhóm hàng |
| `SanPham` | `MaSP`, `TenSP`, `MaNhom`, `DonGiaNhap`, `TiLeLai`, `SoLuongTon`, `NgayNhap` | `nvarchar/decimal/float/int/date` | Mã SP (PK), Tên SP, Nhóm hàng, Giá nhập, Tỉ lệ lãi (%), Tồn kho, Ngày nhập |

### II. FORM 1 – `frmQuanLySanPham`: QUẢN LÝ SẢN PHẨM (5 điểm)
![Form 1 Đề 03 Điện máy](Images/BS03_Form1.png)

– Hiển thị lưới như hình (`Giá bán dự kiến = DonGiaNhap × (1 + TiLeLai / 100)`). Nạp `ComboBox` Nhóm hàng. **(1 điểm)**  
– Chọn dòng đổ dữ liệu lên các ô nhập, khóa `txtMaSP`. **(0,5 điểm)**  
– Nút **Thêm (`Alt+T`)**: `MaSP` dạng `SP` + 3 chữ số (`SP006`), không trùng; `DonGiaNhap` từ `50.000 – 100.000.000`; `TiLeLai` số thực `5,0 – 50,0` (nhận dấu `,`/`.`); `SoLuongTon` nguyên `0 – 1.000`; `NgayNhap <= Ngày hiện tại`. **(1,5 điểm)**  
– Nút **Sửa (`Alt+S`)** **(1 điểm)**; **Xóa (`Alt+X`)** **(0,5 điểm)**; **Làm mới (`Alt+L`)**, **Thống kê (`Alt+K`)**, **Thoát (`Alt+H`)** **(0,5 điểm)**.

### III. FORM 2 – `frmTraCuuSanPham`: TRA CỨU & THỐNG KÊ (2,5 điểm)
![Form 2 Đề 03 Điện máy](Images/BS03_Form2.png)

– Bộ lọc `cboNhomHang` (`Tất cả`), `cboTonKho` (`Tất cả` / `Còn hàng (> 0)` / `Hết hàng (= 0)`), `txtTuKhoa` (tìm theo Tên SP). **(1,75 điểm)**  
– Thống kê: *Tổng số mặt hàng, Tổng vốn tồn kho (`SUM(DonGiaNhap × SoLuongTon)`), Giá bán dự kiến cao nhất*. Nút **Đóng (`Alt+N`)**. **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề 03 Điện máy](Images/BS03_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; báo cáo `"BẢNG KÊ SẢN PHẨM TỒN KHO"` (đơn vị `"SIÊU THỊ ĐIỆN MÁY AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã SP, Tên sản phẩm, SL tồn, Đơn giá nhập, Giá bán dự kiến*) gom nhóm theo `TenNhom` kèm số bản ghi **(1 điểm)**; dòng tổng cộng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 📋 ĐỀ SỐ 04: HỆ THỐNG QUẢN LÝ PHÒNG KHÁCH SẠN (`QLPhongKS`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLPhongKS') IS NULL CREATE DATABASE QLPhongKS;
GO
USE QLPhongKS;
GO
IF OBJECT_ID(N'dbo.Phong', N'U') IS NOT NULL DROP TABLE dbo.Phong;
IF OBJECT_ID(N'dbo.LoaiPhong', N'U') IS NOT NULL DROP TABLE dbo.LoaiPhong;
GO

CREATE TABLE LoaiPhong (
    MaLoai NVARCHAR(10) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

CREATE TABLE Phong (
    MaPhong NVARCHAR(10) PRIMARY KEY,
    TenPhong NVARCHAR(50) NOT NULL,
    MaLoai NVARCHAR(10) FOREIGN KEY REFERENCES LoaiPhong(MaLoai),
    Tang INT NOT NULL,
    DonGiaNgay DECIMAL(18,0) NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL,
    NgayDuaVaoSD DATE NOT NULL
);

INSERT INTO LoaiPhong VALUES 
(N'LP01', N'Phòng Đơn Tiêu Chuẩn (Standard Single)'), 
(N'LP02', N'Phòng Đôi Tiêu Chuẩn (Standard Double)'), 
(N'LP03', N'Phòng Hạng Sang (Deluxe VIP)'),
(N'LP04', N'Phòng Gia Đình (Family Suite)');

INSERT INTO Phong VALUES
(N'P101', N'Phòng 101', N'LP01', 1,  350000, N'Trống',     '2020-05-10'),
(N'P102', N'Phòng 102', N'LP02', 1,  550000, N'Đang thuê', '2020-05-10'),
(N'P201', N'Phòng 201', N'LP03', 2,  950000, N'Trống',     '2021-01-15'),
(N'P202', N'Phòng 202', N'LP04', 2, 1400000, N'Đang thuê', '2021-01-15'),
(N'P301', N'Phòng 301', N'LP03', 3, 1000000, N'Bảo trì',   '2022-08-01');
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `LoaiPhong` | `MaLoai`, `TenLoai` | `nvarchar(10/100)` | Mã loại (PK) và Tên loại phòng |
| `Phong` | `MaPhong`, `TenPhong`, `MaLoai`, `Tang`, `DonGiaNgay`, `TrangThai`, `NgayDuaVaoSD` | `nvarchar/int/decimal/date` | Mã phòng (PK), Tên phòng, Loại phòng, Tầng, Đơn giá ngày, Trạng thái (`Trống`/`Đang thuê`/`Bảo trì`), Ngày vào SD |

### II. FORM 1 – `frmQuanLyPhong`: QUẢN LÝ PHÒNG KHÁCH SẠN (5 điểm)
![Form 1 Đề 04 Khách sạn](Images/BS04_Form1.png)

– Hiển thị lưới như hình (`Giá giờ đầu = DonGiaNgay × 0,25`). Nạp `ComboBox` Loại phòng và `ComboBox` Trạng thái (`Trống`, `Đang thuê`, `Bảo trì`). **(1 điểm)**  
– Chọn dòng đổ lên điều khiển, khóa `txtMaPhong`. **(0,5 điểm)**  
– Nút **Thêm (`Alt+T`)**: `MaPhong` dạng `P` + 3 chữ số (`P302`), không trùng; `Tang` nguyên `1 – 15`; `DonGiaNgay` từ `200.000 – 15.000.000`; bắt buộc chọn Loại phòng & Trạng thái. **(1,5 điểm)**  
– Nút **Sửa (`Alt+S`)** **(1 điểm)**; **Xóa (`Alt+X`)** **(0,5 điểm)**; **Làm mới (`Alt+L`)**, **Thống kê (`Alt+K`)**, **Thoát (`Alt+H`)** **(0,5 điểm)**.

### III. FORM 2 – `frmThongKePhong`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề 04 Khách sạn](Images/BS04_Form2.png)

– Bộ lọc `cboLoaiPhong` (`Tất cả`), `cboTrangThai` (`Tất cả` / `Trống` / `Đang thuê` / `Bảo trì`). **(1,75 điểm)**  
– Thống kê: *Tổng số phòng, Số phòng đang trống, Đơn giá ngày cao nhất*. Nút **Đóng (`Alt+N`)**. **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề 04 Khách sạn](Images/BS04_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; báo cáo `"BẢNG KÊ DANH MỤC PHÒNG KHÁCH SẠN"` (đơn vị `"KHÁCH SẠN AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã phòng, Tên phòng, Tầng, Trạng thái, Đơn giá ngày*) gom nhóm theo `TenLoai` kèm số bản ghi **(1 điểm)**; dòng tổng cộng đơn giá ngày, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.
