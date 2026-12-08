
using System;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class PhieuNhapBLL
    {
        private readonly PhieuNhapDAL dal = new PhieuNhapDAL();

        // LẤY DANH SÁCH PHIẾU NHẬP
        public DataTable LayDanhSachPhieuNhap()
        {
            return dal.LayDanhSachPhieuNhap();
        }

        // LẤY CHI TIẾT PHIẾU NHẬP
        public DataTable LayChiTietPhieuNhap(int maPN)
        {
            if (maPN <= 0)
                return new DataTable();

            return dal.LayChiTietPhieuNhap(maPN);
        }

        // LẤY DANH SÁCH NHÀ CUNG CẤP
        public DataTable LayDanhSachNCC()
        {
            return dal.LayDanhSachNCC();
        }

        // LẤY DANH SÁCH SẢN PHẨM
        public DataTable LayDanhSachSanPham()
        {
            return dal.LayDanhSachSanPham();
        }

        // THÊM PHIẾU NHẬP
        public string ThemPhieuNhap(
            PhieuNhapDTO pn,
            DataTable danhSachChiTiet)
        {
            if (pn == null)
                return "Thông tin phiếu nhập không hợp lệ.";

            if (danhSachChiTiet == null ||
                danhSachChiTiet.Rows.Count == 0)
                return "Phiếu nhập phải có ít nhất một sản phẩm.";

            if (pn.MaNCC <= 0)
                return "Vui lòng chọn nhà cung cấp.";

            if (pn.MaNV <= 0)
                return "Mã nhân viên không hợp lệ.";

            return dal.ThemPhieuNhap(pn, danhSachChiTiet);
        }
    }
}
