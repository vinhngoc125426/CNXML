namespace QuanLyCuaHangTraiCay.Forms
{
    partial class frmThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.Button btnBaoCaoXml;

        private System.Windows.Forms.Button btnBaoCaoHtml;

        private void InitializeComponent()
        {
            this.btnBaoCaoHtml = new System.Windows.Forms.Button();
            this.btnBaoCaoXml = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpBoLoc = new System.Windows.Forms.GroupBox();
            this.btnXemThongKe = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.grpDoanhThu = new System.Windows.Forms.GroupBox();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.grpTopSanPham = new System.Windows.Forms.GroupBox();
            this.dgvTopSanPham = new System.Windows.Forms.DataGridView();
            this.grpTopKhachHang = new System.Windows.Forms.GroupBox();
            this.dgvTopKhachHang = new System.Windows.Forms.DataGridView();
            this.lblTongDoanhThuLabel = new System.Windows.Forms.Label();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.grpBoLoc.SuspendLayout();
            this.grpDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.grpTopSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSanPham)).BeginInit();
            this.grpTopKhachHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopKhachHang)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(960, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "BÁO CÁO THỐNG KÊ DOANH THU";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpBoLoc
            // 
            this.grpBoLoc.Controls.Add(this.btnXemThongKe);
            this.grpBoLoc.Controls.Add(this.dtpDenNgay);
            this.grpBoLoc.Controls.Add(this.lblDenNgay);
            this.grpBoLoc.Controls.Add(this.dtpTuNgay);
            this.grpBoLoc.Controls.Add(this.lblTuNgay);
            this.grpBoLoc.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpBoLoc.Location = new System.Drawing.Point(20, 48);
            this.grpBoLoc.Name = "grpBoLoc";
            this.grpBoLoc.Size = new System.Drawing.Size(920, 65);
            this.grpBoLoc.TabIndex = 1;
            this.grpBoLoc.TabStop = false;
            this.grpBoLoc.Text = "Khoảng thời gian";
            // 
            // btnXemThongKe
            // 
            this.btnXemThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnXemThongKe.FlatAppearance.BorderSize = 0;
            this.btnXemThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemThongKe.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXemThongKe.ForeColor = System.Drawing.Color.White;
            this.btnXemThongKe.Location = new System.Drawing.Point(630, 22);
            this.btnXemThongKe.Name = "btnXemThongKe";
            this.btnXemThongKe.Size = new System.Drawing.Size(140, 30);
            this.btnXemThongKe.TabIndex = 4;
            this.btnXemThongKe.Text = "📊 Xem thống kê";
            this.btnXemThongKe.UseVisualStyleBackColor = false;
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(400, 25);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(150, 24);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDenNgay.Location = new System.Drawing.Point(320, 28);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(66, 17);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(120, 25);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(150, 24);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTuNgay.Location = new System.Drawing.Point(40, 28);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(58, 17);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // grpDoanhThu
            // 
            this.grpDoanhThu.Controls.Add(this.dgvDoanhThu);
            this.grpDoanhThu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDoanhThu.Location = new System.Drawing.Point(20, 120);
            this.grpDoanhThu.Name = "grpDoanhThu";
            this.grpDoanhThu.Size = new System.Drawing.Size(430, 360);
            this.grpDoanhThu.TabIndex = 2;
            this.grpDoanhThu.TabStop = false;
            this.grpDoanhThu.Text = "Doanh thu theo ngày";
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.AllowUserToDeleteRows = false;
            this.dgvDoanhThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoanhThu.Location = new System.Drawing.Point(3, 20);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoanhThu.Size = new System.Drawing.Size(424, 337);
            this.dgvDoanhThu.TabIndex = 0;
            // 
            // grpTopSanPham
            // 
            this.grpTopSanPham.Controls.Add(this.dgvTopSanPham);
            this.grpTopSanPham.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpTopSanPham.Location = new System.Drawing.Point(470, 120);
            this.grpTopSanPham.Name = "grpTopSanPham";
            this.grpTopSanPham.Size = new System.Drawing.Size(470, 175);
            this.grpTopSanPham.TabIndex = 3;
            this.grpTopSanPham.TabStop = false;
            this.grpTopSanPham.Text = "Top 5 sản phẩm bán chạy nhất";
            // 
            // dgvTopSanPham
            // 
            this.dgvTopSanPham.AllowUserToAddRows = false;
            this.dgvTopSanPham.AllowUserToDeleteRows = false;
            this.dgvTopSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopSanPham.Location = new System.Drawing.Point(3, 20);
            this.dgvTopSanPham.Name = "dgvTopSanPham";
            this.dgvTopSanPham.ReadOnly = true;
            this.dgvTopSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopSanPham.Size = new System.Drawing.Size(464, 152);
            this.dgvTopSanPham.TabIndex = 0;
            // 
            // grpTopKhachHang
            // 
            this.grpTopKhachHang.Controls.Add(this.dgvTopKhachHang);
            this.grpTopKhachHang.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpTopKhachHang.Location = new System.Drawing.Point(470, 305);
            this.grpTopKhachHang.Name = "grpTopKhachHang";
            this.grpTopKhachHang.Size = new System.Drawing.Size(470, 175);
            this.grpTopKhachHang.TabIndex = 4;
            this.grpTopKhachHang.TabStop = false;
            this.grpTopKhachHang.Text = "Khách hàng mua nhiều nhất";
            // 
            // dgvTopKhachHang
            // 
            this.dgvTopKhachHang.AllowUserToAddRows = false;
            this.dgvTopKhachHang.AllowUserToDeleteRows = false;
            this.dgvTopKhachHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopKhachHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopKhachHang.Location = new System.Drawing.Point(3, 20);
            this.dgvTopKhachHang.Name = "dgvTopKhachHang";
            this.dgvTopKhachHang.ReadOnly = true;
            this.dgvTopKhachHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopKhachHang.Size = new System.Drawing.Size(464, 152);
            this.dgvTopKhachHang.TabIndex = 0;
            // 
            // lblTongDoanhThuLabel
            // 
            this.lblTongDoanhThuLabel.AutoSize = true;
            this.lblTongDoanhThuLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongDoanhThuLabel.Location = new System.Drawing.Point(25, 495);
            this.lblTongDoanhThuLabel.Name = "lblTongDoanhThuLabel";
            this.lblTongDoanhThuLabel.Size = new System.Drawing.Size(140, 21);
            this.lblTongDoanhThuLabel.TabIndex = 5;
            this.lblTongDoanhThuLabel.Text = "Tổng doanh thu:";
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblTongDoanhThu.Location = new System.Drawing.Point(175, 490);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(73, 28);
            this.lblTongDoanhThu.TabIndex = 6;
            this.lblTongDoanhThu.Text = "0 VNĐ";
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.btnBaoCaoXml.Name = "btnBaoCaoXml";
            this.btnBaoCaoXml.Text = "Xuất XML";
            this.btnBaoCaoXml.BackColor = System.Drawing.Color.FromArgb(6, 119, 87);
            this.btnBaoCaoXml.ForeColor = System.Drawing.Color.White;
            this.btnBaoCaoXml.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaoCaoXml.Location = new System.Drawing.Point(620, 490);
            this.btnBaoCaoXml.Size = new System.Drawing.Size(140, 35);
            this.Controls.Add(this.btnBaoCaoXml);
            this.btnBaoCaoHtml.Name = "btnBaoCaoHtml";
            this.btnBaoCaoHtml.Text = "Doanh thu HTML";
            this.btnBaoCaoHtml.BackColor = System.Drawing.Color.FromArgb(6, 119, 87);
            this.btnBaoCaoHtml.ForeColor = System.Drawing.Color.White;
            this.btnBaoCaoHtml.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaoCaoHtml.Location = new System.Drawing.Point(770, 490);
            this.btnBaoCaoHtml.Size = new System.Drawing.Size(165, 35);
            this.Controls.Add(this.btnBaoCaoHtml);
            this.ClientSize = new System.Drawing.Size(960, 535);
            this.Controls.Add(this.lblTongDoanhThu);
            this.Controls.Add(this.lblTongDoanhThuLabel);
            this.Controls.Add(this.grpTopKhachHang);
            this.Controls.Add(this.grpTopSanPham);
            this.Controls.Add(this.grpDoanhThu);
            this.Controls.Add(this.grpBoLoc);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "frmThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo cáo Thống kê";
            this.grpBoLoc.ResumeLayout(false);
            this.grpBoLoc.PerformLayout();
            this.grpDoanhThu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.grpTopSanPham.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSanPham)).EndInit();
            this.grpTopKhachHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopKhachHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpBoLoc;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.Button btnXemThongKe;
        private System.Windows.Forms.GroupBox grpDoanhThu;
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.GroupBox grpTopSanPham;
        private System.Windows.Forms.DataGridView dgvTopSanPham;
        private System.Windows.Forms.GroupBox grpTopKhachHang;
        private System.Windows.Forms.DataGridView dgvTopKhachHang;
        private System.Windows.Forms.Label lblTongDoanhThuLabel;
        private System.Windows.Forms.Label lblTongDoanhThu;
    }
}