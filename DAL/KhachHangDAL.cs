using DTO;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class KhachHangDAL
    {
        public DataTable GetAllKhachHang()
        {
            string query = "SELECT MaKH, TenKH, SoDienThoai, Email, DiaChi FROM KhachHang";
            return DataProvider.ExecuteQuerySP(query);
        }

        public DataTable TimKiemKhachHang(string tuKhoa)
        {
            string query = @"SELECT MaKH, TenKH, SoDienThoai, Email, DiaChi 
                             FROM KhachHang 
                             WHERE TenKH LIKE @kw OR SoDienThoai LIKE @kw OR Email LIKE @kw OR DiaChi LIKE @kw";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@kw", "%" + tuKhoa + "%")
            };
            return DataProvider.ExecuteQuerySP(query, parameters);
        }

        public bool InsertKhachHang(KhachHangDTO kh)
        {
            string query = "INSERT INTO KhachHang (TenKH, SoDienThoai, Email, DiaChi) VALUES (@TenKH, @SDT, @Email, @DiaChi)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TenKH", kh.TenKH),
                new SqlParameter("@SDT", kh.SoDienThoai),
                new SqlParameter("@Email", kh.Email ?? ""),
                new SqlParameter("@DiaChi", kh.DiaChi ?? "")
            };
            return DataProvider.ExecuteNonQuerySP(query, parameters) > 0;
        }

        public bool UpdateKhachHang(KhachHangDTO kh)
        {
            string query = "UPDATE KhachHang SET TenKH = @TenKH, SoDienThoai = @SDT, Email = @Email, DiaChi = @DiaChi WHERE MaKH = @MaKH";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaKH", kh.MaKH),
                new SqlParameter("@TenKH", kh.TenKH),
                new SqlParameter("@SDT", kh.SoDienThoai),
                new SqlParameter("@Email", kh.Email ?? ""),
                new SqlParameter("@DiaChi", kh.DiaChi ?? "")
            };
            return DataProvider.ExecuteNonQuerySP(query, parameters) > 0;
        }

        public bool DeleteKhachHang(int maKH)
        {
            string query = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaKH", maKH)
            };
            return DataProvider.ExecuteNonQuerySP(query, parameters) > 0;
        }
    }
}