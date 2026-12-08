
#nullable enable

namespace GUI
{
    partial class FrmPhieuXuat
    {
        private System.ComponentModel.IContainer? components = null;

        private System.Windows.Forms.Label lblTieuDe = null!;
        private System.Windows.Forms.Label lblSanPham = null!;
        private System.Windows.Forms.Label lblSoLuong = null!;
        private System.Windows.Forms.Label lblTonKho = null!;
        private System.Windows.Forms.Label lblDonGia = null!;
        private System.Windows.Forms.Label lblKhachNhan = null!;
        private System.Windows.Forms.Label lblTongTien = null!;

        private System.Windows.Forms.ComboBox cboSanPham = null!;
        private System.Windows.Forms.NumericUpDown nudSoLuong = null!;
        private System.Windows.Forms.TextBox txtKhachNhan = null!;
        private System.Windows.Forms.TextBox txtTongTien = null!;

        private System.Windows.Forms.DataGridView dgvChiTiet = null!;

        private System.Windows.Forms.Button btnThem = null!;
        private System.Windows.Forms.Button btnXoa = null!;
        private System.Windows.Forms.Button btnLamMoi = null!;
        private System.Windows.Forms.Button btnLuu = null!;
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
            lblSanPham = new Label();
            lblSoLuong = new Label();
            lblTonKho = new Label();
            lblDonGia = new Label();
            lblKhachNhan = new Label();
            lblTongTien = new Label();
            cboSanPham = new ComboBox();
            nudSoLuong = new NumericUpDown();
            txtKhachNhan = new TextBox();
            txtTongTien = new TextBox();
            dgvChiTiet = new DataGridView();
            btnThem = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnLuu = new Button();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
          
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = SystemColors.HotTrack;
            lblTieuDe.Location = new Point(438, 25);
            lblTieuDe.Margin = new Padding(4, 0, 4, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(396, 48);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ PHIẾU XUẤT";
            
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(44, 112);
            lblSanPham.Margin = new Padding(4, 0, 4, 0);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(96, 25);
            lblSanPham.TabIndex = 1;
            lblSanPham.Text = "Sản phẩm:";
            
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(44, 175);
            lblSoLuong.Margin = new Padding(4, 0, 4, 0);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(89, 25);
            lblSoLuong.TabIndex = 3;
            lblSoLuong.Text = "Số lượng:";
            
            lblTonKho.AutoSize = true;
            lblTonKho.Location = new Point(600, 112);
            lblTonKho.Margin = new Padding(4, 0, 4, 0);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.Size = new Size(96, 25);
            lblTonKho.TabIndex = 5;
            lblTonKho.Text = "Tồn kho: 0";
      
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(600, 175);
            lblDonGia.Margin = new Padding(4, 0, 4, 0);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(136, 25);
            lblDonGia.TabIndex = 6;
            lblDonGia.Text = "Đơn giá: 0 VNĐ";
        
            lblKhachNhan.AutoSize = true;
            lblKhachNhan.Location = new Point(44, 238);
            lblKhachNhan.Margin = new Padding(4, 0, 4, 0);
            lblKhachNhan.Name = "lblKhachNhan";
            lblKhachNhan.Size = new Size(107, 25);
            lblKhachNhan.TabIndex = 7;
            lblKhachNhan.Text = "Khách nhận:";
         
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.Location = new Point(750, 656);
            lblTongTien.Margin = new Padding(4, 0, 4, 0);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(118, 30);
            lblTongTien.TabIndex = 12;
            lblTongTien.Text = "Tổng tiền:";
         
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(175, 106);
            cboSanPham.Margin = new Padding(4, 4, 4, 4);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(374, 33);
            cboSanPham.TabIndex = 2;
            cboSanPham.SelectedIndexChanged += CboSanPham_SelectedIndexChanged;
         
            nudSoLuong.Location = new Point(175, 169);
            nudSoLuong.Margin = new Padding(4, 4, 4, 4);
            nudSoLuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(150, 31);
            nudSoLuong.TabIndex = 4;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
         
            txtKhachNhan.Location = new Point(175, 231);
            txtKhachNhan.Margin = new Padding(4, 4, 4, 4);
            txtKhachNhan.Name = "txtKhachNhan";
            txtKhachNhan.Size = new Size(374, 31);
            txtKhachNhan.TabIndex = 8;
       
            txtTongTien.Location = new Point(888, 650);
            txtTongTien.Margin = new Padding(4, 4, 4, 4);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(305, 31);
            txtTongTien.TabIndex = 13;
            txtTongTien.Text = "0";
            txtTongTien.TextAlign = HorizontalAlignment.Right;
      
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersHeight = 34;
            dgvChiTiet.Location = new Point(44, 306);
            dgvChiTiet.Margin = new Padding(4, 4, 4, 4);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 62;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(1150, 325);
            dgvChiTiet.TabIndex = 11;
       
            btnThem.BackColor = SystemColors.GradientActiveCaption;
            btnThem.ForeColor = Color.Black;
            btnThem.ImageAlign = ContentAlignment.MiddleRight;
            btnThem.Location = new Point(600, 225);
            btnThem.Margin = new Padding(4, 4, 4, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 48);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm sản phẩm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += BtnThem_Click;
        
            btnXoa.Location = new Point(60, 652);
            btnXoa.Margin = new Padding(4, 4, 4, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(125, 48);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += BtnXoa_Click;
         
            btnLamMoi.Location = new Point(211, 650);
            btnLamMoi.Margin = new Padding(4, 4, 4, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(150, 50);
            btnLamMoi.TabIndex = 14;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += BtnLamMoi_Click;
        
            btnLuu.BackColor = Color.Lime;
            btnLuu.Location = new Point(845, 716);
            btnLuu.Margin = new Padding(4, 4, 4, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(146, 50);
            btnLuu.TabIndex = 15;
            btnLuu.Text = "Lưu phiếu xuất";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += BtnLuu_Click;
         
            btnDong.Location = new Point(1044, 716);
            btnDong.Margin = new Padding(4, 4, 4, 4);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(150, 50);
            btnDong.TabIndex = 16;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
     
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 812);
            Controls.Add(lblTieuDe);
            Controls.Add(lblSanPham);
            Controls.Add(cboSanPham);
            Controls.Add(lblSoLuong);
            Controls.Add(nudSoLuong);
            Controls.Add(lblTonKho);
            Controls.Add(lblDonGia);
            Controls.Add(lblKhachNhan);
            Controls.Add(txtKhachNhan);
            Controls.Add(btnThem);
            Controls.Add(btnXoa);
            Controls.Add(dgvChiTiet);
            Controls.Add(lblTongTien);
            Controls.Add(txtTongTien);
            Controls.Add(btnLamMoi);
            Controls.Add(btnLuu);
            Controls.Add(btnDong);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(1057, 674);
            Name = "FrmPhieuXuat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý phiếu xuất kho";
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
