using System;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class NhanVienBLL
    {
        private NhanVienDAL dal = new NhanVienDAL();

        public string KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                return "Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!";
            }

            try
            {
                NhanVienDTO nv = dal.DangNhap(tenDangNhap.Trim(), matKhau.Trim());

                if (nv == null)
                {
                    return "Tên đăng nhập hoặc mật khẩu không chính xác!";
                }

                if (!nv.TrangThai)
                {
                    return "Tài khoản của bạn đã bị khóa! Vui lòng liên hệ Quản lý.";
                }

                Session.MaNV = nv.MaNV;
                Session.TenNV = nv.TenNV;
                Session.ChucVu = nv.ChucVu;

                return "OK";
            }
            catch (Exception ex)
            {
                return "Lỗi kết nối cơ sở dữ liệu: " + ex.Message;
            }
        }

        public DataTable LayDanhSach(string tuKhoa = "")
        {
            return dal.GetDanhSach(tuKhoa);
        }

        public string ThemNhanVien(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNV) || string.IsNullOrWhiteSpace(nv.TenNV) ||
                string.IsNullOrWhiteSpace(nv.TenDangNhap) || string.IsNullOrWhiteSpace(nv.MatKhau))
            {
                return "Vui lòng nhập đầy đủ Mã NV, Họ tên, Tài khoản và Mật khẩu!";
            }

            try
            {
                if (dal.KiemTraTonTai(nv.MaNV, nv.TenDangNhap))
                {
                    return "Mã nhân viên hoặc Tên đăng nhập đã tồn tại!";
                }

                if (dal.Insert(nv))
                    return "OK";

                return "Thêm nhân viên thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi thêm nhân viên: " + ex.Message;
            }
        }

        public string SuaNhanVien(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.TenNV) || string.IsNullOrWhiteSpace(nv.TenDangNhap) || string.IsNullOrWhiteSpace(nv.MatKhau))
            {
                return "Họ tên, Tài khoản và Mật khẩu không được để trống!";
            }

            try
            {
                if (dal.Update(nv))
                    return "OK";

                return "Cập nhật thông tin thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi cập nhật: " + ex.Message;
            }
        }

        public string XoaNhanVien(string maNV, string maNVDangNhap)
        {
            if (maNV == maNVDangNhap)
            {
                return "Không thể tự xóa tài khoản đang đăng nhập!";
            }

            try
            {
                dal.Delete(maNV);
                return "Đã xóa nhân viên!";
            }
            catch
            {
                dal.KhoaTaiKhoan(maNV);
                return "Nhân viên này đã có dữ liệu giao dịch kho nên hệ thống đã chuyển sang trạng thái KHÓA TÀI KHOẢN!";
            }
        }
    }
}