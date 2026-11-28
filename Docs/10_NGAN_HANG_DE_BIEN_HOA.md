# 🎯 NGÂN HÀNG 6 ĐỀ BIẾN HÓA THỰC HÀNH (BÁM SÁT CẤU TRÚC ĐỀ MẪU — KÈM HÌNH THIẾT KẾ)

Cả 6 đề dưới đây được trình bày **đúng chuẩn cấu trúc đề thi kết thúc học phần 75 phút (10 điểm)**: **Cơ sở dữ liệu (Script SQL + Bảng mô tả cột) → Form 1 (kèm hình thiết kế + thang điểm 5đ) → Form 2 (kèm hình thiết kế + thang điểm 2,5đ) → Báo cáo RDLC (kèm hình mẫu + thang điểm 2,5đ)**, hoàn toàn không kèm code đáp án để bạn tự luyện thực hành.

| Mã đề | Bài toán & CSDL | Biến thể nghiệp vụ & Control trọng tâm |
|---|---|---|
| **Đề 06** | Quản lý Hóa đơn Tiền điện (`QLTienDien`) | Tiền điện lũy tiến 3 bậc kWh + VAT, `CheckBox` đã thu tiền, `ChiSoMoi >= ChiSoCu` |
| **Đề 07** | Quản lý Tiền nước Nhân khẩu (`QLTienNuoc`) | Định mức `4 m³/người` + vượt nhân `1,5` + 10% BVMT, `RadioButton` chữ |
| **Đề 08** | Quản lý Thu tiền Phòng trọ (`QLPhongTro`) | Tổng hợp 4 khoản phí, **2 `CheckBox`** trên Form, kiểm tra SĐT `^0\d{9}$` |
| **Đề 09** | Quản lý Bãi đỗ xe Ngày/Đêm (`QLBaiXe`) | Kết hợp **`DateTimePicker` ngày `NULL` (`ShowCheckBox`)** + `CheckBox` vé tháng |
| **Đề 10** | Quản lý Vận tải & Giao hàng (`QLVanChuyen`) | 2 ô số thực (`SoKm`, `TrongLuongKg`), phụ thu hỏa tốc 30%, giao trong `30 ngày` |
| **Đề 11** | Quản lý Hợp đồng Vay vốn (`QLTinDung`) | Tính ngày đáo hạn theo kỳ hạn `1–240` tháng, lãi đơn, kiểm tra `CCCD` 12 số |

---

## ⚡ ĐỀ SỐ 06: HỆ THỐNG QUẢN LÝ HÓA ĐƠN TIỀN ĐIỆN (`QLTienDien`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**  
**Đề bài:** Xây dựng ứng dụng Windows Forms bằng C# *"Quản lý hóa đơn tiền điện"* kết nối cơ sở dữ liệu SQL Server `QLTienDien`, gồm 2 Form và một báo cáo như mô tả dưới đây. Thiết kế giao diện tương tự hình minh họa; đặt tên điều khiển theo quy ước (`txt`, `cbo`, `dtp`, `chk`, `dgv`, `btn`, `lbl`…); gán phím tắt cho các nút bằng ký tự `&` trong thuộc tính `Text`.

