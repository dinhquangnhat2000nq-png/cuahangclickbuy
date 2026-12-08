using System;
using System.Windows.Forms;
using DTO;
using BLL;

namespace GUI
{
    public partial class frmNhanVien : Form
    {
        private NhanVienBLL bll = new NhanVienBLL();

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
            LamMoiInput();
        }

        private void LoadDanhSach()
        {
            dgvNhanVien.DataSource = bll.LayDanhSach();
            DinhDangBang();
        }

        private void DinhDangBang()
        {
            if (dgvNhanVien.Columns.Count > 0)
            {
                if (dgvNhanVien.Columns.Contains("MaNV"))
                {
                    dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
                    dgvNhanVien.Columns["MaNV"].Width = 75;
                }
                if (dgvNhanVien.Columns.Contains("TenNV")) dgvNhanVien.Columns["TenNV"].HeaderText = "Họ và tên";
                if (dgvNhanVien.Columns.Contains("SDT")) dgvNhanVien.Columns["SDT"].HeaderText = "Số điện thoại";
                if (dgvNhanVien.Columns.Contains("DiaChi")) dgvNhanVien.Columns["DiaChi"].HeaderText = "Địa chỉ";
                if (dgvNhanVien.Columns.Contains("ChucVu")) dgvNhanVien.Columns["ChucVu"].HeaderText = "Chức vụ";
                if (dgvNhanVien.Columns.Contains("TenDangNhap")) dgvNhanVien.Columns["TenDangNhap"].HeaderText = "Tài khoản";
                if (dgvNhanVien.Columns.Contains("MatKhau")) dgvNhanVien.Columns["MatKhau"].HeaderText = "Mật khẩu";
                if (dgvNhanVien.Columns.Contains("TrangThai"))
                {
                    dgvNhanVien.Columns["TrangThai"].HeaderText = "Hoạt động";
                    dgvNhanVien.Columns["TrangThai"].Width = 85;
                }
            }
        }

        private void LamMoiInput()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtTaiKhoan.Clear();
            txtMatKhau.Clear();
            txtTimKiem.Clear();
            if (cboChucVu.Items.Count > 0) cboChucVu.SelectedIndex = 0;
            chkTrangThai.Checked = true;
            txtMaNV.Enabled = true;
            txtTaiKhoan.Enabled = true;
            txtMaNV.Focus();
        }

        private NhanVienDTO LayDuLieuTuForm()
        {
            NhanVienDTO nv = new NhanVienDTO();
            nv.MaNV = txtMaNV.Text.Trim();
            nv.TenNV = txtTenNV.Text.Trim();
            nv.SDT = txtSDT.Text.Trim();
            nv.DiaChi = txtDiaChi.Text.Trim();
            nv.ChucVu = cboChucVu.Text;
            nv.TenDangNhap = txtTaiKhoan.Text.Trim();
            nv.MatKhau = txtMatKhau.Text.Trim();
            nv.TrangThai = chkTrangThai.Checked;
            return nv;
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells[0].Value?.ToString();
                txtTenNV.Text = row.Cells[1].Value?.ToString();
                txtSDT.Text = row.Cells[2].Value?.ToString();
                txtDiaChi.Text = row.Cells[3].Value?.ToString();
                cboChucVu.Text = row.Cells[4].Value?.ToString();
                txtTaiKhoan.Text = row.Cells[5].Value?.ToString();
                txtMatKhau.Text = row.Cells[6].Value?.ToString();

                if (row.Cells.Count > 7 && row.Cells[7].Value != null && row.Cells[7].Value != DBNull.Value)
                {
                    chkTrangThai.Checked = Convert.ToBoolean(row.Cells[7].Value);
                }

                txtMaNV.Enabled = false;
                txtTaiKhoan.Enabled = false;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            NhanVienDTO nv = LayDuLieuTuForm();
            string ketQua = bll.ThemNhanVien(nv);

            if (ketQua == "OK")
            {
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                LamMoiInput();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa trong bảng bên dưới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVienDTO nv = LayDuLieuTuForm();
            string ketQua = bll.SuaNhanVien(nv);

            if (ketQua == "OK")
            {
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                LamMoiInput();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNV = txtMaNV.Text.Trim();
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân viên mã {maNV}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string ketQua = bll.XoaNhanVien(maNV, Session.MaNV);
                if (ketQua == "OK")
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSach();
                    LamMoiInput();
                }
                else
                {
                    MessageBox.Show(ketQua, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiInput();
            LoadDanhSach();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().Replace("'", "''");
            System.Data.DataTable dt = bll.LayDanhSach();

            if (!string.IsNullOrEmpty(tuKhoa) && dt != null)
            {
                dt.DefaultView.RowFilter = $"MaNV LIKE '%{tuKhoa}%' OR TenNV LIKE '%{tuKhoa}%' OR SDT LIKE '%{tuKhoa}%' OR TenDangNhap LIKE '%{tuKhoa}%'";
            }

            dgvNhanVien.DataSource = dt;
            DinhDangBang();
        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}