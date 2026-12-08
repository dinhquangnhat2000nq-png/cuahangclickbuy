
namespace DTO
{
    public class ChiTietPhieuNhapDTO
    {
        public int MaPN { get; set; }
        public int MaSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }

        public decimal ThanhTien
        {
            get { return SoLuong * DonGiaNhap; }
        }
    }
}