### I. CƠ SỞ DỮ LIỆU
Chạy script SQL sau để tạo CSDL `QLTienDien` gồm 2 bảng `LoaiHo` và `CongToDien` cùng dữ liệu mẫu:
```sql
IF DB_ID(N'QLTienDien') IS NULL CREATE DATABASE QLTienDien;
GO
USE QLTienDien;
GO
IF OBJECT_ID(N'dbo.CongToDien', N'U') IS NOT NULL DROP TABLE dbo.CongToDien;
IF OBJECT_ID(N'dbo.LoaiHo', N'U') IS NOT NULL DROP TABLE dbo.LoaiHo;
GO

CREATE TABLE LoaiHo (
    MaLoai NVARCHAR(10) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL,
    ThueVAT FLOAT NOT NULL
);

CREATE TABLE CongToDien (
    MaHD NVARCHAR(10) PRIMARY KEY,
    TenChuHo NVARCHAR(60) NOT NULL,
    MaLoai NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES LoaiHo(MaLoai),
    ChiSoCu INT NOT NULL,
    ChiSoMoi INT NOT NULL,
    NgayChot DATE NOT NULL,
    DaThuTien BIT NOT NULL
);
GO

INSERT INTO LoaiHo VALUES
(N'GD', N'Hộ gia đình sinh hoạt', 8.0),
(N'KD', N'Hộ kinh doanh dịch vụ', 10.0),
(N'SX', N'Cơ sở sản xuất',        10.0),
(N'HC', N'Đơn vị hành chính',     8.0);

INSERT INTO CongToDien VALUES
(N'HD001', N'Nguyễn Văn Hùng', N'GD', 1200, 1245, '2025-11-10', 1),
(N'HD002', N'Trần Thị Mai',    N'GD', 2100, 2185, '2025-11-10', 1),
(N'HD003', N'Lê Quốc Bảo',     N'KD', 3400, 3620, '2025-11-12', 0),
(N'HD004', N'Phạm Minh Tuấn',  N'SX', 5000, 5450, '2025-11-15', 1),
(N'HD005', N'Đặng Thu Thảo',   N'GD', 1500, 1630, '2025-11-18', 0);
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `LoaiHo` | `MaLoai` | `nvarchar(10)` | Mã loại hộ – khóa chính |
| | `TenLoai` | `nvarchar(100)` | Tên loại hộ |
| | `ThueVAT` | `float` | Tỉ lệ thuế VAT (%) theo loại hộ |
| `CongToDien` | `MaHD` | `nvarchar(10)` | Mã hóa đơn – khóa chính |
| | `TenChuHo` | `nvarchar(60)` | Tên chủ hộ |
| | `MaLoai` | `nvarchar(10)` | Loại hộ – khóa ngoại tham chiếu `LoaiHo(MaLoai)` |
| | `ChiSoCu` | `int` | Chỉ số công tơ cũ |
| | `ChiSoMoi` | `int` | Chỉ số công tơ mới |
| | `NgayChot` | `date` | Ngày chốt chỉ số |
| | `DaThuTien` | `bit` | Trạng thái (`1`: Đã thu, `0`: Chưa thu) |

### II. FORM 1 – `frmQuanLyTienDien`: QUẢN LÝ HÓA ĐƠN TIỀN ĐIỆN (5 điểm)
![Form 1 Đề 06](Images/De06_Form1.png)

– Kết nối tới CSDL `QLTienDien`. Khi Form hiển thị: `DataGridView` hiển thị danh sách hóa đơn với các cột như hình, cột *"Loại hộ"* lấy `TenLoai` bằng `JOIN`; cột `Số kWh = ChiSoMoi - ChiSoCu`; cột `Tiền điện` tính lũy tiến 3 bậc (`0–50 kWh` giá `1.800 đ/kWh`; `51–100 kWh` giá `2.300 đ/kWh`; từ `kWh` thứ `101` trở lên giá `3.000 đ/kWh`); cột `Tổng tiền = Tiền điện × (1 + ThueVAT / 100)` (làm tròn đến đồng). `ComboBox` *"Loại hộ"* nạp từ `LoaiHo`. **(1 điểm)**  
– Khi chọn một dòng trên `DataGridView` thì thông tin của dòng đó hiển thị lên các điều khiển tương ứng (`chkDaThuTien` là `CheckBox`); ô *"Mã HĐ"* chuyển sang chỉ đọc. **(0,5 điểm)**  
– Nút **"Thêm"** (`Alt+T`): kiểm tra dữ liệu – không được để trống các ô bắt buộc; `MaHD` không được trùng, có dạng `"HD"` + 3 chữ số (VD: `HD006`); `ChiSoCu` và `ChiSoMoi` là số nguyên `>= 0` và `ChiSoMoi >= ChiSoCu`; `NgayChot` không vượt quá ngày hiện tại. Nếu hợp lệ thì thêm vào CSDL (dùng `SqlParameter`), thông báo thành công và nạp lại `DataGridView`; nếu sai thì thông báo lỗi cụ thể và đưa con trỏ về ô bị sai. **(1,5 điểm)**  
– Nút **"Sửa"** (`Alt+S`): yêu cầu đã chọn một dòng; kiểm tra dữ liệu như khi thêm (trừ trùng khóa) rồi cập nhật vào CSDL và nạp lại lưới. **(1 điểm)**  
– Nút **"Xóa"** (`Alt+X`): yêu cầu đã chọn một dòng; hỏi `"Bạn có chắc chắn muốn xóa hóa đơn … không?"` (`Yes/No`); chọn `Yes` thì xóa khỏi CSDL. **(0,5 điểm)**  
– Nút **"Làm mới"** (`Alt+L`) xóa trắng các ô nhập, bỏ chọn lưới và cho phép nhập mã mới; nút **"Thống kê"** (`Alt+K`) mở Form 2 dạng `ShowDialog`; nút **"Thoát"** (`Alt+H`) hỏi `"Bạn có muốn thoát không?"` (`Yes/No`) trước khi thoát. **(0,5 điểm)**

### III. FORM 2 – `frmThongKeTienDien`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề 06](Images/De06_Form2.png)

– Khi Form hiển thị: `ComboBox` *"Loại hộ"* có thêm mục `"Tất cả"` ở đầu danh sách và được chọn sẵn; `ComboBox` *"Trạng thái"* (`Tất cả` / `Đã thu` / `Chưa thu`) và *"Mức tiêu thụ"* (`Tất cả` / `<= 100 kWh` / `Vượt 100 kWh`) chọn mặc định `"Tất cả"`; `DataGridView` hiển thị toàn bộ hóa đơn. **(0,5 điểm)**  
– Nút **"Tìm kiếm"** (`Alt+T`): kết hợp lọc cả 3 điều kiện (`AND`). Nếu 0 bản ghi thỏa mãn thì thông báo `"Không tìm thấy dữ liệu phù hợp"`. **(1,25 điểm)**  
– Sau mỗi lần tìm kiếm, cập nhật nhóm **"Thống kê"** theo các bản ghi đang hiển thị: *Tổng số hóa đơn, Tổng điện năng (kWh), Tổng tiền chưa thu*. Nút **"Đóng"** (`Alt+N`) đóng Form 2. **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề 06](Images/De06_BaoCao.png)

– Nút **"Xuất báo cáo"** (`Alt+X`): nếu lưới đang rỗng thì thông báo `"Không có dữ liệu để xuất báo cáo"`; ngược lại mở Form hiển thị báo cáo từ đúng kết quả đang lọc. **(0,5 điểm)**  
– Báo cáo trình bày như mẫu: tên đơn vị `"CÔNG TY ĐIỆN LỰC AN PHÁT"`, tiêu đề `"BẢNG KÊ HÓA ĐƠN TIỀN ĐIỆN"`, ngày lập hiện tại và dòng điều kiện lọc truyền qua `Parameter`; bảng gồm: *STT, Mã HĐ, Chủ hộ, Số kWh, Tiền điện, Tổng tiền*; gom nhóm theo `TenLoai` kèm số bản ghi từng nhóm. **(1 điểm)**  
– Cuối báo cáo có dòng `TỔNG CỘNG` tính tổng tiền điện và tổng tiền; góc phải ký `"Người lập biểu"`, chân trang có số trang. **(0,5 điểm)**  
– Xuất báo cáo ra file PDF hoặc Excel qua `SaveFileDialog` / trình xem báo cáo. **(0,5 điểm)**

---

## 💧 ĐỀ SỐ 07: HỆ THỐNG QUẢN LÝ TIỀN NƯỚC SINH HOẠT (`QLTienNuoc`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**  
**Đề bài:** Xây dựng ứng dụng Windows Forms bằng C# *"Quản lý hóa đơn tiền nước"* kết nối CSDL `QLTienNuoc`, thiết kế giao diện tương tự hình minh họa, đặt tên điều khiển chuẩn quy ước và gán phím tắt `&`.

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLTienNuoc') IS NULL CREATE DATABASE QLTienNuoc;
GO
USE QLTienNuoc;
GO
IF OBJECT_ID(N'dbo.HoaDonNuoc', N'U') IS NOT NULL DROP TABLE dbo.HoaDonNuoc;
IF OBJECT_ID(N'dbo.KhuVuc', N'U') IS NOT NULL DROP TABLE dbo.KhuVuc;
GO

CREATE TABLE KhuVuc (
    MaKV NVARCHAR(10) PRIMARY KEY,
    TenKV NVARCHAR(100) NOT NULL,
    DonGiaCoBan DECIMAL(18,0) NOT NULL
);

CREATE TABLE HoaDonNuoc (
    MaHD NVARCHAR(10) PRIMARY KEY,
    TenHoGD NVARCHAR(60) NOT NULL,
    MaKV NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES KhuVuc(MaKV),
    SoNhanKhau INT NOT NULL,
    ChiSoCu INT NOT NULL,
    ChiSoMoi INT NOT NULL,
    NgayLap DATE NOT NULL,
    HinhThucTT NVARCHAR(20) NOT NULL
);
GO

INSERT INTO KhuVuc VALUES
(N'KV01', N'Nội thành Quận 1', 7500),
(N'KV02', N'Khu đô thị mới',   8500),
(N'KV03', N'Ngoại thành',      6000);

INSERT INTO HoaDonNuoc VALUES
(N'HN001', N'Hoàng Văn Nam',   N'KV01', 4, 310, 324, '2025-11-05', N'Chuyển khoản'),
(N'HN002', N'Nguyễn Thu Thủy', N'KV02', 3, 150, 170, '2025-11-08', N'Tiền mặt'),
(N'HN003', N'Trần Đình Trọng', N'KV01', 5, 420, 448, '2025-11-10', N'Chuyển khoản'),
(N'HN004', N'Lê Hồng Hạnh',    N'KV03', 2,  80,  86, '2025-11-12', N'Tiền mặt');
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `KhuVuc` | `MaKV` | `nvarchar(10)` | Mã khu vực – khóa chính |
| | `TenKV` | `nvarchar(100)` | Tên khu vực |
| | `DonGiaCoBan` | `decimal(18,0)` | Đơn giá 1 m³ trong định mức |
| `HoaDonNuoc` | `MaHD` | `nvarchar(10)` | Mã hóa đơn – khóa chính |
| | `TenHoGD` | `nvarchar(60)` | Tên hộ gia đình |
| | `MaKV` | `nvarchar(10)` | Khu vực – khóa ngoại tham chiếu `KhuVuc(MaKV)` |
| | `SoNhanKhau` | `int` | Số nhân khẩu |
| | `ChiSoCu` | `int` | Chỉ số đồng hồ cũ |
| | `ChiSoMoi` | `int` | Chỉ số đồng hồ mới |
| | `NgayLap` | `date` | Ngày lập hóa đơn |
| | `HinhThucTT` | `nvarchar(20)` | `"Chuyển khoản"` hoặc `"Tiền mặt"` |

### II. FORM 1 – `frmQuanLyTienNuoc`: QUẢN LÝ HÓA ĐƠN NƯỚC (5 điểm)
![Form 1 Đề 07](Images/De07_Form1.png)

– Kết nối CSDL `QLTienNuoc`. Hiển thị lưới gồm các cột như hình (`Số m³ = ChiSoMoi - ChiSoCu`; `Định mức = SoNhanKhau × 4`; nếu `Số m³ <= Định mức` thì `Tiền nước = Số m³ × DonGiaCoBan`, phần vượt định mức tính `1,5 × DonGiaCoBan`; `Tổng TT = Tiền nước × 1,10` gồm 10% phí BVMT). Nạp `ComboBox` *"Khu vực"*. **(1 điểm)**  
– Chọn một dòng trên lưới: đổ dữ liệu lên ô nhập (`HinhThucTT` hiển thị qua 2 `RadioButton` `rdoChuyenKhoan` / `rdoTienMat`); khóa `txtMaHD`. **(0,5 điểm)**  
– Nút **"Thêm"** (`Alt+T`): `MaHD` không trùng, mẫu `HN` + 3 chữ số; không trống tên hộ gia đình; `SoNhanKhau` nguyên `1 – 20`; `ChiSoCu >= 0`, `ChiSoMoi >= 1` và `ChiSoMoi > ChiSoCu`. **(1,5 điểm)**  
– Nút **"Sửa"** (`Alt+S`) **(1 điểm)**; nút **"Xóa"** (`Alt+X`) hỏi `"Bạn có chắc chắn muốn xóa hóa đơn … không?"` **(0,5 điểm)**; nút **"Làm mới"** (`Alt+L`), **"Thống kê"** (`Alt+K`), **"Thoát"** (`Alt+H`) **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeTienNuoc`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề 07](Images/De07_Form2.png)

