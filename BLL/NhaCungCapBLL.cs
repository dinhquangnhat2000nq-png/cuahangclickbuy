using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class NhaCungCapBLL
    {
        private NhaCungCapDAL dal = new NhaCungCapDAL();

        public DataTable LayDanhSachNCC()
        {
            return dal.GetAllNhaCungCap();
        }

        public DataTable TimKiem(string tuKhoa)
        {
            return dal.TimKiemNhaCungCap(tuKhoa);
        }

        public string ThemNCC(NhaCungCapDTO ncc)
        {
            if (string.IsNullOrWhiteSpace(ncc.TenNCC))
                return "Vui lòng nhập tên nhà cung cấp!";
            if (string.IsNullOrWhiteSpace(ncc.SoDienThoai))
                return "Vui lòng nhập số điện thoại!";

            return dal.InsertNhaCungCap(ncc) ? "OK" : "Thêm nhà cung cấp thất bại!";
        }

        public string SuaNCC(NhaCungCapDTO ncc)
        {
            if (ncc.MaNCC <= 0)
                return "Vui lòng chọn nhà cung cấp cần sửa trên bảng!";
            if (string.IsNullOrWhiteSpace(ncc.TenNCC))
                return "Tên nhà cung cấp không được để trống!";

            return dal.UpdateNhaCungCap(ncc) ? "OK" : "Cập nhật thất bại!";
        }

        public string XoaNCC(int maNCC)
        {
            if (maNCC <= 0)
                return "Vui lòng chọn nhà cung cấp cần xóa!";

            return dal.DeleteNhaCungCap(maNCC) ? "OK" : "Xóa thất bại (nhà cung cấp đang có dữ liệu liên quan)!";
        }
    }
}