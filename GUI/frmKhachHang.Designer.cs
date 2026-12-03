using System;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class frmKhachHang : Form
    {
        private KhachHangBLL bll = new KhachHangBLL();

        public frmKhachHang()
        {
            InitializeComponent();

            // Gắn sự kiện cho Form, các nút bấm, ô tìm kiếm và bảng
            this.Load += frmKhachHang_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDanhSachKH();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachKH()
        {
            dgvKhachHang.DataSource = bll.LayDanhSachKH();

            // Đặt lại tiêu đề cột tiếng Việt cho đẹp
            if (dgvKhachHang.Columns["MaKH"] != null) dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
            if (dgvKhachHang.Columns["TenKH"] != null) dgvKhachHang.Columns["TenKH"].HeaderText = "Tên Khách Hàng";
            if (dgvKhachHang.Columns["SoDienThoai"] != null) dgvKhachHang.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
            if (dgvKhachHang.Columns["Email"] != null) dgvKhachHang.Columns["Email"].HeaderText = "Email";
            if (dgvKhachHang.Columns["DiaChi"] != null) dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa Chỉ";
        }

        private void LamMoiForm()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtTenKH.Focus();
        }

        private KhachHangDTO LayDuLieuTuForm()
        {
            int.TryParse(txtMaKH.Text, out int maKH);

            return new KhachHangDTO
            {
                MaKH = maKH,
                TenKH = txtTenKH.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim()
            };
        }

        // 1. Nút THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            KhachHangDTO kh = LayDuLieuTuForm();
            string ketQua = bll.ThemKH(kh);

            if (ketQua == "OK")
            {
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachKH();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 2. Nút SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            KhachHangDTO kh = LayDuLieuTuForm();
            string ketQua = bll.SuaKH(kh);

            if (ketQua == "OK")
            {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachKH();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 3. Nút XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int maKH = int.Parse(txtMaKH.Text);
                string ketQua = bll.XoaKH(maKH);

                if (ketQua == "OK")
                {
                    MessageBox.Show("Đã xóa khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachKH();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show(ketQua, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 4. Nút LÀM MỚI
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            txtTimKiem.Clear();
            LoadDanhSachKH();
        }

        // 5. Click chọn dòng trên bảng -> Đổ dữ liệu lên các ô nhập
        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["MaKH"].Value?.ToString();
                txtTenKH.Text = row.Cells["TenKH"].Value?.ToString();
                txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            }
        }

        // 6. Gõ vào ô TÌM KIẾM -> Lọc danh sách ngay lập tức
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
                LoadDanhSachKH();
            else
                dgvKhachHang.DataSource = bll.TimKiem(tuKhoa);
        }
    }
}