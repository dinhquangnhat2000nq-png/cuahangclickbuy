
using System;

namespace DTO
{
    public class PhieuNhapDTO
    {
        public int MaPN { get; set; }
        public int MaNCC { get; set; }
        public int MaNV { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal TongTien { get; set; }

        public PhieuNhapDTO()
        {
            MaPN = 0;
            MaNCC = 0;
            MaNV = 0;
            NgayNhap = DateTime.Now;
            TongTien = 0;
        }

        public PhieuNhapDTO(
            int maPN,
            int maNCC,
            int maNV,
            DateTime ngayNhap,
            decimal tongTien)
        {
            MaPN = maPN;
            MaNCC = maNCC;
            MaNV = maNV;
            NgayNhap = ngayNhap;
            TongTien = tongTien;
        }
    }
}
