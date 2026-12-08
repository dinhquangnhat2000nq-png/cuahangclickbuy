
#nullable enable

using System;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class PhieuXuatBLL
    {
        private readonly PhieuXuatDAL dal = new PhieuXuatDAL();

        // 1. Lấy danh sách phiếu xuất
        public DataTable LayDanhSachPhieuXuat()
        {
            return dal.LayDanhSachPhieuXuat();
        }

        // 2. Lấy danh sách sản phẩm
        public DataTable LayDanhSachSanPham()
        {
            return dal.LayDanhSachSanPham();
        }

        // 3. Lấy chi tiết phiếu xuất theo mã phiếu
        public DataTable LayChiTietPhieuXuat(int maPX)
        {
            if (maPX <= 0)
                return new DataTable();

            return dal.LayChiTietPhieuXuat(maPX);
        }

        // 4. Thêm phiếu xuất
        public string ThemPhieuXuat(
            PhieuXuatDTO? px,
            DataTable? danhSachChiTiet)
        {
            if (px == null)
                return "Thông tin phiếu xuất không hợp lệ.";

            if (px.MaNV <= 0)
                return "Mã nhân viên không hợp lệ.";

            if (danhSachChiTiet == null ||
                danhSachChiTiet.Rows.Count == 0)
            {
                return "Vui lòng thêm ít nhất một sản phẩm.";
            }

            if (px.TongTien < 0)
                return "Tổng tiền không hợp lệ.";

            if (string.IsNullOrWhiteSpace(px.KhachNhan))
                return "Vui lòng nhập tên khách nhận.";

            // Kiểm tra dữ liệu từng sản phẩm
            foreach (DataRow row in danhSachChiTiet.Rows)
            {
                if (row["MaSP"] == DBNull.Value ||
                    row["SoLuong"] == DBNull.Value ||
                    row["DonGiaXuat"] == DBNull.Value)
                {
                    return "Thông tin sản phẩm không đầy đủ.";
                }

                int maSP = Convert.ToInt32(row["MaSP"]);
                int soLuong = Convert.ToInt32(row["SoLuong"]);
                decimal donGia = Convert.ToDecimal(row["DonGiaXuat"]);

                if (maSP <= 0)
                    return "Mã sản phẩm không hợp lệ.";

                if (soLuong <= 0)
                    return "Số lượng xuất phải lớn hơn 0.";

                if (donGia < 0)
                    return "Đơn giá xuất không hợp lệ.";
            }

            return dal.ThemPhieuXuat(px, danhSachChiTiet);
        }
    }
}
