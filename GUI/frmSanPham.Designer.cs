namespace GUI
{
    partial class frmSanPham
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
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btnChonAnh = new Button();
            picHinhAnh = new PictureBox();
            txtSoLuong = new TextBox();
            cboHangSX = new ComboBox();
            label8 = new Label();
            txtGiaBan = new TextBox();
            label7 = new Label();
            label6 = new Label();
            txtGiaNhap = new TextBox();
            label5 = new Label();
            cboLoaiSP = new ComboBox();
            txtIMEI = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtTenSP = new TextBox();
            txtMaSP = new TextBox();
            label2 = new Label();
            label1 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            label9 = new Label();
            cboLocHang = new ComboBox();
            label10 = new Label();
            txtTimKiem = new MaskedTextBox();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(txtSoLuong);
            groupBox1.Controls.Add(cboHangSX);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtGiaBan);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtGiaNhap);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cboLoaiSP);
            groupBox1.Controls.Add(txtIMEI);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtTenSP);
            groupBox1.Controls.Add(txtMaSP);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Black;
            groupBox1.Location = new Point(12, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1019, 223);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "THÔNG TIN SẢN PHẨM";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnChonAnh);
            groupBox2.Controls.Add(picHinhAnh);
            groupBox2.Location = new Point(755, 26);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(236, 191);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            // 
            // btnChonAnh
            // 
            btnChonAnh.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChonAnh.Location = new Point(73, 152);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(94, 29);
            btnChonAnh.TabIndex = 3;
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = true;
            // 
            // picHinhAnh
            // 
            picHinhAnh.BorderStyle = BorderStyle.FixedSingle;
            picHinhAnh.Location = new Point(57, 26);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(120, 120);
            picHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
            picHinhAnh.TabIndex = 2;
            picHinhAnh.TabStop = false;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(525, 172);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(204, 30);
            txtSoLuong.TabIndex = 16;
            // 
            // cboHangSX
            // 
            cboHangSX.FormattingEnabled = true;
            cboHangSX.Location = new Point(525, 33);
            cboHangSX.Name = "cboHangSX";
            cboHangSX.Size = new Size(204, 31);
            cboHangSX.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(415, 171);
            label8.Name = "label8";
            label8.Size = new Size(78, 23);
            label8.TabIndex = 12;
            label8.Text = "Số lượng";
            // 
            // txtGiaBan
            // 
            txtGiaBan.Location = new Point(525, 127);
            txtGiaBan.Name = "txtGiaBan";
            txtGiaBan.Size = new Size(204, 30);
            txtGiaBan.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(415, 127);
            label7.Name = "label7";
            label7.Size = new Size(69, 23);
            label7.TabIndex = 11;
            label7.Text = "Giá bán";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(415, 82);
            label6.Name = "label6";
            label6.Size = new Size(79, 23);
            label6.TabIndex = 10;
            label6.Text = "Giá nhập";
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.Location = new Point(525, 82);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(204, 30);
            txtGiaNhap.TabIndex = 14;
            txtGiaNhap.TextChanged += textBox1_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(415, 36);
            label5.Name = "label5";
            label5.Size = new Size(75, 23);
            label5.TabIndex = 9;
            label5.Text = "Hãng SX";
            label5.Click += label5_Click;
            // 
            // cboLoaiSP
            // 
            cboLoaiSP.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiSP.FormattingEnabled = true;
            cboLoaiSP.Location = new Point(154, 171);
            cboLoaiSP.Name = "cboLoaiSP";
            cboLoaiSP.Size = new Size(204, 31);
            cboLoaiSP.TabIndex = 7;
            // 
            // txtIMEI
            // 
            txtIMEI.Location = new Point(154, 127);
            txtIMEI.Name = "txtIMEI";
            txtIMEI.Size = new Size(204, 30);
            txtIMEI.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 130);
            label3.Name = "label3";
            label3.Size = new Size(68, 23);
            label3.TabIndex = 2;
            label3.Text = "Số IMEI";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 172);
            label4.Name = "label4";
            label4.Size = new Size(65, 23);
            label4.TabIndex = 3;
            label4.Text = "Loại SP";
            // 
            // txtTenSP
            // 
            txtTenSP.Location = new Point(154, 82);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(204, 30);
            txtTenSP.TabIndex = 5;
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(154, 30);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(204, 30);
            txtMaSP.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 82);
            label2.Name = "label2";
            label2.Size = new Size(118, 23);
            label2.TabIndex = 1;
            label2.Text = "Tên điện thoại";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 33);
            label1.Name = "label1";
            label1.Size = new Size(58, 23);
            label1.TabIndex = 0;
            label1.Text = "Mã SP";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Red;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(18, 267);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Blue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(148, 267);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Gray;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(276, 267);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(128, 64, 0);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = SystemColors.ButtonHighlight;
            btnLamMoi.Location = new Point(402, 267);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(533, 272);
            label9.Name = "label9";
            label9.Size = new Size(76, 20);
            label9.TabIndex = 8;
            label9.Text = "Lọc hãng:";
            // 
            // cboLocHang
            // 
            cboLocHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocHang.FormattingEnabled = true;
            cboLocHang.Location = new Point(615, 268);
            cboLocHang.Name = "cboLocHang";
            cboLocHang.Size = new Size(151, 28);
            cboLocHang.TabIndex = 9;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(794, 271);
            label10.Name = "label10";
            label10.Size = new Size(78, 20);
            label10.TabIndex = 10;
            label10.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(878, 269);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(125, 27);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.MaskInputRejected += txtTimKiem_MaskInputRejected;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(13, 332);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1002, 240);
            dataGridView1.TabIndex = 11;
            // 
            // frmSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1032, 573);
            Controls.Add(dataGridView1);
            Controls.Add(txtTimKiem);
            Controls.Add(label10);
            Controls.Add(cboLocHang);
            Controls.Add(label9);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(groupBox1);
            Name = "frmSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Điện thoại & IMEI";
            Load += frmSanPham_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox textBox4;
        private TextBox txtMaSP;
        private ContextMenuStrip contextMenuStrip1;
        private ComboBox cboLoaiSP;
        private TextBox txtGiaNhap;
        private ComboBox cboHangSX;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtSoLuong;
        private TextBox txtGiaBan;
        private GroupBox groupBox2;
        private PictureBox picHinhAnh;
        private Button btnChonAnh;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label label9;
        private ComboBox cboLocHang;
        private Label label10;
        private MaskedTextBox txtTimKiem;
        private DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.TextBox txtIMEI;
    }
}