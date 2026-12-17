namespace QuanLyCuaHangTraiCay.Forms
{
    partial class frmLapDonHang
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

        private System.Windows.Forms.Button btnXuatDon;

        private System.Windows.Forms.Button btnHoaDon;

        private void InitializeComponent()
        {
            this.btnHoaDon = new System.Windows.Forms.Button();
            this.btnXuatDon = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpThongTinDon = new System.Windows.Forms.GroupBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.dtpNgayGiao = new System.Windows.Forms.DateTimePicker();
            this.lblNgayGiao = new System.Windows.Forms.Label();
            this.chkMuaTrucTiep = new System.Windows.Forms.CheckBox();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblKH = new System.Windows.Forms.Label();
            this.txtMaDonHang = new System.Windows.Forms.TextBox();
            this.lblMaDH = new System.Windows.Forms.Label();
            this.grpChonHang = new System.Windows.Forms.GroupBox();
            this.btnThemVaoDon = new System.Windows.Forms.Button();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.lblSL = new System.Windows.Forms.Label();
            this.lblSoLuongTonHienCo = new System.Windows.Forms.Label();
            this.lblGiaBan = new System.Windows.Forms.Label();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.lblSP = new System.Windows.Forms.Label();
            this.dgvChiTietDonTam = new System.Windows.Forms.DataGridView();
            this.colMaSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnHuyDong = new System.Windows.Forms.Button();
            this.lblTongTienLabel = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnLuuDonHang = new System.Windows.Forms.Button();
            this.btnLamMoiDon = new System.Windows.Forms.Button();
            this.grpThongTinDon.SuspendLayout();
            this.grpChonHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDonTam)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(924, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "LẬP ĐƠN HÀNG MỚI";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpThongTinDon
            // 
            this.grpThongTinDon.Controls.Add(this.txtGhiChu);
            this.grpThongTinDon.Controls.Add(this.lblGhiChu);
            this.grpThongTinDon.Controls.Add(this.dtpNgayGiao);
            this.grpThongTinDon.Controls.Add(this.lblNgayGiao);
            this.grpThongTinDon.Controls.Add(this.chkMuaTrucTiep);
            this.grpThongTinDon.Controls.Add(this.cboTrangThai);
            this.grpThongTinDon.Controls.Add(this.lblTrangThai);
            this.grpThongTinDon.Controls.Add(this.cboKhachHang);
            this.grpThongTinDon.Controls.Add(this.lblKH);
            this.grpThongTinDon.Controls.Add(this.txtMaDonHang);
            this.grpThongTinDon.Controls.Add(this.lblMaDH);
            this.grpThongTinDon.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpThongTinDon.Location = new System.Drawing.Point(20, 43);
            this.grpThongTinDon.Name = "grpThongTinDon";
            this.grpThongTinDon.Size = new System.Drawing.Size(884, 105);
            this.grpThongTinDon.TabIndex = 1;
            this.grpThongTinDon.TabStop = false;
            this.grpThongTinDon.Text = "Thông tin chung đơn hàng";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGhiChu.Location = new System.Drawing.Point(645, 62);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(225, 24);
            this.txtGhiChu.TabIndex = 9;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGhiChu.Location = new System.Drawing.Point(575, 65);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(54, 17);
            this.lblGhiChu.TabIndex = 8;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // dtpNgayGiao
            // 
            this.dtpNgayGiao.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayGiao.Enabled = false;
            this.dtpNgayGiao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayGiao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayGiao.Location = new System.Drawing.Point(645, 25);
            this.dtpNgayGiao.Name = "dtpNgayGiao";
            this.dtpNgayGiao.Size = new System.Drawing.Size(225, 24);
            this.dtpNgayGiao.TabIndex = 7;
            // 
            // lblNgayGiao
            // 
            this.lblNgayGiao.AutoSize = true;
            this.lblNgayGiao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNgayGiao.Location = new System.Drawing.Point(575, 28);
            this.lblNgayGiao.Name = "lblNgayGiao";
            this.lblNgayGiao.Size = new System.Drawing.Size(71, 17);
            this.lblNgayGiao.TabIndex = 6;
            this.lblNgayGiao.Text = "Ngày giao:";
            // 
            // chkMuaTrucTiep
            // 
            this.chkMuaTrucTiep.AutoSize = true;
            this.chkMuaTrucTiep.Checked = true;
            this.chkMuaTrucTiep.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMuaTrucTiep.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkMuaTrucTiep.Location = new System.Drawing.Point(340, 64);
            this.chkMuaTrucTiep.Name = "chkMuaTrucTiep";
            this.chkMuaTrucTiep.Size = new System.Drawing.Size(217, 19);
            this.chkMuaTrucTiep.TabIndex = 5;
            this.chkMuaTrucTiep.Text = "Mua trực tiếp (Không hẹn ngày giao)";
            this.chkMuaTrucTiep.UseVisualStyleBackColor = true;
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Location = new System.Drawing.Point(100, 62);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(215, 24);
            this.cboTrangThai.TabIndex = 4;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTrangThai.Location = new System.Drawing.Point(15, 65);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(70, 17);
            this.lblTrangThai.TabIndex = 3;
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(340, 25);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(215, 24);
            this.cboKhachHang.TabIndex = 2;
            // 
            // lblKH
            // 
            this.lblKH.AutoSize = true;
            this.lblKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKH.Location = new System.Drawing.Point(260, 28);
            this.lblKH.Name = "lblKH";
            this.lblKH.Size = new System.Drawing.Size(80, 17);
            this.lblKH.TabIndex = 1;
            this.lblKH.Text = "Khách hàng:";
            // 
            // txtMaDonHang
            // 
            this.txtMaDonHang.BackColor = System.Drawing.SystemColors.Info;
            this.txtMaDonHang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtMaDonHang.ForeColor = System.Drawing.Color.Blue;
            this.txtMaDonHang.Location = new System.Drawing.Point(100, 25);
            this.txtMaDonHang.Name = "txtMaDonHang";
            this.txtMaDonHang.ReadOnly = true;
            this.txtMaDonHang.Size = new System.Drawing.Size(140, 24);
            this.txtMaDonHang.TabIndex = 0;
            // 
            // lblMaDH
            // 
            this.lblMaDH.AutoSize = true;
            this.lblMaDH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaDH.Location = new System.Drawing.Point(15, 28);
            this.lblMaDH.Name = "lblMaDH";
            this.lblMaDH.Size = new System.Drawing.Size(53, 17);
            this.lblMaDH.TabIndex = 0;
            this.lblMaDH.Text = "Mã ĐH:";
            // 
            // grpChonHang
            // 
            this.grpChonHang.Controls.Add(this.btnThemVaoDon);
            this.grpChonHang.Controls.Add(this.txtSoLuong);
            this.grpChonHang.Controls.Add(this.lblSL);
            this.grpChonHang.Controls.Add(this.lblSoLuongTonHienCo);
            this.grpChonHang.Controls.Add(this.lblGiaBan);
            this.grpChonHang.Controls.Add(this.cboSanPham);
            this.grpChonHang.Controls.Add(this.lblSP);
            this.grpChonHang.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpChonHang.Location = new System.Drawing.Point(20, 154);
            this.grpChonHang.Name = "grpChonHang";
            this.grpChonHang.Size = new System.Drawing.Size(884, 80);
            this.grpChonHang.TabIndex = 2;
            this.grpChonHang.TabStop = false;
            this.grpChonHang.Text = "Chọn trái cây";
            // 
            // btnThemVaoDon
            // 
            this.btnThemVaoDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnThemVaoDon.FlatAppearance.BorderSize = 0;
            this.btnThemVaoDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemVaoDon.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemVaoDon.ForeColor = System.Drawing.Color.White;
            this.btnThemVaoDon.Location = new System.Drawing.Point(735, 30);
            this.btnThemVaoDon.Name = "btnThemVaoDon";
            this.btnThemVaoDon.Size = new System.Drawing.Size(135, 32);
            this.btnThemVaoDon.TabIndex = 6;
            this.btnThemVaoDon.Text = "➕ Thêm vào đơn";
            this.btnThemVaoDon.UseVisualStyleBackColor = false;
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSoLuong.Location = new System.Drawing.Point(645, 34);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(75, 24);
            this.txtSoLuong.TabIndex = 5;
            this.txtSoLuong.Text = "1";
            // 
            // lblSL
            // 
            this.lblSL.AutoSize = true;
            this.lblSL.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSL.Location = new System.Drawing.Point(580, 37);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(64, 17);
            this.lblSL.TabIndex = 4;
            this.lblSL.Text = "Số lượng:";
            // 
            // lblSoLuongTonHienCo
            // 
            this.lblSoLuongTonHienCo.AutoSize = true;
            this.lblSoLuongTonHienCo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSoLuongTonHienCo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblSoLuongTonHienCo.Location = new System.Drawing.Point(475, 37);
            this.lblSoLuongTonHienCo.Name = "lblSoLuongTonHienCo";
            this.lblSoLuongTonHienCo.Size = new System.Drawing.Size(76, 17);
            this.lblSoLuongTonHienCo.TabIndex = 3;
            this.lblSoLuongTonHienCo.Text = "Tồn kho: 0";
            // 
            // lblGiaBan
            // 
            this.lblGiaBan.AutoSize = true;
            this.lblGiaBan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGiaBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblGiaBan.Location = new System.Drawing.Point(340, 37);
            this.lblGiaBan.Name = "lblGiaBan";
            this.lblGiaBan.Size = new System.Drawing.Size(107, 17);
            this.lblGiaBan.TabIndex = 2;
            this.lblGiaBan.Text = "Giá bán: 0 VNĐ";
            // 
            // cboSanPham
            // 
            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboSanPham.FormattingEnabled = true;
            this.cboSanPham.Location = new System.Drawing.Point(100, 34);
            this.cboSanPham.Name = "cboSanPham";
            this.cboSanPham.Size = new System.Drawing.Size(215, 24);
            this.cboSanPham.TabIndex = 1;
            // 
            // lblSP
            // 
            this.lblSP.AutoSize = true;
            this.lblSP.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSP.Location = new System.Drawing.Point(15, 37);
            this.lblSP.Name = "lblSP";
            this.lblSP.Size = new System.Drawing.Size(69, 17);
            this.lblSP.TabIndex = 0;
            this.lblSP.Text = "Sản phẩm:";
            // 
            // dgvChiTietDonTam
            // 
            this.dgvChiTietDonTam.AllowUserToAddRows = false;
            this.dgvChiTietDonTam.AllowUserToDeleteRows = false;
            this.dgvChiTietDonTam.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietDonTam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietDonTam.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaSP,
            this.colTenSP,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien});
            this.dgvChiTietDonTam.Location = new System.Drawing.Point(20, 240);
            this.dgvChiTietDonTam.MultiSelect = false;
            this.dgvChiTietDonTam.Name = "dgvChiTietDonTam";
            this.dgvChiTietDonTam.ReadOnly = true;
            this.dgvChiTietDonTam.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietDonTam.Size = new System.Drawing.Size(884, 205);
            this.dgvChiTietDonTam.TabIndex = 3;
            // 
            // colMaSP
            // 
            this.colMaSP.DataPropertyName = "MaSanPham";
            this.colMaSP.HeaderText = "Mã SP";
            this.colMaSP.Name = "colMaSP";
            this.colMaSP.ReadOnly = true;
            // 
            // colTenSP
            // 
            this.colTenSP.DataPropertyName = "TenSanPham";
            this.colTenSP.HeaderText = "Tên Sản Phẩm";
            this.colTenSP.Name = "colTenSP";
            this.colTenSP.ReadOnly = true;
            // 
            // colSoLuong
            // 
            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.HeaderText = "Số Lượng";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.HeaderText = "Đơn Giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            // 
            // colThanhTien
            // 
            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.HeaderText = "Thành Tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            // 
            // btnHuyDong
            // 
            this.btnHuyDong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnHuyDong.Location = new System.Drawing.Point(20, 455);
            this.btnHuyDong.Name = "btnHuyDong";
            this.btnHuyDong.Size = new System.Drawing.Size(130, 32);
            this.btnHuyDong.TabIndex = 4;
            this.btnHuyDong.Text = "🗑 Hủy dòng chọn";
            this.btnHuyDong.UseVisualStyleBackColor = true;
            // 
            // lblTongTienLabel
            // 
            this.lblTongTienLabel.AutoSize = true;
            this.lblTongTienLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongTienLabel.Location = new System.Drawing.Point(510, 460);
            this.lblTongTienLabel.Name = "lblTongTienLabel";
            this.lblTongTienLabel.Size = new System.Drawing.Size(91, 21);
            this.lblTongTienLabel.TabIndex = 5;
            this.lblTongTienLabel.Text = "Tổng tiền:";
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblTongTien.Location = new System.Drawing.Point(610, 453);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(81, 30);
            this.lblTongTien.TabIndex = 6;
            this.lblTongTien.Text = "0 VNĐ";
            // 
            // btnLuuDonHang
            // 
            this.btnLuuDonHang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnLuuDonHang.FlatAppearance.BorderSize = 0;
            this.btnLuuDonHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuDonHang.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLuuDonHang.ForeColor = System.Drawing.Color.White;
            this.btnLuuDonHang.Location = new System.Drawing.Point(560, 500);
            this.btnLuuDonHang.Name = "btnLuuDonHang";
            this.btnLuuDonHang.Size = new System.Drawing.Size(180, 40);
            this.btnLuuDonHang.TabIndex = 7;
            this.btnLuuDonHang.Text = "💾 Lưu đơn hàng";
            this.btnLuuDonHang.UseVisualStyleBackColor = false;
            // 
            // btnLamMoiDon
            // 
            this.btnLamMoiDon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoiDon.Location = new System.Drawing.Point(754, 500);
            this.btnLamMoiDon.Name = "btnLamMoiDon";
            this.btnLamMoiDon.Size = new System.Drawing.Size(150, 40);
            this.btnLamMoiDon.TabIndex = 8;
            this.btnLamMoiDon.Text = "Hủy / Lập đơn mới";
            this.btnLamMoiDon.UseVisualStyleBackColor = true;
            // 
            // frmLapDonHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.btnXuatDon.Name = "btnXuatDon";
            this.btnXuatDon.Text = "Xuất XML đơn vừa lưu";
            this.btnXuatDon.BackColor = System.Drawing.Color.FromArgb(6, 119, 87);
            this.btnXuatDon.ForeColor = System.Drawing.Color.White;
            this.btnXuatDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatDon.Location = new System.Drawing.Point(20, 500);
            this.btnXuatDon.Size = new System.Drawing.Size(182, 40);
            this.Controls.Add(this.btnXuatDon);
            this.btnHoaDon.Name = "btnHoaDon";
            this.btnHoaDon.Text = "Hóa đơn HTML";
            this.btnHoaDon.BackColor = System.Drawing.Color.FromArgb(6, 119, 87);
            this.btnHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoaDon.Location = new System.Drawing.Point(210, 500);
            this.btnHoaDon.Size = new System.Drawing.Size(150, 40);
            this.Controls.Add(this.btnHoaDon);
            this.ClientSize = new System.Drawing.Size(924, 555);
            this.Controls.Add(this.btnLamMoiDon);
            this.Controls.Add(this.btnLuuDonHang);
            this.Controls.Add(this.lblTongTien);
            this.Controls.Add(this.lblTongTienLabel);
            this.Controls.Add(this.btnHuyDong);
            this.Controls.Add(this.dgvChiTietDonTam);
            this.Controls.Add(this.grpChonHang);
            this.Controls.Add(this.grpThongTinDon);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "frmLapDonHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lập đơn bán hàng";
            this.grpThongTinDon.ResumeLayout(false);
            this.grpThongTinDon.PerformLayout();
            this.grpChonHang.ResumeLayout(false);
            this.grpChonHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDonTam)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpThongTinDon;
        private System.Windows.Forms.TextBox txtMaDonHang;
        private System.Windows.Forms.Label lblMaDH;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblKH;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.CheckBox chkMuaTrucTiep;
        private System.Windows.Forms.DateTimePicker dtpNgayGiao;
        private System.Windows.Forms.Label lblNgayGiao;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.GroupBox grpChonHang;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblSP;
        private System.Windows.Forms.Label lblGiaBan;
        private System.Windows.Forms.Label lblSoLuongTonHienCo;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.Button btnThemVaoDon;
        private System.Windows.Forms.DataGridView dgvChiTietDonTam;
        private System.Windows.Forms.Button btnHuyDong;
        private System.Windows.Forms.Label lblTongTienLabel;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnLuuDonHang;
        private System.Windows.Forms.Button btnLamMoiDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
    }
}