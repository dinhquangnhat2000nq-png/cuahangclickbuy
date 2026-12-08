
#nullable enable

#pragma warning disable CS0618

using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DAL;

namespace GUI
{
    public class FrmThongKe : Form
    {
        // =========================================
        // 1. KHAI BÁO CONTROL
        // =========================================

        private readonly DateTimePicker dtpTuNgay = new DateTimePicker();
        private readonly DateTimePicker dtpDenNgay = new DateTimePicker();

        private readonly Label lblSoPhieuNhap = new Label();
        private readonly Label lblTongNhap = new Label();
        private readonly Label lblSoPhieuXuat = new Label();
        private readonly Label lblTongXuat = new Label();
        private readonly Label lblTongTon = new Label();
        private readonly Label lblGiaTriTon = new Label();

        private readonly DataGridView dgvBaoCao = new DataGridView();
        private readonly DataGridView dgvSapHetHang = new DataGridView();

        private readonly Button btnThongKe = new Button();
        private readonly Button btnLamMoi = new Button();
        private readonly Button btnXuatExcel = new Button();

        private readonly Panel pnlBieuDo = new Panel();
        private readonly TabControl tabBaoCao = new TabControl();

        private DataTable dtBieuDo = new DataTable();

        private readonly Color mauDo = Color.FromArgb(204, 16, 22);
        private readonly Color mauXanh = Color.FromArgb(40, 120, 200);
        private readonly Color mauChu = Color.FromArgb(55, 55, 55);

        private const int MUC_CANH_BAO_TON = 5;

        public FrmThongKe()
        {
            InitializeForm();
        }

        // =========================================
        // 2. KHỞI TẠO FORM
        // =========================================

        private void InitializeForm()
        {
            Text = "BÁO CÁO VÀ THỐNG KÊ KHO";
            Size = new Size(1200, 850);
            MinimumSize = new Size(1050, 750);
            BackColor = Color.White;
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTieuDe = new Label
            {
                Text = "BÁO CÁO VÀ THỐNG KÊ KHO",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = mauDo,
                Location = new Point(25, 15),
                Size = new Size(650, 40)
            };

            Controls.Add(lblTieuDe);

            TaoBoLocNgay();

            TaoLabelThongKe(
                "Số phiếu nhập",
                lblSoPhieuNhap,
                30, 145,
                Color.FromArgb(45, 115, 190));

            TaoLabelThongKe(
                "Tổng tiền nhập",
                lblTongNhap,
                380, 145,
                Color.FromArgb(35, 145, 120));

            TaoLabelThongKe(
                "Số phiếu xuất",
                lblSoPhieuXuat,
                730, 145,
                Color.FromArgb(210, 135, 45));

            TaoLabelThongKe(
                "Doanh thu xuất",
                lblTongXuat,
                30, 250,
                Color.FromArgb(190, 75, 75));

            TaoLabelThongKe(
                "Tổng số lượng tồn",
                lblTongTon,
                380, 250,
                Color.FromArgb(110, 90, 180));

            TaoLabelThongKe(
                "Giá trị hàng tồn",
                lblGiaTriTon,
                730, 250,
                Color.FromArgb(65, 105, 130));

            Label lblTieuDeBieuDo = new Label
            {
                Text = "BIỂU ĐỒ GIÁ TRỊ NHẬP - XUẤT",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Location = new Point(30, 355),
                Size = new Size(500, 25)
            };

            Controls.Add(lblTieuDeBieuDo);

            pnlBieuDo.Location = new Point(30, 385);
            pnlBieuDo.Size = new Size(1120, 175);
            pnlBieuDo.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            pnlBieuDo.BackColor = Color.White;
            pnlBieuDo.BorderStyle = BorderStyle.FixedSingle;
            pnlBieuDo.Paint += PnlBieuDo_Paint;

            Controls.Add(pnlBieuDo);

            // TAB BÁO CÁO

            tabBaoCao.Location = new Point(30, 570);
            tabBaoCao.Size = new Size(1120, 220);
            tabBaoCao.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            TabPage tabChiTiet =
                new TabPage("Chi tiết nhập - xuất - tồn");

            TabPage tabSapHet =
                new TabPage("Sản phẩm sắp hết hàng");

            CauHinhGrid(dgvBaoCao);
            dgvBaoCao.Dock = DockStyle.Fill;

            CauHinhGrid(dgvSapHetHang);
            dgvSapHetHang.Dock = DockStyle.Fill;

            tabChiTiet.Controls.Add(dgvBaoCao);
            tabSapHet.Controls.Add(dgvSapHetHang);

            tabBaoCao.TabPages.Add(tabChiTiet);
            tabBaoCao.TabPages.Add(tabSapHet);

            Controls.Add(tabBaoCao);

            Load += FrmThongKe_Load;
        }

