
#nullable enable

using System;
using System.Data;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class FrmDanhSachPhieuNhap : Form
    {
        private readonly PhieuNhapBLL bll = new PhieuNhapBLL();
        private DataTable dtPhieuNhap = new DataTable();

        public FrmDanhSachPhieuNhap()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            TaiDanhSachPhieuNhap();
        }

        private void TaiDanhSachPhieuNhap()
        {
            try
            {
                dtPhieuNhap = bll.LayDanhSachPhieuNhap();

                dgvPhieuNhap.DataSource = dtPhieuNhap;

                if (dgvPhieuNhap.Columns.Contains("MaPN"))
                    dgvPhieuNhap.Columns["MaPN"]!.HeaderText = "Mã phiếu";

                if (dgvPhieuNhap.Columns.Contains("NgayNhap"))
                {
                    dgvPhieuNhap.Columns["NgayNhap"]!.HeaderText = "Ngày nhập";
                    dgvPhieuNhap.Columns["NgayNhap"]!.DefaultCellStyle.Format =
                        "dd/MM/yyyy HH:mm";
                }

                if (dgvPhieuNhap.Columns.Contains("TenNCC"))
                    dgvPhieuNhap.Columns["TenNCC"]!.HeaderText = "Nhà cung cấp";

                if (dgvPhieuNhap.Columns.Contains("MaNV"))
                    dgvPhieuNhap.Columns["MaNV"]!.HeaderText = "Mã nhân viên";

                if (dgvPhieuNhap.Columns.Contains("TongTien"))
                {
                    dgvPhieuNhap.Columns["TongTien"]!.HeaderText = "Tổng tiền";
                    dgvPhieuNhap.Columns["TongTien"]!.DefaultCellStyle.Format =
                        "N0";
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

        private void DgvPhieuNhap_SelectionChanged(
            object? sender, EventArgs e)
        {
            HienThiChiTietPhieuNhap();
        }

        private void HienThiChiTietPhieuNhap()
        {
            if (dgvPhieuNhap.CurrentRow == null ||
                dgvPhieuNhap.CurrentRow.IsNewRow)
                return;

            if (!dgvPhieuNhap.Columns.Contains("MaPN") ||
                !dgvPhieuNhap.Columns.Contains("TongTien"))
                return;

            try
            {
                int maPN = Convert.ToInt32(
                    dgvPhieuNhap.CurrentRow.Cells["MaPN"].Value);

                decimal tongTien = Convert.ToDecimal(
                    dgvPhieuNhap.CurrentRow.Cells["TongTien"].Value);

                DataTable dt = bll.LayChiTietPhieuNhap(maPN);

                dgvChiTiet.DataSource = dt;

                if (dgvChiTiet.Columns.Contains("MaSP"))
                    dgvChiTiet.Columns["MaSP"]!.HeaderText = "Mã SP";

                if (dgvChiTiet.Columns.Contains("TenSP"))
                    dgvChiTiet.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";

                if (dgvChiTiet.Columns.Contains("SoLuong"))
                    dgvChiTiet.Columns["SoLuong"]!.HeaderText = "Số lượng";

                if (dgvChiTiet.Columns.Contains("DonGiaNhap"))
                {
                    dgvChiTiet.Columns["DonGiaNhap"]!.HeaderText =
                        "Đơn giá nhập";

                    dgvChiTiet.Columns["DonGiaNhap"]!.DefaultCellStyle.Format =
                        "N0";
                }

                if (dgvChiTiet.Columns.Contains("ThanhTien"))
                {
                    dgvChiTiet.Columns["ThanhTien"]!.HeaderText = "Thành tiền";

                    dgvChiTiet.Columns["ThanhTien"]!.DefaultCellStyle.Format =
                        "N0";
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

        private void BtnTimKiem_Click(object? sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            try
            {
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

                    MessageBox.Show(
                        "Không tìm thấy phiếu nhập phù hợp.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                lblSoPhieu.Text =
                    "Số phiếu tìm thấy: " + dgvPhieuNhap.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

   
        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSachPhieuNhap();
        }

  
        private void BtnDong_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }
    }
}
