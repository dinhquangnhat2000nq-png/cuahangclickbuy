IF DB_ID(N'QuanLyKhoClickbuy1') IS NULL
    CREATE DATABASE QuanLyKhoClickbuy1;
GO

USE QuanLyKhoClickbuy1;
GO

IF OBJECT_ID('KhachHang', 'U') IS NULL
BEGIN
    CREATE TABLE KhachHang (
        MaKH INT IDENTITY(1,1) PRIMARY KEY,
        TenKH NVARCHAR(100) NOT NULL,
        SoDienThoai VARCHAR(15) NOT NULL,
        Email VARCHAR(100) NULL,
        DiaChi NVARCHAR(255) NULL
    );

    INSERT INTO KhachHang
    (TenKH, SoDienThoai, Email, DiaChi)
    VALUES
    (N'Nguy?n V?n An', '0901234567', 'an.nguyen@gmail.com', N'123 C?u Gi?y, Hà N?i'),
    (N'Tr?n Th? Bình', '0912345678', 'binh.tran@gmail.com', N'45 Lê L?i, Qu?n 1, TP.HCM'),
    (N'Lê Hoàng C??ng', '0987654321', 'cuong.le@yahoo.com', N'78 Nguy?n V?n Linh, ?à N?ng'),
    (N'Ph?m Minh Dung', '0934567890', 'dung.pham@gmail.com', N'12 Tr?n Phú, H?i Phòng'),
    (N'Hoàng Qu?c Huy', '0978112233', 'huy.hoang@outlook.com', N'99 Lý Th??ng Ki?t, C?n Th?'),
    (N'V? Th? Lan Anh', '0905667788', 'lananh.vu@gmail.com', N'210 Xã ?àn, ??ng ?a, Hà N?i'),
    (N'??ng Quang Minh', '0918998877', 'minh.dang@gmail.com', N'56 Nguy?n Trãi, Thanh Xuân, Hà N?i'),
    (N'Bùi Thanh Tùng', '0963445566', 'tung.bui@gmail.com', N'14 Võ V?n T?n, Qu?n 3, TP.HCM'),
    (N'Ngô Thu Hà', '0945112244', 'ha.ngo@gmail.com', N'88 Hùng V??ng, Hu?'),
    (N'?? ??c Th?ng', '0971334455', 'thang.do@gmail.com', N'302 Lê Du?n, Vinh, Ngh? An');
END
GO

IF OBJECT_ID('LoaiSanPham', 'U') IS NULL
BEGIN
    CREATE TABLE LoaiSanPham (
        MaLoai INT IDENTITY(1,1) PRIMARY KEY,
        TenLoai NVARCHAR(100) NOT NULL
    );

    INSERT INTO LoaiSanPham (TenLoai)
    VALUES
    (N'?i?n tho?i'),
    (N'Máy tính b?ng'),
    (N'Laptop'),
    (N'Ph? ki?n');
END
GO

IF OBJECT_ID('HangSanXuat', 'U') IS NULL
BEGIN
    CREATE TABLE HangSanXuat (
        MaHang INT IDENTITY(1,1) PRIMARY KEY,
        TenHang NVARCHAR(100) NOT NULL
    );

    INSERT INTO HangSanXuat (TenHang)
    VALUES
    (N'Apple'),
    (N'Samsung'),
    (N'Xiaomi'),
    (N'OPPO'),
    (N'Vivo');
END
GO

IF OBJECT_ID('NhaCungCap', 'U') IS NULL
BEGIN
    CREATE TABLE NhaCungCap (
        MaNCC INT IDENTITY(1,1) PRIMARY KEY,
        TenNCC NVARCHAR(150) NOT NULL,
        SoDienThoai VARCHAR(15) NULL,
        DiaChi NVARCHAR(255) NULL,
        Email VARCHAR(150) NULL
    );

    INSERT INTO NhaCungCap
    (TenNCC, SoDienThoai, DiaChi, Email)
    VALUES
    (N'Công ty phân ph?i Apple Vi?t Nam',
     '0901111111', N'Qu?n 1, TP.HCM', 'apple@ncc.com'),

    (N'Công ty Samsung Vi?t Nam',
     '0902222222', N'B?c Ninh', 'samsung@ncc.com'),

    (N'Công ty Xiaomi Vi?t Nam',
     '0903333333', N'C?u Gi?y, Hà N?i', 'xiaomi@ncc.com'),

    (N'Công ty OPPO Vi?t Nam',
     '0904444444', N'??ng ?a, Hà N?i', 'oppo@ncc.com'),

    (N'Công ty phân ph?i ?i?n tho?i t?ng h?p',
     '0905555555', N'?à N?ng', 'tonghop@ncc.com');
