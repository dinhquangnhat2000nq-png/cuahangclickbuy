
using System;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class ThongKeBLL
    {
        private readonly ThongKeDAL dal = new ThongKeDAL();

        // 1. LAY THONG KE TONG QUAN
        public ThongKeDTO LayTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraKhoangNgay(tuNgay, denNgay);

            return dal.LayTongQuan(tuNgay, denNgay);
        }

        // 2. LAY BAO CAO CHI TIET
        public DataTable LayBaoCao(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraKhoangNgay(tuNgay, denNgay);

            return dal.LayBaoCao(tuNgay, denNgay);
        }

        // 3. KIEM TRA KHOANG NGAY
        private void KiemTraKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            if (denNgay.Date < tuNgay.Date)
            {
                throw new ArgumentException(
                    "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!"
                );
            }
        }
    }
}
