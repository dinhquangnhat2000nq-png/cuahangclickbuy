using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class KhachHangBLL
    {
        private KhachHangDAL dal = new KhachHangDAL();

        public DataTable LayDanhSachKH()
        {
            return dal.GetAllKhachHang();
        }

        public DataTable TimKiem(string tuKhoa)
        {
            return dal.TimKiemKhachHang(tuKhoa);
        }

        public string ThemKH(KhachHangDTO kh)
        {
            if (string.IsNullOrWhiteSpace(kh.TenKH))
                return "Vui lòng nhập tên khách hàng!";
            if (string.IsNullOrWhiteSpace(kh.SoDienThoai))
                return "Vui lòng nhập số điện thoại!";

            return dal.InsertKhachHang(kh) ? "OK" : "Thêm khách hàng thất bại!";
        }

        public string SuaKH(KhachHangDTO kh)
        {
            if (kh.MaKH <= 0)
                return "Vui lòng chọn khách hàng cần sửa trên bảng!";
            if (string.IsNullOrWhiteSpace(kh.TenKH))
                return "Tên khách hàng không được để trống!";
            if (string.IsNullOrWhiteSpace(kh.SoDienThoai))
                return "Số điện thoại không được để trống!";

            return dal.UpdateKhachHang(kh) ? "OK" : "Cập nhật khách hàng thất bại!";
        }

        public string XoaKH(int maKH)
        {
            if (maKH <= 0)
                return "Vui lòng chọn khách hàng cần xóa!";

            return dal.DeleteKhachHang(maKH) ? "OK" : "Xóa thất bại (khách hàng đang có hóa đơn liên quan)!";
        }
    }
}