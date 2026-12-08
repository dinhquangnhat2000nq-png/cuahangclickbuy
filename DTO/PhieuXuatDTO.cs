
using System;

namespace DTO
{
    public class PhieuXuatDTO
    {
        public int MaPX { get; set; }
        public int MaNV { get; set; }
        public DateTime NgayXuat { get; set; }
        public string KhachNhan { get; set; }
        public decimal TongTien { get; set; }

        public PhieuXuatDTO()
        {
            MaPX = 0;
            MaNV = 0;
            NgayXuat = DateTime.Now;
            KhachNhan = "";
            TongTien = 0;
        }

        public PhieuXuatDTO(
            int maPX,
            int maNV,
            DateTime ngayXuat,
            string khachNhan,
            decimal tongTien)
        {
            MaPX = maPX;
            MaNV = maNV;
            NgayXuat = ngayXuat;
            KhachNhan = khachNhan;
            TongTien = tongTien;
        }
    }
}
