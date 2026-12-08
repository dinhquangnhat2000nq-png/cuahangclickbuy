
#nullable enable

namespace GUI
{
    partial class FrmDanhSachPhieuXuat
    {
        private System.ComponentModel.IContainer? components = null;

        private System.Windows.Forms.Label lblTieuDe = null!;
        private System.Windows.Forms.Label lblTimKiem = null!;
        private System.Windows.Forms.Label lblDanhSach = null!;
        private System.Windows.Forms.Label lblChiTiet = null!;
        private System.Windows.Forms.Label lblTong = null!;

        private System.Windows.Forms.TextBox txtTimKiem = null!;

        private System.Windows.Forms.DataGridView dgvPhieuXuat = null!;
        private System.Windows.Forms.DataGridView dgvChiTiet = null!;

        private System.Windows.Forms.Label lblTongTien = null!;
        private System.Windows.Forms.Label lblSoPhieu = null!;

        private System.Windows.Forms.Button btnTimKiem = null!;
        private System.Windows.Forms.Button btnLamMoi = null!;
        private System.Windows.Forms.Button btnDong = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblTimKiem = new Label();
            lblDanhSach = new Label();
            lblChiTiet = new Label();
            lblTong = new Label();
            txtTimKiem = new TextBox();
            dgvPhieuXuat = new DataGridView();
            dgvChiTiet = new DataGridView();
            lblTongTien = new Label();
            lblSoPhieu = new Label();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            
            lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.DarkRed;
            lblTieuDe.Location = new Point(264, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(500, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "LỊCH SỬ XUẤT KHO";
            
            lblTimKiem.Location = new Point(30, 80);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(100, 30);
            lblTimKiem.TabIndex = 1;
            lblTimKiem.Text = "Tìm kiếm:";
            
            lblDanhSach.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDanhSach.Location = new Point(30, 125);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(350, 30);
            lblDanhSach.TabIndex = 5;
            lblDanhSach.Text = "DANH SÁCH PHIẾU XUẤT";
            
            lblChiTiet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChiTiet.Location = new Point(30, 400);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Size = new Size(400, 30);
            lblChiTiet.TabIndex = 7;
            lblChiTiet.Text = "CHI TIẾT SẢN PHẨM ĐÃ XUẤT";
            
            lblTong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTong.Location = new Point(650, 635);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(160, 30);
            lblTong.TabIndex = 10;
            lblTong.Text = "Tổng tiền phiếu:";
           
            txtTimKiem.Location = new Point(130, 77);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(300, 34);
            txtTimKiem.TabIndex = 2;
            
            dgvPhieuXuat.AllowUserToAddRows = false;
            dgvPhieuXuat.AllowUserToDeleteRows = false;
            dgvPhieuXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuXuat.ColumnHeadersHeight = 34;
            dgvPhieuXuat.Location = new Point(30, 160);
            dgvPhieuXuat.MultiSelect = false;
            dgvPhieuXuat.Name = "dgvPhieuXuat";
            dgvPhieuXuat.ReadOnly = true;
            dgvPhieuXuat.RowHeadersVisible = false;
            dgvPhieuXuat.RowHeadersWidth = 62;
            dgvPhieuXuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuXuat.Size = new Size(1020, 220);
            dgvPhieuXuat.TabIndex = 6;
            dgvPhieuXuat.SelectionChanged += DgvPhieuXuat_SelectionChanged;
           
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersHeight = 34;
            dgvChiTiet.Location = new Point(30, 435);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 62;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(1020, 180);
            dgvChiTiet.TabIndex = 8;
            
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.DarkRed;
            lblTongTien.Location = new Point(810, 635);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(240, 30);
            lblTongTien.TabIndex = 11;
            lblTongTien.Text = "0 VNĐ";
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
             
            lblSoPhieu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSoPhieu.Location = new Point(30, 635);
            lblSoPhieu.Name = "lblSoPhieu";
            lblSoPhieu.Size = new Size(350, 30);
            lblSoPhieu.TabIndex = 9;
            lblSoPhieu.Text = "Tổng số phiếu xuất: 0";
            
            btnTimKiem.Location = new Point(450, 75);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(110, 35);
            btnTimKiem.TabIndex = 3;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += BtnTimKiem_Click;
           
            btnLamMoi.Location = new Point(575, 75);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 35);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += BtnLamMoi_Click;
            
            btnDong.Location = new Point(900, 675);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(150, 35);
            btnDong.TabIndex = 12;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += BtnDong_Click;
           
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1078, 726);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(lblDanhSach);
            Controls.Add(dgvPhieuXuat);
            Controls.Add(lblChiTiet);
            Controls.Add(dgvChiTiet);
            Controls.Add(lblSoPhieu);
            Controls.Add(lblTong);
            Controls.Add(lblTongTien);
            Controls.Add(btnDong);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(950, 650);
            Name = "FrmDanhSachPhieuXuat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DANH SÁCH PHIẾU XUẤT KHO";
            ((System.ComponentModel.ISupportInitialize)dgvPhieuXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
