
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class ThongKeDAL
    {
        // THONG KE TONG QUAN
        public ThongKeDTO LayTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM SanPham) AS SoMatHang,

                    (SELECT ISNULL(SUM(SoLuongTon), 0)
                     FROM SanPham) AS TongTon,

                    (SELECT COUNT(*)
                     FROM PhieuNhap
                     WHERE NgayNhap >= @TuNgay
                       AND NgayNhap < DATEADD(DAY, 1, @DenNgay)) AS SoPhieuNhap,

                    (SELECT COUNT(*)
                     FROM PhieuXuat
                     WHERE NgayXuat >= @TuNgay
                       AND NgayXuat < DATEADD(DAY, 1, @DenNgay)) AS SoPhieuXuat,

                    (SELECT ISNULL(SUM(TongTien), 0)
                     FROM PhieuNhap
                     WHERE NgayNhap >= @TuNgay
                       AND NgayNhap < DATEADD(DAY, 1, @DenNgay)) AS TienNhap,

                    (SELECT ISNULL(SUM(TongTien), 0)
                     FROM PhieuXuat
                     WHERE NgayXuat >= @TuNgay
                       AND NgayXuat < DATEADD(DAY, 1, @DenNgay)) AS TienXuat";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TuNgay", SqlDbType.DateTime)
                {
                    Value = tuNgay.Date
                },
                new SqlParameter("@DenNgay", SqlDbType.DateTime)
                {
                    Value = denNgay.Date
                }
            };

            DataTable dt = DataProvider.ExecuteQuerySP(sql, parameters);

            if (dt.Rows.Count == 0)
                return new ThongKeDTO();

            DataRow row = dt.Rows[0];

            return new ThongKeDTO
            {
                SoMatHang = Convert.ToInt32(row["SoMatHang"]),
                TongTon = Convert.ToInt32(row["TongTon"]),
                SoPhieuNhap = Convert.ToInt32(row["SoPhieuNhap"]),
                SoPhieuXuat = Convert.ToInt32(row["SoPhieuXuat"]),
                TienNhap = Convert.ToDecimal(row["TienNhap"]),
                TienXuat = Convert.ToDecimal(row["TienXuat"])
            };
        }

        // BAO CAO CHI TIET NHAP - XUAT - TON
        public DataTable LayBaoCao(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT
                    sp.MaSP,
                    sp.TenSP,
                    sp.SoLuongTon,

                    ISNULL(n.SoLuongNhap, 0) AS SoLuongNhap,
                    ISNULL(x.SoLuongXuat, 0) AS SoLuongXuat,

                    ISNULL(n.TienNhap, 0) AS TienNhap,
                    ISNULL(x.TienXuat, 0) AS TienXuat

                FROM SanPham sp

                OUTER APPLY
                (
                    SELECT
                        SUM(ct.SoLuong) AS SoLuongNhap,
                        SUM(ct.SoLuong * ct.DonGiaNhap) AS TienNhap
                    FROM ChiTietPhieuNhap ct
                    INNER JOIN PhieuNhap pn
                        ON pn.MaPN = ct.MaPN
                    WHERE ct.MaSP = sp.MaSP
                      AND pn.NgayNhap >= @TuNgay
                      AND pn.NgayNhap < DATEADD(DAY, 1, @DenNgay)
                ) n

                OUTER APPLY
                (
                    SELECT
                        SUM(ct.SoLuong) AS SoLuongXuat,
                        SUM(ct.SoLuong * ct.DonGiaXuat) AS TienXuat
                    FROM ChiTietPhieuXuat ct
                    INNER JOIN PhieuXuat px
                        ON px.MaPX = ct.MaPX
                    WHERE ct.MaSP = sp.MaSP
                      AND px.NgayXuat >= @TuNgay
                      AND px.NgayXuat < DATEADD(DAY, 1, @DenNgay)
                ) x

                ORDER BY sp.TenSP";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TuNgay", SqlDbType.DateTime)
                {
                    Value = tuNgay.Date
                },
                new SqlParameter("@DenNgay", SqlDbType.DateTime)
                {
                    Value = denNgay.Date
                }
            };

            return DataProvider.ExecuteQuerySP(sql, parameters);
        }
    }
}
