namespace GUI
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnDangXuat = new Button();
            btnThongKe = new Button();
            btnNhanVien = new Button();
            btnNhaCungCap = new Button();
            btnKhachHang = new Button();
            btnXuatKho = new Button();
            btnNhapKho = new Button();
            btnSanPham = new Button();
            pnlLogo = new Panel();
            label2 = new Label();
            label1 = new Label();
            pnlHeader = new Panel();
            lblUserInfo = new Label();
            lblHeaderTitle = new Label();
            pnlDesktop = new Panel();
            label3 = new Label();
            pnlSidebar.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlDesktop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(34, 36, 42);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(btnThongKe);
            pnlSidebar.Controls.Add(btnNhanVien);
            pnlSidebar.Controls.Add(btnNhaCungCap);
            pnlSidebar.Controls.Add(btnKhachHang);
            pnlSidebar.Controls.Add(btnXuatKho);
            pnlSidebar.Controls.Add(btnNhapKho);
            pnlSidebar.Controls.Add(btnSanPham);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(230, 603);
            pnlSidebar.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(52, 55, 64);
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.FromArgb(255, 128, 128);
            btnDangXuat.Location = new Point(0, 551);
            btnDangXuat.Margin = new Padding(0);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Padding = new Padding(20, 0, 0, 0);
            btnDangXuat.Size = new Size(230, 52);
            btnDangXuat.TabIndex = 9;
            btnDangXuat.Text = "        Đăng Xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Dock = DockStyle.Top;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(0, 397);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Padding = new Padding(20, 0, 0, 0);
            btnThongKe.Size = new Size(230, 52);
            btnThongKe.TabIndex = 8;
            btnThongKe.Text = "Báo cáo và Thống kê";
            btnThongKe.TextAlign = ContentAlignment.MiddleLeft;
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.Dock = DockStyle.Top;
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Location = new Point(0, 345);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Padding = new Padding(20, 0, 0, 0);
            btnNhanVien.Size = new Size(230, 52);
            btnNhanVien.TabIndex = 7;
            btnNhanVien.Text = "Quản lý Nhân viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnNhaCungCap
            // 
            btnNhaCungCap.Dock = DockStyle.Top;
            btnNhaCungCap.FlatAppearance.BorderSize = 0;
            btnNhaCungCap.FlatStyle = FlatStyle.Flat;
            btnNhaCungCap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNhaCungCap.ForeColor = Color.White;
            btnNhaCungCap.Location = new Point(0, 293);
            btnNhaCungCap.Name = "btnNhaCungCap";
            btnNhaCungCap.Padding = new Padding(20, 0, 0, 0);
            btnNhaCungCap.Size = new Size(230, 52);
            btnNhaCungCap.TabIndex = 6;
            btnNhaCungCap.Text = "Nhà cung cấp";
            btnNhaCungCap.TextAlign = ContentAlignment.MiddleLeft;
            btnNhaCungCap.UseVisualStyleBackColor = true;
            btnNhaCungCap.Click += btnNhaCungCap_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.Dock = DockStyle.Top;
            btnKhachHang.FlatAppearance.BorderSize = 0;
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKhachHang.ForeColor = Color.White;
            btnKhachHang.Location = new Point(0, 241);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Padding = new Padding(20, 0, 0, 0);
            btnKhachHang.Size = new Size(230, 52);
            btnKhachHang.TabIndex = 5;
            btnKhachHang.Text = "Quản lý Khách hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.UseVisualStyleBackColor = true;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnXuatKho
            // 
            btnXuatKho.Dock = DockStyle.Top;
            btnXuatKho.FlatAppearance.BorderSize = 0;
            btnXuatKho.FlatStyle = FlatStyle.Flat;
            btnXuatKho.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnXuatKho.ForeColor = Color.White;
            btnXuatKho.Location = new Point(0, 189);
            btnXuatKho.Name = "btnXuatKho";
            btnXuatKho.Padding = new Padding(20, 0, 0, 0);
            btnXuatKho.Size = new Size(230, 52);
            btnXuatKho.TabIndex = 4;
            btnXuatKho.Text = "Quản lý Xuất kho";
            btnXuatKho.TextAlign = ContentAlignment.MiddleLeft;
            btnXuatKho.UseVisualStyleBackColor = true;
            btnXuatKho.Click += btnXuatKho_Click;
            // 
            // btnNhapKho
            // 
            btnNhapKho.Dock = DockStyle.Top;
            btnNhapKho.FlatAppearance.BorderSize = 0;
            btnNhapKho.FlatStyle = FlatStyle.Flat;
            btnNhapKho.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNhapKho.ForeColor = Color.White;
            btnNhapKho.Location = new Point(0, 137);
            btnNhapKho.Name = "btnNhapKho";
            btnNhapKho.Padding = new Padding(20, 0, 0, 0);
            btnNhapKho.Size = new Size(230, 52);
            btnNhapKho.TabIndex = 3;
            btnNhapKho.Text = "Quản lý Nhập kho";
            btnNhapKho.TextAlign = ContentAlignment.MiddleLeft;
            btnNhapKho.UseVisualStyleBackColor = true;
            btnNhapKho.Click += btnNhapKho_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.Dock = DockStyle.Top;
            btnSanPham.FlatAppearance.BorderSize = 0;
            btnSanPham.FlatStyle = FlatStyle.Flat;
            btnSanPham.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSanPham.ForeColor = Color.White;
            btnSanPham.Location = new Point(0, 85);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Padding = new Padding(20, 0, 0, 0);
            btnSanPham.Size = new Size(230, 52);
            btnSanPham.TabIndex = 2;
            btnSanPham.Text = "Quản lý Sản phẩm";
            btnSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.BackColor = Color.FromArgb(204, 16, 22);
            pnlLogo.Controls.Add(label2);
            pnlLogo.Controls.Add(label1);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(230, 85);
            pnlLogo.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.ForeColor = Color.White;
            label2.Location = new Point(28, 47);
            label2.Name = "label2";
            label2.Size = new Size(173, 23);
            label2.TabIndex = 1;
            label2.Text = "QUẢN LÝ KHO HÀNG";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.ForeColor = Color.White;
            label1.Location = new Point(37, 9);
            label1.Name = "label1";
            label1.Size = new Size(147, 38);
            label1.TabIndex = 0;
            label1.Text = "CLICKBUY";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(230, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(952, 60);
            pnlHeader.TabIndex = 1;
            // 
            // lblUserInfo
            // 
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.AutoSize = true;
            lblUserInfo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblUserInfo.ForeColor = Color.FromArgb(64, 64, 64);
            lblUserInfo.Location = new Point(772, 19);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(168, 23);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Xin chào: Nhân viên";
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblHeaderTitle.ForeColor = Color.FromArgb(204, 16, 22);
            lblHeaderTitle.Location = new Point(20, 17);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(271, 31);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "TRANG CHỦ HỆ THỐNG";
            // 
            // pnlDesktop
            // 
            pnlDesktop.BackColor = Color.FromArgb(244, 246, 249);
            pnlDesktop.Controls.Add(label3);
            pnlDesktop.Dock = DockStyle.Fill;
            pnlDesktop.Location = new Point(230, 60);
            pnlDesktop.Name = "pnlDesktop";
            pnlDesktop.Size = new Size(952, 543);
            pnlDesktop.TabIndex = 2;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label3.ForeColor = Color.Gray;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(952, 543);
            label3.TabIndex = 0;
            label3.Text = "CHÀO MỪNG ĐẾN VỚI PHẦN MỀM QUẢN LÝ KHO CLICKBUY";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 603);
            Controls.Add(pnlDesktop);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Name = "frmMain";
            Text = "Hệ thống Quản lý Kho Clickbuy";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            pnlSidebar.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDesktop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlLogo;
        private Label label2;
        private Label label1;
        private Button btnXuatKho;
        private Button btnNhapKho;
        private Button btnSanPham;
        private Button btnDangXuat;
        private Button btnThongKe;
        private Button btnNhanVien;
        private Button btnNhaCungCap;
        private Button btnKhachHang;
        private Panel pnlHeader;
        private Label lblUserInfo;
        private Label lblHeaderTitle;
        private Panel pnlDesktop;
        private Label label3;
    }
}