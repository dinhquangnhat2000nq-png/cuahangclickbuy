
using System;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmThongKe : Form
    {
        private readonly ThongKeBLL thongKeBLL = new ThongKeBLL();

        public FrmThongKe()
        {
            InitializeComponent();
        }

        private void FrmThongKe_Load(object? sender, EventArgs e)
        {
            tu.Value = DateTime.Today.AddDays(-30);
            den.Value = DateTime.Today;

            LoadReport();
        }

   
        private void BtnThongKe_Click(object? sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                if (den.Value.Date < tu.Value.Date)
                {
                    MessageBox.Show(
                        "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                ThongKeDTO tk = thongKeBLL.LayTongQuan(
                    tu.Value,
                    den.Value
                );

                lblSoMatHang.Text = tk.SoMatHang.ToString("N0");
                lblTongTon.Text = tk.TongTon.ToString("N0");
                lblSoPhieuNhap.Text = tk.SoPhieuNhap.ToString("N0");
                lblSoPhieuXuat.Text = tk.SoPhieuXuat.ToString("N0");
                lblTienNhap.Text = tk.TienNhap.ToString("N0") + " đ";
                lblTienXuat.Text = tk.TienXuat.ToString("N0") + " đ";

                grid.DataSource = thongKeBLL.LayBaoCao(
                    tu.Value,
                    den.Value
                );

                foreach (string column in new[]
                {
                    "TienNhap",
                    "TienXuat"
                })
                {
                    DataGridViewColumn? col = grid.Columns[column];

                    if (col != null)
                    {
                        col.DefaultCellStyle.Format = "N0";
                    }
                }

                DoiTenCot();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải báo cáo: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void DoiTenCot()
        {
            string[,] tenCot =
            {
                { "MaSP", "Mã sản phẩm" },
                { "TenSP", "Tên sản phẩm" },
                { "SoLuongTon", "Số lượng tồn" },
                { "SoLuongNhap", "Số lượng nhập" },
                { "SoLuongXuat", "Số lượng xuất" },
                { "TienNhap", "Tiền nhập" },
                { "TienXuat", "Tiền xuất" }
            };

            for (int i = 0; i < tenCot.GetLength(0); i++)
            {
                DataGridViewColumn? col = grid.Columns[tenCot[i, 0]];

                if (col != null)
                {
                    col.HeaderText = tenCot[i, 1];
                }
            }
        }
    }
}
