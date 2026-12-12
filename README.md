# Hệ thống Quản lý Kho Clickbuy (QuanLyKhoClickbuy)

Phần mềm quản lý kho hàng điện thoại và phụ kiện **Clickbuy** được xây dựng bằng **C# Windows Forms**, **.NET** và **Microsoft SQL Server** theo kiến trúc 4 tầng (`DTO`, `DAL`, `BLL`, `GUI`). Dự án phục vụ đồ án môn Lập trình .NET, được phát triển theo nhóm 3 thành viên.

> **Lưu ý:** Toàn bộ nhóm sử dụng chung cơ sở dữ liệu chuẩn hóa trong thư mục `DataBase/` và mở dự án bằng tệp giải pháp `QuanLyKhoClickbuy.slnx`. Không tự ý thay đổi cấu trúc DB, tên bảng/cột hoặc namespace khi chưa trao đổi với nhóm.

------------------------------------------------------------------------

## 1. Mục tiêu dự án

Xây dựng ứng dụng desktop hỗ trợ các nghiệp vụ cốt lõi của cửa hàng Clickbuy:

- Đăng nhập và quản lý nhân viên (kèm tài khoản & phân quyền `Admin` / `Thủ kho` / `Nhân viên bán hàng`).
- Quản lý sản phẩm, giá nhập, giá bán và số lượng tồn kho.
- Quản lý khách hàng và nhà cung cấp.
- Lập phiếu nhập kho, cập nhật tăng tồn kho.
- Lập phiếu xuất kho, cập nhật giảm tồn kho (không cho xuất vượt tồn).
- Thống kê doanh thu, tình hình nhập/xuất và tra cứu dữ liệu.

Phạm vi được thiết kế vừa vặn để nhóm hoàn thành, tích hợp và kiểm thử đúng tiến độ.

## 2. Công nghệ sử dụng

| Thành phần | Công nghệ |
| :--- | :--- |
| Ngôn ngữ | C# |
| Giao diện | Windows Forms (WinForms) |
| Nền tảng | .NET (SDK-style project) |
| Cơ sở dữ liệu | Microsoft SQL Server |
| Công cụ quản trị DB | SQL Server Management Studio (SSMS) |
| Kết nối DB | ADO.NET (`System.Data.SqlClient` / `Microsoft.Data.SqlClient`) |
| IDE | Visual Studio Community (hỗ trợ `.slnx`) |
| Quản lý mã nguồn | Git và GitHub |

Tất cả thành viên dùng chung phiên bản Visual Studio mở được `QuanLyKhoClickbuy.slnx` và đồng bộ script SQL để tránh lỗi tương thích.

## 3. Phân công thành viên, phạm vi chức năng và danh sách file

Dự án được chia cho **3 thành viên**, bám sát các bảng trong cơ sở dữ liệu `Clickbuy`. Mỗi thành viên chịu trách nhiệm xuyên suốt cả 4 tầng (`GUI`, `BLL`, `DAL`, `DTO`) cho phân hệ của mình.

| Thành viên | Họ và tên | Vai trò chính | Nhánh Git |
| :--- | :--- | :--- | :--- |
| **Thành viên 1** | **Trần Xuân Thịnh** | Trưởng nhóm, Hệ thống, Nhân viên & Tích hợp | `feature/system-management` |
| **Thành viên 2** | **Đinh Quang Nhật** | Quản lý Sản phẩm, Nhà cung cấp & Thống kê | `feature/product-management` |
| **Thành viên 3** | **Nguyễn Hải Hoàn** | Quản lý Khách hàng & Giao dịch Nhập / Xuất kho | `feature/sales-inventory` |

---

### Thành viên 1: Trần Xuân Thịnh -- Hệ thống, Nhân viên & Tích hợp (`feature/system-management`)

**Công việc đảm nhận:**
- Khởi tạo kiến trúc Solution 4 tầng (`GUI`, `BLL`, `DAL`, `DTO`), cấu hình `QuanLyKhoClickbuy.slnx` và lớp kết nối SQL Server (`DataProvider.cs`, `Session.cs`).
- Thiết kế, chuẩn hóa và quản lý kịch bản cơ sở dữ liệu dùng chung trong thư mục `DataBase/`.
- Xây dựng chức năng **Đăng nhập** (`frmDangNhap` — kiểm tra tài khoản, mật khẩu, trạng thái hoạt động), **Màn hình chính** (`frmMain` — điều hướng các Form nghiệp vụ, phân quyền theo chức vụ, đăng xuất) và **Quản lý Nhân viên** (`frmNhanVien` — CRUD, tìm kiếm, cấp/cập nhật/khóa tài khoản).
- Điều phối Git/GitHub, review code, merge các nhánh của thành viên 2 & 3 vào `develop`/`main`, kiểm thử tích hợp và duy trì tài liệu `README.md`.