END
GO

IF OBJECT_ID('SanPham', 'U') IS NULL
BEGIN
    CREATE TABLE SanPham (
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
        FOREIGN KEY (MaLoai) REFERENCES LoaiSanPham(MaLoai),

        CONSTRAINT FK_SP_Hang
        FOREIGN KEY (MaHang) REFERENCES HangSanXuat(MaHang),

        CONSTRAINT CK_SP_Gia
        CHECK (GiaNhap >= 0 AND GiaBan >= 0 AND SoLuongTon >= 0)
    );

    INSERT INTO SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'iPhone 15 128GB', l.MaLoai, h.MaHang,
           18000000, 19990000, 10, N'Images/iphone15.jpg'
    FROM LoaiSanPham l CROSS JOIN HangSanXuat h
    WHERE l.TenLoai=N'?i?n tho?i' AND h.TenHang=N'Apple';

    INSERT INTO SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'iPhone 16 128GB', l.MaLoai, h.MaHang,
           20000000, 22990000, 8, N'Images/iphone16.jpg'
    FROM LoaiSanPham l CROSS JOIN HangSanXuat h
    WHERE l.TenLoai=N'?i?n tho?i' AND h.TenHang=N'Apple';

    INSERT INTO SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'Samsung Galaxy S24', l.MaLoai, h.MaHang,
           16000000, 18990000, 12, N'Images/s24.jpg'
    FROM LoaiSanPham l CROSS JOIN HangSanXuat h
    WHERE l.TenLoai=N'?i?n tho?i' AND h.TenHang=N'Samsung';

    INSERT INTO SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'Samsung Galaxy A55', l.MaLoai, h.MaHang,
           8500000, 9990000, 15, N'Images/a55.jpg'
    FROM LoaiSanPham l CROSS JOIN HangSanXuat h
    WHERE l.TenLoai=N'?i?n tho?i' AND h.TenHang=N'Samsung';

    INSERT INTO SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'Xiaomi Redmi Note 13', l.MaLoai, h.MaHang,
           4500000, 5290000, 20, N'Images/redmi13.jpg'
    FROM LoaiSanPham l CROSS JOIN HangSanXuat h
    WHERE l.TenLoai=N'?i?n tho?i' AND h.TenHang=N'Xiaomi';

    INSERT INTO SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'OPPO Reno 11', l.MaLoai, h.MaHang,
           8000000, 9490000, 10, N'Images/reno11.jpg'
    FROM LoaiSanPham l CROSS JOIN HangSanXuat h
    WHERE l.TenLoai=N'?i?n tho?i' AND h.TenHang=N'OPPO';

    INSERT INTO SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'iPad Air M2', l.MaLoai, h.MaHang,
           14000000, 15990000, 6, N'Images/ipadair.jpg'
    FROM LoaiSanPham l CROSS JOIN HangSanXuat h
    WHERE l.TenLoai=N'Máy tính b?ng' AND h.TenHang=N'Apple';

    INSERT INTO SanPham
    (TenSP, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
    SELECT N'MacBook Air M2', l.MaLoai, h.MaHang,
           21000000, 23990000, 5, N'Images/macbook.jpg'
    FROM LoaiSanPham l CROSS JOIN HangSanXuat h
    WHERE l.TenLoai=N'Laptop' AND h.TenHang=N'Apple';
END
GO

IF OBJECT_ID('IMEI', 'U') IS NULL
BEGIN
    CREATE TABLE IMEI (
        MaIMEI BIGINT IDENTITY(1,1) PRIMARY KEY,
        MaSP INT NOT NULL,
        SoIMEI VARCHAR(20) NOT NULL UNIQUE,
        TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Trong kho',
        NgayNhap DATETIME DEFAULT GETDATE(),
        NgayBan DATETIME NULL,

        CONSTRAINT FK_IMEI_SanPham
        FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP),

        CONSTRAINT CK_IMEI_TrangThai
        CHECK (TrangThai IN (N'Trong kho', N'?ã bán'))
    );
END
GO

IF OBJECT_ID('ChiTietCungCap', 'U') IS NULL
BEGIN
    CREATE TABLE ChiTietCungCap (
        MaNCC INT NOT NULL,
        MaSP INT NOT NULL,
        GiaNhap DECIMAL(18,2) NOT NULL DEFAULT 0,

        PRIMARY KEY (MaNCC, MaSP),

        FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
        FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
    );
END
GO

SELECT * FROM KhachHang;
SELECT * FROM SanPham;
SELECT * FROM NhaCungCap;
SELECT * FROM LoaiSanPham;
SELECT * FROM HangSanXuat;
SELECT * FROM IMEI;
SELECT * FROM ChiTietCungCap;
GO
