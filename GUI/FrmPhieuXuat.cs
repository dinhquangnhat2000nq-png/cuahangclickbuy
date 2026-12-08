
#nullable enable

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public class FrmPhieuXuat : Form
    {
        private readonly PhieuXuatBLL bll = new PhieuXuatBLL();

        private DataTable dtSanPham = new DataTable();
        private DataTable dtChiTiet = new DataTable();

        private ComboBox cboSanPham = new ComboBox();
        private NumericUpDown nudSoLuong = new NumericUpDown();
        private TextBox txtKhachNhan = new TextBox();
        private TextBox txtTongTien = new TextBox();

        private DataGridView dgvChiTiet = new DataGridView();

        private Label lblTonKho = new Label();
        private Label lblDonGia = new Label();

        private Button btnThem = new Button();
        private Button btnXoa = new Button();
        private Button btnLamMoi = new Button();
        private Button btnLuu = new Button();
        private Button btnDong = new Button();

        public FrmPhieuXuat()
        {
            InitializeComponent();
            TaoBangChiTiet();
            TaiDanhSachSanPham();
        }

        // Khởi tạo giao diện
        private void InitializeComponent()
        {
            this.Text = "QUẢN LÝ PHIẾU XUẤT KHO";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "QUẢN LÝ XUẤT KHO";
            lblTieuDe.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.DarkRed;
            lblTieuDe.Location = new Point(20, 15);
            lblTieuDe.Size = new Size(500, 45);
            this.Controls.Add(lblTieuDe);

            // Thông tin khách nhận
            Label lblKhachNhan = new Label();
            lblKhachNhan.Text = "Khách nhận:";
            lblKhachNhan.Location = new Point(30, 85);
            lblKhachNhan.Size = new Size(120, 30);
            this.Controls.Add(lblKhachNhan);

            txtKhachNhan.Location = new Point(155, 82);
            txtKhachNhan.Size = new Size(300, 30);
            this.Controls.Add(txtKhachNhan);

            // Chọn sản phẩm
            Label lblSanPham = new Label();
            lblSanPham.Text = "Sản phẩm:";
            lblSanPham.Location = new Point(30, 135);
            lblSanPham.Size = new Size(120, 30);
            this.Controls.Add(lblSanPham);

            cboSanPham.Location = new Point(155, 132);
            cboSanPham.Size = new Size(400, 30);
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.SelectedIndexChanged += CboSanPham_SelectedIndexChanged;
            this.Controls.Add(cboSanPham);

            // Số lượng tồn
            Label lblTon = new Label();
            lblTon.Text = "Tồn kho:";
            lblTon.Location = new Point(590, 135);
            lblTon.Size = new Size(80, 30);
            this.Controls.Add(lblTon);

            lblTonKho.Location = new Point(680, 135);
            lblTonKho.Size = new Size(100, 30);
            lblTonKho.ForeColor = Color.DarkGreen;
            this.Controls.Add(lblTonKho);

            // Giá bán
            Label lblGia = new Label();
            lblGia.Text = "Giá bán:";
            lblGia.Location = new Point(30, 185);
            lblGia.Size = new Size(120, 30);
            this.Controls.Add(lblGia);

            lblDonGia.Location = new Point(155, 185);
            lblDonGia.Size = new Size(200, 30);
            lblDonGia.ForeColor = Color.DarkBlue;
            this.Controls.Add(lblDonGia);

            // Số lượng xuất
            Label lblSoLuong = new Label();
            lblSoLuong.Text = "Số lượng xuất:";
            lblSoLuong.Location = new Point(400, 185);
            lblSoLuong.Size = new Size(120, 30);
            this.Controls.Add(lblSoLuong);

            nudSoLuong.Location = new Point(520, 182);
            nudSoLuong.Size = new Size(100, 30);
            nudSoLuong.Minimum = 1;
            nudSoLuong.Maximum = 100000;
            this.Controls.Add(nudSoLuong);

            // Nút thêm sản phẩm
            btnThem.Text = "Thêm sản phẩm";
            btnThem.Location = new Point(680, 180);
            btnThem.Size = new Size(150, 35);
            btnThem.BackColor = Color.LightBlue;
            btnThem.Click += BtnThem_Click;
            this.Controls.Add(btnThem);

            // Bảng chi tiết
            Label lblChiTiet = new Label();
            lblChiTiet.Text = "CHI TIẾT PHIẾU XUẤT";
            lblChiTiet.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblChiTiet.Location = new Point(30, 240);
            lblChiTiet.Size = new Size(300, 30);
            this.Controls.Add(lblChiTiet);

            dgvChiTiet.Location = new Point(30, 275);
            dgvChiTiet.Size = new Size(920, 230);
            dgvChiTiet.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.RowHeadersVisible = false;
            this.Controls.Add(dgvChiTiet);

            // Nút xóa
            btnXoa.Text = "Xóa sản phẩm";
            btnXoa.Location = new Point(30, 520);
            btnXoa.Size = new Size(140, 35);
            btnXoa.Click += BtnXoa_Click;
            this.Controls.Add(btnXoa);

            // Nút làm mới
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Location = new Point(185, 520);
            btnLamMoi.Size = new Size(120, 35);
            btnLamMoi.Click += BtnLamMoi_Click;
            this.Controls.Add(btnLamMoi);

            // Tổng tiền
            Label lblTongTien = new Label();
            lblTongTien.Text = "Tổng tiền:";
            lblTongTien.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTongTien.Location = new Point(600, 525);
            lblTongTien.Size = new Size(110, 30);
            this.Controls.Add(lblTongTien);

            txtTongTien.Location = new Point(710, 520);
            txtTongTien.Size = new Size(240, 35);
            txtTongTien.ReadOnly = true;
            txtTongTien.Text = "0";
            txtTongTien.TextAlign = HorizontalAlignment.Right;
            txtTongTien.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(txtTongTien);

            // Nút lưu
            btnLuu.Text = "LƯU PHIẾU XUẤT";
            btnLuu.Location = new Point(600, 590);
            btnLuu.Size = new Size(170, 45);
            btnLuu.BackColor = Color.LightGreen;
            btnLuu.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLuu.Click += BtnLuu_Click;
            this.Controls.Add(btnLuu);

            // Nút đóng
            btnDong.Text = "Đóng";
            btnDong.Location = new Point(800, 590);
            btnDong.Size = new Size(150, 45);
            btnDong.Click += (s, e) => this.Close();
            this.Controls.Add(btnDong);
        }

        // Tạo bảng chi tiết phiếu xuất
        private void TaoBangChiTiet()
        {
            dtChiTiet = new DataTable();

            dtChiTiet.Columns.Add("MaSP", typeof(int));
            dtChiTiet.Columns.Add("TenSP", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGiaXuat", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));

            dgvChiTiet.DataSource = dtChiTiet;

            dgvChiTiet.Columns["MaSP"]!.HeaderText = "Mã SP";
            dgvChiTiet.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";
            dgvChiTiet.Columns["SoLuong"]!.HeaderText = "Số lượng";
            dgvChiTiet.Columns["DonGiaXuat"]!.HeaderText = "Đơn giá";
            dgvChiTiet.Columns["ThanhTien"]!.HeaderText = "Thành tiền";

            dgvChiTiet.Columns["MaSP"]!.FillWeight = 50;
            dgvChiTiet.Columns["TenSP"]!.FillWeight = 180;
        }

        // Tải danh sách sản phẩm
        private void TaiDanhSachSanPham()
        {
            try
            {
                dtSanPham = bll.LayDanhSachSanPham();

                cboSanPham.DataSource = dtSanPham;
                cboSanPham.DisplayMember = "TenSP";
                cboSanPham.ValueMember = "MaSP";

                if (dtSanPham.Rows.Count > 0)
                    HienThiThongTinSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không tải được danh sách sản phẩm: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Hiển thị thông tin sản phẩm được chọn
        private void CboSanPham_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            HienThiThongTinSanPham();
        }

        private void HienThiThongTinSanPham()
        {
            if (cboSanPham.SelectedValue == null)
                return;

            int maSP;

            try
            {
                maSP = Convert.ToInt32(cboSanPham.SelectedValue);
            }
            catch
            {
                return;
            }

            foreach (DataRow row in dtSanPham.Rows)
            {
                if (Convert.ToInt32(row["MaSP"]) == maSP)
                {
                    int tonKho = Convert.ToInt32(row["SoLuongTon"]);
                    decimal giaBan = Convert.ToDecimal(row["GiaBan"]);

                    lblTonKho.Text = tonKho.ToString();
                    lblDonGia.Text = giaBan.ToString("N0") + " VNĐ";

                    nudSoLuong.Maximum = Math.Max(1, tonKho);
                    nudSoLuong.Value = 1;

                    if (tonKho <= 0)
                        btnThem.Enabled = false;
                    else
                        btnThem.Enabled = true;

                    return;
                }
            }
        }

        // Thêm sản phẩm vào phiếu
        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
                return;

            int maSP = Convert.ToInt32(cboSanPham.SelectedValue);
            int soLuong = Convert.ToInt32(nudSoLuong.Value);

            DataRow? sanPham = null;

            foreach (DataRow row in dtSanPham.Rows)
            {
                if (Convert.ToInt32(row["MaSP"]) == maSP)
                {
                    sanPham = row;
                    break;
                }
            }

            if (sanPham == null)
                return;

            int tonKho = Convert.ToInt32(sanPham["SoLuongTon"]);
            decimal donGia = Convert.ToDecimal(sanPham["GiaBan"]);
            string tenSP = Convert.ToString(sanPham["TenSP"]) ?? "";

            if (soLuong <= 0 || soLuong > tonKho)
            {
                MessageBox.Show("Số lượng xuất vượt quá tồn kho.");
                return;
            }

            // Kiểm tra sản phẩm đã có trong phiếu chưa
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (Convert.ToInt32(row["MaSP"]) == maSP)
                {
                    int soLuongCu = Convert.ToInt32(row["SoLuong"]);

                    if (soLuongCu + soLuong > tonKho)
                    {
                        MessageBox.Show(
                            "Tổng số lượng xuất vượt quá tồn kho.");
                        return;
                    }

                    int soLuongMoi = soLuongCu + soLuong;

                    row["SoLuong"] = soLuongMoi;
                    row["ThanhTien"] = soLuongMoi * donGia;

                    CapNhatTongTien();
                    return;
                }
            }

            decimal thanhTien = soLuong * donGia;

            dtChiTiet.Rows.Add(
                maSP,
                tenSP,
                soLuong,
                donGia,
                thanhTien);

            CapNhatTongTien();
        }

        // Xóa sản phẩm khỏi phiếu
        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.");
                return;
            }

            int index = dgvChiTiet.CurrentRow.Index;

            if (index >= 0 && index < dtChiTiet.Rows.Count)
            {
                dtChiTiet.Rows.RemoveAt(index);
                CapNhatTongTien();
            }
        }

        // Tính tổng tiền
        private void CapNhatTongTien()
        {
            decimal tongTien = 0;

            foreach (DataRow row in dtChiTiet.Rows)
            {
                tongTien += Convert.ToDecimal(row["ThanhTien"]);
            }

            txtTongTien.Text = tongTien.ToString("N0");
        }

        // Làm mới phiếu
        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            dtChiTiet.Rows.Clear();
            txtKhachNhan.Clear();
            CapNhatTongTien();
        }

        // Lưu phiếu xuất
        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKhachNhan.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách nhận.");
                txtKhachNhan.Focus();
                return;
            }

            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm sản phẩm cần xuất.");
                return;
            }

            try
            {
                decimal tongTien = 0;

                foreach (DataRow row in dtChiTiet.Rows)
                {
                    tongTien += Convert.ToDecimal(row["ThanhTien"]);
                }

                PhieuXuatDTO px = new PhieuXuatDTO
                {
                    MaNV = 1,
                    NgayXuat = DateTime.Now,
                    KhachNhan = txtKhachNhan.Text.Trim(),
                    TongTien = tongTien
                };

                string ketQua = bll.ThemPhieuXuat(px, dtChiTiet);

                if (ketQua == "OK")
                {
                    MessageBox.Show(
                        "Xuất kho thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    dtChiTiet.Rows.Clear();
                    txtKhachNhan.Clear();
                    CapNhatTongTien();

                    TaiDanhSachSanPham();
                }
                else
                {
                    MessageBox.Show(
                        ketQua,
                        "Không thể xuất kho",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    // Tải lại tồn kho mới nhất
                    TaiDanhSachSanPham();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi xuất kho: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
