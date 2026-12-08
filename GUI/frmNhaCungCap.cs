using System;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class frmNhaCungCap : Form
    {
        private NhaCungCapBLL bll = new NhaCungCapBLL();

        public frmNhaCungCap()
        {
            InitializeComponent();

            this.Load += frmNhaCungCap_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvNhaCungCap.CellClick += dgvNhaCungCap_CellClick;
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDanhSachNCC();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachNCC()
        {
            dgvNhaCungCap.DataSource = bll.LayDanhSachNCC();

            if (dgvNhaCungCap.Columns["MaNCC"] != null) dgvNhaCungCap.Columns["MaNCC"].HeaderText = "Mã NCC";
            if (dgvNhaCungCap.Columns["TenNCC"] != null) dgvNhaCungCap.Columns["TenNCC"].HeaderText = "Tên Nhà Cung Cấp";
            if (dgvNhaCungCap.Columns["SoDienThoai"] != null) dgvNhaCungCap.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
            if (dgvNhaCungCap.Columns["SDT"] != null) dgvNhaCungCap.Columns["SDT"].HeaderText = "Số Điện Thoại";
            if (dgvNhaCungCap.Columns["Email"] != null) dgvNhaCungCap.Columns["Email"].HeaderText = "Email";
            if (dgvNhaCungCap.Columns["DiaChi"] != null) dgvNhaCungCap.Columns["DiaChi"].HeaderText = "Địa Chỉ";
        }

        private void LamMoiForm()
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtTenNCC.Focus();
        }

        private NhaCungCapDTO LayDuLieuTuForm()
        {
            int.TryParse(txtMaNCC.Text, out int maNCC);

            return new NhaCungCapDTO
            {
                MaNCC = maNCC,
                TenNCC = txtTenNCC.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim()
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            NhaCungCapDTO ncc = LayDuLieuTuForm();
            string ketQua = bll.ThemNCC(ncc);

            if (ketQua == "OK")
            {
                MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachNCC();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            NhaCungCapDTO ncc = LayDuLieuTuForm();
            string ketQua = bll.SuaNCC(ncc);

            if (ketQua == "OK")
            {
                MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachNCC();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nhà cung cấp này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int maNCC = int.Parse(txtMaNCC.Text);
                string ketQua = bll.XoaNCC(maNCC);

                if (ketQua == "OK")
                {
                    MessageBox.Show("Đã xóa nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachNCC();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show(ketQua, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            txtTimKiem.Clear();
            LoadDanhSachNCC();
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhaCungCap.Rows[e.RowIndex];
                txtMaNCC.Text = row.Cells["MaNCC"].Value?.ToString();
                txtTenNCC.Text = row.Cells["TenNCC"].Value?.ToString();

                if (dgvNhaCungCap.Columns["SoDienThoai"] != null)
                    txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
                else if (dgvNhaCungCap.Columns["SDT"] != null)
                    txtSDT.Text = row.Cells["SDT"].Value?.ToString();

                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
                LoadDanhSachNCC();
            else
                dgvNhaCungCap.DataSource = bll.TimKiem(tuKhoa);
        }
    }
}