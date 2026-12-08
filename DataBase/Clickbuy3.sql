
USE QuanLyKhoClickbuy1;
GO

CREATE TABLE PhieuNhap
(
    MaPN INT IDENTITY(1,1) PRIMARY KEY,
    MaNCC INT NOT NULL,
    MaNV INT NOT NULL,
    NgayNhap DATETIME NOT NULL DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) NOT NULL DEFAULT 0
);
GO

CREATE TABLE ChiTietPhieuNhap
(
    MaPN INT NOT NULL,
    MaSP INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGiaNhap DECIMAL(18,2) NOT NULL,

    PRIMARY KEY (MaPN, MaSP),

    CONSTRAINT FK_CTPN_PhieuNhap
        FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN),

    CONSTRAINT CK_CTPN_SoLuong
        CHECK (SoLuong > 0),

    CONSTRAINT CK_CTPN_DonGia
        CHECK (DonGiaNhap >= 0)
);
GO
USE QuanLyKhoClickbuy1;
EXEC sp_help 'SanPham';
USE QuanLyKhoClickbuy1;

SELECT 
    TABLE_SCHEMA,
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
USE QuanLyKhoClickbuy1;
GO

SELECT 
    TABLE_NAME AS TenBang,
    COLUMN_NAME AS TenCot,
    DATA_TYPE AS KieuDuLieu,
    CHARACTER_MAXIMUM_LENGTH AS DoDai,
    IS_NULLABLE AS ChoPhepNull
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN (
    'SanPham',
    'PhieuNhap',
    'ChiTietPhieuNhap'
)
ORDER BY TABLE_NAME, ORDINAL_POSITION;

USE QuanLyKhoClickbuy1;
GO

-- TẠO BẢNG PHIẾU XUẤT
IF OBJECT_ID('dbo.PhieuXuat', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhieuXuat
    (
        MaPX INT IDENTITY(1,1) PRIMARY KEY,
        MaNV INT NOT NULL,
        NgayXuat DATETIME NOT NULL DEFAULT GETDATE(),
        KhachNhan NVARCHAR(150) NULL,
        TongTien DECIMAL(18,2) NOT NULL DEFAULT 0
    );
END
GO

-- TẠO BẢNG CHI TIẾT PHIẾU XUẤT
IF OBJECT_ID('dbo.ChiTietPhieuXuat', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietPhieuXuat
    (
        MaPX INT NOT NULL,
        MaSP INT NOT NULL,
        SoLuong INT NOT NULL,
        DonGiaXuat DECIMAL(18,2) NOT NULL,

        CONSTRAINT PK_ChiTietPhieuXuat
            PRIMARY KEY (MaPX, MaSP),

        CONSTRAINT FK_CTPX_PhieuXuat
            FOREIGN KEY (MaPX)
            REFERENCES dbo.PhieuXuat(MaPX),

        CONSTRAINT FK_CTPX_SanPham
            FOREIGN KEY (MaSP)
            REFERENCES dbo.SanPham(MaSP),

        CONSTRAINT CK_CTPX_SoLuong
            CHECK (SoLuong > 0),

        CONSTRAINT CK_CTPX_DonGia
            CHECK (DonGiaXuat >= 0)
    );
END
GO

-- KIỂM TRA KẾT QUẢ
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME IN ('PhieuXuat', 'ChiTietPhieuXuat');
GO
USE QuanLyKhoClickbuy1;
GO

SELECT * FROM PhieuXuat;
SELECT * FROM ChiTietPhieuXuat;

SELECT MaSP, TenSP, SoLuongTon
FROM SanPham;
SELECT * FROM PhieuNhap;
SELECT * FROM ChiTietPhieuNhap;