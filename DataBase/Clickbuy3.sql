
USE master;
GO

IF DB_ID(N'QuanLyKhoClickbuy2') IS NULL
BEGIN
    CREATE DATABASE QuanLyKhoClickbuy2;
END
GO

USE QuanLyKhoClickbuy1;
GO


IF OBJECT_ID(N'dbo.PhieuNhap', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhieuNhap
    (
        MaPN INT IDENTITY(1,1) PRIMARY KEY,
        MaNCC INT NOT NULL,
        MaNV VARCHAR(10) NOT NULL,
        NgayNhap DATETIME NOT NULL DEFAULT GETDATE(),
        TongTien DECIMAL(18,2) NOT NULL DEFAULT 0,

        CHECK (TongTien >= 0)
    );
END
GO


IF OBJECT_ID(N'dbo.ChiTietPhieuNhap', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietPhieuNhap
    (
        MaPN INT NOT NULL,
        MaSP INT NOT NULL,
        SoLuong INT NOT NULL,
        DonGiaNhap DECIMAL(18,2) NOT NULL,

        PRIMARY KEY (MaPN, MaSP),

        FOREIGN KEY (MaPN)
            REFERENCES dbo.PhieuNhap(MaPN),

        CHECK (SoLuong > 0),
        CHECK (DonGiaNhap >= 0)
    );
END
GO


IF OBJECT_ID(N'dbo.PhieuXuat', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhieuXuat
    (
        MaPX INT IDENTITY(1,1) PRIMARY KEY,
        MaNV VARCHAR(10) NOT NULL,
        NgayXuat DATETIME NOT NULL DEFAULT GETDATE(),
        KhachNhan NVARCHAR(100) NULL,
        TongTien DECIMAL(18,2) NOT NULL DEFAULT 0,

        CHECK (TongTien >= 0)
    );
END
GO


IF OBJECT_ID(N'dbo.ChiTietPhieuXuat', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietPhieuXuat
    (
        MaPX INT NOT NULL,
        MaSP INT NOT NULL,
        SoLuong INT NOT NULL,
        DonGiaXuat DECIMAL(18,2) NOT NULL,

        PRIMARY KEY (MaPX, MaSP),

        FOREIGN KEY (MaPX)
            REFERENCES dbo.PhieuXuat(MaPX),

        CHECK (SoLuong > 0),
        CHECK (DonGiaXuat >= 0)
    );
END
GO


SELECT DB_NAME() AS DatabaseHienTai;
GO



SELECT TABLE_NAME AS TenBang
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO


SELECT * FROM dbo.PhieuNhap;
SELECT * FROM dbo.ChiTietPhieuNhap;
SELECT * FROM dbo.PhieuXuat;
SELECT * FROM dbo.ChiTietPhieuXuat;
GO