– Khi Form mở: `cboKhuVuc` có `"Tất cả"` ở đầu, `cboHinhThucTT` (`Tất cả` / `Chuyển khoản` / `Tiền mặt`), `cboDinhMuc` (`Tất cả` / `Trong định mức` / `Vượt định mức`) mặc định chọn `"Tất cả"`; lưới hiển thị toàn bộ hóa đơn. **(0,5 điểm)**  
– Nút **"Tìm kiếm"** (`Alt+T`): lọc kết hợp `AND`; nếu 0 dòng thông báo `"Không tìm thấy dữ liệu phù hợp"`. **(1,25 điểm)**  
– Cập nhật nhóm **"Thống kê"**: *Tổng số hộ, Số hộ vượt định mức, Tổng số m³ tiêu thụ, Tổng tiền thanh toán*. Nút **"Đóng"** (`Alt+N`). **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề 07](Images/De07_BaoCao.png)

– Kiểm tra lưới rỗng (`"Không có dữ liệu để xuất báo cáo"`) **(0,5 điểm)**; trình bày báo cáo `"BẢNG KÊ THU TIỀN NƯỚC SINH HOẠT"` (đơn vị `"CÔNG TY CẤP NƯỚC SẠCH AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã HĐ, Hộ gia đình, Nhân khẩu, Số m³, Tổng TT*) gom nhóm theo `TenKV` kèm số bản ghi **(1 điểm)**; dòng tổng cộng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 🏠 ĐỀ SỐ 08: HỆ THỐNG QUẢN LÝ THU TIỀN PHÒNG TRỌ (`QLPhongTro`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**  
**Đề bài:** Xây dựng ứng dụng Windows Forms bằng C# *"Quản lý thu tiền phòng trọ"* kết nối CSDL `QLPhongTro`, thiết kế giao diện tương tự hình minh họa, đặt tên điều khiển chuẩn quy ước và gán phím tắt `&`.

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLPhongTro') IS NULL CREATE DATABASE QLPhongTro;
GO
USE QLPhongTro;
GO
IF OBJECT_ID(N'dbo.PhieuThuTro', N'U') IS NOT NULL DROP TABLE dbo.PhieuThuTro;
IF OBJECT_ID(N'dbo.DayTro', N'U') IS NOT NULL DROP TABLE dbo.DayTro;
GO

CREATE TABLE DayTro (
    MaDay NVARCHAR(10) PRIMARY KEY,
    TenDay NVARCHAR(100) NOT NULL,
    GiaPhongThang DECIMAL(18,0) NOT NULL,
    GiaDien DECIMAL(18,0) NOT NULL,
    GiaNuoc DECIMAL(18,0) NOT NULL
);

CREATE TABLE PhieuThuTro (
    MaPT NVARCHAR(10) PRIMARY KEY,
    TenPhong NVARCHAR(30) NOT NULL,
    TenNguoiThue NVARCHAR(60) NOT NULL,
    SDT NVARCHAR(10) NOT NULL,
    MaDay NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES DayTro(MaDay),
    SoDien INT NOT NULL,
    SoNuoc INT NOT NULL,
    CoInternet BIT NOT NULL,
    NgayThu DATE NOT NULL,
    DaThanhToan BIT NOT NULL
);
GO

INSERT INTO DayTro VALUES
(N'D01', N'Dãy A - Phòng khép kín có điều hòa', 2800000, 3500, 15000),
(N'D02', N'Dãy B - Phòng tiêu chuẩn sinh viên', 1800000, 3500, 12000),
(N'D03', N'Dãy C - Căn hộ mini gác lửng',       3800000, 4000, 18000);

INSERT INTO PhieuThuTro VALUES
(N'PT001', N'A101', N'Nguyễn Minh Quân', N'0912345678', N'D01', 80, 6, 1, '2025-11-05', 1),
(N'PT002', N'B202', N'Trần Thảo Nguyên', N'0987654321', N'D02', 45, 4, 1, '2025-11-06', 1),
(N'PT003', N'C301', N'Lê Hoàng Nam',     N'0905112233', N'D03',110, 8, 1, '2025-11-08', 0),
(N'PT004', N'B105', N'Phạm Quốc Khánh',  N'0933445566', N'D02', 30, 3, 0, '2025-11-10', 0);
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `DayTro` | `MaDay`, `TenDay` | `nvarchar(10/100)` | Mã dãy (PK) và Tên dãy trọ |
| | `GiaPhongThang`, `GiaDien`, `GiaNuoc` | `decimal(18,0)` | Giá phòng/tháng, đơn giá điện, đơn giá nước |
| `PhieuThuTro` | `MaPT` | `nvarchar(10)` | Mã phiếu thu – khóa chính |
| | `TenPhong`, `TenNguoiThue`, `SDT` | `nvarchar` | Tên phòng, người thuê, SĐT 10 số |
| | `MaDay` | `nvarchar(10)` | Khóa ngoại tham chiếu `DayTro(MaDay)` |
| | `SoDien`, `SoNuoc` | `int` | Số kWh điện & số m³ nước sử dụng |
| | `CoInternet`, `DaThanhToan` | `bit` | Dùng Internet (`1/0`), Đã thu tiền (`1/0`) |
| | `NgayThu` | `date` | Ngày lập phiếu thu |

### II. FORM 1 – `frmQuanLyPhongTro`: QUẢN LÝ THU TIỀN PHÒNG TRỌ (5 điểm)
![Form 1 Đề 08](Images/De08_Form1.png)

– Kết nối CSDL `QLPhongTro`. Hiển thị lưới như hình (`Tiền điện = SoDien × GiaDien`; `Tiền nước = SoNuoc × GiaNuoc`; `Phí DV = 150.000` nếu có Internet hoặc `50.000` nếu không; `Tổng cộng = GiaPhongThang + Tiền điện + Tiền nước + Phí DV`). Nạp `ComboBox` Dãy trọ. **(1 điểm)**  
– Chọn một dòng trên lưới đổ lên các ô nhập (gồm 2 `CheckBox` `chkCoInternet` và `chkDaThanhToan`), khóa `txtMaPT`. **(0,5 điểm)**  
– Nút **"Thêm"** (`Alt+T`): `MaPT` dạng `PT` + 3 chữ số, không trùng; không trống tên phòng, người thuê; `SDT` gồm đúng 10 chữ số bắt đầu bằng `0`; `SoDien` nguyên `0 – 5.000`; `SoNuoc` nguyên `0 – 500`. **(1,5 điểm)**  
– Nút **"Sửa"** (`Alt+S`) **(1 điểm)**; nút **"Xóa"** (`Alt+X`) hỏi xác nhận Yes/No **(0,5 điểm)**; **"Làm mới"** (`Alt+L`), **"Thống kê"** (`Alt+K`), **"Thoát"** (`Alt+H`) **(0,5 điểm)**.

### III. FORM 2 – `frmThongKePhongTro`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề 08](Images/De08_Form2.png)

– Khi mở Form: `cboDayTro` có `"Tất cả"`, `cboTrangThai` (`Tất cả` / `Đã thu` / `Còn nợ`) mặc định `"Tất cả"`, `txtTuKhoa` trống; lưới hiển thị toàn bộ phiếu thu. **(0,5 điểm)**  
– Nút **"Tìm kiếm"** (`Alt+T`): lọc kết hợp `AND` (Từ khóa tìm gần đúng theo `TenPhong`, `TenNguoiThue` hoặc `SDT`). Thông báo `"Không tìm thấy dữ liệu phù hợp"` nếu 0 dòng. **(1,25 điểm)**  
– Cập nhật nhóm **"Thống kê"**: *Tổng số phiếu thu, Tổng tiền phòng, Tổng tiền còn nợ*. Nút **"Đóng"** (`Alt+N`). **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề 08](Images/De08_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; trình bày báo cáo `"BẢNG KÊ THU TIỀN PHÒNG TRỌ"` (đơn vị `"KHU NHÀ TRỌ AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã PT, Phòng, Người thuê, Tiền phòng, Tổng cộng*) gom nhóm theo `TenDay` kèm số bản ghi **(1 điểm)**; dòng tổng cộng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 🚗 ĐỀ SỐ 09: HỆ THỐNG QUẢN LÝ BÃI ĐỖ XE (`QLBaiXe`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**  
**Đề bài:** Xây dựng ứng dụng Windows Forms bằng C# *"Quản lý bãi đỗ xe"* kết nối CSDL `QLBaiXe`, thiết kế giao diện tương tự hình minh họa, đặt tên điều khiển chuẩn quy ước và gán phím tắt `&`.

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLBaiXe') IS NULL CREATE DATABASE QLBaiXe;
GO
USE QLBaiXe;
GO
IF OBJECT_ID(N'dbo.VeGuiXe', N'U') IS NOT NULL DROP TABLE dbo.VeGuiXe;
IF OBJECT_ID(N'dbo.LoaiXe', N'U') IS NOT NULL DROP TABLE dbo.LoaiXe;
GO

CREATE TABLE LoaiXe (
    MaLX NVARCHAR(10) PRIMARY KEY,
    TenLX NVARCHAR(100) NOT NULL,
    GiaNgay DECIMAL(18,0) NOT NULL,
    PhuThuQuaDem DECIMAL(18,0) NOT NULL
);

CREATE TABLE VeGuiXe (
    MaVe NVARCHAR(10) PRIMARY KEY,
    BienSo NVARCHAR(20) NOT NULL,
    ChuXe NVARCHAR(60) NOT NULL,
    MaLX NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES LoaiXe(MaLX),
    NgayGui DATE NOT NULL,
    NgayLay DATE NULL,
    GuiThang BIT NOT NULL
);
GO

INSERT INTO LoaiXe VALUES
(N'XM',  N'Xe máy / Xe điện',       10000,  5000),
(N'OTO4',N'Ô tô con 4 - 7 chỗ',     80000, 40000),
(N'OTOT',N'Ô tô tải / Xe 16 chỗ',  120000, 60000);

INSERT INTO VeGuiXe VALUES
(N'VX001', N'29A-123.45', N'Nguyễn Văn Bình', N'OTO4', '2025-11-10', '2025-11-12', 0),
(N'VX002', N'29H1-567.89',N'Trần Minh Tâm',   N'XM',   '2025-11-01', '2025-11-15', 1),
(N'VX003', N'30G-888.99', N'Lê Quang Hải',    N'OTO4', '2025-11-20', NULL,         0),
(N'VX004', N'29C-456.78', N'Phạm Văn Đồng',   N'OTOT', '2025-11-18', '2025-11-19', 0);
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `LoaiXe` | `MaLX`, `TenLX` | `nvarchar(10/100)` | Mã loại xe (PK) và Tên loại xe |
| | `GiaNgay`, `PhuThuQuaDem` | `decimal(18,0)` | Đơn giá ban ngày & phụ thu qua 1 đêm |
| `VeGuiXe` | `MaVe` | `nvarchar(10)` | Mã vé – khóa chính |
| | `BienSo`, `ChuXe` | `nvarchar` | Biển số xe, tên chủ xe |
| | `MaLX` | `nvarchar(10)` | Khóa ngoại tham chiếu `LoaiXe(MaLX)` |
| | `NgayGui` | `date` | Ngày vào bãi |
| | `NgayLay` | `date` (`NULL`) | Ngày lấy xe (`NULL` nếu đang gửi trong bãi) |
| | `GuiThang` | `bit` | Vé tháng (`1`: Vé tháng, `0`: Vé lượt) |

### II. FORM 1 – `frmQuanLyBaiXe`: QUẢN LÝ VÉ GỬI XE (5 điểm)
![Form 1 Đề 09](Images/De09_Form1.png)

– Kết nối CSDL `QLBaiXe`. Hiển thị lưới gồm các cột như hình (`Ngày tính = NgayLay` hoặc ngày hiện tại nếu `NgayLay IS NULL`; `Số ngày = (Ngày tính - NgayGui) + 1`; nếu `Vé tháng` tính `Số ngày × GiaNgay × 80%`, nếu `Vé lượt` tính `Số ngày × GiaNgay + (Số ngày - 1) × PhuThuQuaDem`). **(1 điểm)**  
– Chọn một dòng đổ lên điều khiển: `dtpNgayLay` bật `ShowCheckBox = true` (bỏ tích nếu `NgayLay` là `NULL`), `chkGuiThang` là `CheckBox`; khóa `txtMaVe`. **(0,5 điểm)**  
– Nút **"Thêm"** (`Alt+T`): `MaVe` dạng `VX` + 3 chữ số, không trùng; không trống Biển số, Chủ xe; nếu `dtpNgayLay.Checked = true` thì `NgayLay >= NgayGui`. **(1,5 điểm)**  
– Nút **"Sửa"** (`Alt+S`) **(1 điểm)**; **"Xóa"** (`Alt+X`) hỏi xác nhận Yes/No **(0,5 điểm)**; **"Làm mới"** (`Alt+L`), **"Thống kê"** (`Alt+K`), **"Thoát"** (`Alt+H`) **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeBaiXe`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề 09](Images/De09_Form2.png)

– Khi mở Form: `cboLoaiXe` (`Tất cả`), `cboTinhTrang` (`Tất cả` / `Đang gửi` / `Đã lấy xe`), `cboLoaiVe` (`Tất cả` / `Vé tháng` / `Vé lượt`) đều mặc định `"Tất cả"`. **(0,5 điểm)**  
– Nút **"Tìm kiếm"** (`Alt+T`): lọc kết hợp `AND`; thông báo `"Không tìm thấy dữ liệu phù hợp"` nếu 0 kết quả. **(1,25 điểm)**  
– Cập nhật nhóm **"Thống kê"**: *Tổng số vé, Số xe đang gửi trong bãi, Tổng doanh thu*. Nút **"Đóng"** (`Alt+N`). **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề 09](Images/De09_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; trình bày báo cáo `"BẢNG KÊ DOANH THU BÃI ĐỖ XE"` (đơn vị `"TRUNG TÂM TRÔNG GIỮ XE AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã vé, Biển số, Ngày gửi, Số ngày, Thành tiền*) gom nhóm theo `TenLX` kèm số bản ghi **(1 điểm)**; dòng tổng cộng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 🚚 ĐỀ SỐ 10: HỆ THỐNG QUẢN LÝ VẬN TẢI & GIAO HÀNG (`QLVanChuyen`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**  
**Đề bài:** Xây dựng ứng dụng Windows Forms bằng C# *"Quản lý vận tải & giao hàng"* kết nối CSDL `QLVanChuyen`, thiết kế giao diện tương tự hình minh họa, đặt tên điều khiển chuẩn quy ước và gán phím tắt `&`.

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLVanChuyen') IS NULL CREATE DATABASE QLVanChuyen;
GO
USE QLVanChuyen;
GO
IF OBJECT_ID(N'dbo.DonVanChuyen', N'U') IS NOT NULL DROP TABLE dbo.DonVanChuyen;
IF OBJECT_ID(N'dbo.TuyenDuong', N'U') IS NOT NULL DROP TABLE dbo.TuyenDuong;
GO

CREATE TABLE TuyenDuong (
    MaTuyen NVARCHAR(10) PRIMARY KEY,
    TenTuyen NVARCHAR(100) NOT NULL,
    CuocCoBanKm DECIMAL(18,0) NOT NULL
);

CREATE TABLE DonVanChuyen (
    MaDon NVARCHAR(10) PRIMARY KEY,
    TenKhachGui NVARCHAR(60) NOT NULL,
    MaTuyen NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES TuyenDuong(MaTuyen),
    SoKm FLOAT NOT NULL,
    TrongLuongKg FLOAT NOT NULL,
    GiaoNhanh BIT NOT NULL,
    NgayGui DATE NOT NULL,
    NgayGiaoDuKien DATE NOT NULL
);
GO

INSERT INTO TuyenDuong VALUES
(N'T01', N'Nội thành Hà Nội',         5000),
(N'T02', N'Liên tỉnh Miền Bắc',       3500),
(N'T03', N'Trục Bắc - Trung - Nam',   2500);

INSERT INTO DonVanChuyen VALUES
(N'VC001', N'Shop Điện Tử Minh Anh',  N'T01',  15.5,  4.0, 1, '2025-11-10', '2025-11-10'),
(N'VC002', N'Công ty Thực Phẩm Xanh', N'T02', 120.0, 35.0, 1, '2025-11-12', '2025-11-13'),
(N'VC003', N'Xưởng Nội Thất Hòa Bình',N'T03',1650.0,150.0, 0, '2025-11-15', '2025-11-20'),
(N'VC004', N'Nhà Sách Trí Tuệ',       N'T02',  85.0, 18.5, 0, '2025-11-18', '2025-11-20');
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `TuyenDuong` | `MaTuyen`, `TenTuyen` | `nvarchar(10/100)` | Mã tuyến (PK) và Tên tuyến đường |
| | `CuocCoBanKm` | `decimal(18,0)` | Đơn giá cước 1 km |
| `DonVanChuyen` | `MaDon` | `nvarchar(10)` | Mã đơn – khóa chính |
| | `TenKhachGui`, `MaTuyen` | `nvarchar` | Tên khách gửi, Khóa ngoại `TuyenDuong(MaTuyen)` |
| | `SoKm`, `TrongLuongKg` | `float` | Quãng đường (Km) & Trọng lượng (Kg) |
| | `GiaoNhanh` | `bit` | `1`: Giao hỏa tốc (+30%), `0`: Tiêu chuẩn |
| | `NgayGui`, `NgayGiaoDuKien` | `date` | Ngày gửi và ngày giao dự kiến |

### II. FORM 1 – `frmQuanLyVanChuyen`: QUẢN LÝ ĐƠN VẬN CHUYỂN (5 điểm)
![Form 1 Đề 10](Images/De10_Form1.png)

– Kết nối CSDL `QLVanChuyen`. Hiển thị lưới như hình (`Phụ phí vượt 10 kg = 15.000 đ/kg` cho phần vượt; `Cước tạm = SoKm × CuocCoBanKm + Phụ phí`; nếu `GiaoNhanh = 1` thì `Tổng cước = Cước tạm × 1,3`). **(1 điểm)**  
– Chọn dòng hiển thị lên các ô nhập (`chkGiaoNhanh` là `CheckBox`); khóa `txtMaDon`. **(0,5 điểm)**  
– Nút **"Thêm"** (`Alt+T`): `MaDon` dạng `VC` + 3 chữ số, không trùng; `SoKm` số thực `0,5 – 3.000` (nhận dấu `,`/`.`); `TrongLuongKg` số thực `0,1 – 10.000`; `NgayGiaoDuKien >= NgayGui` và cách nhau tối đa `30 ngày`. **(1,5 điểm)**  
– Nút **"Sửa"** (`Alt+S`) **(1 điểm)**; **"Xóa"** (`Alt+X`) hỏi xác nhận Yes/No **(0,5 điểm)**; **"Làm mới"** (`Alt+L`), **"Thống kê"** (`Alt+K`), **"Thoát"** (`Alt+H`) **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeVanChuyen`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề 10](Images/De10_Form2.png)

– Khi mở Form: `cboTuyenDuong` (`Tất cả`), `cboHinhThuc` (`Tất cả` / `Hỏa tốc` / `Tiêu chuẩn`), `dtpTuNgay` & `dtpDenNgay` (bật `ShowCheckBox = true`, bỏ tích mặc định). **(0,5 điểm)**  
– Nút **"Tìm kiếm"** (`Alt+T`): lọc kết hợp `AND`; thông báo `"Không tìm thấy dữ liệu phù hợp"` nếu 0 dòng. **(1,25 điểm)**  
– Cập nhật nhóm **"Thống kê"**: *Tổng số đơn, Số đơn hỏa tốc, Tổng trọng lượng (Kg), Tổng cước vận chuyển*. Nút **"Đóng"** (`Alt+N`). **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề 10](Images/De10_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; trình bày báo cáo `"BẢNG KÊ CƯỚC VẬN CHUYỂN HÀNG HÓA"` (đơn vị `"CÔNG TY VẬN TẢI AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã đơn, Khách gửi, Số Km, Trọng lượng, Tổng cước*) gom nhóm theo `TenTuyen` kèm số bản ghi **(1 điểm)**; dòng tổng cộng, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.

---

## 🏦 ĐỀ SỐ 11: HỆ THỐNG QUẢN LÝ HỢP ĐỒNG VAY VỐN TÍN DỤNG (`QLTinDung`)
**Thời gian làm bài: 75 phút (thực hành trên máy)**  
**Đề bài:** Xây dựng ứng dụng Windows Forms bằng C# *"Quản lý hợp đồng vay vốn"* kết nối CSDL `QLTinDung`, thiết kế giao diện tương tự hình minh họa, đặt tên điều khiển chuẩn quy ước và gán phím tắt `&`.

### I. CƠ SỞ DỮ LIỆU
```sql
IF DB_ID(N'QLTinDung') IS NULL CREATE DATABASE QLTinDung;
GO
USE QLTinDung;
GO
IF OBJECT_ID(N'dbo.HopDongVay', N'U') IS NOT NULL DROP TABLE dbo.HopDongVay;
IF OBJECT_ID(N'dbo.GoiVay', N'U') IS NOT NULL DROP TABLE dbo.GoiVay;
GO

CREATE TABLE GoiVay (
    MaGoi NVARCHAR(10) PRIMARY KEY,
    TenGoi NVARCHAR(100) NOT NULL,
    LaiSuatNam FLOAT NOT NULL
);

CREATE TABLE HopDongVay (
    MaHD NVARCHAR(10) PRIMARY KEY,
    TenKhachVay NVARCHAR(60) NOT NULL,
    CCCD NVARCHAR(12) NOT NULL,
    MaGoi NVARCHAR(10) NOT NULL FOREIGN KEY REFERENCES GoiVay(MaGoi),
    SoTienVay DECIMAL(18,0) NOT NULL,
    KyHanThang INT NOT NULL,
    NgayGiaiNgan DATE NOT NULL,
    DaTatToan BIT NOT NULL
);
GO

INSERT INTO GoiVay VALUES
(N'GV01', N'Vay mua nhà an cư',         7.5),
(N'GV02', N'Vay sản xuất kinh doanh',   9.0),
(N'GV03', N'Vay tiêu dùng tín chấp',   12.0);

INSERT INTO HopDongVay VALUES
(N'TD001', N'Nguyễn Thành Long', N'001085001122', N'GV01', 1200000000, 120, '2024-01-15', 0),
(N'TD002', N'Trần Bích Ngọc',    N'001190003344', N'GV02',  500000000,  36, '2024-06-01', 0),
(N'TD003', N'Lê Văn Sơn',        N'038092005566', N'GV03',   60000000,  12, '2024-05-10', 1),
(N'TD004', N'Phạm Thu Hương',    N'079188007788', N'GV02',  300000000,  24, '2025-02-20', 0);
GO
```

| Bảng | Cột | Kiểu dữ liệu | Ý nghĩa / ràng buộc |
|---|---|---|---|
| `GoiVay` | `MaGoi`, `TenGoi`, `LaiSuatNam` | `nvarchar` / `float` | Mã gói (PK), Tên gói vay, Lãi suất (%/năm) |
| `HopDongVay` | `MaHD` | `nvarchar(10)` | Mã hợp đồng – khóa chính |
| | `TenKhachVay`, `CCCD` | `nvarchar` | Tên khách vay, CCCD 12 số |
| | `MaGoi` | `nvarchar(10)` | Khóa ngoại tham chiếu `GoiVay(MaGoi)` |
| | `SoTienVay`, `KyHanThang`, `NgayGiaiNgan`, `DaTatToan` | `decimal/int/date/bit` | Tiền vay, kỳ hạn (tháng), ngày giải ngân, đã tất toán |

### II. FORM 1 – `frmQuanLyHopDongVay`: QUẢN LÝ HỢP ĐỒNG VAY VỐN (5 điểm)
![Form 1 Đề 11](Images/De11_Form1.png)

– Kết nối CSDL `QLTinDung`. Hiển thị lưới gồm các cột như hình (`Ngày đáo hạn = Ngày giải ngân + KyHanThang`; `Tiền lãi = SoTienVay × (LaiSuatNam / 100 / 12) × KyHanThang`; `Tổng phải trả = SoTienVay + Tiền lãi`; `Trả/tháng = Tổng phải trả / KyHanThang`). **(1 điểm)**  
– Chọn dòng hiển thị lên ô nhập (`chkDaTatToan` là `CheckBox`), khóa `txtMaHD`. **(0,5 điểm)**  
– Nút **"Thêm"** (`Alt+T`): `MaHD` dạng `TD` + 3 chữ số, không trùng; `CCCD` đúng 12 chữ số; `SoTienVay` từ `10.000.000 – 10.000.000.000`; `KyHanThang` nguyên `1 – 240`; `NgayGiaiNgan <= Ngày hiện tại`. **(1,5 điểm)**  
– Nút **"Sửa"** (`Alt+S`) **(1 điểm)**; **"Xóa"** (`Alt+X`) hỏi xác nhận Yes/No **(0,5 điểm)**; **"Làm mới"** (`Alt+L`), **"Thống kê"** (`Alt+K`), **"Thoát"** (`Alt+H`) **(0,5 điểm)**.

### III. FORM 2 – `frmThongKeTinDung`: TÌM KIẾM VÀ THỐNG KÊ (2,5 điểm)
![Form 2 Đề 11](Images/De11_Form2.png)

– Khi mở Form: `cboGoiVay` (`Tất cả`), `cboTrangThai` (`Tất cả` / `Đang vay` / `Đã tất toán`), `txtTuKhoa` trống; lưới hiển thị toàn bộ hợp đồng. **(0,5 điểm)**  
– Nút **"Tìm kiếm"** (`Alt+T`): lọc kết hợp `AND` (Từ khóa tìm theo Tên khách vay hoặc CCCD); thông báo nếu 0 kết quả. **(1,25 điểm)**  
– Cập nhật nhóm **"Thống kê"**: *Tổng số hợp đồng, Tổng dư nợ gốc, Tổng tiền lãi dự kiến, Khoản trả/tháng cao nhất*. Nút **"Đóng"** (`Alt+N`). **(0,75 điểm)**

### IV. BÁO CÁO (2,5 điểm)
Mẫu báo cáo (tương ứng với điều kiện lọc trong hình Form 2):  
![Báo cáo Đề 11](Images/De11_BaoCao.png)

– Chặn rỗng **(0,5 điểm)**; trình bày báo cáo `"BẢNG KÊ HỢP ĐỒNG VAY VỐN TÍN DỤNG"` (đơn vị `"QUỸ TÍN DỤNG AN PHÁT"`), điều kiện lọc qua `Parameter`, bảng 6 cột (*STT, Mã HĐ, Khách vay, Ngày đáo hạn, Số tiền vay, Tổng phải trả*) gom nhóm theo `TenGoi` kèm số bản ghi **(1 điểm)**; dòng tổng cộng tính tổng Số tiền vay và Tổng phải trả, `"Người lập biểu"`, số trang **(0,5 điểm)**; xuất PDF hoặc Excel **(0,5 điểm)**.
