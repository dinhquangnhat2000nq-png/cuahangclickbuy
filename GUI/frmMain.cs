using System;
using System.Drawing;
using System.Windows.Forms;
using DTO;

namespace GUI
{
    public partial class frmMain : Form
    {
        private Form activeForm = null;
        private Button currentButton = null;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            
            string tenNV = string.IsNullOrEmpty(Session.TenNV) ? "Admin" : Session.TenNV;
            string chucVu = string.IsNullOrEmpty(Session.ChucVu) ? "Quản lý" : Session.ChucVu;
            lblUserInfo.Text = $"Xin chào: {tenNV} ({chucVu})";

            
            PhanQuyen(chucVu);
        }

        private void PhanQuyen(string chucVu)
        {
            btnNhanVien.Visible = true;
            btnThongKe.Visible = true;
            btnNhaCungCap.Visible = true;
            btnNhapKho.Visible = true;
            btnXuatKho.Visible = true;

            if (chucVu.Equals("Nhân viên", StringComparison.OrdinalIgnoreCase) ||
                chucVu.Equals("Nhân viên bán hàng", StringComparison.OrdinalIgnoreCase))
            {
                btnNhanVien.Visible = false;
                btnThongKe.Visible = false;
                btnNhaCungCap.Visible = false;
            }
            else if (chucVu.Equals("Thủ kho", StringComparison.OrdinalIgnoreCase))
            {
                btnNhanVien.Visible = false;
                btnThongKe.Visible = false;
            }
        }

        
        private void ActivateButton(object btnSender, string title)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    if (currentButton != null)
                    {
                        currentButton.BackColor = Color.FromArgb(34, 36, 42);
                    }
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = Color.FromArgb(204, 16, 22);
                    lblHeaderTitle.Text = title.ToUpper();
                }
            }
        }

        
        private void OpenChildForm(Form childForm, object btnSender, string title)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            ActivateButton(btnSender, title);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlDesktop.Controls.Clear();
            pnlDesktop.Controls.Add(childForm);
            pnlDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, "Quản lý Sản phẩm");
            // OpenChildForm(new frmSanPham(), sender, "Quản lý Sản phẩm");
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, "Quản lý Nhập kho");
            // OpenChildForm(new frmNhapKho(), sender, "Quản lý Nhập kho");
        }

        private void btnXuatKho_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, "Quản lý Xuất kho");
            // OpenChildForm(new frmXuatKho(), sender, "Quản lý Xuất kho");
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, "Quản lý Khách hàng");
            // OpenChildForm(new frmKhachHang(), sender, "Quản lý Khách hàng");
        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, "Quản lý Nhà cung cấp");
            // OpenChildForm(new frmNhaCungCap(), sender, "Quản lý Nhà cung cấp");
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            // Bỏ dấu // ở dòng dưới nếu bạn đã tạo xong frmNhanVien
            ActivateButton(sender, "Quản lý Nhân viên");
            OpenChildForm(new frmNhanVien(), sender, "Quản lý Nhân viên");
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, "Báo cáo & Thống kê");
            // OpenChildForm(new frmThongKe(), sender, "Báo cáo & Thống kê");
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất khỏi hệ thống?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Session.Clear();
                this.Close();
            }
        }
    }
}