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
