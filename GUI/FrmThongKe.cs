
using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public class FrmThongKe : Form
    {
        private readonly ThongKeBLL thongKeBLL = new ThongKeBLL();

        private readonly DateTimePicker tu = new DateTimePicker();
        private readonly DateTimePicker den = new DateTimePicker();

        private readonly DataGridView grid = new DataGridView();
        private readonly FlowLayoutPanel cards = new FlowLayoutPanel();

        public FrmThongKe()
        {
            Text = "Báo cáo và thống kê";
            BackColor = Color.White;

            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 500);
            Size = new Size(1100, 680);

            Build();
            LoadReport();
        }

        private void Build()
        {
            Label title = new Label
            {
                Text = "BÁO CÁO & THỐNG KÊ KHO",
                Left = 25,
                Top = 18,
                AutoSize = true,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(190, 20, 30)
            };

            Controls.Add(title);

            Controls.Add(new Label
            {
                Text = "Từ ngày",
                Left = 25,
                Top = 72,
                AutoSize = true
            });

            tu.SetBounds(85, 67, 150, 30);
            tu.Format = DateTimePickerFormat.Custom;
            tu.CustomFormat = "dd/MM/yyyy";
            tu.Value = DateTime.Today.AddDays(-30);
            Controls.Add(tu);

            Controls.Add(new Label
            {
                Text = "Đến ngày",
                Left = 255,
                Top = 72,
                AutoSize = true
            });

            den.SetBounds(325, 67, 150, 30);
            Controls.Add(den);

            Button btnThongKe = new Button
            {
                Text = "Thống kê",
                Left = 495,
                Top = 65,
                Width = 110,
                Height = 34,
                BackColor = Color.FromArgb(190, 20, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnThongKe.Click += BtnThongKe_Click;
            Controls.Add(btnThongKe);

            cards.SetBounds(25, 115, ClientSize.Width - 50, 105);
            cards.Anchor = AnchorStyles.Top |
                           AnchorStyles.Left |
                           AnchorStyles.Right;
            cards.WrapContents = true;
            Controls.Add(cards);

            grid.SetBounds(
                25,
                235,
                ClientSize.Width - 50,
                ClientSize.Height - 260
            );

            grid.Anchor = AnchorStyles.Top |
                          AnchorStyles.Bottom |
                          AnchorStyles.Left |
                          AnchorStyles.Right;

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.RowHeadersVisible = false;
            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            Controls.Add(grid);
        }

        // Su kien nut thong ke
        private void BtnThongKe_Click(object? sender, EventArgs e)
        {
            LoadReport();
        }

        // Tai du lieu thong ke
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

                cards.Controls.Clear();

                AddCard("Mặt hàng", tk.SoMatHang.ToString("N0"));
                AddCard("Tổng tồn kho", tk.TongTon.ToString("N0"));
                AddCard("Phiếu nhập", tk.SoPhieuNhap.ToString("N0"));
                AddCard("Phiếu xuất", tk.SoPhieuXuat.ToString("N0"));
                AddCard("Giá trị nhập", tk.TienNhap.ToString("N0") + " đ");
                AddCard("Giá trị xuất", tk.TienXuat.ToString("N0") + " đ");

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

        // Tao the thong ke
        private void AddCard(string title, string value)
        {
            Panel panel = new Panel
            {
                Width = 175,
                Height = 88,
                BackColor = Color.FromArgb(245, 246, 248),
                Margin = new Padding(0, 0, 12, 8)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Left = 12,
                Top = 10,
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            panel.Controls.Add(lblTitle);

            Label lblValue = new Label
            {
                Text = value,
                Left = 12,
                Top = 37,
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(190, 20, 30)
            };

            panel.Controls.Add(lblValue);
            cards.Controls.Add(panel);
        }

        // Doi ten cot DataGridView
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
                string maCot = tenCot[i, 0];

                DataGridViewColumn? col = grid.Columns[maCot];

                if (col != null)
                {
                    col.HeaderText = tenCot[i, 1];
                }
            }
        }
    }
}
