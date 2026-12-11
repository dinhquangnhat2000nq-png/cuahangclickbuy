
IF DB_ID(N'QuanLyKhoClickbuy1') IS NULL
BEGIN
    CREATE DATABASE QuanLyKhoClickbuy1;
END
GO

USE QuanLyKhoClickbuy1;
GO
IF OBJECT_ID('dbo.KhachHang', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.KhachHang
    (
        MaKH INT IDENTITY(1,1) PRIMARY KEY,
        TenKH NVARCHAR(100) NOT NULL,
        SoDienThoai VARCHAR(15) NOT NULL,
        Email VARCHAR(100) NULL,
        DiaChi NVARCHAR(255) NULL
    );
END
GO

ALTER TABLE dbo.KhachHang
ALTER COLUMN TenKH NVARCHAR(100) NOT NULL;

ALTER TABLE dbo.KhachHang
ALTER COLUMN DiaChi NVARCHAR(255) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.KhachHang)
BEGIN
    INSERT INTO dbo.KhachHang
    (TenKH, SoDienThoai, Email, DiaChi)
    VALUES
    (N'Nguyễn Văn An', '0901234567', 'an.nguyen@gmail.com', N'123 Cầu Giấy, Hà Nội'),
    (N'Trần Thị Bình', '0912345678', 'binh.tran@gmail.com', N'45 Lê Lợi, Quận 1, TP.HCM'),
    (N'Lê Hoàng Cường', '0987654321', 'cuong.le@yahoo.com', N'78 Nguyễn Văn Linh, Đà Nẵng'),
    (N'Phạm Minh Dũng', '0934567890', 'dung.pham@gmail.com', N'12 Trần Phú, Hải Phòng'),
    (N'Hoàng Quốc Huy', '0978112233', 'huy.hoang@outlook.com', N'99 Lý Thường Kiệt, Cần Thơ'),
    (N'Vũ Thị Lan Anh', '0905667788', 'lananh.vu@gmail.com', N'210 Xã Đàn, Đống Đa, Hà Nội'),
    (N'Đặng Quang Minh', '0918998877', 'minh.dang@gmail.com', N'56 Nguyễn Trãi, Thanh Xuân, Hà Nội'),
    (N'Bùi Thanh Tùng', '0963445566', 'tung.bui@gmail.com', N'14 Võ Văn Tần, Quận 3, TP.HCM'),
    (N'Ngô Thu Hà', '0945112244', 'ha.ngo@gmail.com', N'88 Hùng Vương, Huế'),
    (N'Đỗ Đức Thắng', '0971334455', 'thang.do@gmail.com', N'302 Lê Duẩn, Vinh, Nghệ An');
END
GO
UPDATE dbo.KhachHang SET TenKH=N'Nguyễn Văn An', DiaChi=N'123 Cầu Giấy, Hà Nội' WHERE MaKH=1;
UPDATE dbo.KhachHang SET TenKH=N'Trần Thị Bình', DiaChi=N'45 Lê Lợi, Quận 1, TP.HCM' WHERE MaKH=2;
UPDATE dbo.KhachHang SET TenKH=N'Lê Hoàng Cường', DiaChi=N'78 Nguyễn Văn Linh, Đà Nẵng' WHERE MaKH=3;
UPDATE dbo.KhachHang SET TenKH=N'Phạm Minh Dũng', DiaChi=N'12 Trần Phú, Hải Phòng' WHERE MaKH=4;
UPDATE dbo.KhachHang SET TenKH=N'Hoàng Quốc Huy', DiaChi=N'99 Lý Thường Kiệt, Cần Thơ' WHERE MaKH=5;
UPDATE dbo.KhachHang SET TenKH=N'Vũ Thị Lan Anh', DiaChi=N'210 Xã Đàn, Đống Đa, Hà Nội' WHERE MaKH=6;
UPDATE dbo.KhachHang SET TenKH=N'Đặng Quang Minh', DiaChi=N'56 Nguyễn Trãi, Thanh Xuân, Hà Nội' WHERE MaKH=7;
UPDATE dbo.KhachHang SET TenKH=N'Bùi Thanh Tùng', DiaChi=N'14 Võ Văn Tần, Quận 3, TP.HCM' WHERE MaKH=8;
UPDATE dbo.KhachHang SET TenKH=N'Ngô Thu Hà', DiaChi=N'88 Hùng Vương, Huế' WHERE MaKH=9;
UPDATE dbo.KhachHang SET TenKH=N'Đỗ Đức Thắng', DiaChi=N'302 Lê Duẩn, Vinh, Nghệ An' WHERE MaKH=10;
GO
IF OBJECT_ID('dbo.LoaiSanPham', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoaiSanPham
    (
        MaLoai INT IDENTITY(1,1) PRIMARY KEY,
        TenLoai NVARCHAR(100) NOT NULL
    );
END
GO

ALTER TABLE dbo.LoaiSanPham
ALTER COLUMN TenLoai NVARCHAR(100) NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.LoaiSanPham)
BEGIN
    INSERT INTO dbo.LoaiSanPham (TenLoai)
    VALUES
    (N'Điện thoại'),
    (N'Máy tính bảng'),
    (N'Laptop'),
    (N'Phụ kiện');
