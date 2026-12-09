
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    partial class FrmThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tu = new DateTimePicker();
            den = new DateTimePicker();
            btnThongKe = new Button();
            grid = new DataGridView();

            lblSoMatHang = new Label();
            lblTongTon = new Label();
            lblSoPhieuNhap = new Label();
            lblSoPhieuXuat = new Label();
            lblTienNhap = new Label();
            lblTienXuat = new Label();

            lblTieuDe = new Label();
            lblTuNgay = new Label();
            lblDenNgay = new Label();

            lblChaoMung = new Label();
            lblPhuDe = new Label();
            lblBangBaoCao = new Label();

            lblTitleSoMatHang = new Label();
            lblTitleTongTon = new Label();
            lblTitleSoPhieuNhap = new Label();
            lblTitleSoPhieuXuat = new Label();
            lblTitleTienNhap = new Label();
            lblTitleTienXuat = new Label();

            panelSoMatHang = new Panel();
            panelTongTon = new Panel();
            panelSoPhieuNhap = new Panel();
            panelSoPhieuXuat = new Panel();
            panelTienNhap = new Panel();
            panelTienXuat = new Panel();

            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();

           
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 251);
            ClientSize = new Size(1200, 820);
            MinimumSize = new Size(1050, 750);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Báo cáo và thống kê kho";

       
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(25, 45, 75);
            lblTieuDe.Location = new Point(35, 25);
            lblTieuDe.Text = "BÁO CÁO VÀ THỐNG KÊ KHO";

            lblPhuDe.AutoSize = true;
            lblPhuDe.Font = new Font("Segoe UI", 10F);
            lblPhuDe.ForeColor = Color.FromArgb(110, 125, 145);
            lblPhuDe.Location = new Point(39, 72);
            lblPhuDe.Text = "Tổng quan tình hình nhập, xuất và tồn kho";

            lblChaoMung.AutoSize = true;
            lblChaoMung.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChaoMung.ForeColor = Color.FromArgb(45, 65, 90);
            lblChaoMung.Location = new Point(850, 35);
            lblChaoMung.Text = "Xin chào: Nguyễn Văn An (Admin)";

          
            Panel panelLoc = new Panel();
            panelLoc.Location = new Point(35, 115);
            panelLoc.Size = new Size(1125, 85);
            panelLoc.BackColor = Color.White;
            panelLoc.BorderStyle = BorderStyle.FixedSingle;

            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTuNgay.ForeColor = Color.FromArgb(60, 75, 95);
            lblTuNgay.Location = new Point(20, 29);
            lblTuNgay.Text = "Từ ngày";

            tu.Format = DateTimePickerFormat.Custom;
            tu.CustomFormat = "dd/MM/yyyy";
            tu.Font = new Font("Segoe UI", 10F);
            tu.Location = new Point(95, 25);
            tu.Size = new Size(170, 30);

            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDenNgay.ForeColor = Color.FromArgb(60, 75, 95);
            lblDenNgay.Location = new Point(315, 29);
            lblDenNgay.Text = "Đến ngày";

            den.Format = DateTimePickerFormat.Custom;
            den.CustomFormat = "dd/MM/yyyy";
            den.Font = new Font("Segoe UI", 10F);
            den.Location = new Point(395, 25);
            den.Size = new Size(170, 30);

            btnThongKe.Location = new Point(610, 20);
            btnThongKe.Size = new Size(145, 42);
            btnThongKe.Text = "THỐNG KÊ";
            btnThongKe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.BackColor = Color.FromArgb(37, 99, 235);
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.Click += BtnThongKe_Click;

            panelLoc.Controls.Add(lblTuNgay);
            panelLoc.Controls.Add(tu);
            panelLoc.Controls.Add(lblDenNgay);
            panelLoc.Controls.Add(den);
            panelLoc.Controls.Add(btnThongKe);

          
            panelSoMatHang.Location = new Point(35, 220);
            panelSoMatHang.Size = new Size(350, 105);
            panelSoMatHang.BackColor = Color.White;
            panelSoMatHang.BorderStyle = BorderStyle.FixedSingle;

            lblTitleSoMatHang.Text = "SỐ MẶT HÀNG";
            lblTitleSoMatHang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleSoMatHang.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleSoMatHang.Location = new Point(20, 15);
            lblTitleSoMatHang.AutoSize = true;

            lblSoMatHang.Text = "0";
            lblSoMatHang.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblSoMatHang.ForeColor = Color.FromArgb(37, 99, 235);
            lblSoMatHang.Location = new Point(18, 39);
            lblSoMatHang.AutoSize = true;

            panelSoMatHang.Controls.Add(lblTitleSoMatHang);
            panelSoMatHang.Controls.Add(lblSoMatHang);

         
            panelTongTon.Location = new Point(425, 220);
            panelTongTon.Size = new Size(350, 105);
            panelTongTon.BackColor = Color.White;
            panelTongTon.BorderStyle = BorderStyle.FixedSingle;

            lblTitleTongTon.Text = "TỔNG TỒN KHO";
            lblTitleTongTon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleTongTon.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleTongTon.Location = new Point(20, 15);
            lblTitleTongTon.AutoSize = true;

            lblTongTon.Text = "0";
            lblTongTon.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTongTon.ForeColor = Color.FromArgb(22, 163, 74);
            lblTongTon.Location = new Point(18, 39);
            lblTongTon.AutoSize = true;

            panelTongTon.Controls.Add(lblTitleTongTon);
            panelTongTon.Controls.Add(lblTongTon);

            panelSoPhieuNhap.Location = new Point(815, 220);
            panelSoPhieuNhap.Size = new Size(345, 105);
            panelSoPhieuNhap.BackColor = Color.White;
            panelSoPhieuNhap.BorderStyle = BorderStyle.FixedSingle;

            lblTitleSoPhieuNhap.Text = "SỐ PHIẾU NHẬP";
            lblTitleSoPhieuNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleSoPhieuNhap.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleSoPhieuNhap.Location = new Point(20, 15);
            lblTitleSoPhieuNhap.AutoSize = true;

            lblSoPhieuNhap.Text = "0";
            lblSoPhieuNhap.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblSoPhieuNhap.ForeColor = Color.FromArgb(14, 165, 233);
            lblSoPhieuNhap.Location = new Point(18, 39);
            lblSoPhieuNhap.AutoSize = true;

            panelSoPhieuNhap.Controls.Add(lblTitleSoPhieuNhap);
            panelSoPhieuNhap.Controls.Add(lblSoPhieuNhap);

    
            panelSoPhieuXuat.Location = new Point(35, 345);
            panelSoPhieuXuat.Size = new Size(350, 105);
            panelSoPhieuXuat.BackColor = Color.White;
            panelSoPhieuXuat.BorderStyle = BorderStyle.FixedSingle;

            lblTitleSoPhieuXuat.Text = "SỐ PHIẾU XUẤT";
            lblTitleSoPhieuXuat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleSoPhieuXuat.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleSoPhieuXuat.Location = new Point(20, 15);
            lblTitleSoPhieuXuat.AutoSize = true;

            lblSoPhieuXuat.Text = "0";
            lblSoPhieuXuat.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblSoPhieuXuat.ForeColor = Color.FromArgb(234, 88, 12);
            lblSoPhieuXuat.Location = new Point(18, 39);
            lblSoPhieuXuat.AutoSize = true;

            panelSoPhieuXuat.Controls.Add(lblTitleSoPhieuXuat);
            panelSoPhieuXuat.Controls.Add(lblSoPhieuXuat);

          
            panelTienNhap.Location = new Point(425, 345);
            panelTienNhap.Size = new Size(350, 105);
            panelTienNhap.BackColor = Color.White;
            panelTienNhap.BorderStyle = BorderStyle.FixedSingle;

            lblTitleTienNhap.Text = "TIỀN NHẬP";
            lblTitleTienNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleTienNhap.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleTienNhap.Location = new Point(20, 15);
            lblTitleTienNhap.AutoSize = true;

            lblTienNhap.Text = "0 đ";
            lblTienNhap.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTienNhap.ForeColor = Color.FromArgb(22, 163, 74);
            lblTienNhap.Location = new Point(18, 43);
            lblTienNhap.AutoSize = true;

            panelTienNhap.Controls.Add(lblTitleTienNhap);
            panelTienNhap.Controls.Add(lblTienNhap);

            panelTienXuat.Location = new Point(815, 345);
            panelTienXuat.Size = new Size(345, 105);
            panelTienXuat.BackColor = Color.White;
            panelTienXuat.BorderStyle = BorderStyle.FixedSingle;

            lblTitleTienXuat.Text = "TIỀN XUẤT";
            lblTitleTienXuat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleTienXuat.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleTienXuat.Location = new Point(20, 15);
            lblTitleTienXuat.AutoSize = true;

            lblTienXuat.Text = "0 đ";
            lblTienXuat.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTienXuat.ForeColor = Color.FromArgb(220, 38, 38);
            lblTienXuat.Location = new Point(18, 43);
            lblTienXuat.AutoSize = true;

            panelTienXuat.Controls.Add(lblTitleTienXuat);
            panelTienXuat.Controls.Add(lblTienXuat);

            lblBangBaoCao.AutoSize = true;
            lblBangBaoCao.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBangBaoCao.ForeColor = Color.FromArgb(25, 45, 75);
            lblBangBaoCao.Location = new Point(35, 470);
            lblBangBaoCao.Text = "CHI TIẾT NHẬP - XUẤT - TỒN KHO";

            grid.Location = new Point(35, 510);
            grid.Size = new Size(1125, 270);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                          AnchorStyles.Left | AnchorStyles.Right;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(230, 235, 242);
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 58, 95);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersHeight = 42;

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 58, 95);
            grid.DefaultCellStyle.Padding = new Padding(5);

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 252);
            grid.RowTemplate.Height = 36;

   
            Controls.Add(lblTieuDe);
            Controls.Add(lblPhuDe);
            Controls.Add(lblChaoMung);
            Controls.Add(panelLoc);

            Controls.Add(panelSoMatHang);
            Controls.Add(panelTongTon);
            Controls.Add(panelSoPhieuNhap);
            Controls.Add(panelSoPhieuXuat);
            Controls.Add(panelTienNhap);
            Controls.Add(panelTienXuat);

            Controls.Add(lblBangBaoCao);
            Controls.Add(grid);

            Load += FrmThongKe_Load;

            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DateTimePicker tu;
        private DateTimePicker den;
        private Button btnThongKe;
        private DataGridView grid;

        private Label lblSoMatHang;
        private Label lblTongTon;
        private Label lblSoPhieuNhap;
        private Label lblSoPhieuXuat;
        private Label lblTienNhap;
        private Label lblTienXuat;

        private Label lblTieuDe;
        private Label lblTuNgay;
        private Label lblDenNgay;
        private Label lblChaoMung;
        private Label lblPhuDe;
        private Label lblBangBaoCao;

        private Label lblTitleSoMatHang;
        private Label lblTitleTongTon;
        private Label lblTitleSoPhieuNhap;
        private Label lblTitleSoPhieuXuat;
        private Label lblTitleTienNhap;
        private Label lblTitleTienXuat;

        private Panel panelSoMatHang;
        private Panel panelTongTon;
        private Panel panelSoPhieuNhap;
        private Panel panelSoPhieuXuat;
        private Panel panelTienNhap;
        private Panel panelTienXuat;
    }
}