| Form | Namespace / Thư mục | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmDangNhap` | `GUI` (`GUI/frmDangNhap.cs`) | `NhanVien` | Đăng nhập bằng `TaiKhoan`/`MatKhau`, kiểm tra trạng thái hoạt động, lưu `Session` |
| `frmMain` | `GUI` (`GUI/frmMain.cs`) | `NhanVien` (phiên đăng nhập) | Màn hình chính, điều hướng sang toàn bộ Form nghiệp vụ, phân quyền theo `ChucVu`, đăng xuất |
| `frmNhanVien` | `GUI` (`GUI/frmNhanVien.cs`) | `NhanVien` | CRUD & tìm kiếm nhân viên, cấp/sửa/khóa mở tài khoản liên kết |

**Danh sách file phụ trách:**
- **Solution & Tài liệu:** `QuanLyKhoClickbuy.slnx`, `.gitignore`, `README.md`, các file `.csproj` của 4 project.
- **Database:** `DataBase/Clickbuy.sql`, `DataBase/Clickbuy2.sql`, `DataBase/Clickbuy3.sql`.
- **DTO:** `DTO/NhanVienDTO.cs`, `DTO/Session.cs`.
- **DAL:** `DAL/DataProvider.cs`, `DAL/NhanVienDAL.cs`.
- **BLL:** `BLL/NhanVienBLL.cs`.
- **GUI:**
  - `GUI/Program.cs`
  - `GUI/frmDangNhap.cs`, `frmDangNhap.Designer.cs`, `frmDangNhap.resx`
  - `GUI/frmMain.cs`, `frmMain.Designer.cs`, `frmMain.resx`
  - `GUI/frmNhanVien.cs`, `frmNhanVien.Designer.cs`, `frmNhanVien.resx`

---

### Thành viên 2: Đinh Quang Nhật -- Quản lý Sản phẩm, Nhà cung cấp & Thống kê (`feature/product-management`)

**Công việc đảm nhận:**
- Xây dựng trọn bộ CRUD và tìm kiếm cho phân hệ **Sản phẩm** và **Nhà cung cấp**.
- Xây dựng chức năng **Báo cáo & Thống kê** doanh thu, số lượng nhập/xuất kho.
- Thiết kế giao diện chuẩn WinForms Designer (`.Designer.cs`) cho 3 Form phụ trách.

| Form | Namespace / Thư mục | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmSanPham` | `GUI` (`GUI/frmSanPham.cs`) | `SanPham` | CRUD & tìm kiếm sản phẩm (`MaSP`, `TenSP`, `HangSX`, `GiaNhap`, `GiaBan`, `SoLuongTon`), quản lý tồn kho |
| `frmNhaCungCap` | `GUI` (`GUI/frmNhaCungCap.cs`) | `NhaCungCap` | Quản lý nhà cung cấp (`MaNCC`, `TenNCC`, `SDT`, `DiaChi`), tra cứu đối tác nhập hàng |
| `FrmThongKe` | `GUI` (`GUI/FrmThongKe.cs`) | `PhieuNhap`, `PhieuXuat`, `SanPham` | Thống kê doanh thu, tổng nhập, tổng xuất và tồn kho theo thời gian |

**Danh sách file phụ trách:**
- **DTO:** `DTO/SanPhamDTO.cs`, `DTO/NhaCungCapDTO.cs`, `DTO/ThongKeDTO.cs`.
- **DAL:** `DAL/SanPhamDAL.cs`, `DAL/NhaCungCapDAL.cs`, `DAL/ThongKeDAL.cs`.
- **BLL:** `BLL/SanPhamBLL.cs`, `BLL/NhaCungCapBLL.cs`, `BLL/ThongKeBLL.cs`.
- **GUI:**
  - `GUI/frmSanPham.cs`, `frmSanPham.Designer.cs`, `frmSanPham.resx`
  - `GUI/frmNhaCungCap.cs`, `frmNhaCungCap.Designer.cs`, `frmNhaCungCap.resx`
  - `GUI/FrmThongKe.cs`, `FrmThongKe.Designer.cs`, `FrmThongKe.resx`

---

### Thành viên 3: Nguyễn Hải Hoàn -- Khách hàng và Giao dịch Nhập / Xuất (`feature/sales-inventory`)

