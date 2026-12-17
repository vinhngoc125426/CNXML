using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using QuanLyCuaHangTraiCay.Services;
using System.Windows.Forms;
using QuanLyCuaHangTraiCay.Database;

namespace QuanLyCuaHangTraiCay.Forms
{
    public partial class frmSanPham : Form
    {
        private bool dangThemMoi = false;

        private readonly Timer searchTimer = new Timer { Interval = 350 };

        public frmSanPham()
        {
            InitializeComponent();
            frmQuanLyXML.StyleGrid(dgvSanPham);
            DangKySuKien();
        }

        private void DangKySuKien()
        {
            this.Shown += (s, e) => {
                Reload();
                KhoaDieuKhien(true);
            };

            dgvSanPham.CellClick += DgvSanPham_CellClick;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLuu.Click += BtnLuu_Click;

            // Tìm kiếm nâng cao có dấu / không dấu
            btnTimKiem.Click += (s, e) => LoadDuLieu();
            txtTimKiem.TextChanged += (s, e) => { searchTimer.Stop(); searchTimer.Start(); };
            searchTimer.Tick += (s, e) => { if (Enabled) LoadDuLieu(); };
            FormClosed += (s, e) => searchTimer.Dispose();
            cboLocDanhMuc.SelectionChangeCommitted += (s,e) => LoadDuLieu();

            // Sự kiện Xuất / Nhập XML theo quy tắc thống nhất
            btnXuatXML.Click += BtnXuatXML_Click;
            btnNhapXML.Click += BtnNhapXML_Click;
        }

        private void KhoaDieuKhien(bool khoa)
        {
            txtMaSanPham.Enabled = !khoa && dangThemMoi;
            txtTenSanPham.Enabled = !khoa;
            cboDanhMuc.Enabled = !khoa;
            cboNhaCungCap.Enabled = !khoa;
            txtGiaBan.Enabled = !khoa;
            txtGiaNhap.Enabled = !khoa;
            txtSoLuongTon.Enabled = !khoa;
            txtMoTa.Enabled = !khoa;

            btnThem.Enabled = khoa;
            btnSua.Enabled = khoa;
            btnXoa.Enabled = khoa;
            btnLuu.Enabled = !khoa;
            btnNhapXML.Enabled = btnXuatXML.Enabled = khoa;
        }

        private void XoaTrangInput()
        {
            txtMaSanPham.Clear();
            txtTenSanPham.Clear();
            txtGiaBan.Clear();
            txtGiaNhap.Clear();
            txtSoLuongTon.Clear();
            txtMoTa.Clear();
            lblThongBao.Text = "";
        }

        private async void Reload()
        {
            try
            {
                var lists = await this.RunDb(() => new {
                    Categories = DBConnection.ExecuteQuery("SELECT MaDanhMuc, TenDanhMuc FROM DanhMuc"),
                    Suppliers = DBConnection.ExecuteQuery("SELECT MaNCC, TenNCC FROM NhaCungCap")
                });
                LoadCombobox(lists.Categories, lists.Suppliers);
                LoadDuLieu();
            }
            catch (Exception ex) { MessageBox.Show(frmQuanLyXML.Error(ex)); }
        }

        private void LoadCombobox(DataTable categories, DataTable suppliers)
        {
            cboDanhMuc.DataSource = categories;
            cboDanhMuc.DisplayMember = "TenDanhMuc";
            cboDanhMuc.ValueMember = "MaDanhMuc";

            cboNhaCungCap.DataSource = suppliers;
            cboNhaCungCap.DisplayMember = "TenNCC";
            cboNhaCungCap.ValueMember = "MaNCC";

            DataTable dtLoc = categories.Copy();
            DataRow dr = dtLoc.NewRow();
            dr["MaDanhMuc"] = "";
            dr["TenDanhMuc"] = "-- Tất cả --";
            dtLoc.Rows.InsertAt(dr, 0);
            cboLocDanhMuc.DataSource = dtLoc;
            cboLocDanhMuc.DisplayMember = "TenDanhMuc";
            cboLocDanhMuc.ValueMember = "MaDanhMuc";
        }

