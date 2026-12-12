
#nullable enable

namespace GUI
{
    partial class FrmPhieuNhap
    {
        private System.ComponentModel.IContainer? components = null;

        private System.Windows.Forms.ComboBox cboNCC = null!;
        private System.Windows.Forms.ComboBox cboSanPham = null!;
        private System.Windows.Forms.DateTimePicker dtpNgayNhap = null!;
        private System.Windows.Forms.TextBox txtMaNV = null!;
        private System.Windows.Forms.TextBox txtSoLuong = null!;
        private System.Windows.Forms.TextBox txtDonGia = null!;
        private System.Windows.Forms.DataGridView dgvChiTiet = null!;
        private System.Windows.Forms.Label lblTongTien = null!;

        private System.Windows.Forms.Button btnThemSP = null!;
        private System.Windows.Forms.Button btnXoaSP = null!;
        private System.Windows.Forms.Button btnLuu = null!;
        private System.Windows.Forms.Button btnLamMoi = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cboNCC = new ComboBox();
            cboSanPham = new ComboBox();
            dtpNgayNhap = new DateTimePicker();
            txtMaNV = new TextBox();
            txtSoLuong = new TextBox();
            txtDonGia = new TextBox();
            dgvChiTiet = new DataGridView();
            lblTongTien = new Label();
            btnThemSP = new Button();
            btnXoaSP = new Button();
            btnLuu = new Button();
            btnLamMoi = new Button();
            lblTieuDe = new Label();
            gbThongTin = new GroupBox();
            lblNCC = new Label();
            lblNgay = new Label();
            lblNV = new Label();
            gbSanPham = new GroupBox();
            lblSP = new Label();
            lblSL = new Label();
            lblGia = new Label();
            lblChiTiet = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            gbThongTin.SuspendLayout();
            gbSanPham.SuspendLayout();
            SuspendLayout();
            // 
            // cboNCC
            // 
            cboNCC.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNCC.Location = new Point(145, 32);
            cboNCC.Name = "cboNCC";
            cboNCC.Size = new Size(280, 27);
            cboNCC.TabIndex = 1;
            // 
            // cboSanPham
            // 
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(145, 32);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(350, 27);
            cboSanPham.TabIndex = 1;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.Format = DateTimePickerFormat.Short;
            dtpNgayNhap.Location = new Point(640, 32);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(250, 27);
            dtpNgayNhap.TabIndex = 3;
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(145, 77);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.ReadOnly = true;
            txtMaNV.Size = new Size(150, 27);
            txtMaNV.TabIndex = 5;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(620, 32);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(120, 27);
            txtSoLuong.TabIndex = 3;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(145, 82);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(180, 27);
            txtDonGia.TabIndex = 5;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.ColumnHeadersHeight = 34;
            dgvChiTiet.Location = new Point(25, 420);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 62;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(980, 150);
            dgvChiTiet.TabIndex = 4;
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTongTien.Font = new Font("Arial", 13F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.DarkRed;
            lblTongTien.Location = new Point(650, 585);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(350, 30);
            lblTongTien.TabIndex = 5;
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnThemSP
            // 
            btnThemSP.Font = new Font("Arial", 9F, FontStyle.Bold);
            btnThemSP.Location = new Point(380, 78);
            btnThemSP.Name = "btnThemSP";
            btnThemSP.Size = new Size(160, 35);
            btnThemSP.TabIndex = 6;
            btnThemSP.Text = "Thêm sản phẩm";
            btnThemSP.Click += btnThemSP_Click;
            // 
            // btnXoaSP
            // 
            btnXoaSP.Font = new Font("Arial", 9F, FontStyle.Bold);
            btnXoaSP.Location = new Point(560, 78);
            btnXoaSP.Name = "btnXoaSP";
            btnXoaSP.Size = new Size(150, 35);
            btnXoaSP.TabIndex = 7;
            btnXoaSP.Text = "Xóa sản phẩm";
            btnXoaSP.Click += btnXoaSP_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuu.BackColor = Color.LightGreen;
            btnLuu.Font = new Font("Arial", 9F, FontStyle.Bold);
            btnLuu.Location = new Point(600, 625);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(180, 35);
            btnLuu.TabIndex = 6;
            btnLuu.Text = "LƯU PHIẾU NHẬP";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.Font = new Font("Arial", 9F, FontStyle.Bold);
            btnLamMoi.Location = new Point(800, 625);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(150, 35);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "LÀM MỚI";
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Arial", 20F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Location = new Point(317, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(448, 40);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ NHẬP KHO ";
            // 
            // gbThongTin
            // 
            gbThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbThongTin.Controls.Add(lblNCC);
            gbThongTin.Controls.Add(cboNCC);
            gbThongTin.Controls.Add(lblNgay);
            gbThongTin.Controls.Add(dtpNgayNhap);
            gbThongTin.Controls.Add(lblNV);
            gbThongTin.Controls.Add(txtMaNV);
            gbThongTin.Font = new Font("Arial", 10F, FontStyle.Bold);
            gbThongTin.Location = new Point(25, 80);
            gbThongTin.Name = "gbThongTin";
            gbThongTin.Size = new Size(980, 130);
            gbThongTin.TabIndex = 1;
            gbThongTin.TabStop = false;
            gbThongTin.Text = "Thông tin phiếu nhập";
            // 
            // lblNCC
            // 
            lblNCC.Location = new Point(20, 35);
            lblNCC.Name = "lblNCC";
            lblNCC.Size = new Size(120, 25);
            lblNCC.TabIndex = 0;
            lblNCC.Text = "Nhà cung cấp:";
            // 
            // lblNgay
            // 
            lblNgay.Location = new Point(520, 35);
            lblNgay.Name = "lblNgay";
            lblNgay.Size = new Size(120, 25);
            lblNgay.TabIndex = 2;
            lblNgay.Text = "Ngày nhập:";
            // 
            // lblNV
            // 
            lblNV.Location = new Point(20, 80);
            lblNV.Name = "lblNV";
            lblNV.Size = new Size(120, 25);
            lblNV.TabIndex = 4;
            lblNV.Text = "Mã nhân viên:";
            // 
            // gbSanPham
            // 
            gbSanPham.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbSanPham.Controls.Add(lblSP);
            gbSanPham.Controls.Add(cboSanPham);
            gbSanPham.Controls.Add(lblSL);
            gbSanPham.Controls.Add(txtSoLuong);
            gbSanPham.Controls.Add(lblGia);
            gbSanPham.Controls.Add(txtDonGia);
            gbSanPham.Controls.Add(btnThemSP);
            gbSanPham.Controls.Add(btnXoaSP);
            gbSanPham.Font = new Font("Arial", 10F, FontStyle.Bold);
            gbSanPham.Location = new Point(25, 225);
            gbSanPham.Name = "gbSanPham";
            gbSanPham.Size = new Size(980, 145);
            gbSanPham.TabIndex = 2;
            gbSanPham.TabStop = false;
            gbSanPham.Text = "Thêm sản phẩm nhập";
            // 
            // lblSP
            // 
            lblSP.Location = new Point(20, 35);
            lblSP.Name = "lblSP";
            lblSP.Size = new Size(120, 25);
            lblSP.TabIndex = 0;
            lblSP.Text = "Sản phẩm:";
            // 
            // lblSL
            // 
            lblSL.Location = new Point(520, 35);
            lblSL.Name = "lblSL";
            lblSL.Size = new Size(100, 25);
            lblSL.TabIndex = 2;
            lblSL.Text = "Số lượng:";
            // 
            // lblGia
            // 
            lblGia.Location = new Point(20, 85);
            lblGia.Name = "lblGia";
            lblGia.Size = new Size(120, 25);
            lblGia.TabIndex = 4;
            lblGia.Text = "Đơn giá:";
            // 
            // lblChiTiet
            // 
            lblChiTiet.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblChiTiet.Location = new Point(25, 385);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Size = new Size(300, 30);
            lblChiTiet.TabIndex = 3;
            lblChiTiet.Text = "CHI TIẾT PHIẾU NHẬP";
            // 
            // FrmPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1050, 700);
            Controls.Add(lblTieuDe);
            Controls.Add(gbThongTin);
            Controls.Add(gbSanPham);
            Controls.Add(lblChiTiet);
            Controls.Add(dgvChiTiet);
            Controls.Add(lblTongTien);
            Controls.Add(btnLuu);
            Controls.Add(btnLamMoi);
            Font = new Font("Arial", 9F);
            Name = "FrmPhieuNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ NHẬP KHO";
            Load += FrmPhieuNhap_Load;
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            gbThongTin.ResumeLayout(false);
            gbThongTin.PerformLayout();
            gbSanPham.ResumeLayout(false);
            gbSanPham.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTieuDe = null!;
        private System.Windows.Forms.GroupBox gbThongTin = null!;
        private System.Windows.Forms.Label lblNCC = null!;
        private System.Windows.Forms.Label lblNgay = null!;
        private System.Windows.Forms.Label lblNV = null!;
        private System.Windows.Forms.GroupBox gbSanPham = null!;
        private System.Windows.Forms.Label lblSP = null!;
        private System.Windows.Forms.Label lblSL = null!;
        private System.Windows.Forms.Label lblGia = null!;
        private System.Windows.Forms.Label lblChiTiet = null!;
    }
}
