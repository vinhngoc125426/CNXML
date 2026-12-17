using QuanLyCuaHangTraiCay.Services;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCuaHangTraiCay.Database;

namespace QuanLyCuaHangTraiCay.Forms
{
    public partial class frmLapDonHang : Form
    {
        private DataTable dtChiTietTam;
        private string lastOrder;

        public frmLapDonHang()
        {
            InitializeComponent();
            KhoiTaoBangTam();
            DangKySuKien();
        }

        private void KhoiTaoBangTam()
        {
            dtChiTietTam = new DataTable();
            dtChiTietTam.Columns.Add("MaSanPham", typeof(string));
            dtChiTietTam.Columns.Add("TenSanPham", typeof(string));
            dtChiTietTam.Columns.Add("SoLuong", typeof(int));
            dtChiTietTam.Columns.Add("DonGia", typeof(decimal));
            dtChiTietTam.Columns.Add("ThanhTien", typeof(decimal));

            dgvChiTietDonTam.AutoGenerateColumns = false;
            dgvChiTietDonTam.DataSource = dtChiTietTam;
        }

        private void DangKySuKien()
        {
            frmQuanLyXML.StyleGrid(dgvChiTietDonTam);
            btnXuatDon.Enabled = btnHoaDon.Enabled = false;
            btnXuatDon.Click += (s,e) => XemDon(false);
            btnHoaDon.Click += (s,e) => XemDon(true);
            this.Shown += (s, e) => {
                LoadTrangThai();
                Reload();
            };

            cboSanPham.SelectedIndexChanged += CboSanPham_SelectedIndexChanged;
            chkMuaTrucTiep.CheckedChanged += (s, e) => {
                dtpNgayGiao.Enabled = !chkMuaTrucTiep.Checked;
            };
            btnThemVaoDon.Click += BtnThemVaoDon_Click;
            btnHuyDong.Click += BtnHuyDong_Click;
            btnLuuDonHang.Click += BtnLuuDonHang_Click;
            btnLamMoiDon.Click += (s, e) => LamMoiDon();
        }

        private void LoadTrangThai()
        {
            DataTable dtTrangThai = new DataTable();
            dtTrangThai.Columns.Add("Key", typeof(string));
            dtTrangThai.Columns.Add("Name", typeof(string));

            dtTrangThai.Rows.Add("CHO_XU_LY", "Chờ xử lý");
            dtTrangThai.Rows.Add("DANG_GIAO", "Đang giao");
            dtTrangThai.Rows.Add("DA_GIAO", "Đã giao");
            dtTrangThai.Rows.Add("DA_HUY", "Đã hủy");

            cboTrangThai.DataSource = dtTrangThai;
            cboTrangThai.DisplayMember = "Name";
            cboTrangThai.ValueMember = "Key";
            cboTrangThai.SelectedValue = "CHO_XU_LY";
        }

        private void XemDon(bool html)
        {
            var filter = new ExportFilter { Type = "DonHang", Ids = lastOrder };
            using (var form = new frmQuanLyXML(filter, false, html ? "HoaDon" : null))
            {
                form.ShowDialog(this);
                if (form.Imported) Reload();
            }
        }

        private async void Reload()
        {
            btnLuuDonHang.Enabled = false;
            try
            {
                var data = await this.RunDb(() => new
                {
                    Customers = DBConnection.ExecuteQuery("SELECT MaKhachHang, HoTen FROM KhachHang"),
                    Products = DBConnection.ExecuteQuery("SELECT MaSanPham, TenSanPham, GiaBan, SoLuongTon FROM SanPham WHERE TrangThai = 1"),
                    Next = DBConnection.ExecuteScalar("SELECT ISNULL(MAX(TRY_CONVERT(int,SUBSTRING(MaDonHang,3,8))),0)+1 FROM DonHang")
                });
                txtMaDonHang.Text = "DH" + Convert.ToInt32(data.Next).ToString("D3");
                cboKhachHang.DisplayMember = "HoTen";
                cboKhachHang.ValueMember = "MaKhachHang";
                cboKhachHang.DataSource = data.Customers;
                cboSanPham.DisplayMember = "TenSanPham";
                cboSanPham.ValueMember = "MaSanPham";
                cboSanPham.DataSource = data.Products;
                CapNhatThongTinSanPhamDangChon();
                btnLuuDonHang.Enabled = true;
            }
            catch (Exception ex) { MessageBox.Show("Không tải được đơn mới. " + frmQuanLyXML.Error(ex)); }
        }