        private async void LoadDuLieu()
        {
            string sql = @"SELECT sp.MaSanPham, sp.TenSanPham, dm.TenDanhMuc, ncc.TenNCC, 
                                  sp.GiaBan, sp.GiaNhap, sp.SoLuongTon, sp.MoTa, sp.MaDanhMuc, sp.MaNCC
                           FROM SanPham sp
                           JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc
                           JOIN NhaCungCap ncc ON sp.MaNCC = ncc.MaNCC
                           WHERE 1=1";

            string keyword = txtTimKiem.Text.Trim();
            string maDM = cboLocDanhMuc.SelectedValue?.ToString();

            if (!string.IsNullOrEmpty(keyword))
            {
                sql += @" AND (
                            sp.MaSanPham COLLATE SQL_Latin1_General_CP1_CI_AI LIKE '%' + @Keyword + '%' 
                            OR sp.TenSanPham COLLATE SQL_Latin1_General_CP1_CI_AI LIKE '%' + @Keyword + '%'
                         )";
            }
            if (!string.IsNullOrEmpty(maDM))
            {
                sql += " AND sp.MaDanhMuc = @MaDM";
            }

            SqlParameter[] parameters = new[] {
                new SqlParameter("@Keyword", keyword),
                new SqlParameter("@MaDM", maDM ?? "")
            };

            searchTimer.Stop();
            DataTable dt;
            try { dt = await this.RunDb(() => DBConnection.ExecuteQuery(sql, parameters)); }
            catch (Exception ex) { MessageBox.Show(frmQuanLyXML.Error(ex)); return; }
            lblThongBao.Text = dt.Rows.Count == 0 ? "Không có sản phẩm phù hợp." : dt.Rows.Count + " sản phẩm · Ctrl hoặc Shift để chọn nhiều dòng.";
            dgvSanPham.DataSource = dt;
            if (dgvSanPham.Columns.Contains("MaDanhMuc")) dgvSanPham.Columns["MaDanhMuc"].Visible = false;
            if (dgvSanPham.Columns.Contains("MaNCC")) dgvSanPham.Columns["MaNCC"].Visible = false;
        }

        private void DgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow r = dgvSanPham.Rows[e.RowIndex];
                txtMaSanPham.Text = r.Cells["MaSanPham"].Value?.ToString();
                txtTenSanPham.Text = r.Cells["TenSanPham"].Value?.ToString();
                txtGiaBan.Text = r.Cells["GiaBan"].Value?.ToString();
                txtGiaNhap.Text = r.Cells["GiaNhap"].Value?.ToString();
                txtSoLuongTon.Text = r.Cells["SoLuongTon"].Value?.ToString();
                txtMoTa.Text = r.Cells["MoTa"].Value?.ToString();

                cboDanhMuc.SelectedValue = r.Cells["MaDanhMuc"].Value?.ToString();
                cboNhaCungCap.SelectedValue = r.Cells["MaNCC"].Value?.ToString();

