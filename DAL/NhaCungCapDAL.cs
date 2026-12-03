using System.Data;
using DTO;

namespace DAL
{
    public class NhaCungCapDAL
    {
        public DataTable GetAllNhaCungCap()
        {
            string query = "SELECT MaNCC, TenNCC, SoDienThoai, Email, DiaChi FROM NhaCungCap";
            return DataProvider.ExecuteQuerySP(query);
        }

        public DataTable TimKiemNhaCungCap(string tuKhoa)
        {
            string query = $@"SELECT MaNCC, TenNCC, SoDienThoai, Email, DiaChi 
                              FROM NhaCungCap 
                              WHERE TenNCC LIKE N'%{tuKhoa}%' OR SoDienThoai LIKE '%{tuKhoa}%'";
            return DataProvider.ExecuteQuerySP(query);
        }

        public bool InsertNhaCungCap(NhaCungCapDTO ncc)
        {
            string query = $@"INSERT INTO NhaCungCap (TenNCC, SoDienThoai, DiaChi, Email)
                              VALUES (N'{ncc.TenNCC}', '{ncc.SoDienThoai}', N'{ncc.DiaChi}', '{ncc.Email}')";
            return DataProvider.ExecuteNonQuerySP(query) > 0;
        }

        public bool UpdateNhaCungCap(NhaCungCapDTO ncc)
        {
            string query = $@"UPDATE NhaCungCap 
                              SET TenNCC = N'{ncc.TenNCC}', SoDienThoai = '{ncc.SoDienThoai}', 
                                  DiaChi = N'{ncc.DiaChi}', Email = '{ncc.Email}'
                              WHERE MaNCC = {ncc.MaNCC}";
            return DataProvider.ExecuteNonQuerySP(query) > 0;
        }

        public bool DeleteNhaCungCap(int maNCC)
        {
            string query = $"DELETE FROM NhaCungCap WHERE MaNCC = {maNCC}";
            return DataProvider.ExecuteNonQuerySP(query) > 0;
        }
    }
}