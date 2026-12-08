
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class PhieuXuatDAL
    {
        // 1. Lấy danh sách phiếu xuất
        public DataTable LayDanhSachPhieuXuat()
        {
            string sql = @"
                SELECT
                    PX.MaPX,
                    PX.NgayXuat,
                    PX.KhachNhan,
                    PX.MaNV,
                    PX.TongTien
                FROM dbo.PhieuXuat PX
                ORDER BY PX.MaPX DESC";

            return DataProvider.ExecuteQuerySP(sql);
        }

        // 2. Lấy danh sách sản phẩm
        public DataTable LayDanhSachSanPham()
        {
            string sql = @"
                SELECT
                    MaSP,
                    TenSP,
                    SoLuongTon,
                    GiaBan
                FROM dbo.SanPham
                ORDER BY TenSP";

            return DataProvider.ExecuteQuerySP(sql);
        }

        // 3. Lấy chi tiết sản phẩm theo mã phiếu xuất
        public DataTable LayChiTietPhieuXuat(int maPX)
        {
            string sql = @"
                SELECT
                    CT.MaSP,
                    SP.TenSP,
                    CT.SoLuong,
                    CT.DonGiaXuat,
                    CT.SoLuong * CT.DonGiaXuat AS ThanhTien
                FROM dbo.ChiTietPhieuXuat CT
                INNER JOIN dbo.SanPham SP
                    ON CT.MaSP = SP.MaSP
                WHERE CT.MaPX = @MaPX
                ORDER BY SP.TenSP";

            DataTable dt = new DataTable();

            using (SqlConnection conn = DataProvider.GetConnectionSP())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaPX", SqlDbType.Int).Value = maPX;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        // 4. Thêm phiếu xuất và cập nhật tồn kho
        public string ThemPhieuXuat(
            PhieuXuatDTO? px,
            DataTable? danhSachChiTiet)
        {
            if (px == null)
                return "Thông tin phiếu xuất không hợp lệ.";

            if (danhSachChiTiet == null ||
                danhSachChiTiet.Rows.Count == 0)
            {
                return "Phiếu xuất phải có ít nhất một sản phẩm.";
            }

            if (px.MaNV <= 0)
                return "Mã nhân viên không hợp lệ.";

            using (SqlConnection conn = DataProvider.GetConnectionSP())
            {
                SqlTransaction? transaction = null;

                try
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    // 4.1. Thêm phiếu xuất
                    string sqlPhieuXuat = @"
                        INSERT INTO dbo.PhieuXuat
                        (MaNV, NgayXuat, KhachNhan, TongTien)
                        VALUES
                        (@MaNV, @NgayXuat, @KhachNhan, @TongTien);

                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int maPX;

                    using (SqlCommand cmd = new SqlCommand(
                        sqlPhieuXuat, conn, transaction))
                    {
                        cmd.Parameters.Add("@MaNV", SqlDbType.Int)
                            .Value = px.MaNV;

                        cmd.Parameters.Add("@NgayXuat", SqlDbType.DateTime)
                            .Value = px.NgayXuat;

                        cmd.Parameters.Add("@KhachNhan", SqlDbType.NVarChar, 150)
                            .Value = string.IsNullOrWhiteSpace(px.KhachNhan)
                                ? DBNull.Value
                                : px.KhachNhan.Trim();

                        SqlParameter tongTienParam =
                            cmd.Parameters.Add("@TongTien", SqlDbType.Decimal);

                        tongTienParam.Precision = 18;
                        tongTienParam.Scale = 2;
                        tongTienParam.Value = px.TongTien;

                        object? result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                            throw new Exception("Không tạo được mã phiếu xuất.");

                        maPX = Convert.ToInt32(result);
                    }

                    // 4.2. Thêm chi tiết và trừ tồn kho
                    foreach (DataRow row in danhSachChiTiet.Rows)
                    {
                        if (row["MaSP"] == DBNull.Value ||
                            row["SoLuong"] == DBNull.Value ||
                            row["DonGiaXuat"] == DBNull.Value)
                        {
                            throw new Exception(
                                "Dữ liệu chi tiết phiếu xuất bị thiếu.");
                        }

                        int maSP = Convert.ToInt32(row["MaSP"]);
                        int soLuong = Convert.ToInt32(row["SoLuong"]);
                        decimal donGia = Convert.ToDecimal(row["DonGiaXuat"]);

                        if (maSP <= 0 || soLuong <= 0 || donGia < 0)
                        {
                            throw new Exception(
                                "Thông tin sản phẩm xuất không hợp lệ.");
                        }

                        // 4.3. Kiểm tra và trừ số lượng tồn
                        string sqlCapNhatKho = @"
                            UPDATE dbo.SanPham
                            SET SoLuongTon = SoLuongTon - @SoLuong
                            WHERE MaSP = @MaSP
                              AND SoLuongTon >= @SoLuong;

                            IF @@ROWCOUNT = 0
                                THROW 50001,
                                N'Sản phẩm không tồn tại hoặc số lượng tồn không đủ.',
                                1;";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlCapNhatKho, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaSP", SqlDbType.Int)
                                .Value = maSP;

                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = soLuong;

                            cmd.ExecuteNonQuery();
                        }

                        // 4.4. Thêm chi tiết phiếu xuất
                        string sqlChiTiet = @"
                            INSERT INTO dbo.ChiTietPhieuXuat
                            (MaPX, MaSP, SoLuong, DonGiaXuat)
                            VALUES
                            (@MaPX, @MaSP, @SoLuong, @DonGiaXuat)";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlChiTiet, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaPX", SqlDbType.Int)
                                .Value = maPX;

                            cmd.Parameters.Add("@MaSP", SqlDbType.Int)
                                .Value = maSP;

                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = soLuong;

                            SqlParameter giaParam =
                                cmd.Parameters.Add(
                                    "@DonGiaXuat", SqlDbType.Decimal);

                            giaParam.Precision = 18;
                            giaParam.Scale = 2;
                            giaParam.Value = donGia;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    return "OK";
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Bỏ qua lỗi rollback.
                        }
                    }

                    return "Lỗi xuất kho: " + ex.Message;
                }
            }
        }
    }
}
