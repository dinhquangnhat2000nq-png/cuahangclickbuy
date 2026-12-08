using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class SanPhamBLL
    {
        private SanPhamDAL dal = new SanPhamDAL();

        public DataTable LayDanhSachSanPham() => dal.GetAllSanPham();
        public DataTable LayDanhSachLoai() => dal.GetAllLoaiSP();
        public DataTable LayDanhSachHang() => dal.GetAllHangSX();
        public DataTable LocTheoHang(int maHang) => dal.LocTheoHang(maHang);
        public DataTable TimKiem(string tuKhoa) => dal.TimKiemSanPham(tuKhoa);

        public string ThemSanPham(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP)) return "Tên sản phẩm không được để trống!";
            if (string.IsNullOrWhiteSpace(sp.IMEI)) return "Mã IMEI không được để trống!";
            if (sp.GiaBan < sp.GiaNhap) return "Giá bán không được nhỏ hơn giá nhập!";

            return dal.InsertSanPham(sp) ? "OK" : "Thêm thất bại (Có thể trùng mã IMEI)!";
        }

        public string SuaSanPham(SanPhamDTO sp)
        {
            if (sp.MaSP <= 0) return "Vui lòng chọn sản phẩm cần sửa!";
            if (string.IsNullOrWhiteSpace(sp.TenSP)) return "Tên sản phẩm không được để trống!";
            if (string.IsNullOrWhiteSpace(sp.IMEI)) return "Mã IMEI không được để trống!";

            return dal.UpdateSanPham(sp) ? "OK" : "Cập nhật thất bại!";
        }

        public string XoaSanPham(int maSP)
        {
            if (maSP <= 0) return "Vui lòng chọn sản phẩm cần xóa!";
            return dal.DeleteSanPham(maSP) ? "OK" : "Xóa thất bại (Sản phẩm đã phát sinh giao dịch)!";
        }
    }
}