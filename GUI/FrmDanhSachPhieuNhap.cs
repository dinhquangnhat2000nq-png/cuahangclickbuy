
#nullable enable

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public class FrmDanhSachPhieuNhap : Form
    {
        private readonly PhieuNhapBLL bll = new PhieuNhapBLL();

        private DataTable dtPhieuNhap = new DataTable();

        private TextBox txtTimKiem = new TextBox();
        private DataGridView dgvPhieuNhap = new DataGridView();
        private DataGridView dgvChiTiet = new DataGridView();

        private Label lblTongTien = new Label();
        private Label lblSoPhieu = new Label();

        private Button btnTimKiem = new Button();
        private Button btnLamMoi = new Button();
        private Button btnDong = new Button();

        public FrmDanhSachPhieuNhap()
        {
            InitializeComponent();
            TaiDanhSachPhieuNhap();
        }

        // KHỞI TẠO GIAO DIỆN
        private void InitializeComponent()
        {
            this.Text = "DANH SÁCH PHIẾU NHẬP KHO";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            // TIÊU ĐỀ
            Label lblTieuDe = new Label();
            lblTieuDe.Text = "LỊCH SỬ NHẬP KHO";
            lblTieuDe.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.DarkGreen;
            lblTieuDe.Location = new Point(25, 15);
            lblTieuDe.Size = new Size(500, 45);
            this.Controls.Add(lblTieuDe);

            // TÌM KIẾM
            Label lblTimKiem = new Label();
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.Location = new Point(30, 80);
            lblTimKiem.Size = new Size(100, 30);
            this.Controls.Add(lblTimKiem);

            txtTimKiem.Location = new Point(130, 77);
            txtTimKiem.Size = new Size(300, 30);
            this.Controls.Add(txtTimKiem);

            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Location = new Point(450, 75);
            btnTimKiem.Size = new Size(110, 35);
            btnTimKiem.Click += BtnTimKiem_Click;
            this.Controls.Add(btnTimKiem);

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Location = new Point(575, 75);
            btnLamMoi.Size = new Size(110, 35);
            btnLamMoi.Click += BtnLamMoi_Click;
            this.Controls.Add(btnLamMoi);

            // DANH SÁCH PHIẾU NHẬP
            Label lblDanhSach = new Label();
            lblDanhSach.Text = "DANH SÁCH PHIẾU NHẬP";
            lblDanhSach.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblDanhSach.Location = new Point(30, 125);
            lblDanhSach.Size = new Size(350, 30);
            this.Controls.Add(lblDanhSach);

            dgvPhieuNhap.Location = new Point(30, 160);
            dgvPhieuNhap.Size = new Size(1020, 220);
            dgvPhieuNhap.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuNhap.AllowUserToAddRows = false;
            dgvPhieuNhap.AllowUserToDeleteRows = false;
            dgvPhieuNhap.ReadOnly = true;
            dgvPhieuNhap.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuNhap.MultiSelect = false;
            dgvPhieuNhap.RowHeadersVisible = false;
            dgvPhieuNhap.SelectionChanged +=
                DgvPhieuNhap_SelectionChanged;
            this.Controls.Add(dgvPhieuNhap);

            // CHI TIẾT PHIẾU NHẬP
            Label lblChiTiet = new Label();
            lblChiTiet.Text = "CHI TIẾT SẢN PHẨM ĐÃ NHẬP";
            lblChiTiet.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblChiTiet.Location = new Point(30, 400);
            lblChiTiet.Size = new Size(400, 30);
            this.Controls.Add(lblChiTiet);

            dgvChiTiet.Location = new Point(30, 435);
            dgvChiTiet.Size = new Size(1020, 180);
            dgvChiTiet.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.RowHeadersVisible = false;
            this.Controls.Add(dgvChiTiet);

            // SỐ PHIẾU
            lblSoPhieu.Location = new Point(30, 635);
            lblSoPhieu.Size = new Size(300, 30);
            lblSoPhieu.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            this.Controls.Add(lblSoPhieu);

            // TỔNG TIỀN
            Label lblTong = new Label();
            lblTong.Text = "Tổng tiền phiếu:";
            lblTong.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTong.Location = new Point(650, 635);
            lblTong.Size = new Size(160, 30);
            this.Controls.Add(lblTong);

            lblTongTien.Location = new Point(810, 635);
            lblTongTien.Size = new Size(240, 30);
            lblTongTien.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTongTien.ForeColor = Color.DarkGreen;
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            this.Controls.Add(lblTongTien);

            // NÚT ĐÓNG
            btnDong.Text = "Đóng";
            btnDong.Location = new Point(900, 675);
            btnDong.Size = new Size(150, 35);
            btnDong.Click += (s, e) => this.Close();
            this.Controls.Add(btnDong);
        }

        // TẢI DANH SÁCH PHIẾU NHẬP
        private void TaiDanhSachPhieuNhap()
        {
            try
            {
                dtPhieuNhap = bll.LayDanhSachPhieuNhap();

                dgvPhieuNhap.DataSource = dtPhieuNhap;

                if (dgvPhieuNhap.Columns.Count > 0)
                {
                    dgvPhieuNhap.Columns["MaPN"]!.HeaderText = "Mã phiếu";
                    dgvPhieuNhap.Columns["NgayNhap"]!.HeaderText = "Ngày nhập";
                    dgvPhieuNhap.Columns["TenNCC"]!.HeaderText = "Nhà cung cấp";
                    dgvPhieuNhap.Columns["MaNV"]!.HeaderText = "Mã nhân viên";
                    dgvPhieuNhap.Columns["TongTien"]!.HeaderText = "Tổng tiền";

                    dgvPhieuNhap.Columns["TongTien"]!.DefaultCellStyle
                        .Format = "N0";

                    dgvPhieuNhap.Columns["NgayNhap"]!.DefaultCellStyle
                        .Format = "dd/MM/yyyy HH:mm";
                }

                lblSoPhieu.Text =
                    "Tổng số phiếu nhập: " + dtPhieuNhap.Rows.Count;

                lblTongTien.Text = "0 VNĐ";
                dgvChiTiet.DataSource = null;

                if (dgvPhieuNhap.Rows.Count > 0)
                {
                    dgvPhieuNhap.ClearSelection();
                    dgvPhieuNhap.Rows[0].Selected = true;
                    HienThiChiTietPhieuNhap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không tải được danh sách phiếu nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // KHI CHỌN PHIẾU NHẬP
        private void DgvPhieuNhap_SelectionChanged(
            object? sender, EventArgs e)
        {
            HienThiChiTietPhieuNhap();
        }

        // HIỂN THỊ CHI TIẾT PHIẾU NHẬP
        private void HienThiChiTietPhieuNhap()
        {
            if (dgvPhieuNhap.CurrentRow == null ||
                dgvPhieuNhap.CurrentRow.IsNewRow)
            {
                return;
            }

            try
            {
                int maPN = Convert.ToInt32(
                    dgvPhieuNhap.CurrentRow.Cells["MaPN"].Value);

                decimal tongTien = Convert.ToDecimal(
                    dgvPhieuNhap.CurrentRow.Cells["TongTien"].Value);

                DataTable dt = bll.LayChiTietPhieuNhap(maPN);

                dgvChiTiet.DataSource = dt;

                if (dgvChiTiet.Columns.Count > 0)
                {
                    dgvChiTiet.Columns["MaSP"]!.HeaderText = "Mã SP";
                    dgvChiTiet.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";
                    dgvChiTiet.Columns["SoLuong"]!.HeaderText = "Số lượng";
                    dgvChiTiet.Columns["DonGiaNhap"]!.HeaderText = "Đơn giá nhập";
                    dgvChiTiet.Columns["ThanhTien"]!.HeaderText = "Thành tiền";

                    dgvChiTiet.Columns["DonGiaNhap"]!.DefaultCellStyle
                        .Format = "N0";

                    dgvChiTiet.Columns["ThanhTien"]!.DefaultCellStyle
                        .Format = "N0";
                }

                lblTongTien.Text = tongTien.ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không tải được chi tiết phiếu nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // TÌM KIẾM PHIẾU NHẬP
        private void BtnTimKiem_Click(object? sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            DataView view = dtPhieuNhap.DefaultView;

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                view.RowFilter = "";
            }
            else
            {
                string tuKhoaAnToan = tuKhoa.Replace("'", "''");

                view.RowFilter =
                    "Convert(MaPN, 'System.String') LIKE '%" +
                    tuKhoaAnToan +
                    "%' OR Convert(TenNCC, 'System.String') LIKE '%" +
                    tuKhoaAnToan + "%'";
            }

            dgvPhieuNhap.DataSource = view;

            if (dgvPhieuNhap.Rows.Count > 0)
            {
                dgvPhieuNhap.ClearSelection();
                dgvPhieuNhap.Rows[0].Selected = true;
                HienThiChiTietPhieuNhap();
            }
            else
            {
                dgvChiTiet.DataSource = null;
                lblTongTien.Text = "0 VNĐ";

                MessageBox.Show("Không tìm thấy phiếu nhập phù hợp.");
            }

            lblSoPhieu.Text =
                "Số phiếu tìm thấy: " + dgvPhieuNhap.Rows.Count;
        }

        // LÀM MỚI DANH SÁCH
        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSachPhieuNhap();
        }
    }
}

