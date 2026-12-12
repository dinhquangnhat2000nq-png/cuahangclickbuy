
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
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top;
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = SystemColors.HotTrack;
            lblTieuDe.Location = new Point(350, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(334, 41);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ PHIẾU XUẤT";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(13, 40);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(93, 19);
            lblSanPham.TabIndex = 1;
            lblSanPham.Text = "Sản phẩm:";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(13, 82);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(89, 19);
            lblSoLuong.TabIndex = 3;
            lblSoLuong.Text = "Số lượng:";
            // 
            // lblTonKho
            // 
            lblTonKho.AutoSize = true;
            lblTonKho.Location = new Point(535, 40);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.Size = new Size(93, 19);
            lblTonKho.TabIndex = 5;
            lblTonKho.Text = "Tồn kho: 0";
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(537, 82);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(131, 19);
            lblDonGia.TabIndex = 6;
            lblDonGia.Text = "Đơn giá: 0 VNĐ";
            // 
            // lblKhachNhan
            // 
            lblKhachNhan.AutoSize = true;
            lblKhachNhan.Location = new Point(13, 119);
            lblKhachNhan.Name = "lblKhachNhan";
            lblKhachNhan.Size = new Size(109, 19);
            lblKhachNhan.TabIndex = 7;
            lblKhachNhan.Text = "Khách nhận:";
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.Location = new Point(600, 525);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(103, 25);
            lblTongTien.TabIndex = 12;
            lblTongTien.Text = "Tổng tiền:";
            // 
            // cboSanPham
            // 
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(105, 40);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(300, 27);
            cboSanPham.TabIndex = 2;
            cboSanPham.SelectedIndexChanged += CboSanPham_SelectedIndexChanged;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(105, 82);
            nudSoLuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(120, 27);
            nudSoLuong.TabIndex = 4;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtKhachNhan
            // 
            txtKhachNhan.Location = new Point(105, 119);
            txtKhachNhan.Name = "txtKhachNhan";
            txtKhachNhan.Size = new Size(300, 27);
            txtKhachNhan.TabIndex = 8;
            // 
            // txtTongTien
            // 
            txtTongTien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTongTien.Location = new Point(710, 520);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(245, 27);
            txtTongTien.TabIndex = 13;
            txtTongTien.Text = "0";
            txtTongTien.TextAlign = HorizontalAlignment.Right;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersHeight = 34;
            dgvChiTiet.Location = new Point(35, 245);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 62;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(920, 260);
            dgvChiTiet.TabIndex = 11;
            // 
            // btnThem
            // 
            btnThem.BackColor = SystemColors.GradientActiveCaption;
            btnThem.ForeColor = Color.Black;
            btnThem.ImageAlign = ContentAlignment.MiddleRight;
            btnThem.Location = new Point(537, 117);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(120, 38);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm sản phẩm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += BtnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(48, 522);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 38);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += BtnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.Location = new Point(169, 520);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(120, 40);
            btnLamMoi.TabIndex = 14;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += BtnLamMoi_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuu.BackColor = Color.Lime;
            btnLuu.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.Location = new Point(676, 573);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(140, 40);
            btnLuu.TabIndex = 15;
            btnLuu.Text = "Lưu phiếu xuất";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += BtnLuu_Click;
            // 
            // btnDong
            // 
            btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDong.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDong.Location = new Point(835, 573);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(120, 40);
            btnDong.TabIndex = 16;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(lblTonKho);
            groupBox1.Controls.Add(lblSanPham);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(lblDonGia);
            groupBox1.Controls.Add(lblSoLuong);
            groupBox1.Controls.Add(lblKhachNhan);
            groupBox1.Controls.Add(nudSoLuong);
            groupBox1.Controls.Add(txtKhachNhan);
            groupBox1.Controls.Add(cboSanPham);
            groupBox1.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(35, 64);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(907, 161);
            groupBox1.TabIndex = 17;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin phiếu nhập";
            // 
            // FrmPhieuXuat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 650);
            Controls.Add(groupBox1);
            Controls.Add(lblTieuDe);
            Controls.Add(btnXoa);
            Controls.Add(dgvChiTiet);
            Controls.Add(lblTongTien);
            Controls.Add(txtTongTien);
            Controls.Add(btnLamMoi);
            Controls.Add(btnLuu);
            Controls.Add(btnDong);
            MinimumSize = new Size(849, 549);
            Name = "FrmPhieuXuat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý phiếu xuất kho";
            Load += FrmPhieuXuat_Load;
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private GroupBox groupBox1;
    }
}