        // =========================================
        // 3. BỘ LỌC NGÀY VÀ CÁC NÚT
        // =========================================

        private void TaoBoLocNgay()
        {
            Label lblTuNgay = new Label
            {
                Text = "Từ ngày:",
                Location = new Point(30, 90),
                Size = new Size(70, 25),
                Font = new Font("Arial", 10)
            };

            dtpTuNgay.Location = new Point(105, 85);
            dtpTuNgay.Size = new Size(160, 30);
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";

            Label lblDenNgay = new Label
            {
                Text = "Đến ngày:",
                Location = new Point(290, 90),
                Size = new Size(80, 25),
                Font = new Font("Arial", 10)
            };

            dtpDenNgay.Location = new Point(375, 85);
            dtpDenNgay.Size = new Size(160, 30);
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";

            dtpTuNgay.Value = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtpDenNgay.Value = DateTime.Today;

            // NÚT THỐNG KÊ

            btnThongKe.Text = "THỐNG KÊ";
            btnThongKe.Location = new Point(560, 80);
            btnThongKe.Size = new Size(125, 38);
            btnThongKe.BackColor = mauDo;
            btnThongKe.ForeColor = Color.White;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Arial", 9, FontStyle.Bold);
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.Click += BtnThongKe_Click;

            // NÚT LÀM MỚI

            btnLamMoi.Text = "LÀM MỚI";
            btnLamMoi.Location = new Point(700, 80);
            btnLamMoi.Size = new Size(110, 38);
            btnLamMoi.BackColor = Color.FromArgb(35, 145, 100);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Arial", 9, FontStyle.Bold);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.Click += BtnLamMoi_Click;

            // NÚT XUẤT EXCEL

            btnXuatExcel.Text = "XUẤT EXCEL";
            btnXuatExcel.Location = new Point(825, 80);
            btnXuatExcel.Size = new Size(130, 38);
            btnXuatExcel.BackColor = Color.FromArgb(30, 120, 75);
            btnXuatExcel.ForeColor = Color.White;
            btnXuatExcel.FlatStyle = FlatStyle.Flat;
            btnXuatExcel.Font = new Font("Arial", 9, FontStyle.Bold);
            btnXuatExcel.Cursor = Cursors.Hand;
            btnXuatExcel.Click += BtnXuatExcel_Click;

            Controls.Add(lblTuNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(lblDenNgay);
            Controls.Add(dtpDenNgay);
            Controls.Add(btnThongKe);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXuatExcel);
        }

        // =========================================
        // 4. TẠO CÁC Ô THỐNG KÊ
        // =========================================

        private void TaoLabelThongKe(
            string tieuDe,
            Label lblGiaTri,
            int x,
            int y,
            Color mauNen)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(320, 90),
                BackColor = mauNen,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTen = new Label
            {
                Text = tieuDe,
                Location = new Point(15, 10),
                Size = new Size(290, 25),
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.White
            };

            lblGiaTri.Text = "0";
            lblGiaTri.Location = new Point(15, 42);
            lblGiaTri.Size = new Size(290, 35);
            lblGiaTri.Font = new Font("Arial", 16, FontStyle.Bold);
            lblGiaTri.ForeColor = Color.White;

            panel.Controls.Add(lblTen);
            panel.Controls.Add(lblGiaTri);

            Controls.Add(panel);
        }

        // =========================================
        // 5. CẤU HÌNH DATAGRIDVIEW
        // =========================================

        private void CauHinhGrid(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            dgv.AutoGenerateColumns = true;
            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.RowHeadersVisible = false;

            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(204, 16, 22);

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9, FontStyle.Bold);

            dgv.DefaultCellStyle.Font =
                new Font("Arial", 9);

