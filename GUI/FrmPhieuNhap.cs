
#nullable enable

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmPhieuNhap : Form
    {
        private readonly PhieuNhapBLL bll = new PhieuNhapBLL();

        private DataTable chiTiet = new DataTable();

        private ComboBox cboNCC = null!;
        private ComboBox cboSanPham = null!;
        private DateTimePicker dtpNgayNhap = null!;
        private TextBox txtMaNV = null!;
        private TextBox txtSoLuong = null!;
        private TextBox txtDonGia = null!;
        private DataGridView dgvChiTiet = null!;
        private Label lblTongTien = null!;

        private Button btnThemSP = null!;
        private Button btnXoaSP = null!;
        private Button btnLuu = null!;
        private Button btnLamMoi = null!;

        public FrmPhieuNhap()
        {
          

            TaoGiaoDien();
            TaoBangChiTiet();
            TaiDuLieu();
        }

        // ==============================
        // TẠO GIAO DIỆN
        // ==============================

        private void TaoGiaoDien()
        {
            Text = "QUẢN LÝ NHẬP KHO";
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            Label lblTieuDe = new Label
            {
                Text = "QUẢN LÝ NHẬP KHO",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(350, 20),
                Size = new Size(400, 40)
            };

            Controls.Add(lblTieuDe);

            // Thông tin phiếu nhập
            GroupBox gbThongTin = new GroupBox
            {
                Text = "Thông tin phiếu nhập",
                Location = new Point(25, 80),
                Size = new Size(980, 130),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            Controls.Add(gbThongTin);

            gbThongTin.Controls.Add(TaoLabel("Nhà cung cấp:", 20, 35));

            cboNCC = new ComboBox
            {
                Location = new Point(145, 32),
                Size = new Size(280, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            gbThongTin.Controls.Add(cboNCC);

            gbThongTin.Controls.Add(TaoLabel("Ngày nhập:", 520, 35));

            dtpNgayNhap = new DateTimePicker
            {
                Location = new Point(640, 32),
                Size = new Size(250, 28),
                Format = DateTimePickerFormat.Short
            };

            gbThongTin.Controls.Add(dtpNgayNhap);

            gbThongTin.Controls.Add(TaoLabel("Mã nhân viên:", 20, 80));

            txtMaNV = new TextBox
            {
                Location = new Point(145, 77),
                Size = new Size(150, 28),
                ReadOnly = true
            };

            gbThongTin.Controls.Add(txtMaNV);

            // Thêm sản phẩm
            GroupBox gbSanPham = new GroupBox
            {
                Text = "Thêm sản phẩm nhập",
                Location = new Point(25, 225),
                Size = new Size(980, 145),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            Controls.Add(gbSanPham);

            gbSanPham.Controls.Add(TaoLabel("Sản phẩm:", 20, 35));

            cboSanPham = new ComboBox
            {
                Location = new Point(145, 32),
                Size = new Size(350, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            gbSanPham.Controls.Add(cboSanPham);

            gbSanPham.Controls.Add(TaoLabel("Số lượng:", 520, 35));

            txtSoLuong = new TextBox
            {
                Location = new Point(620, 32),
                Size = new Size(120, 28)
            };

            gbSanPham.Controls.Add(txtSoLuong);

            gbSanPham.Controls.Add(TaoLabel("Đơn giá:", 20, 85));

            txtDonGia = new TextBox
            {
                Location = new Point(145, 82),
                Size = new Size(180, 28)
            };

            gbSanPham.Controls.Add(txtDonGia);

            btnThemSP = TaoButton("Thêm sản phẩm", 380, 78, 160);
            btnThemSP.Click += btnThemSP_Click;
            gbSanPham.Controls.Add(btnThemSP);

            btnXoaSP = TaoButton("Xóa sản phẩm", 560, 78, 150);
            btnXoaSP.Click += btnXoaSP_Click;
            gbSanPham.Controls.Add(btnXoaSP);

            // Bảng chi tiết
            Label lblChiTiet = new Label
            {
                Text = "CHI TIẾT PHIẾU NHẬP",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(25, 385),
                Size = new Size(300, 30)
            };

            Controls.Add(lblChiTiet);

            dgvChiTiet = new DataGridView
            {
                Location = new Point(25, 420),
                Size = new Size(980, 150),
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            Controls.Add(dgvChiTiet);

            // Tổng tiền
            lblTongTien = new Label
            {
                Text = "Tổng tiền: 0 VNĐ",
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                Location = new Point(650, 585),
                Size = new Size(350, 30),
                TextAlign = ContentAlignment.MiddleRight
            };

            Controls.Add(lblTongTien);

            // Nút lưu
            btnLuu = TaoButton("LƯU PHIẾU NHẬP", 600, 625, 180);
            btnLuu.BackColor = Color.LightGreen;
            btnLuu.Click += btnLuu_Click;
            Controls.Add(btnLuu);

            // Nút làm mới
            btnLamMoi = TaoButton("LÀM MỚI", 800, 625, 150);
            btnLamMoi.Click += btnLamMoi_Click;
            Controls.Add(btnLamMoi);
        }

        private Label TaoLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(120, 25),
                Font = new Font("Arial", 9)
            };
        }

        private Button TaoButton(
            string text,
            int x,
            int y,
            int width)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 35),
                Font = new Font("Arial", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        // ==============================
        // TẠO BẢNG CHI TIẾT
        // ==============================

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

        // ==============================
        // TẢI DỮ LIỆU
        // ==============================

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

                // Mã nhân viên tạm thời để chạy thử.
                // Sau khi tích hợp đăng nhập sẽ thay bằng Session.MaNV.
                txtMaNV.Text = "1";

                if (cboSanPham.SelectedItem is DataRowView row)
                {
                    txtDonGia.Text =
                        Convert.ToDecimal(row["GiaNhap"]).ToString("0.##");
                }

                cboSanPham.SelectedIndexChanged +=
                    cboSanPham_SelectedIndexChanged;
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
            object? sender,
            EventArgs e)
        {
            if (cboSanPham.SelectedItem is DataRowView row)
            {
                txtDonGia.Text =
                    Convert.ToDecimal(row["GiaNhap"]).ToString("0.##");
            }
        }

        // ==============================
        // THÊM SẢN PHẨM
        // ==============================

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
                MessageBox.Show(
                    "Số lượng phải là số nguyên lớn hơn 0.");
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

        // ==============================
        // XÓA SẢN PHẨM
        // ==============================

        private void btnXoaSP_Click(object? sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm cần xóa.");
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

        // ==============================
        // TÍNH TỔNG TIỀN
        // ==============================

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

        // ==============================
        // LƯU PHIẾU NHẬP
        // ==============================

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (cboNCC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp.");
                return;
            }

            if (chiTiet.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Chưa có sản phẩm trong phiếu nhập.");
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

        // ==============================
        // LÀM MỚI
        // ==============================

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
    }
}
