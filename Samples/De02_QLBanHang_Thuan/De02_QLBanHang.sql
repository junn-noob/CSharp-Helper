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