            dgv.RowTemplate.Height = 28;
        }

        // =========================================
        // 6. FORM LOAD
        // =========================================

        private void FrmThongKe_Load(
            object? sender,
            EventArgs e)
        {
            ThucHienThongKe();
        }

        // =========================================
        // 7. HÀM LẤY GIÁ TRỊ AN TOÀN
        // =========================================

        private decimal LaySoTien(object? value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            return Convert.ToDecimal(value);
        }

        private long LaySoLuong(object? value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            return Convert.ToInt64(value);
        }

        // =========================================
        // 8. THỰC HIỆN THỐNG KÊ
        // =========================================

        private void ThucHienThongKe()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                LoadThongKeTongQuan(tuNgay, denNgay);
                LoadThongKeChiTiet(tuNgay, denNgay);
                LoadSanPhamSapHet();
                LoadBieuDo(tuNgay, denNgay);

                pnlBieuDo.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi thống kê:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // 9. THỐNG KÊ TỔNG QUAN
        // =========================================

        private void LoadThongKeTongQuan(
            DateTime tuNgay,
            DateTime denNgay)
        {
            string sql = @"
                SELECT
                    (
                        SELECT COUNT(*)
                        FROM dbo.PhieuNhap
                        WHERE NgayNhap >= @TuNgay
                          AND NgayNhap < @DenNgay
                    ) AS SoPhieuNhap,

                    (
                        SELECT ISNULL(
                            SUM(CT.SoLuong * CT.DonGiaNhap), 0)
                        FROM dbo.PhieuNhap PN
                        INNER JOIN dbo.ChiTietPhieuNhap CT
                            ON PN.MaPN = CT.MaPN
                        WHERE PN.NgayNhap >= @TuNgay
                          AND PN.NgayNhap < @DenNgay
                    ) AS TongTienNhap,

                    (
                        SELECT COUNT(*)
                        FROM dbo.PhieuXuat
                        WHERE NgayXuat >= @TuNgay
                          AND NgayXuat < @DenNgay
                    ) AS SoPhieuXuat,

                    (
                        SELECT ISNULL(
                            SUM(CT.SoLuong * CT.DonGiaXuat), 0)
                        FROM dbo.PhieuXuat PX
                        INNER JOIN dbo.ChiTietPhieuXuat CT
                            ON PX.MaPX = CT.MaPX
                        WHERE PX.NgayXuat >= @TuNgay
                          AND PX.NgayXuat < @DenNgay
                    ) AS TongTienXuat,

                    (
                        SELECT ISNULL(SUM(SoLuongTon), 0)
                        FROM dbo.SanPham
                    ) AS TongSoLuongTon,

                    (
                        SELECT ISNULL(
                            SUM(SoLuongTon * GiaNhap), 0)
                        FROM dbo.SanPham
                    ) AS GiaTriTon";

            using (SqlConnection conn = DataProvider.GetConnectionSP())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TuNgay", SqlDbType.DateTime).Value =
                    tuNgay;

                cmd.Parameters.Add("@DenNgay", SqlDbType.DateTime).Value =
                    denNgay.AddDays(1);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblSoPhieuNhap.Text =
                            LaySoLuong(reader["SoPhieuNhap"])
                            .ToString("N0");

                        lblTongNhap.Text =
                            LaySoTien(reader["TongTienNhap"])
                            .ToString("N0") + " VNĐ";

                        lblSoPhieuXuat.Text =
                            LaySoLuong(reader["SoPhieuXuat"])
                            .ToString("N0");

                        lblTongXuat.Text =
                            LaySoTien(reader["TongTienXuat"])
                            .ToString("N0") + " VNĐ";

                        lblTongTon.Text =
                            LaySoLuong(reader["TongSoLuongTon"])
                            .ToString("N0");

                        lblGiaTriTon.Text =
                            LaySoTien(reader["GiaTriTon"])
                            .ToString("N0") + " VNĐ";
                    }
                }
            }
        }

        // =========================================
        // 10. BÁO CÁO CHI TIẾT NHẬP - XUẤT - TỒN
        // =========================================

        private void LoadThongKeChiTiet(
            DateTime tuNgay,
            DateTime denNgay)
        {
            string sql = @"
                SELECT
                    SP.MaSP,
                    SP.TenSP,

                    ISNULL(N.SoLuongNhap, 0) AS SoLuongNhap,
                    ISNULL(N.TienNhap, 0) AS TienNhap,

                    ISNULL(X.SoLuongXuat, 0) AS SoLuongXuat,
                    ISNULL(X.TienXuat, 0) AS TienXuat,

                    SP.SoLuongTon,

                    ISNULL(
                        SP.SoLuongTon * SP.GiaNhap, 0)
                        AS GiaTriTon

                FROM dbo.SanPham SP

                LEFT JOIN
                (
                    SELECT
                        CT.MaSP,
                        SUM(CT.SoLuong) AS SoLuongNhap,
                        SUM(
                            CT.SoLuong * CT.DonGiaNhap
                        ) AS TienNhap

                    FROM dbo.ChiTietPhieuNhap CT

                    INNER JOIN dbo.PhieuNhap PN
                        ON CT.MaPN = PN.MaPN

                    WHERE PN.NgayNhap >= @TuNgay
                      AND PN.NgayNhap < @DenNgay

                    GROUP BY CT.MaSP
                ) N ON SP.MaSP = N.MaSP

                LEFT JOIN
                (
                    SELECT
                        CT.MaSP,
                        SUM(CT.SoLuong) AS SoLuongXuat,
                        SUM(
                            CT.SoLuong * CT.DonGiaXuat
                        ) AS TienXuat

                    FROM dbo.ChiTietPhieuXuat CT

                    INNER JOIN dbo.PhieuXuat PX
                        ON CT.MaPX = PX.MaPX

                    WHERE PX.NgayXuat >= @TuNgay
                      AND PX.NgayXuat < @DenNgay

                    GROUP BY CT.MaSP
                ) X ON SP.MaSP = X.MaSP

                ORDER BY SP.MaSP";

            using (SqlConnection conn = DataProvider.GetConnectionSP())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TuNgay", SqlDbType.DateTime).Value =
                    tuNgay;

                cmd.Parameters.Add("@DenNgay", SqlDbType.DateTime).Value =
                    denNgay.AddDays(1);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvBaoCao.DataSource = dt;
                }
            }

            DoiTenCot(dgvBaoCao, "MaSP", "Mã sản phẩm");
            DoiTenCot(dgvBaoCao, "TenSP", "Tên sản phẩm");
            DoiTenCot(dgvBaoCao, "SoLuongNhap", "SL nhập");
            DoiTenCot(dgvBaoCao, "TienNhap", "Tiền nhập");
            DoiTenCot(dgvBaoCao, "SoLuongXuat", "SL xuất");
            DoiTenCot(dgvBaoCao, "TienXuat", "Tiền xuất");
            DoiTenCot(dgvBaoCao, "SoLuongTon", "SL tồn");
            DoiTenCot(dgvBaoCao, "GiaTriTon", "Giá trị tồn");

            DinhDangCotTien(dgvBaoCao, "TienNhap");
            DinhDangCotTien(dgvBaoCao, "TienXuat");
            DinhDangCotTien(dgvBaoCao, "GiaTriTon");
        }

        // =========================================
        // 11. SẢN PHẨM SẮP HẾT HÀNG
        // =========================================

        private void LoadSanPhamSapHet()
        {
            string sql = @"
                SELECT
                    MaSP,
                    TenSP,
                    SoLuongTon
                FROM dbo.SanPham
                WHERE SoLuongTon <= @MucCanhBao
                ORDER BY SoLuongTon ASC, TenSP";

            using (SqlConnection conn = DataProvider.GetConnectionSP())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MucCanhBao", SqlDbType.Int).Value =
                    MUC_CANH_BAO_TON;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvSapHetHang.DataSource = dt;
                }
            }

            DoiTenCot(dgvSapHetHang, "MaSP", "Mã sản phẩm");
            DoiTenCot(dgvSapHetHang, "TenSP", "Tên sản phẩm");
            DoiTenCot(dgvSapHetHang, "SoLuongTon", "Số lượng tồn");

            if (dgvSapHetHang.Columns["SoLuongTon"]
                is DataGridViewColumn cot)
            {
                cot.DefaultCellStyle.ForeColor = Color.Red;

                cot.DefaultCellStyle.Font =
                    new Font("Arial", 9, FontStyle.Bold);
            }
        }

        // =========================================
        // 12. LẤY DỮ LIỆU BIỂU ĐỒ
        // =========================================

        private void LoadBieuDo(
            DateTime tuNgay,
            DateTime denNgay)
        {
            string sql = @"
                SELECT
                    Ngay,
                    SUM(TienNhap) AS TienNhap,
                    SUM(TienXuat) AS TienXuat
                FROM
                (
                    SELECT
                        CAST(PN.NgayNhap AS DATE) AS Ngay,
                        CT.SoLuong * CT.DonGiaNhap AS TienNhap,
                        0 AS TienXuat
                    FROM dbo.PhieuNhap PN
                    INNER JOIN dbo.ChiTietPhieuNhap CT
                        ON PN.MaPN = CT.MaPN
                    WHERE PN.NgayNhap >= @TuNgay
                      AND PN.NgayNhap < @DenNgay

                    UNION ALL

                    SELECT
                        CAST(PX.NgayXuat AS DATE) AS Ngay,
                        0 AS TienNhap,
                        CT.SoLuong * CT.DonGiaXuat AS TienXuat
                    FROM dbo.PhieuXuat PX
                    INNER JOIN dbo.ChiTietPhieuXuat CT
                        ON PX.MaPX = CT.MaPX
                    WHERE PX.NgayXuat >= @TuNgay
                      AND PX.NgayXuat < @DenNgay
                ) AS DuLieu

                GROUP BY Ngay
                ORDER BY Ngay";

            using (SqlConnection conn = DataProvider.GetConnectionSP())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TuNgay", SqlDbType.DateTime).Value =
                    tuNgay;

                cmd.Parameters.Add("@DenNgay", SqlDbType.DateTime).Value =
                    denNgay.AddDays(1);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    dtBieuDo = new DataTable();
                    adapter.Fill(dtBieuDo);
                }
            }
        }

        // =========================================
        // 13. VẼ BIỂU ĐỒ
        // =========================================

        private void PnlBieuDo_Paint(
            object? sender,
            PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            g.Clear(Color.White);

            using (Font fontChu = new Font("Arial", 8))
            using (Font fontDam = new Font("Arial", 8, FontStyle.Bold))
            using (SolidBrush brushChu = new SolidBrush(mauChu))
            using (SolidBrush brushNhap = new SolidBrush(mauXanh))
            using (SolidBrush brushXuat = new SolidBrush(mauDo))
            using (Pen pen = new Pen(Color.LightGray))
            {
                if (dtBieuDo.Rows.Count == 0)
                {
                    g.DrawString(
                        "Không có dữ liệu nhập hoặc xuất trong khoảng thời gian này.",
                        fontDam,
                        brushChu,
                        20,
                        25);

                    return;
                }

                int left = 75;
                int top = 20;
                int bottom = pnlBieuDo.Height - 30;

                int chartHeight = Math.Max(1, bottom - top);
                int chartWidth = Math.Max(
                    1,
                    pnlBieuDo.Width - left - 20);

                decimal giaTriMax = 0;

                foreach (DataRow row in dtBieuDo.Rows)
                {
                    decimal nhap = LaySoTien(row["TienNhap"]);
                    decimal xuat = LaySoTien(row["TienXuat"]);

                    if (nhap > giaTriMax)
                        giaTriMax = nhap;

                    if (xuat > giaTriMax)
                        giaTriMax = xuat;
                }

                if (giaTriMax <= 0)
                    giaTriMax = 1;

                // VẼ TRỤC

                g.DrawLine(pen, left, top, left, bottom);

                g.DrawLine(
                    pen,
                    left,
                    bottom,
                    pnlBieuDo.Width - 15,
                    bottom);

                // ĐƯỜNG CHIA GIÁ TRỊ

                for (int i = 0; i <= 4; i++)
                {
                    int y = bottom - i * chartHeight / 4;

                    g.DrawLine(
                        pen,
                        left,
                        y,
                        pnlBieuDo.Width - 15,
                        y);

                    decimal giaTri = giaTriMax * i / 4;

                    g.DrawString(
                        giaTri.ToString("N0"),
                        fontChu,
                        brushChu,
                        2,
                        y - 7);
                }

                int soNgay = dtBieuDo.Rows.Count;

                int khoang = Math.Max(
                    1,
                    chartWidth / Math.Max(1, soNgay));

                int rongCot = Math.Max(
                    2,
                    Math.Min(20, khoang / 3));

                for (int i = 0; i < soNgay; i++)
                {
                    DataRow row = dtBieuDo.Rows[i];

                    decimal nhap = LaySoTien(row["TienNhap"]);
                    decimal xuat = LaySoTien(row["TienXuat"]);

                    int x = left + i * khoang + 3;

                    int caoNhap = (int)(
                        nhap / giaTriMax * chartHeight);

                    int caoXuat = (int)(
                        xuat / giaTriMax * chartHeight);

                    if (caoNhap > 0)
                    {
                        g.FillRectangle(
                            brushNhap,
                            x,
                            bottom - caoNhap,
                            rongCot,
                            caoNhap);
                    }

                    if (caoXuat > 0)
                    {
                        g.FillRectangle(
                            brushXuat,
                            x + rongCot + 2,
                            bottom - caoXuat,
                            rongCot,
                            caoXuat);
                    }

                    DateTime ngay =
                        Convert.ToDateTime(row["Ngay"]);

                    int buocHienThi = Math.Max(1, soNgay / 15);

                    if (i % buocHienThi == 0 || i == soNgay - 1)
                    {
                        g.DrawString(
                            ngay.ToString("dd/MM"),
                            fontChu,
                            brushChu,
                            x - 3,
                            bottom + 5);
                    }
                }

                // CHÚ THÍCH

                g.FillRectangle(brushNhap, 85, 5, 12, 9);
                g.DrawString(
                    "Nhập kho",
                    fontChu,
                    brushChu,
                    102,
                    2);

                g.FillRectangle(brushXuat, 175, 5, 12, 9);
                g.DrawString(
                    "Xuất kho",
                    fontChu,
                    brushChu,
                    192,
                    2);
            }
        }

        // =========================================
        // 14. ĐỔI TÊN CỘT
        // =========================================

        private void DoiTenCot(
            DataGridView dgv,
            string tenCot,
            string tieuDe)
        {
            if (dgv.Columns[tenCot] is DataGridViewColumn cot)
            {
                cot.HeaderText = tieuDe;
            }
        }

        // =========================================
        // 15. ĐỊNH DẠNG CỘT TIỀN
        // =========================================

        private void DinhDangCotTien(
            DataGridView dgv,
            string tenCot)
        {
            if (dgv.Columns[tenCot] is DataGridViewColumn cot)
            {
                cot.DefaultCellStyle.Format = "N0";
            }
        }

        // =========================================
        // 16. NÚT THỐNG KÊ
        // =========================================

        private void BtnThongKe_Click(
            object? sender,
            EventArgs e)
        {
            ThucHienThongKe();
        }

        // =========================================
        // 17. NÚT LÀM MỚI
        // =========================================

        private void BtnLamMoi_Click(
            object? sender,
            EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtpDenNgay.Value = DateTime.Today;

            ThucHienThongKe();
        }

        // =========================================
        // 18. XUẤT BÁO CÁO CSV
        // =========================================

        private void BtnXuatExcel_Click(
            object? sender,
            EventArgs e)
        {
            DataGridView dgv;

            if (tabBaoCao.SelectedIndex == 1)
                dgv = dgvSapHetHang;
            else
                dgv = dgvBaoCao;

            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu để xuất.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (SaveFileDialog save = new SaveFileDialog())
            {
                save.Title = "Xuất báo cáo";

                save.Filter = "Excel CSV (*.csv)|*.csv";

                save.FileName =
                    "BaoCaoKho_" +
                    DateTime.Now.ToString("ddMMyyyy_HHmm") +
                    ".csv";

                if (save.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    StringBuilder sb = new StringBuilder();

                    // TIÊU ĐỀ CỘT

                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        if (i > 0)
                            sb.Append(",");

                        string tenCot =
                            dgv.Columns[i]?.HeaderText ?? "";

                        sb.Append(ChuyenThanhCSV(tenCot));
                    }

                    sb.AppendLine();

                    // DỮ LIỆU

                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            if (i > 0)
                                sb.Append(",");

                            object? value = row.Cells[i]?.Value;

                            string noiDung =
                                value == null || value == DBNull.Value
                                ? ""
                                : Convert.ToString(value) ?? "";

                            sb.Append(ChuyenThanhCSV(noiDung));
                        }

                        sb.AppendLine();
                    }

                    // GHI FILE UTF8 BOM

                    File.WriteAllText(
                        save.FileName,
                        sb.ToString(),
                        new UTF8Encoding(true));

                    MessageBox.Show(
                        "Xuất báo cáo thành công!\n" + save.FileName,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi xuất báo cáo:\n" + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =========================================
        // 19. CHUYỂN DỮ LIỆU SANG CSV
        // =========================================

        private string ChuyenThanhCSV(string noiDung)
        {
            return "\"" +
                noiDung.Replace("\"", "\"\"") +
                "\"";
        }
    }
}

#pragma warning restore CS0618