END
GO
UPDATE dbo.LoaiSanPham SET TenLoai=N'Điện thoại' WHERE MaLoai=1;
UPDATE dbo.LoaiSanPham SET TenLoai=N'Máy tính bảng' WHERE MaLoai=2;
UPDATE dbo.LoaiSanPham SET TenLoai=N'Laptop' WHERE MaLoai=3;
UPDATE dbo.LoaiSanPham SET TenLoai=N'Phụ kiện' WHERE MaLoai=4;
GO

IF OBJECT_ID('dbo.HangSanXuat', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HangSanXuat
    (
        MaHang INT IDENTITY(1,1) PRIMARY KEY,
        TenHang NVARCHAR(100) NOT NULL
    );
END
GO

ALTER TABLE dbo.HangSanXuat
ALTER COLUMN TenHang NVARCHAR(100) NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.HangSanXuat)
BEGIN
    INSERT INTO dbo.HangSanXuat (TenHang)
    VALUES
    (N'Apple'),
    (N'Samsung'),
    (N'Xiaomi'),
    (N'OPPO'),
    (N'Vivo');
END
GO

IF OBJECT_ID('dbo.NhaCungCap', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhaCungCap
    (
        MaNCC INT IDENTITY(1,1) PRIMARY KEY,
        TenNCC NVARCHAR(150) NOT NULL,
        SoDienThoai VARCHAR(15) NULL,
        DiaChi NVARCHAR(255) NULL,
        Email VARCHAR(150) NULL
    );
END
GO

ALTER TABLE dbo.NhaCungCap
ALTER COLUMN TenNCC NVARCHAR(150) NOT NULL;

ALTER TABLE dbo.NhaCungCap
ALTER COLUMN DiaChi NVARCHAR(255) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.NhaCungCap)
BEGIN
    INSERT INTO dbo.NhaCungCap
    (TenNCC, SoDienThoai, DiaChi, Email)
    VALUES
    (N'Công ty phân phối Apple Việt Nam', '0901111111', N'Quận 1, TP.HCM', 'apple@ncc.com'),
    (N'Công ty Samsung Việt Nam', '0902222222', N'Bắc Ninh', 'samsung@ncc.com'),
    (N'Công ty Xiaomi Việt Nam', '0903333333', N'Cầu Giấy, Hà Nội', 'xiaomi@ncc.com'),
    (N'Công ty OPPO Việt Nam', '0904444444', N'Đống Đa, Hà Nội', 'oppo@ncc.com'),
    (N'Công ty phân phối điện thoại tổng hợp', '0905555555', N'Đà Nẵng', 'tonghop@ncc.com');
END
GO

UPDATE dbo.NhaCungCap
SET TenNCC=N'Công ty phân phối Apple Việt Nam',
    DiaChi=N'Quận 1, TP.HCM'
WHERE MaNCC=1;

UPDATE dbo.NhaCungCap
SET TenNCC=N'Công ty Samsung Việt Nam',
    DiaChi=N'Bắc Ninh'
WHERE MaNCC=2;

UPDATE dbo.NhaCungCap
SET TenNCC=N'Công ty Xiaomi Việt Nam',
    DiaChi=N'Cầu Giấy, Hà Nội'
WHERE MaNCC=3;

UPDATE dbo.NhaCungCap
SET TenNCC=N'Công ty OPPO Việt Nam',
    DiaChi=N'Đống Đa, Hà Nội'
WHERE MaNCC=4;

UPDATE dbo.NhaCungCap
SET TenNCC=N'Công ty phân phối điện thoại tổng hợp',
    DiaChi=N'Đà Nẵng'
WHERE MaNCC=5;
GO

