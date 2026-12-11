
USE master;
GO
IF DB_ID(N'QuanLyKhoClickbuy') IS NULL
BEGIN
    CREATE DATABASE QuanLyKhoClickbuy;
END
GO

USE QuanLyKhoClickbuy;
GO

IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhanVien (
        MaNV VARCHAR(10) PRIMARY KEY,
        TenNV NVARCHAR(100) NOT NULL,
        SDT VARCHAR(15),
        DiaChi NVARCHAR(200),
        ChucVu NVARCHAR(50) NOT NULL,
        TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
        MatKhau VARCHAR(100) NOT NULL,
        TrangThai BIT DEFAULT 1
    );
END
GO

INSERT INTO dbo.NhanVien (MaNV, TenNV, SDT, DiaChi, ChucVu, TenDangNhap, MatKhau, TrangThai)
SELECT v.MaNV, v.TenNV, v.SDT, v.DiaChi, v.ChucVu, v.TenDangNhap, v.MatKhau, v.TrangThai
FROM (VALUES
    ('NV01', N'Nguyễn Văn An', '0987654321', N'Hà Nội', N'Admin', 'admin', '123456', 1),
    ('NV02', N'Trần Thị Bình', '0912345678', N'Hà Nội', N'Thu kho', 'thukho', '123456', 1),
    ('NV03', N'Lê Hoàng Nam', '0909112233', N'Hà Nội', N'Bán hàng', 'banhang', '123456', 1),
    ('NV04', N'Phạm Minh Tuấn', '0933445566', N'Hà Nội', N'Bán hàng', 'khoa', '123456', 0)
) AS v(MaNV, TenNV, SDT, DiaChi, ChucVu, TenDangNhap, MatKhau, TrangThai)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.NhanVien AS nv WHERE nv.MaNV = v.MaNV
);
GO

SELECT * FROM dbo.NhanVien;
GO
