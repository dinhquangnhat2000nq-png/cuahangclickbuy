
#nullable enable

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public class FrmDanhSachPhieuXuat : Form
    {
        private readonly PhieuXuatBLL bll = new PhieuXuatBLL();

        private DataTable dtPhieuXuat = new DataTable();

        private TextBox txtTimKiem = new TextBox();
        private DataGridView dgvPhieuXuat = new DataGridView();
        private DataGridView dgvChiTiet = new DataGridView();

        private Label lblTongTien = new Label();
        private Label lblSoPhieu = new Label();

        private Button btnTimKiem = new Button();
        private Button btnLamMoi = new Button();
        private Button btnDong = new Button();

        public FrmDanhSachPhieuXuat()
        {
            InitializeComponent();
            TaiDanhSachPhieuXuat();
        }

        // Khởi tạo giao diện
        private void InitializeComponent()
        {
            this.Text = "DANH SÁCH PHIẾU XUẤT KHO";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            // Tiêu đề
            Label lblTieuDe = new Label();
            lblTieuDe.Text = "LỊCH SỬ XUẤT KHO";
            lblTieuDe.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.DarkRed;
            lblTieuDe.Location = new Point(25, 15);
            lblTieuDe.Size = new Size(500, 45);
            this.Controls.Add(lblTieuDe);

            // Tìm kiếm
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

            // Tiêu đề danh sách
            Label lblDanhSach = new Label();
            lblDanhSach.Text = "DANH SÁCH PHIẾU XUẤT";
            lblDanhSach.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblDanhSach.Location = new Point(30, 125);
            lblDanhSach.Size = new Size(350, 30);
            this.Controls.Add(lblDanhSach);

            // Bảng phiếu xuất
            dgvPhieuXuat.Location = new Point(30, 160);
            dgvPhieuXuat.Size = new Size(1020, 220);
            dgvPhieuXuat.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuXuat.AllowUserToAddRows = false;
            dgvPhieuXuat.AllowUserToDeleteRows = false;
            dgvPhieuXuat.ReadOnly = true;
            dgvPhieuXuat.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuXuat.MultiSelect = false;
            dgvPhieuXuat.RowHeadersVisible = false;
            dgvPhieuXuat.SelectionChanged += DgvPhieuXuat_SelectionChanged;
            this.Controls.Add(dgvPhieuXuat);

            // Tiêu đề chi tiết
            Label lblChiTiet = new Label();
            lblChiTiet.Text = "CHI TIẾT SẢN PHẨM ĐÃ XUẤT";
            lblChiTiet.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblChiTiet.Location = new Point(30, 400);
            lblChiTiet.Size = new Size(400, 30);
            this.Controls.Add(lblChiTiet);

            // Bảng chi tiết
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

            // Số phiếu
            lblSoPhieu.Location = new Point(30, 635);
            lblSoPhieu.Size = new Size(300, 30);
            lblSoPhieu.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            this.Controls.Add(lblSoPhieu);

            // Tổng tiền
            Label lblTong = new Label();
            lblTong.Text = "Tổng tiền phiếu:";
            lblTong.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTong.Location = new Point(650, 635);
            lblTong.Size = new Size(160, 30);
            this.Controls.Add(lblTong);

            lblTongTien.Location = new Point(810, 635);
            lblTongTien.Size = new Size(240, 30);
            lblTongTien.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTongTien.ForeColor = Color.DarkRed;
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            this.Controls.Add(lblTongTien);

            // Nút đóng
            btnDong.Text = "Đóng";
            btnDong.Location = new Point(900, 675);
            btnDong.Size = new Size(150, 35);
            btnDong.Click += (s, e) => this.Close();
            this.Controls.Add(btnDong);
        }

        // Tải danh sách phiếu xuất
        private void TaiDanhSachPhieuXuat()
        {
            try
            {
                dtPhieuXuat = bll.LayDanhSachPhieuXuat();

                dgvPhieuXuat.DataSource = dtPhieuXuat;

                if (dgvPhieuXuat.Columns.Count > 0)
                {
                    dgvPhieuXuat.Columns["MaPX"]!.HeaderText = "Mã phiếu";
                    dgvPhieuXuat.Columns["NgayXuat"]!.HeaderText = "Ngày xuất";
                    dgvPhieuXuat.Columns["KhachNhan"]!.HeaderText = "Khách nhận";
                    dgvPhieuXuat.Columns["MaNV"]!.HeaderText = "Mã nhân viên";
                    dgvPhieuXuat.Columns["TongTien"]!.HeaderText = "Tổng tiền";

                    dgvPhieuXuat.Columns["TongTien"]!.DefaultCellStyle
                        .Format = "N0";

                    dgvPhieuXuat.Columns["NgayXuat"]!.DefaultCellStyle
                        .Format = "dd/MM/yyyy HH:mm";
                }

                lblSoPhieu.Text =
                    "Tổng số phiếu xuất: " + dtPhieuXuat.Rows.Count;

                lblTongTien.Text = "0 VNĐ";
                dgvChiTiet.DataSource = null;

                if (dgvPhieuXuat.Rows.Count > 0)
                {
                    dgvPhieuXuat.ClearSelection();
                    dgvPhieuXuat.Rows[0].Selected = true;
                    HienThiChiTietPhieuXuat();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không tải được danh sách phiếu xuất: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Hiển thị chi tiết phiếu xuất đang chọn
        private void DgvPhieuXuat_SelectionChanged(
            object? sender, EventArgs e)
        {
            HienThiChiTietPhieuXuat();
        }

        private void HienThiChiTietPhieuXuat()
        {
            if (dgvPhieuXuat.CurrentRow == null ||
                dgvPhieuXuat.CurrentRow.IsNewRow)
            {
                return;
            }

            try
            {
                int maPX = Convert.ToInt32(
                    dgvPhieuXuat.CurrentRow.Cells["MaPX"].Value);

                decimal tongTien = Convert.ToDecimal(
                    dgvPhieuXuat.CurrentRow.Cells["TongTien"].Value);

                DataTable dt = bll.LayChiTietPhieuXuat(maPX);

                dgvChiTiet.DataSource = dt;

                if (dgvChiTiet.Columns.Count > 0)
                {
                    dgvChiTiet.Columns["MaSP"]!.HeaderText = "Mã SP";
                    dgvChiTiet.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";
                    dgvChiTiet.Columns["SoLuong"]!.HeaderText = "Số lượng";
                    dgvChiTiet.Columns["DonGiaXuat"]!.HeaderText = "Đơn giá xuất";
                    dgvChiTiet.Columns["ThanhTien"]!.HeaderText = "Thành tiền";

                    dgvChiTiet.Columns["DonGiaXuat"]!.DefaultCellStyle
                        .Format = "N0";

                    dgvChiTiet.Columns["ThanhTien"]!.DefaultCellStyle
                        .Format = "N0";
                }

                lblTongTien.Text = tongTien.ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không tải được chi tiết phiếu xuất: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Tìm kiếm phiếu xuất
        private void BtnTimKiem_Click(object? sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            if (dtPhieuXuat == null)
                return;

            DataView view = dtPhieuXuat.DefaultView;

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                view.RowFilter = "";
            }
            else
            {
                string tuKhoaAnToan = tuKhoa.Replace("'", "''");

                view.RowFilter =
                    "Convert(MaPX, 'System.String') LIKE '%" +
                    tuKhoaAnToan +
                    "%' OR Convert(KhachNhan, 'System.String') LIKE '%" +
                    tuKhoaAnToan + "%'";
            }

            dgvPhieuXuat.DataSource = view;

            if (dgvPhieuXuat.Rows.Count > 0)
            {
                dgvPhieuXuat.ClearSelection();
                dgvPhieuXuat.Rows[0].Selected = true;
                HienThiChiTietPhieuXuat();
            }
            else
            {
                dgvChiTiet.DataSource = null;
                lblTongTien.Text = "0 VNĐ";
                MessageBox.Show("Không tìm thấy phiếu xuất phù hợp.");
            }

            lblSoPhieu.Text =
                "Số phiếu tìm thấy: " + dgvPhieuXuat.Rows.Count;
        }

        // Làm mới danh sách
        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSachPhieuXuat();
        }
    }
}