IF OBJECT_ID('dbo.SanPham', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SanPham
    (
        MaSP INT IDENTITY(1,1) PRIMARY KEY,
        TenSP NVARCHAR(200) NOT NULL,
        IMEI VARCHAR(20) NULL,
        MaLoai INT NOT NULL,
        MaHang INT NOT NULL,
        GiaNhap DECIMAL(18,2) NOT NULL,
        GiaBan DECIMAL(18,2) NOT NULL,
        SoLuongTon INT NOT NULL DEFAULT 0,
        HinhAnh NVARCHAR(500) NULL,

        CONSTRAINT FK_SP_Loai
        FOREIGN KEY (MaLoai) REFERENCES dbo.LoaiSanPham(MaLoai),

        CONSTRAINT FK_SP_Hang
        FOREIGN KEY (MaHang) REFERENCES dbo.HangSanXuat(MaHang),

        CONSTRAINT CK_SP_Gia
        CHECK (GiaNhap >= 0 AND GiaBan >= 0 AND SoLuongTon >= 0)
    );
END
GO

ALTER TABLE dbo.SanPham
ALTER COLUMN TenSP NVARCHAR(200) NOT NULL;

ALTER TABLE dbo.SanPham
ALTER COLUMN HinhAnh NVARCHAR(500) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SanPham)
BEGIN
    INSERT INTO dbo.SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'iPhone 15 128GB', l.MaLoai, h.MaHang,
           18000000, 19990000, 10, N'Images/iphone15.jpg'
    FROM dbo.LoaiSanPham l CROSS JOIN dbo.HangSanXuat h
    WHERE l.MaLoai=1 AND h.MaHang=1;

    INSERT INTO dbo.SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'iPhone 16 128GB', l.MaLoai, h.MaHang,
           20000000, 22990000, 8, N'Images/iphone16.jpg'
    FROM dbo.LoaiSanPham l CROSS JOIN dbo.HangSanXuat h
    WHERE l.MaLoai=1 AND h.MaHang=1;

    INSERT INTO dbo.SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'Samsung Galaxy S24', l.MaLoai, h.MaHang,
           16000000, 18990000, 12, N'Images/s24.jpg'
    FROM dbo.LoaiSanPham l CROSS JOIN dbo.HangSanXuat h
    WHERE l.MaLoai=1 AND h.MaHang=2;

    INSERT INTO dbo.SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'Samsung Galaxy A55', l.MaLoai, h.MaHang,
           8500000, 9990000, 15, N'Images/a55.jpg'
    FROM dbo.LoaiSanPham l CROSS JOIN dbo.HangSanXuat h
    WHERE l.MaLoai=1 AND h.MaHang=2;

    INSERT INTO dbo.SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'Xiaomi Redmi Note 13', l.MaLoai, h.MaHang,
           4500000, 5290000, 20, N'Images/redmi13.jpg'
    FROM dbo.LoaiSanPham l CROSS JOIN dbo.HangSanXuat h
    WHERE l.MaLoai=1 AND h.MaHang=3;

    INSERT INTO dbo.SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'OPPO Reno 11', l.MaLoai, h.MaHang,
           8000000, 9490000, 10, N'Images/reno11.jpg'
    FROM dbo.LoaiSanPham l CROSS JOIN dbo.HangSanXuat h
    WHERE l.MaLoai=1 AND h.MaHang=4;

    INSERT INTO dbo.SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'iPad Air M2', l.MaLoai, h.MaHang,
           14000000, 15990000, 6, N'Images/ipadair.jpg'
    FROM dbo.LoaiSanPham l CROSS JOIN dbo.HangSanXuat h
    WHERE l.MaLoai=2 AND h.MaHang=1;

    INSERT INTO dbo.SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'MacBook Air M2', l.MaLoai, h.MaHang,
           21000000, 23990000, 5, N'Images/macbook.jpg'
    FROM dbo.LoaiSanPham l CROSS JOIN dbo.HangSanXuat h
    WHERE l.MaLoai=3 AND h.MaHang=1;
END
GO

IF OBJECT_ID('dbo.IMEI', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.IMEI
    (
        MaIMEI BIGINT IDENTITY(1,1) PRIMARY KEY,
        MaSP INT NOT NULL,
        SoIMEI VARCHAR(20) NOT NULL UNIQUE,
        TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Trong kho',
        NgayNhap DATETIME DEFAULT GETDATE(),
        NgayBan DATETIME NULL,

        CONSTRAINT FK_IMEI_SanPham
        FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP),

        CONSTRAINT CK_IMEI_TrangThai
        CHECK (TrangThai IN (N'Trong kho', N'Đã bán'))
    );
END
GO

IF OBJECT_ID('dbo.ChiTietCungCap', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietCungCap
    (
        MaNCC INT NOT NULL,
        MaSP INT NOT NULL,
        GiaNhap DECIMAL(18,2) NOT NULL DEFAULT 0,

        PRIMARY KEY (MaNCC, MaSP),

        FOREIGN KEY (MaNCC) REFERENCES dbo.NhaCungCap(MaNCC),
        FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP)
    );
END
GO
SELECT * FROM dbo.KhachHang;
SELECT * FROM dbo.LoaiSanPham;
SELECT * FROM dbo.HangSanXuat;
SELECT * FROM dbo.NhaCungCap;
SELECT * FROM dbo.SanPham;
SELECT * FROM dbo.IMEI;
SELECT * FROM dbo.ChiTietCungCap;
GO