**Công việc đảm nhận:**
- Xây dựng chức năng **Quản lý Khách hàng** (CRUD & tìm kiếm).
- Xây dựng nghiệp vụ **Nhập kho** và **Xuất kho** đảm bảo lưu phiếu, chi tiết phiếu và cập nhật tồn kho (`SanPham.SoLuongTon`) nhất quán, không cho xuất vượt số lượng tồn kho.

| Form | Namespace / Thư mục | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmKhachHang` | `GUI` (`GUI/frmKhachHang.cs`) | `KhachHang` | CRUD & tìm kiếm khách hàng (`MaKH`, `TenKH`, `SDT`, `DiaChi`) |
| `FrmPhieuNhap` & `FrmDanhSachPhieuNhap` | `GUI` (`GUI/FrmPhieuNhap.cs`) | `PhieuNhap`, `ChiTietPhieuNhap`, `SanPham`, `NhaCungCap` | Lập phiếu nhập kho, lưu chi tiết và cộng tăng `SoLuongTon` sản phẩm, xem lịch sử phiếu nhập |
| `FrmPhieuXuat` & `FrmDanhSachPhieuXuat` | `GUI` (`GUI/FrmPhieuXuat.cs`) | `PhieuXuat`, `ChiTietPhieuXuat`, `SanPham`, `KhachHang` | Lập phiếu xuất kho, kiểm tra tồn kho, trừ giảm `SoLuongTon` sản phẩm, xem lịch sử phiếu xuất |

**Danh sách file phụ trách:**
- **DTO:** `DTO/KhachHangDTO.cs`, `DTO/PhieuNhapDTO.cs`, `DTO/ChiTietPhieuNhapDTO.cs`, `DTO/PhieuXuatDTO.cs`.
- **DAL:** `DAL/KhachHangDAL.cs`, `DAL/PhieuNhapDAL.cs`, `DAL/PhieuXuatDAL.cs`.
- **BLL:** `BLL/KhachHangBLL.cs`, `BLL/PhieuNhapBLL.cs`, `BLL/PhieuXuatBLL.cs`.
- **GUI:**
  - `GUI/frmKhachHang.cs`, `frmKhachHang.Designer.cs`, `frmKhachHang.resx`
  - `GUI/FrmPhieuNhap.cs`, `FrmPhieuNhap.Designer.cs`, `FrmPhieuNhap.resx`
  - `GUI/FrmDanhSachPhieuNhap.cs`, `FrmDanhSachPhieuNhap.Designer.cs`, `FrmDanhSachPhieuNhap.resx`
  - `GUI/FrmPhieuXuat.cs`, `FrmPhieuXuat.Designer.cs`, `FrmPhieuXuat.resx`
  - `GUI/FrmDanhSachPhieuXuat.cs`, `FrmDanhSachPhieuXuat.Designer.cs`, `FrmDanhSachPhieuXuat.resx`

Phân công trên là phân công chính. Các thành viên phối hợp khi chức năng của mình sử dụng dữ liệu do thành viên khác quản lý.

## 4. Cấu trúc Solution và thư mục

```text
cuahangclickbuy/
├── QuanLyKhoClickbuy.slnx
├── .gitignore
├── README.md
│
├── GUI/                             # Tầng giao diện người dùng (Presentation Layer)
│   ├── Program.cs
│   ├── frmDangNhap.cs
│   ├── frmMain.cs
│   ├── frmNhanVien.cs
│   ├── frmSanPham.cs
│   ├── frmNhaCungCap.cs
│   ├── frmKhachHang.cs
│   ├── FrmPhieuNhap.cs
│   ├── FrmDanhSachPhieuNhap.cs
│   ├── FrmPhieuXuat.cs
│   ├── FrmDanhSachPhieuXuat.cs
│   └── FrmThongKe.cs
│
├── BLL/                             # Tầng xử lý nghiệp vụ (Business Logic Layer)
│   ├── NhanVienBLL.cs
│   ├── SanPhamBLL.cs
│   ├── NhaCungCapBLL.cs
│   ├── KhachHangBLL.cs
│   ├── PhieuNhapBLL.cs
│   ├── PhieuXuatBLL.cs
│   └── ThongKeBLL.cs
│
├── DAL/                             # Tầng truy xuất dữ liệu (Data Access Layer)
│   ├── DataProvider.cs
│   ├── NhanVienDAL.cs
│   ├── SanPhamDAL.cs
│   ├── NhaCungCapDAL.cs
│   ├── KhachHangDAL.cs
│   ├── PhieuNhapDAL.cs
│   ├── PhieuXuatDAL.cs
│   └── ThongKeDAL.cs
│
├── DTO/                             # Tầng đối tượng truyền dữ liệu (Data Transfer Object)
│   ├── Session.cs
│   ├── NhanVienDTO.cs
│   ├── SanPhamDTO.cs
│   ├── NhaCungCapDTO.cs
│   ├── KhachHangDTO.cs
│   ├── PhieuNhapDTO.cs
│   ├── ChiTietPhieuNhapDTO.cs
│   ├── PhieuXuatDTO.cs
│   └── ThongKeDTO.cs
│
└── DataBase/                        # Kịch bản SQL Server & dữ liệu mẫu
    ├── Clickbuy.sql
    ├── Clickbuy2.sql
    └── Clickbuy3.sql