                dangThemMoi = false;
                KhoaDieuKhien(true);
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            dangThemMoi = true;
            XoaTrangInput();
            KhoaDieuKhien(false);
            txtMaSanPham.Focus();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSanPham.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa dưới bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dangThemMoi = false;
            KhoaDieuKhien(false);
            txtTenSanPham.Focus();
        }

        private async void BtnLuu_Click(object sender, EventArgs e)
        {
            string ma = txtMaSanPham.Text.Trim();
            string ten = txtTenSanPham.Text.Trim();
            string maDM = cboDanhMuc.SelectedValue?.ToString();
            string maNCC = cboNhaCungCap.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || !ma.StartsWith("SP")) 
            {
                MessageBox.Show("Mã sản phẩm phải bắt đầu bằng 'SP' và không để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtGiaBan.Text, out decimal giaBan) ||
                !decimal.TryParse(txtGiaNhap.Text, out decimal giaNhap) ||
                !int.TryParse(txtSoLuongTon.Text, out int soLuongTon))
            {
                MessageBox.Show("Giá bán, giá nhập và tồn kho phải là số hợp lệ!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (giaBan <= 0 || giaNhap <= 0 || soLuongTon < 0 || maDM == null || maNCC == null)
            {
                MessageBox.Show("Chọn danh mục và nhà cung cấp, nhập giá dương và tồn kho không âm.");
                return;
            }
            if (giaBan < giaNhap) 
            {
                MessageBox.Show("Giá bán phải lớn hơn hoặc bằng giá nhập (GiaBan >= GiaNhap)!", "Quy tắc định giá", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                return;
            }

            try
            {
                if (dangThemMoi)
                {
                    string sql = @"INSERT INTO SanPham(MaSanPham, TenSanPham, MaDanhMuc, MaNCC, GiaBan, GiaNhap, SoLuongTon, MoTa)
                                   VALUES(@Ma, @Ten, @DM, @NCC, @GiaBan, @GiaNhap, @Ton, @MoTa)";
                    await this.WriteDb(sql, new[] {
                        new SqlParameter("@Ma", ma),
                        new SqlParameter("@Ten", ten),
                        new SqlParameter("@DM", maDM),
                        new SqlParameter("@NCC", maNCC),
                        new SqlParameter("@GiaBan", giaBan),
                        new SqlParameter("@GiaNhap", giaNhap),
                        new SqlParameter("@Ton", soLuongTon),
                        new SqlParameter("@MoTa", txtMoTa.Text.Trim())
                    });
                    MessageBox.Show("Thêm sản phẩm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string sql = @"UPDATE SanPham 
                                   SET TenSanPham = @Ten, MaDanhMuc = @DM, MaNCC = @NCC, GiaBan = @GiaBan, 
                                       GiaNhap = @GiaNhap, SoLuongTon = @Ton, MoTa = @MoTa
                                   WHERE MaSanPham = @Ma";
                    await this.WriteDb(sql, new[] {
                        new SqlParameter("@Ten", ten),
                        new SqlParameter("@DM", maDM),
                        new SqlParameter("@NCC", maNCC),
                        new SqlParameter("@GiaBan", giaBan),
                        new SqlParameter("@GiaNhap", giaNhap),
                        new SqlParameter("@Ton", soLuongTon),
                        new SqlParameter("@MoTa", txtMoTa.Text.Trim()),
                        new SqlParameter("@Ma", ma)
                    });
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDuLieu();
                KhoaDieuKhien(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + frmQuanLyXML.Error(ex), "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaSanPham.Text.Trim();
            if (string.IsNullOrEmpty(ma)) return;

            if (MessageBox.Show($"Xác nhận xóa sản phẩm {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    await this.WriteDb("DELETE FROM SanPham WHERE MaSanPham = @Ma", new[] { new SqlParameter("@Ma", ma) });
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    XoaTrangInput();
                    LoadDuLieu();
                    KhoaDieuKhien(true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa vì sản phẩm này đã phát sinh đơn hàng: " + frmQuanLyXML.Error(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnXuatXML_Click(object sender, EventArgs e)
        {
            var rows = dgvSanPham.Rows.Cast<DataGridViewRow>();
            if (dgvSanPham.SelectedRows.Count > 0)
            {
                var answer = MessageBox.Show("Có · Chỉ xuất dòng đã chọn\nKhông · Xuất tất cả kết quả lọc",
                    "Phạm vi xuất", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (answer == DialogResult.Cancel) return;
                if (answer == DialogResult.Yes) rows = dgvSanPham.SelectedRows.Cast<DataGridViewRow>();
            }
            var ids = rows.Select(r => r.Cells["MaSanPham"].Value.ToString()).ToArray();
            if (ids.Length == 0) { MessageBox.Show("Không có sản phẩm để xuất."); return; }
            OpenXml(new ExportFilter { Selected = ids });
        }

        private void BtnNhapXML_Click(object sender, EventArgs e) => OpenXml(null);

        private void OpenXml(ExportFilter filter)
        {
            using (var form = new frmQuanLyXML(filter, filter == null))
            {
                form.ShowDialog(this);
                if (form.Imported)
                {
                    XoaTrangInput();
                    KhoaDieuKhien(true);
                    Reload();
                }
            }
        }
    }
}