        private void CboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatThongTinSanPhamDangChon();
        }

        private void CapNhatThongTinSanPhamDangChon()
        {
            if (cboSanPham.SelectedItem != null && cboSanPham.SelectedValue != null)
            {
                DataRowView drv = cboSanPham.SelectedItem as DataRowView;
                if (drv != null)
                {
                    decimal gia = Convert.ToDecimal(drv["GiaBan"]);
                    int tonKho = Convert.ToInt32(drv["SoLuongTon"]);
                    lblGiaBan.Text = $"Giá bán: {gia:N0} VNĐ";
                    lblSoLuongTonHienCo.Text = $"Tồn kho: {tonKho}";
                }
            }
        }

        private void BtnThemVaoDon_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem == null) return;

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuongMua) || soLuongMua <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng mua hợp lệ (> 0)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView drv = (DataRowView)cboSanPham.SelectedItem;
            string maSP = drv["MaSanPham"].ToString();
            string tenSP = drv["TenSanPham"].ToString();
            decimal donGia = Convert.ToDecimal(drv["GiaBan"]);
            int tonKho = Convert.ToInt32(drv["SoLuongTon"]);

            int soLuongDaChon = 0;
            DataRow existingRow = null;
            foreach (DataRow r in dtChiTietTam.Rows)
            {
                if (r["MaSanPham"].ToString() == maSP)
                {
                    existingRow = r;
                    soLuongDaChon = Convert.ToInt32(r["SoLuong"]);
                    break;
                }
            }

            if (soLuongMua > tonKho - soLuongDaChon)
            {
                MessageBox.Show($"Không đủ tồn kho! Tồn hiện có: {tonKho}, bạn đã thêm: {soLuongDaChon}.", "Hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existingRow != null)
            {
                existingRow["SoLuong"] = soLuongDaChon + soLuongMua;
                existingRow["ThanhTien"] = (soLuongDaChon + soLuongMua) * donGia;
            }
            else
            {
                DataRow newRow = dtChiTietTam.NewRow();
                newRow["MaSanPham"] = maSP;
                newRow["TenSanPham"] = tenSP;
                newRow["SoLuong"] = soLuongMua;
                newRow["DonGia"] = donGia;
                newRow["ThanhTien"] = soLuongMua * donGia;
                dtChiTietTam.Rows.Add(newRow);
            }

            TinhTongTien();
            txtSoLuong.Text = "1";
        }

        private void BtnHuyDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTietDonTam.CurrentRow != null && dgvChiTietDonTam.CurrentRow.Index >= 0)
            {
                ((DataRowView)dgvChiTietDonTam.CurrentRow.DataBoundItem).Delete();
                TinhTongTien();
            }
        }

        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow r in dtChiTietTam.Rows)
            {
                tong += Convert.ToDecimal(r["ThanhTien"]);
            }
            lblTongTien.Text = $"{tong:N0} VNĐ";
        }

        private void LamMoiDon()
        {
            dtChiTietTam.Clear();
            TinhTongTien();
            txtSoLuong.Text = "1";
            txtGhiChu.Clear();
            chkMuaTrucTiep.Checked = true;
            dtpNgayGiao.Value = DateTime.Now;
            cboTrangThai.SelectedValue = "CHO_XU_LY";
            Reload();
        }

        private async void BtnLuuDonHang_Click(object sender, EventArgs e)
        {
            if (dtChiTietTam.Rows.Count == 0)
            {
                MessageBox.Show("Đơn hàng chưa có sản phẩm nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDH = txtMaDonHang.Text.Trim();
            string maKH = cboKhachHang.SelectedValue.ToString();
            string trangThai = cboTrangThai.SelectedValue?.ToString() ?? "CHO_XU_LY";
            string ghiChu = txtGhiChu.Text.Trim();

            // Nếu mua trực tiếp -> NgayGiao = null; nếu đặt giao -> lấy ngày trên picker
            object ngayGiaoValue = chkMuaTrucTiep.Checked ? (object)DBNull.Value : dtpNgayGiao.Value;

            var lines = dtChiTietTam.Copy();
            try
            {
                await this.RunDb(() =>
                {
                    SaveOrder(maDH, maKH, trangThai, ghiChu, ngayGiaoValue, lines);
                    return true;
                });
            }
            catch (Exception ex) { MessageBox.Show(frmQuanLyXML.Error(ex), "Lỗi lập đơn hàng"); return; }

            lastOrder = maDH;
            btnXuatDon.Enabled = btnHoaDon.Enabled = true;
            btnXuatDon.Text = "Xuất XML · " + maDH;
            MessageBox.Show("Đã lưu đơn " + maDH + ". Có thể xuất XML hoặc xem hóa đơn ở góc dưới bên trái.");
            LamMoiDon();
        }

        internal static void SaveOrder(string maDH, string maKH, string trangThai, string ghiChu, object ngayGiaoValue, DataTable lines)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert DonHang với đầy đủ TrangThai, NgayGiao, GhiChu
                        string insertDonHang = @"INSERT INTO DonHang(MaDonHang, MaKhachHang, NgayDat, NgayGiao, TongTien, TrangThai, GhiChu)
                                                 VALUES(@MaDH, @MaKH, GETDATE(), @NgayGiao, 0, @TrangThai, @GhiChu)";
                        using (SqlCommand cmd = new SqlCommand(insertDonHang, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@MaDH", maDH);
                            cmd.Parameters.AddWithValue("@MaKH", maKH);
                            cmd.Parameters.AddWithValue("@NgayGiao", ngayGiaoValue);
                            cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                            cmd.Parameters.AddWithValue("@GhiChu", string.IsNullOrEmpty(ghiChu) ? (object)DBNull.Value : ghiChu);
                            cmd.ExecuteNonQuery();
                        }

                        decimal tongTien = 0;

                        // 2. Insert ChiTietDonHang & Trừ tồn kho SanPham
                        foreach (DataRow r in lines.Rows)
                        {
                            string maSP = r["MaSanPham"].ToString();
                            int sl = Convert.ToInt32(r["SoLuong"]);
                            decimal gia = Convert.ToDecimal(r["DonGia"]);
                            tongTien += (sl * gia);

                            string insertCT = @"INSERT INTO ChiTietDonHang(MaDonHang, MaSanPham, SoLuong, DonGia)
                                                VALUES(@MaDH, @MaSP, @SL, @Gia)";
                            using (SqlCommand cmdCT = new SqlCommand(insertCT, conn, trans))
                            {
                                cmdCT.Parameters.AddWithValue("@MaDH", maDH);
                                cmdCT.Parameters.AddWithValue("@MaSP", maSP);
                                cmdCT.Parameters.AddWithValue("@SL", sl);
                                cmdCT.Parameters.AddWithValue("@Gia", gia);
                                cmdCT.ExecuteNonQuery();
                            }

                            string updateKho = @"UPDATE SanPham SET SoLuongTon = SoLuongTon - @SL WHERE MaSanPham = @MaSP AND SoLuongTon >= @SL";
                            using (SqlCommand cmdKho = new SqlCommand(updateKho, conn, trans))
                            {
                                cmdKho.Parameters.AddWithValue("@SL", sl);
                                cmdKho.Parameters.AddWithValue("@MaSP", maSP);
                                if (cmdKho.ExecuteNonQuery() != 1) throw new DataException("Không đủ tồn kho của " + maSP);
                            }
                        }

                        // 3. Cập nhật lại tổng tiền cho DonHang
                        string updateTongTien = @"UPDATE DonHang SET TongTien = @TongTien WHERE MaDonHang = @MaDH";
                        using (SqlCommand cmdTT = new SqlCommand(updateTongTien, conn, trans))
                        {
                            cmdTT.Parameters.AddWithValue("@TongTien", tongTien);
                            cmdTT.Parameters.AddWithValue("@MaDH", maDH);
                            cmdTT.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        if (trans.Connection != null) trans.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
