#nullable enable

using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmPhieuXuat : Form
    {
        private readonly PhieuXuatBLL bll = new PhieuXuatBLL();
        private DataTable dtSanPham = new DataTable();
        private DataTable dtChiTiet = new DataTable();

        public FrmPhieuXuat()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            TaoBangChiTiet();
            TaiDanhSachSanPham();
        }

        private void TaoBangChiTiet()
        {
            dtChiTiet = new DataTable();

            dtChiTiet.Columns.Add("MaSP", typeof(int));
            dtChiTiet.Columns.Add("TenSP", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGiaXuat", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));

            dgvChiTiet.AutoGenerateColumns = true;
            dgvChiTiet.DataSource = dtChiTiet;

            if (dgvChiTiet.Columns.Contains("MaSP"))
                dgvChiTiet.Columns["MaSP"]!.Visible = false;

            if (dgvChiTiet.Columns.Contains("TenSP"))
                dgvChiTiet.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";

            if (dgvChiTiet.Columns.Contains("SoLuong"))
                dgvChiTiet.Columns["SoLuong"]!.HeaderText = "Số lượng";

            if (dgvChiTiet.Columns.Contains("DonGiaXuat"))
                dgvChiTiet.Columns["DonGiaXuat"]!.HeaderText = "Đơn giá";

            if (dgvChiTiet.Columns.Contains("ThanhTien"))
                dgvChiTiet.Columns["ThanhTien"]!.HeaderText = "Thành tiền";

            dgvChiTiet.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void TaiDanhSachSanPham()
        {
            try
            {
                dtSanPham = bll.LayDanhSachSanPham();

                cboSanPham.DataSource = null;
                cboSanPham.DataSource = dtSanPham;
                cboSanPham.DisplayMember = "TenSP";
                cboSanPham.ValueMember = "MaSP";

                HienThiThongTinSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách sản phẩm!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CboSanPham_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            HienThiThongTinSanPham();
        }

        private void HienThiThongTinSanPham()
        {
            if (cboSanPham.SelectedItem is not DataRowView row)
                return;

            int tonKho = Convert.ToInt32(row["SoLuongTon"]);
            decimal donGia = Convert.ToDecimal(row["GiaBan"]);

            lblTonKho.Text = "Tồn kho: " + tonKho;
            lblDonGia.Text = "Đơn giá: " + donGia.ToString("N0") + " VNĐ";

            nudSoLuong.Minimum = 1;
            nudSoLuong.Maximum = Math.Max(1, tonKho);
            nudSoLuong.Value = 1;

            btnThem.Enabled = tonKho > 0;
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is not DataRowView row)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            int maSP = Convert.ToInt32(row["MaSP"]);
            string tenSP = Convert.ToString(row["TenSP"]) ?? "";
            int tonKho = Convert.ToInt32(row["SoLuongTon"]);
            decimal donGia = Convert.ToDecimal(row["GiaBan"]);
            int soLuong = Convert.ToInt32(nudSoLuong.Value);

            DataRow? dongCu = null;

            foreach (DataRow dr in dtChiTiet.Rows)
            {
                if (Convert.ToInt32(dr["MaSP"]) == maSP)
                {
                    dongCu = dr;
                    break;
                }
            }

            int soLuongDaThem = dongCu == null
                ? 0
                : Convert.ToInt32(dongCu["SoLuong"]);

            if (soLuongDaThem + soLuong > tonKho)
            {
                MessageBox.Show(
                    "Số lượng xuất vượt quá số lượng tồn kho!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dongCu != null)
            {
                int tongSoLuong = soLuongDaThem + soLuong;

                dongCu["SoLuong"] = tongSoLuong;
                dongCu["ThanhTien"] = tongSoLuong * donGia;
            }
            else
            {
                dtChiTiet.Rows.Add(
                    maSP,
                    tenSP,
                    soLuong,
                    donGia,
                    soLuong * donGia);
            }

            CapNhatTongTien();
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null ||
                dgvChiTiet.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            int index = dgvChiTiet.CurrentRow.Index;

            if (index >= 0 && index < dtChiTiet.Rows.Count)
            {
                dtChiTiet.Rows.RemoveAt(index);
                CapNhatTongTien();
            }
        }

        private void CapNhatTongTien()
        {
            decimal tongTien = 0;

            foreach (DataRow row in dtChiTiet.Rows)
            {
                tongTien += Convert.ToDecimal(row["ThanhTien"]);
            }

            txtTongTien.Text = tongTien.ToString("N0");
        }

        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            dtChiTiet.Clear();

            txtKhachNhan.Clear();
            txtTongTien.Text = "0";

            if (cboSanPham.Items.Count > 0)
                cboSanPham.SelectedIndex = 0;

            nudSoLuong.Value = 1;

            HienThiThongTinSanPham();
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Phiếu xuất chưa có sản phẩm!");
                return;
            }

            decimal tongTien = 0;

            foreach (DataRow row in dtChiTiet.Rows)
            {
                tongTien += Convert.ToDecimal(row["ThanhTien"]);
            }

            try
            {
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

                    BtnLamMoi_Click(sender, e);
                    TaiDanhSachSanPham();
                }
                else
                {
                    MessageBox.Show(
                        "Xuất kho thất bại!\n" + ketQua,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi lưu phiếu xuất!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void FrmPhieuXuat_Load(object sender, EventArgs e)
        {

        }
    }
}