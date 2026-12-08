
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class PhieuNhapDAL
    {
        // LẤY DANH SÁCH PHIẾU NHẬP
        public DataTable LayDanhSachPhieuNhap()
        {
            string sql = @"
                SELECT
                    PN.MaPN,
                    PN.NgayNhap,
                    NCC.TenNCC,
                    PN.MaNV,
                    PN.TongTien
                FROM dbo.PhieuNhap PN
                INNER JOIN dbo.NhaCungCap NCC
                    ON PN.MaNCC = NCC.MaNCC
                ORDER BY PN.MaPN DESC";

            return DataProvider.ExecuteQuerySP(sql);
        }

        // LẤY CHI TIẾT PHIẾU NHẬP
        public DataTable LayChiTietPhieuNhap(int maPN)
        {
            string sql = @"
                SELECT
                    CT.MaSP,
                    SP.TenSP,
                    CT.SoLuong,
                    CT.DonGiaNhap,
                    CT.SoLuong * CT.DonGiaNhap AS ThanhTien
                FROM dbo.ChiTietPhieuNhap CT
                INNER JOIN dbo.SanPham SP
                    ON CT.MaSP = SP.MaSP
                WHERE CT.MaPN = @MaPN
                ORDER BY CT.MaSP";

            using (SqlConnection conn = DataProvider.GetConnectionSP())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaPN", SqlDbType.Int).Value = maPN;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        // LẤY DANH SÁCH NHÀ CUNG CẤP
        public DataTable LayDanhSachNCC()
        {
            string sql = @"
                SELECT MaNCC, TenNCC
                FROM dbo.NhaCungCap
                ORDER BY TenNCC";

            return DataProvider.ExecuteQuerySP(sql);
        }

        // LẤY DANH SÁCH SẢN PHẨM
        public DataTable LayDanhSachSanPham()
        {
            string sql = @"
                SELECT
                    MaSP,
                    TenSP,
                    SoLuongTon,
                    GiaNhap
                FROM dbo.SanPham
                ORDER BY TenSP";

            return DataProvider.ExecuteQuerySP(sql);
        }

        // THÊM PHIẾU NHẬP VÀ CẬP NHẬT TỒN KHO
        public string ThemPhieuNhap(
            PhieuNhapDTO pn,
            DataTable danhSachChiTiet)
        {
            if (pn == null)
                return "Thông tin phiếu nhập không hợp lệ.";

            if (danhSachChiTiet == null ||
                danhSachChiTiet.Rows.Count == 0)
            {
                return "Phiếu nhập phải có ít nhất một sản phẩm.";
            }

            using (SqlConnection conn = DataProvider.GetConnectionSP())
            {
                conn.Open();

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. THÊM PHIẾU NHẬP
                        string sqlPN = @"
                            INSERT INTO dbo.PhieuNhap
                                (MaNCC, MaNV, NgayNhap, TongTien)
                            VALUES
                                (@MaNCC, @MaNV, @NgayNhap, @TongTien);

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int maPN;

                        using (SqlCommand cmd =
                            new SqlCommand(sqlPN, conn, tran))
                        {
                            cmd.Parameters.Add("@MaNCC",
                                SqlDbType.Int).Value = pn.MaNCC;

                            cmd.Parameters.Add("@MaNV",
                                SqlDbType.Int).Value = pn.MaNV;

                            cmd.Parameters.Add("@NgayNhap",
                                SqlDbType.DateTime).Value = pn.NgayNhap;

                            SqlParameter pTongTien =
                                cmd.Parameters.Add("@TongTien",
                                    SqlDbType.Decimal);

                            pTongTien.Precision = 18;
                            pTongTien.Scale = 2;
                            pTongTien.Value = pn.TongTien;

                            maPN = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. THÊM CHI TIẾT PHIẾU NHẬP
                        foreach (DataRow row in danhSachChiTiet.Rows)
                        {
                            int maSP = Convert.ToInt32(row["MaSP"]);
                            int soLuong = Convert.ToInt32(row["SoLuong"]);
                            decimal donGia =
                                Convert.ToDecimal(row["DonGiaNhap"]);

                            if (soLuong <= 0)
                                throw new Exception(
                                    "Số lượng nhập phải lớn hơn 0.");

                            if (donGia < 0)
                                throw new Exception(
                                    "Đơn giá nhập không được âm.");

                            // KIỂM TRA SẢN PHẨM
                            string sqlCheck = @"
                                SELECT COUNT(*)
                                FROM dbo.SanPham
                                WHERE MaSP = @MaSP";

                            using (SqlCommand cmd =
                                new SqlCommand(sqlCheck, conn, tran))
                            {
                                cmd.Parameters.Add("@MaSP",
                                    SqlDbType.Int).Value = maSP;

                                int tonTai =
                                    Convert.ToInt32(cmd.ExecuteScalar());

                                if (tonTai == 0)
                                    throw new Exception(
                                        "Không tìm thấy sản phẩm mã: " + maSP);
                            }

                            // THÊM CHI TIẾT
                            string sqlCT = @"
                                INSERT INTO dbo.ChiTietPhieuNhap
                                    (MaPN, MaSP, SoLuong, DonGiaNhap)
                                VALUES
                                    (@MaPN, @MaSP, @SoLuong, @DonGiaNhap)";

                            using (SqlCommand cmd =
                                new SqlCommand(sqlCT, conn, tran))
                            {
                                cmd.Parameters.Add("@MaPN",
                                    SqlDbType.Int).Value = maPN;

                                cmd.Parameters.Add("@MaSP",
                                    SqlDbType.Int).Value = maSP;

                                cmd.Parameters.Add("@SoLuong",
                                    SqlDbType.Int).Value = soLuong;

                                SqlParameter pDonGia =
                                    cmd.Parameters.Add("@DonGiaNhap",
                                        SqlDbType.Decimal);

                                pDonGia.Precision = 18;
                                pDonGia.Scale = 2;
                                pDonGia.Value = donGia;

                                cmd.ExecuteNonQuery();
                            }

                            // CẬP NHẬT TỒN KHO
                            string sqlUpdate = @"
                                UPDATE dbo.SanPham
                                SET SoLuongTon = SoLuongTon + @SoLuong,
                                    GiaNhap = @GiaNhap
                                WHERE MaSP = @MaSP";

                            using (SqlCommand cmd =
                                new SqlCommand(sqlUpdate, conn, tran))
                            {
                                cmd.Parameters.Add("@SoLuong",
                                    SqlDbType.Int).Value = soLuong;

                                SqlParameter pGiaNhap =
                                    cmd.Parameters.Add("@GiaNhap",
                                        SqlDbType.Decimal);

                                pGiaNhap.Precision = 18;
                                pGiaNhap.Scale = 2;
                                pGiaNhap.Value = donGia;

                                cmd.Parameters.Add("@MaSP",
                                    SqlDbType.Int).Value = maSP;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return "OK";
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        return "Lỗi nhập kho: " + ex.Message;
                    }
                }
            }
        }
    }
}
