using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class frmSanPham : Form
    {
        private SanPhamBLL bll = new SanPhamBLL();
        private string duongDanAnhHienTai = "";
        private bool dangLoadCombo = false;

        // Tự tạo OpenFileDialog & biến trỏ tới DataGridView có sẵn trên Form để hết lỗi CS0103
        private OpenFileDialog ofdChonAnh = new OpenFileDialog();
        private DataGridView dgvSanPham;

        public frmSanPham()
        {
            InitializeComponent();

            // Tự động tìm bảng DataGridView đầu tiên trên Form (bất kể bạn đặt tên là dataGridView1 hay dgvSanPham)
            dgvSanPham = this.Controls.OfType<DataGridView>().FirstOrDefault();

            // Tự động gắn sự kiện cho toàn bộ nút bấm & control
            this.Load += frmSanPham_Load;
            btnChonAnh.Click += btnChonAnh_Click;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            if (dgvSanPham != null) dgvSanPham.CellClick += dgvSanPham_CellClick;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            cboLocHang.SelectedIndexChanged += cboLocHang_SelectedIndexChanged;
        }

        // 1. Tải dữ liệu khi mở Form
        private void frmSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                LoadComboBox();
                LoadDanhSachSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBox()
        {
            dangLoadCombo = true;

            // Tải Loại SP
            cboLoaiSP.DataSource = bll.LayDanhSachLoai();
            cboLoaiSP.DisplayMember = "TenLoai";
            cboLoaiSP.ValueMember = "MaLoai";

            // Tải Hãng SX cho phần nhập
            DataTable dtHang = bll.LayDanhSachHang();
            cboHangSX.DataSource = dtHang.Copy();
            cboHangSX.DisplayMember = "TenHang";
            cboHangSX.ValueMember = "MaHang";

            // Tải Hãng SX cho phần Lọc
            DataTable dtLoc = dtHang.Copy();
            DataRow rowAll = dtLoc.NewRow();
            rowAll["MaHang"] = 0;
            rowAll["TenHang"] = "-- Tất cả hãng --";
            dtLoc.Rows.InsertAt(rowAll, 0);

            cboLocHang.DataSource = dtLoc;
            cboLocHang.DisplayMember = "TenHang";
            cboLocHang.ValueMember = "MaHang";
            cboLocHang.SelectedIndex = 0;

            dangLoadCombo = false;
        }

        private void LoadDanhSachSanPham()
        {
            if (dgvSanPham == null) return;
            dgvSanPham.DataSource = bll.LayDanhSachSanPham();

            if (dgvSanPham.Columns["MaLoai"] != null) dgvSanPham.Columns["MaLoai"].Visible = false;
            if (dgvSanPham.Columns["MaHang"] != null) dgvSanPham.Columns["MaHang"].Visible = false;
            if (dgvSanPham.Columns["HinhAnh"] != null) dgvSanPham.Columns["HinhAnh"].Visible = false;
        }

        private void LamMoiForm()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtIMEI.Clear();
            txtGiaNhap.Text = "0";
            txtGiaBan.Text = "0";
            txtSoLuong.Text = "0";
            duongDanAnhHienTai = "";
            picHinhAnh.Image = null;
            if (cboLoaiSP.Items.Count > 0) cboLoaiSP.SelectedIndex = 0;
            if (cboHangSX.Items.Count > 0) cboHangSX.SelectedIndex = 0;
            txtTenSP.Focus();
        }

        private SanPhamDTO LayDuLieuTuForm()
        {
            decimal.TryParse(txtGiaNhap.Text, out decimal giaNhap);
            decimal.TryParse(txtGiaBan.Text, out decimal giaBan);
            int.TryParse(txtSoLuong.Text, out int soLuong);
            int.TryParse(txtMaSP.Text, out int maSP);

            return new SanPhamDTO
            {
                MaSP = maSP,
                TenSP = txtTenSP.Text.Trim(),
                IMEI = txtIMEI.Text.Trim(),
                MaLoai = cboLoaiSP.SelectedValue != null ? Convert.ToInt32(cboLoaiSP.SelectedValue) : 0,
                MaHang = cboHangSX.SelectedValue != null ? Convert.ToInt32(cboHangSX.SelectedValue) : 0,
                GiaNhap = giaNhap,
                GiaBan = giaBan,
                SoLuongTon = soLuong,
                HinhAnh = duongDanAnhHienTai
            };
        }

        // 2. Nút Chọn ảnh...
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            ofdChonAnh.Filter = "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofdChonAnh.ShowDialog() == DialogResult.OK)
            {
                string fileGoc = ofdChonAnh.FileName;
                string tenFile = DateTime.Now.Ticks + "_" + Path.GetFileName(fileGoc);
                string thuMucImages = Path.Combine(Application.StartupPath, "Images");

                if (!Directory.Exists(thuMucImages))
                    Directory.CreateDirectory(thuMucImages);

                string fileDich = Path.Combine(thuMucImages, tenFile);
                File.Copy(fileGoc, fileDich, true);

                duongDanAnhHienTai = Path.Combine("Images", tenFile);
                picHinhAnh.Image = Image.FromFile(fileDich);
            }
        }

        // 3. Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            SanPhamDTO sp = LayDuLieuTuForm();
            string ketQua = bll.ThemSanPham(sp);
            if (ketQua == "OK")
            {
                MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachSanPham();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 4. Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            SanPhamDTO sp = LayDuLieuTuForm();
            string ketQua = bll.SuaSanPham(sp);
            if (ketQua == "OK")
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachSanPham();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 5. Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int maSP = int.Parse(txtMaSP.Text);
                string ketQua = bll.XoaSanPham(maSP);
                if (ketQua == "OK")
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachSanPham();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show(ketQua, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 6. Nút Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            if (cboLocHang.Items.Count > 0) cboLocHang.SelectedIndex = 0;
            txtTimKiem.Clear();
            LoadDanhSachSanPham();
        }

        // 7. Click vào dòng trên bảng để hiện ngược lên các ô nhập
        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSanPham != null)
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value?.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value?.ToString();
                txtIMEI.Text = row.Cells["IMEI"].Value?.ToString();
                cboLoaiSP.SelectedValue = row.Cells["MaLoai"].Value;
                cboHangSX.SelectedValue = row.Cells["MaHang"].Value;
                txtGiaNhap.Text = row.Cells["GiaNhap"].Value?.ToString();
                txtGiaBan.Text = row.Cells["GiaBan"].Value?.ToString();
                txtSoLuong.Text = row.Cells["SoLuongTon"].Value?.ToString();

                duongDanAnhHienTai = row.Cells["HinhAnh"].Value?.ToString() ?? "";
                string fullPath = Path.Combine(Application.StartupPath, duongDanAnhHienTai);
                if (!string.IsNullOrEmpty(duongDanAnhHienTai) && File.Exists(fullPath))
                {
                    picHinhAnh.Image = Image.FromFile(fullPath);
                }
                else
                {
                    picHinhAnh.Image = null;
                }
            }
        }

        // 8. Tìm kiếm realtime
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dgvSanPham == null) return;
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
                LoadDanhSachSanPham();
            else
                dgvSanPham.DataSource = bll.TimKiem(tuKhoa);
        }

        // 9. Lọc theo hãng
        private void cboLocHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoadCombo || cboLocHang.SelectedValue == null || dgvSanPham == null) return;

            if (int.TryParse(cboLocHang.SelectedValue.ToString(), out int maHang))
            {
                if (maHang == 0)
                    LoadDanhSachSanPham();
                else
                    dgvSanPham.DataSource = bll.LocTheoHang(maHang);
            }
        }

        // Giữ lại 2 hàm rỗng này để file frmSanPham.Designer.cs không bao giờ báo lỗi thiếu sự kiện
        private void label5_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void txtTimKiem_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}