```

Mỗi Form gồm 3 file nằm cùng thư mục:

| File | Nội dung |
| :--- | :--- |
| `FrmXxx.cs` | Code xử lý sự kiện, gọi BLL |
| `FrmXxx.Designer.cs` | Code giao diện do Visual Studio sinh khi kéo thả control |
| `FrmXxx.resx` | Tài nguyên của Form (ảnh, icon...) |

### Ý nghĩa các tầng

- **GUI (Presentation):** hiển thị Form, nhận thao tác người dùng và gọi BLL.
- **BLL (Business Logic):** kiểm tra dữ liệu và xử lý quy tắc nghiệp vụ.
- **DAL (Data Access):** thực hiện truy vấn SQL Server thông qua `DataProvider`.
- **DTO (Data Transfer Object):** các lớp đối tượng truyền dữ liệu giữa các tầng, khớp với các cột trong bảng cơ sở dữ liệu.

Quan hệ tham chiếu project:

```text
GUI  ->  BLL
GUI  ->  DTO

BLL  ->  DAL
BLL  ->  DTO

DAL  ->  DTO
```

Không để GUI truy vấn SQL trực tiếp. Không đẩy mật khẩu SQL Server thật lên GitHub.

## 5. Cơ sở dữ liệu dùng chung

Cả nhóm sử dụng **một database SQL Server** được khởi tạo từ các kịch bản trong thư mục `DataBase/`.

### Tóm tắt các bảng chính

| STT | Bảng | Khóa chính | Khóa ngoại | Cột chính & vai trò |
| :-: | :--- | :--- | :--- | :--- |
| 1 | `NhanVien` | `MaNV` | — | `HoTen`, `SDT`, `DiaChi`, `ChucVu`, `TaiKhoan`, `MatKhau`, `TrangThai` |
| 2 | `KhachHang` | `MaKH` | — | `TenKH`, `SDT`, `DiaChi` |
| 3 | `NhaCungCap` | `MaNCC` | — | `TenNCC`, `SDT`, `DiaChi` |
| 4 | `SanPham` | `MaSP` | — | `TenSP`, `HangSX`, `GiaNhap`, `GiaBan`, `SoLuongTon` |
| 5 | `PhieuNhap` | `MaPN` | `MaNCC`, `MaNV` | `NgayNhap`, `TongTien` |
| 6 | `ChiTietPhieuNhap` | `(MaPN, MaSP)` | `MaPN`, `MaSP` | `SoLuong`, `DonGiaNhap`, `ThanhTien` |
| 7 | `PhieuXuat` | `MaPX` | `MaKH`, `MaNV` | `NgayXuat`, `TongTien` |
| 8 | `ChiTietPhieuXuat` | `(MaPX, MaSP)` | `MaPX`, `MaSP` | `SoLuong`, `DonGiaXuat`, `ThanhTien` |

### Tạo database & Kết nối SQL Server

1. Mở **SQL Server Management Studio (SSMS)**, kết nối vào Server cục bộ.
2. Mở và chạy lần lượt các file trong `DataBase/` (`Clickbuy.sql`, `Clickbuy2.sql`, `Clickbuy3.sql`) bằng nút **Execute (`F5`)**.
3. Mở file `DAL/DataProvider.cs` trong Visual Studio và cập nhật tên `Data Source` cho khớp với tên SQL Server trên máy cá nhân (ví dụ: `DESKTOP-ABC\SQLEXPRESS` hoặc `.`).

## 6. Quy trình nghiệp vụ cần thống nhất

### Nhập kho
1. Chọn nhà cung cấp (`NhaCungCap`) và nhân viên lập phiếu (`Session`).
2. Thêm sản phẩm, nhập số lượng và đơn giá nhập (`ChiTietPhieuNhap`).
3. Hệ thống tự động tính thành tiền từng dòng và tổng tiền phiếu nhập (`TongTien`).
4. Lưu phiếu nhập, chi tiết phiếu nhập và cộng tăng `SanPham.SoLuongTon`.

### Xuất kho
1. Chọn khách hàng (`KhachHang`) và nhân viên lập phiếu (`Session`).
2. Chọn sản phẩm và nhập số lượng xuất (`ChiTietPhieuXuat`).
3. Kiểm tra điều kiện `Số lượng xuất <= SoLuongTon` và tính tổng tiền (`TongTien`).
4. Lưu phiếu xuất, chi tiết phiếu xuất và trừ giảm `SanPham.SoLuongTon`.

Không cho phép xuất số lượng lớn hơn tồn kho hiện tại.

## 7. Quy ước Git và GitHub

### Nhánh Git

```text
main
└── develop
    ├── feature/system-management
    ├── feature/product-management
    └── feature/sales-inventory
