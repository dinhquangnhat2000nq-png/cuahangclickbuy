
#nullable enable

using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmPhieuNhap : Form
    {
        private readonly PhieuNhapBLL bll = new PhieuNhapBLL();
        private DataTable chiTiet = new DataTable();

        public FrmPhieuNhap()
        {
            InitializeComponent();

            TaoBangChiTiet();
            TaiDuLieu();
        }



        private void TaoBangChiTiet()
        {
            chiTiet = new DataTable();

            chiTiet.Columns.Add("MaSP", typeof(int));
            chiTiet.Columns.Add("TenSP", typeof(string));
            chiTiet.Columns.Add("SoLuong", typeof(int));
            chiTiet.Columns.Add("DonGiaNhap", typeof(decimal));
            chiTiet.Columns.Add("ThanhTien", typeof(decimal));

            dgvChiTiet.DataSource = chiTiet;
        }


        private void TaiDuLieu()
        {
            try
            {
                DataTable dtNCC = bll.LayDanhSachNCC();
                DataTable dtSP = bll.LayDanhSachSanPham();

                cboNCC.DataSource = dtNCC;
                cboNCC.DisplayMember = "TenNCC";
                cboNCC.ValueMember = "MaNCC";

                cboSanPham.DataSource = dtSP;
                cboSanPham.DisplayMember = "TenSP";
                cboSanPham.ValueMember = "MaSP";

                txtMaNV.Text = "1";

                if (cboSanPham.SelectedItem is DataRowView row)
                {
                    txtDonGia.Text =
                        Convert.ToDecimal(row["GiaNhap"]).ToString("0.##");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không tải được dữ liệu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cboSanPham_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is DataRowView row)
            {
                txtDonGia.Text =
                    Convert.ToDecimal(row["GiaNhap"]).ToString("0.##");
            }
        }



        private void btnThemSP_Click(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is not DataRowView sp)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.");
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong)
                || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0.");
                txtSoLuong.Focus();
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia)
                || donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ.");
                txtDonGia.Focus();
                return;
            }

            int maSP = Convert.ToInt32(sp["MaSP"]);
            string tenSP = Convert.ToString(sp["TenSP"]) ?? "";

            DataRow? dongCu = null;

            foreach (DataRow row in chiTiet.Rows)
            {
                if (Convert.ToInt32(row["MaSP"]) == maSP)
                {
                    dongCu = row;
                    break;
                }
            }

            if (dongCu != null)
            {
                int soLuongMoi =
                    Convert.ToInt32(dongCu["SoLuong"]) + soLuong;

                dongCu["SoLuong"] = soLuongMoi;
                dongCu["DonGiaNhap"] = donGia;
                dongCu["ThanhTien"] = soLuongMoi * donGia;
            }
            else
            {
                chiTiet.Rows.Add(
                    maSP,
                    tenSP,
                    soLuong,
                    donGia,
                    soLuong * donGia);
            }

            TinhTongTien();
            txtSoLuong.Clear();
            txtSoLuong.Focus();
        }


        private void btnXoaSP_Click(object? sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.");
                return;
            }

            if (dgvChiTiet.CurrentRow.IsNewRow)
                return;

            int index = dgvChiTiet.CurrentRow.Index;

            if (index >= 0 && index < chiTiet.Rows.Count)
            {
                chiTiet.Rows.RemoveAt(index);
                TinhTongTien();
            }
        }



        private decimal TinhTongTien()
        {
            decimal tong = 0;

            foreach (DataRow row in chiTiet.Rows)
            {
                tong += Convert.ToDecimal(row["ThanhTien"]);
            }

            lblTongTien.Text =
                "Tổng tiền: " + tong.ToString("N0") + " VNĐ";

            return tong;
        }



        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (cboNCC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp.");
                return;
            }

            if (chiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm trong phiếu nhập.");
                return;
            }

            if (!int.TryParse(txtMaNV.Text, out int maNV)
                || maNV <= 0)
            {
                MessageBox.Show("Mã nhân viên không hợp lệ.");
                return;
            }

            try
            {
                PhieuNhapDTO pn = new PhieuNhapDTO
                {
                    MaNCC = Convert.ToInt32(cboNCC.SelectedValue),
                    MaNV = maNV,
                    NgayNhap = dtpNgayNhap.Value,
                    TongTien = TinhTongTien()
                };

                string ketQua = bll.ThemPhieuNhap(pn, chiTiet);

                if (ketQua == "OK")
                {
                    MessageBox.Show(
                        "Lưu phiếu nhập thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    chiTiet.Clear();
                    TinhTongTien();
                }
                else
                {
                    MessageBox.Show(
                        ketQua,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi lưu phiếu nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            chiTiet.Clear();

            dtpNgayNhap.Value = DateTime.Now;
            txtSoLuong.Clear();

            if (cboNCC.Items.Count > 0)
                cboNCC.SelectedIndex = 0;

            if (cboSanPham.Items.Count > 0)
                cboSanPham.SelectedIndex = 0;

            TinhTongTien();
        }

        private void FrmPhieuNhap_Load(object sender, EventArgs e)
        {

        }
    }
}
