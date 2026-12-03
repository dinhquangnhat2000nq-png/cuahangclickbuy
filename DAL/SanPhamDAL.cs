using System;
using System.Data;
using DTO;

namespace DAL
{
    public class SanPhamDAL
    {
        public DataTable GetAllSanPham()
        {
            string query = @"SELECT sp.MaSP, sp.TenSP, sp.IMEI, sp.MaLoai, l.TenLoai, 
                                    sp.MaHang, h.TenHang, sp.GiaNhap, sp.GiaBan, sp.SoLuongTon, sp.HinhAnh
                             FROM SanPham sp
                             LEFT JOIN LoaiSanPham l ON sp.MaLoai = l.MaLoai
                             LEFT JOIN HangSanXuat h ON sp.MaHang = h.MaHang";
            return DataProvider.ExecuteQuerySP(query);
        }

        public DataTable GetAllLoaiSP()
        {
            return DataProvider.ExecuteQuerySP("SELECT * FROM LoaiSanPham");
        }

        public DataTable GetAllHangSX()
        {
            return DataProvider.ExecuteQuerySP("SELECT * FROM HangSanXuat");
        }
        public DataTable LocTheoHang(int maHang)
        {
            string query = $@"SELECT sp.MaSP, sp.TenSP, sp.IMEI, sp.MaLoai, l.TenLoai, 
                                     sp.MaHang, h.TenHang, sp.GiaNhap, sp.GiaBan, sp.SoLuongTon, sp.HinhAnh
                              FROM SanPham sp
                              LEFT JOIN LoaiSanPham l ON sp.MaLoai = l.MaLoai
                              LEFT JOIN HangSanXuat h ON sp.MaHang = h.MaHang
                              WHERE sp.MaHang = {maHang}";
            return DataProvider.ExecuteQuerySP(query);
        }
        public DataTable TimKiemSanPham(string tuKhoa)
        {
            string query = $@"SELECT sp.MaSP, sp.TenSP, sp.IMEI, sp.MaLoai, l.TenLoai, 
                                     sp.MaHang, h.TenHang, sp.GiaNhap, sp.GiaBan, sp.SoLuongTon, sp.HinhAnh
                              FROM SanPham sp
                              LEFT JOIN LoaiSanPham l ON sp.MaLoai = l.MaLoai
                              LEFT JOIN HangSanXuat h ON sp.MaHang = h.MaHang
                              WHERE sp.TenSP LIKE N'%{tuKhoa}%' OR sp.IMEI LIKE '%{tuKhoa}%'";
            return DataProvider.ExecuteQuerySP(query);
        }
        public bool InsertSanPham(SanPhamDTO sp)
        {
            string query = $@"INSERT INTO SanPham (TenSP, IMEI, MaLoai, MaHang, GiaNhap, GiaBan, SoLuongTon, HinhAnh)
                              VALUES (N'{sp.TenSP}', '{sp.IMEI}', {sp.MaLoai}, {sp.MaHang}, {sp.GiaNhap}, {sp.GiaBan}, {sp.SoLuongTon}, N'{sp.HinhAnh}')";
            return DataProvider.ExecuteNonQuerySP(query) > 0;
        }
        public bool UpdateSanPham(SanPhamDTO sp)
        {
            string query = $@"UPDATE SanPham 
                              SET TenSP = N'{sp.TenSP}', IMEI = '{sp.IMEI}', MaLoai = {sp.MaLoai}, MaHang = {sp.MaHang}, 
                                  GiaNhap = {sp.GiaNhap}, GiaBan = {sp.GiaBan}, SoLuongTon = {sp.SoLuongTon}, HinhAnh = N'{sp.HinhAnh}'
                              WHERE MaSP = {sp.MaSP}";
            return DataProvider.ExecuteNonQuerySP(query) > 0;
        }

        public bool DeleteSanPham(int maSP)
        {
            string query = $"DELETE FROM SanPham WHERE MaSP = {maSP}";
            return DataProvider.ExecuteNonQuerySP(query) > 0;
        }
    }
}