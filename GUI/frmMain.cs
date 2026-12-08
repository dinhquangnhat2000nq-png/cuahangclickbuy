
#nullable enable

using System;
using System.Drawing;
using System.Windows.Forms;
using DTO;

namespace GUI
{
    public partial class frmMain : Form
    {
        private Form? activeForm = null;
        private Button? currentButton = null;

        // NÚT DANH SÁCH PHIẾU XUẤT TẠO BẰNG CODE
        private Button btnDanhSachPhieuXuat = new Button();
        private Button btnDanhSachPhieuNhap = new Button();

        public frmMain()
        {
            InitializeComponent();

            // TẠO NÚT DANH SÁCH PHIẾU XUẤT
            TaoNutDanhSachPhieuXuat();
            
        }

        // TẠO NÚT DANH SÁCH PHIẾU XUẤT
        private void TaoNutDanhSachPhieuXuat()
        {
            // Lấy panel đang chứa nút Xuất kho
            Control? menu = btnXuatKho.Parent;

            if (menu == null)
            {
                MessageBox.Show("Không tìm thấy khu vực chứa nút Xuất kho.");
                return;
            }

            btnDanhSachPhieuXuat.Name = "btnDanhSachPhieuXuat";
            btnDanhSachPhieuXuat.Text = "Danh sách phiếu xuất";

            // Sao chép kích thước và giao diện nút Xuất kho
            btnDanhSachPhieuXuat.Size = btnXuatKho.Size;
            btnDanhSachPhieuXuat.Font = btnXuatKho.Font;
            btnDanhSachPhieuXuat.BackColor = btnXuatKho.BackColor;
            btnDanhSachPhieuXuat.ForeColor = btnXuatKho.ForeColor;
            btnDanhSachPhieuXuat.FlatStyle = btnXuatKho.FlatStyle;
            btnDanhSachPhieuXuat.TextAlign = btnXuatKho.TextAlign;
            btnDanhSachPhieuXuat.Cursor = Cursors.Hand;
            btnDanhSachPhieuXuat.Anchor = btnXuatKho.Anchor;

            // Đặt nút mới ngay dưới nút Xuất kho
            int viTriCu = btnXuatKho.Bottom;
            int khoangCach = 5;

            btnDanhSachPhieuXuat.Location = new Point(
                btnXuatKho.Left,
                viTriCu + khoangCach
            );


            // Đẩy các nút bên dưới xuống để không bị chồng lên nhau
            foreach (Control control in menu.Controls)
            {
                if (control != btnXuatKho &&
                    control.Top >= viTriCu - 2)
                {
                    control.Top += btnDanhSachPhieuXuat.Height + khoangCach;
                }
            }

            // Gắn sự kiện Click
            btnDanhSachPhieuXuat.Click +=
                btnDanhSachPhieuXuat_Click;

            // Thêm nút vào menu
            menu.Controls.Add(btnDanhSachPhieuXuat);
            btnDanhSachPhieuXuat.BringToFront();
        }

        // FORM LOAD
        private void frmMain_Load(object? sender, EventArgs e)
        {
            string tenNV = string.IsNullOrEmpty(Session.TenNV)
                ? "Admin" : Session.TenNV;

            string chucVu = string.IsNullOrEmpty(Session.ChucVu)
                ? "Quản lý" : Session.ChucVu;

            lblUserInfo.Text = $"Xin chào: {tenNV} ({chucVu})";

            PhanQuyen(chucVu);
        }

        // PHÂN QUYỀN
        private void PhanQuyen(string chucVu)
        {
            btnNhanVien.Visible = true;
            btnThongKe.Visible = true;
            btnNhaCungCap.Visible = true;
            btnNhapKho.Visible = true;
            btnXuatKho.Visible = true;
            btnDanhSachPhieuXuat.Visible = true;

            if (chucVu.Equals("Nhân viên",
                StringComparison.OrdinalIgnoreCase) ||
                chucVu.Equals("Nhân viên bán hàng",
                StringComparison.OrdinalIgnoreCase))
            {
                btnNhanVien.Visible = false;
                btnThongKe.Visible = false;
                btnNhaCungCap.Visible = false;
            }
            else if (chucVu.Equals("Thủ kho",
                StringComparison.OrdinalIgnoreCase))
            {
                btnNhanVien.Visible = false;
                btnThongKe.Visible = false;
            }
        }

        // ĐỔI MÀU NÚT ĐƯỢC CHỌN
        private void ActivateButton(object? btnSender, string title)
        {
            if (btnSender is Button button)
            {
                if (currentButton != button)
                {
                    if (currentButton != null)
                    {
                        currentButton.BackColor =
                            Color.FromArgb(34, 36, 42);
                    }

                    currentButton = button;
                    currentButton.BackColor =
                        Color.FromArgb(204, 16, 22);
                }

                lblHeaderTitle.Text = title.ToUpper();
            }
        }

        // MỞ FORM CON TRONG PANEL
        private void OpenChildForm(
            Form childForm,
            object? btnSender,
            string title)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
                activeForm = null;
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

        // QUẢN LÝ SẢN PHẨM
        private void btnSanPham_Click(object? sender, EventArgs e)
        {
            OpenChildForm(
                new frmSanPham(),
                sender,
                "Quản lý Sản phẩm");
        }

        // QUẢN LÝ NHẬP KHO
        private void btnNhapKho_Click(object? sender, EventArgs e)
        {
            OpenChildForm(
                new FrmPhieuNhap(),
                sender,
                "Quản lý Nhập kho");
        }

        // QUẢN LÝ XUẤT KHO
        private void btnXuatKho_Click(object? sender, EventArgs e)
        {
            OpenChildForm(
                new FrmPhieuXuat(),
                sender,
                "Quản lý Xuất kho");
        }

        // DANH SÁCH PHIẾU XUẤT
        private void btnDanhSachPhieuXuat_Click(
            object? sender, EventArgs e)
        {
            OpenChildForm(
                new FrmDanhSachPhieuXuat(),
                sender,
                "Danh sách phiếu xuất");
        }

        // QUẢN LÝ KHÁCH HÀNG
        private void btnKhachHang_Click(object? sender, EventArgs e)
        {
            OpenChildForm(
                new frmKhachHang(),
                sender,
                "Quản lý Khách hàng");
        }

        // QUẢN LÝ NHÀ CUNG CẤP
        private void btnNhaCungCap_Click(object? sender, EventArgs e)
        {
            OpenChildForm(
                new frmNhaCungCap(),
                sender,
                "Quản lý Nhà cung cấp");
        }

        // QUẢN LÝ NHÂN VIÊN
        private void btnNhanVien_Click(object? sender, EventArgs e)
        {
            OpenChildForm(
                new frmNhanVien(),
                sender,
                "Quản lý Nhân viên");
        }
        // BÁO CÁO VÀ THỐNG KÊ
        private void btnThongKe_Click(object? sender, EventArgs e)
        {
            OpenChildForm(
                new FrmThongKe(),
                sender,
                "Báo cáo & Thống kê");
        
        }

        // ĐĂNG XUẤT
        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có muốn đăng xuất khỏi hệ thống?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (activeForm != null)
                {
                    activeForm.Close();
                    activeForm.Dispose();
                    activeForm = null;
                }

                Session.Clear();
                Close();
            }
        }
    }
}
