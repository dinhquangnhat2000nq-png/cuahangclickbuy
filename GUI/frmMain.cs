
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

        // Hai nút danh sách phiếu
        private Button btnDanhSachPhieuXuat = new Button();
        private Button btnDanhSachPhieuNhap = new Button();

        public frmMain()
        {
            InitializeComponent();

            // Tạo hai nút danh sách phiếu
            TaoHaiNutDanhSachPhieu();
        }

        // TẠO HAI NÚT DANH SÁCH PHIẾU
        private void TaoHaiNutDanhSachPhieu()
        {
            Control? menu = btnXuatKho.Parent;

            if (menu == null)
            {
                MessageBox.Show("Không tìm thấy khu vực chứa nút Xuất kho.");
                return;
            }

            int khoangCach = 5;

            // Sao chép giao diện từ nút Xuất kho
            SaoChepGiaoDienNut(btnDanhSachPhieuXuat);
            SaoChepGiaoDienNut(btnDanhSachPhieuNhap);

            // Thiết lập nút danh sách phiếu xuất
            btnDanhSachPhieuXuat.Name = "btnDanhSachPhieuXuat";
            btnDanhSachPhieuXuat.Text = "Danh sách phiếu xuất";

            // Thiết lập nút danh sách phiếu nhập
            btnDanhSachPhieuNhap.Name = "btnDanhSachPhieuNhap";
            btnDanhSachPhieuNhap.Text = "Danh sách phiếu nhập";

            // Vị trí nút đầu tiên
            int viTriCu = btnXuatKho.Bottom;

            btnDanhSachPhieuXuat.Location = new Point(
                btnXuatKho.Left,
                viTriCu + khoangCach
            );

            // Vị trí nút thứ hai
            btnDanhSachPhieuNhap.Location = new Point(
                btnXuatKho.Left,
                btnDanhSachPhieuXuat.Bottom + khoangCach
            );

            // Đẩy các nút bên dưới xuống
            int tongKhoangCach =
                btnDanhSachPhieuXuat.Height +
                btnDanhSachPhieuNhap.Height +
                khoangCach * 2;

            foreach (Control control in menu.Controls)
            {
                if (control != btnXuatKho &&
                    control.Top >= viTriCu - 2)
                {
                    control.Top += tongKhoangCach;
                }
            }

            // Gắn sự kiện Click
            btnDanhSachPhieuXuat.Click += btnDanhSachPhieuXuat_Click;
            btnDanhSachPhieuNhap.Click += btnDanhSachPhieuNhap_Click;

            // Thêm hai nút vào menu
            menu.Controls.Add(btnDanhSachPhieuXuat);
            menu.Controls.Add(btnDanhSachPhieuNhap);

            btnDanhSachPhieuXuat.BringToFront();
            btnDanhSachPhieuNhap.BringToFront();
        }

        // SAO CHÉP GIAO DIỆN NÚT XUẤT KHO
        private void SaoChepGiaoDienNut(Button button)
        {
            button.Size = btnXuatKho.Size;
            button.Font = btnXuatKho.Font;
            button.BackColor = btnXuatKho.BackColor;
            button.ForeColor = btnXuatKho.ForeColor;
            button.FlatStyle = btnXuatKho.FlatStyle;
            button.TextAlign = btnXuatKho.TextAlign;
            button.Cursor = Cursors.Hand;
            button.Anchor = btnXuatKho.Anchor;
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
            btnDanhSachPhieuNhap.Visible = true;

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

        // DANH SÁCH PHIẾU NHẬP
        private void btnDanhSachPhieuNhap_Click(
            object? sender, EventArgs e)
        {
            OpenChildForm(
                new FrmDanhSachPhieuNhap(),
                sender,
                "Danh sách phiếu nhập");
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
