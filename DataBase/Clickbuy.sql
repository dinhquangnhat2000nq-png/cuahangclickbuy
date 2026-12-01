CREATE DATABASE QuanLyKhoClickbuy;
GO
USE QuanLyKhoClickbuy;
GO

-- Tạo bảng Nhân Viên (TV1 quản lý chính)
CREATE TABLE NhanVien (
    MaNV VARCHAR(10) PRIMARY KEY,
    TenNV NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15),
    DiaChi NVARCHAR(200),
    ChucVu NVARCHAR(50) NOT NULL, -- 'Admin', 'Thu kho', 'Ban hang'
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(100) NOT NULL,
    TrangThai BIT DEFAULT 1 -- 1: Đang làm việc, 0: Đã khóa
);
GO

-- Thêm dữ liệu mẫu cho 3 vai trò để test phân quyền
INSERT INTO NhanVien (MaNV, TenNV, SDT, DiaChi, ChucVu, TenDangNhap, MatKhau, TrangThai)
VALUES 
('NV01', N'Nguyễn Văn An', '0987654321', N'Hà Nội', N'Admin', 'admin', '123456', 1),
('NV02', N'Trần Thị Bình', '0912345678', N'Hà Nội', N'Thu kho', 'thukho', '123456', 1),
('NV03', N'Lê Hoàng Nam', '0909112233', N'Hà Nội', N'Ban hang', 'banhang', '123456', 1),
('NV04', N'Phạm Minh Tuấn', '0933445566', N'Hà Nội', N'Ban hang', 'khoa', '123456', 0);
GO