```

- `main`: phiên bản ổn định, dùng để bàn giao/demo.
- `develop`: nhánh tích hợp chức năng.
- `feature/...`: nhánh làm việc riêng của từng thành viên.

### Lần đầu lấy project

```bash
git clone https://github.com/dinhquangnhat2000nq-png/cuahangclickbuy.git
cd cuahangclickbuy
```

### Lưu và đẩy code lên nhánh cá nhân

```bash
git status
git add .
git commit -m "Add feature description"
git push -u origin feature/ten-nhanh
```

### Quy tắc làm việc nhóm

- Không push trực tiếp lên `main`.
- Không tự ý merge khi chưa review.
- Không cùng sửa một Form hoặc một file cấu hình nếu chưa trao đổi.
- Không commit thư mục build (`bin/`, `obj/`, `.vs/`).

## 8. Quy ước code

- Dùng PascalCase cho class, method, property: `SanPhamBLL`, `GetAll()`, `MaSP`.
- Tên lớp tầng nghiệp vụ kết thúc bằng `BLL`: `SanPhamBLL`.
- Tên lớp truy cập dữ liệu kết thúc bằng `DAL`: `SanPhamDAL`.
- Tên lớp dữ liệu kết thúc bằng `DTO`: `SanPhamDTO`.
- Dùng parameterized query (`SqlParameter`), không nối chuỗi trực tiếp để tạo câu SQL từ dữ liệu người dùng.
- Kiểm tra dữ liệu đầu vào và hiển thị thông báo lỗi rõ ràng.

## 9. Checklist trước khi hoàn thành

### Môi trường & Database
- [ ] Cả 3 máy cài Visual Studio (workload .NET Desktop Development) và SQL Server / SSMS.
- [ ] Clone được repository và mở được `QuanLyKhoClickbuy.slnx`.
- [ ] Chạy thành công script tạo database và dữ liệu mẫu trong `DataBase/`.
- [ ] Cập nhật đúng `Data Source` trong `DAL/DataProvider.cs` và kết nối thành công.

### Chức năng & Tích hợp
- [ ] Đăng nhập đúng/sai và phân quyền theo chức vụ.
- [ ] CRUD nhân viên, sản phẩm, nhà cung cấp, khách hàng.
- [ ] Tìm kiếm dữ liệu hoạt động mượt mà.
- [ ] Nhập kho cộng tồn kho đúng; xuất kho trừ tồn kho đúng và chặn xuất vượt tồn.
- [ ] Thống kê hiển thị đúng số liệu.
- [ ] Tất cả Form mở được từ `frmMain`, không có lỗi build.

## 10. Hướng dẫn chạy dự án

1. Cài Visual Studio Community và workload **.NET desktop development**.
2. Cài Microsoft SQL Server và SQL Server Management Studio (SSMS).
3. Clone repository về máy.
4. Chạy các file SQL trong thư mục `DataBase/` bằng SSMS.
5. Mở `QuanLyKhoClickbuy.slnx` bằng Visual Studio.
6. Sửa tên Server trong `DAL/DataProvider.cs` cho khớp với máy cá nhân.
7. Chuột phải vào project **`GUI`** $\rightarrow$ chọn **Set as Startup Project**.
8. Build Solution (`Ctrl + Shift + B`) và nhấn **`F5`** để chạy ứng dụng.

### Tài khoản đăng nhập mẫu

| Tên đăng nhập | Mật khẩu | Chức vụ | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền quản trị hệ thống |
| `thukho` | `123456` | `Thủ kho` | Quản lý sản phẩm, nhập/xuất kho |
| `nam` | `123456` | `Nhân viên bán hàng` | Quản lý khách hàng, xuất kho |
