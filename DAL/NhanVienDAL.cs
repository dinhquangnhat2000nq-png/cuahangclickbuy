using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class NhanVienDAL
    {
        public NhanVienDTO DangNhap(string tenDangNhap, string matKhau)
        {
            string query = @"SELECT MaNV, TenNV, SDT, DiaChi, ChucVu, TenDangNhap, MatKhau, TrangThai 
                             FROM NhanVien 
                             WHERE TenDangNhap = @user AND MatKhau = @pass";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@user", tenDangNhap),
                new SqlParameter("@pass", matKhau)
            };

            DataTable dt = DataProvider.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new NhanVienDTO
                {
                    MaNV = row["MaNV"].ToString(),
                    TenNV = row["TenNV"].ToString(),
                    SDT = row["SDT"].ToString(),
                    DiaChi = row["DiaChi"].ToString(),
                    ChucVu = row["ChucVu"].ToString(),
                    TenDangNhap = row["TenDangNhap"].ToString(),
                    MatKhau = row["MatKhau"].ToString(),
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                };
            }

            return null;
        }

        public DataTable GetDanhSach(string tuKhoa = "")
        {
            string query = @"SELECT MaNV AS [Mã NV], TenNV AS [Họ tên], SDT AS [SĐT], 
                                    DiaChi AS [Địa chỉ], ChucVu AS [Chức vụ], 
                                    TenDangNhap AS [Tài khoản], MatKhau AS [Mật khẩu], 
                                    TrangThai AS [Hoạt động] 
                             FROM NhanVien";

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query += " WHERE TenNV LIKE @kw OR SDT LIKE @kw OR MaNV LIKE @kw";
            }

            SqlParameter[] parameters = string.IsNullOrEmpty(tuKhoa) ? null : new SqlParameter[]
            {
                new SqlParameter("@kw", "%" + tuKhoa + "%")
            };

            return DataProvider.ExecuteQuery(query, parameters);
        }

        public bool KiemTraTonTai(string maNV, string tenDangNhap)
        {
            string checkQuery = "SELECT COUNT(*) FROM NhanVien WHERE MaNV = @ma OR TenDangNhap = @user";
            DataTable dtCheck = DataProvider.ExecuteQuery(checkQuery, new SqlParameter[]
            {
                new SqlParameter("@ma", maNV),
                new SqlParameter("@user", tenDangNhap)
            });
            return Convert.ToInt32(dtCheck.Rows[0][0]) > 0;
        }

        public bool Insert(NhanVienDTO nv)
        {
            string insertQuery = @"INSERT INTO NhanVien (MaNV, TenNV, SDT, DiaChi, ChucVu, TenDangNhap, MatKhau, TrangThai)
                                   VALUES (@ma, @ten, @sdt, @dc, @cv, @user, @pass, @tt)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ma", nv.MaNV),
                new SqlParameter("@ten", nv.TenNV),
                new SqlParameter("@sdt", nv.SDT),
                new SqlParameter("@dc", nv.DiaChi),
                new SqlParameter("@cv", nv.ChucVu),
                new SqlParameter("@user", nv.TenDangNhap),
                new SqlParameter("@pass", nv.MatKhau),
                new SqlParameter("@tt", nv.TrangThai)
            };

            return DataProvider.ExecuteNonQuery(insertQuery, parameters) > 0;
        }

        public bool Update(NhanVienDTO nv)
        {
            string updateQuery = @"UPDATE NhanVien 
                                   SET TenNV = @ten, SDT = @sdt, DiaChi = @dc, ChucVu = @cv, 
                                       TenDangNhap = @user, MatKhau = @pass, TrangThai = @tt
                                   WHERE MaNV = @ma";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ma", nv.MaNV),
                new SqlParameter("@ten", nv.TenNV),
                new SqlParameter("@sdt", nv.SDT),
                new SqlParameter("@dc", nv.DiaChi),
                new SqlParameter("@cv", nv.ChucVu),
                new SqlParameter("@user", nv.TenDangNhap),
                new SqlParameter("@pass", nv.MatKhau),
                new SqlParameter("@tt", nv.TrangThai)
            };

            return DataProvider.ExecuteNonQuery(updateQuery, parameters) > 0;
        }

        public bool Delete(string maNV)
        {
            string deleteQuery = "DELETE FROM NhanVien WHERE MaNV = @ma";
            return DataProvider.ExecuteNonQuery(deleteQuery, new SqlParameter[] { new SqlParameter("@ma", maNV) }) > 0;
        }

        public bool KhoaTaiKhoan(string maNV)
        {
            string lockQuery = "UPDATE NhanVien SET TrangThai = 0 WHERE MaNV = @ma";
            return DataProvider.ExecuteNonQuery(lockQuery, new SqlParameter[] { new SqlParameter("@ma", maNV) }) > 0;
        }
    }
}