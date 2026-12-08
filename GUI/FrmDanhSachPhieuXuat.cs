
using System;
using System.Data;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class FrmDanhSachPhieuXuat : Form
    {
        private readonly PhieuXuatBLL bll = new PhieuXuatBLL();
        private DataTable dtPhieuXuat = new DataTable();

        public FrmDanhSachPhieuXuat()
        {
            InitializeComponent();

         
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            TaiDanhSachPhieuXuat();
        }

        private void TaiDanhSachPhieuXuat()
        {
            try
            {
                dtPhieuXuat = bll.LayDanhSachPhieuXuat();

                dgvPhieuXuat.DataSource = dtPhieuXuat;

                if (dgvPhieuXuat.Columns.Contains("MaPX"))
                    dgvPhieuXuat.Columns["MaPX"]!.HeaderText = "Mã phiếu";

                if (dgvPhieuXuat.Columns.Contains("NgayXuat"))
                {
                    dgvPhieuXuat.Columns["NgayXuat"]!.HeaderText = "Ngày xuất";
                    dgvPhieuXuat.Columns["NgayXuat"]!.DefaultCellStyle.Format =
                        "dd/MM/yyyy HH:mm";
                }

                if (dgvPhieuXuat.Columns.Contains("KhachNhan"))
                    dgvPhieuXuat.Columns["KhachNhan"]!.HeaderText = "Khách nhận";

                if (dgvPhieuXuat.Columns.Contains("MaNV"))
                    dgvPhieuXuat.Columns["MaNV"]!.HeaderText = "Mã nhân viên";

                if (dgvPhieuXuat.Columns.Contains("TongTien"))
                {
                    dgvPhieuXuat.Columns["TongTien"]!.HeaderText = "Tổng tiền";
                    dgvPhieuXuat.Columns["TongTien"]!.DefaultCellStyle.Format =
                        "N0";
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

        private void DgvPhieuXuat_SelectionChanged(
            object? sender, EventArgs e)
        {
            HienThiChiTietPhieuXuat();
        }

        private void HienThiChiTietPhieuXuat()
        {
            if (dgvPhieuXuat.CurrentRow == null ||
                dgvPhieuXuat.CurrentRow.IsNewRow)
                return;

            if (!dgvPhieuXuat.Columns.Contains("MaPX") ||
                !dgvPhieuXuat.Columns.Contains("TongTien"))
                return;

            try
            {
                int maPX = Convert.ToInt32(
                    dgvPhieuXuat.CurrentRow.Cells["MaPX"].Value);

                decimal tongTien = Convert.ToDecimal(
                    dgvPhieuXuat.CurrentRow.Cells["TongTien"].Value);

                DataTable dt = bll.LayChiTietPhieuXuat(maPX);

                dgvChiTiet.DataSource = dt;

                if (dgvChiTiet.Columns.Contains("MaSP"))
                    dgvChiTiet.Columns["MaSP"]!.HeaderText = "Mã SP";

                if (dgvChiTiet.Columns.Contains("TenSP"))
                    dgvChiTiet.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";

                if (dgvChiTiet.Columns.Contains("SoLuong"))
                    dgvChiTiet.Columns["SoLuong"]!.HeaderText = "Số lượng";

                if (dgvChiTiet.Columns.Contains("DonGiaXuat"))
                {
                    dgvChiTiet.Columns["DonGiaXuat"]!.HeaderText =
                        "Đơn giá xuất";

                    dgvChiTiet.Columns["DonGiaXuat"]!.DefaultCellStyle.Format =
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
                    "Không tải được chi tiết phiếu xuất: " + ex.Message,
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

                    MessageBox.Show(
                        "Không tìm thấy phiếu xuất phù hợp.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                lblSoPhieu.Text =
                    "Số phiếu tìm thấy: " + dgvPhieuXuat.Rows.Count;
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
            TaiDanhSachPhieuXuat();
        }

        private void BtnDong_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
