namespace DTO
{
    public static class Session
    {
        public static string MaNV { get; set; }
        public static string TenNV { get; set; }
        public static string ChucVu { get; set; }

        public static void Clear()
        {
            MaNV = null;
            TenNV = null;
            ChucVu = null;
        }
    }
}