using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCuaHangTraiCay.Database;

namespace QuanLyCuaHangTraiCay.Forms
{
    public partial class frmDanhMuc : Form
    {
        private bool dangThemMoi = false;

        public frmDanhMuc()
        {
            InitializeComponent();
            frmQuanLyXML.StyleGrid(dgvDanhMuc);
            DangKySuKien();
        }

        private void DangKySuKien()
        {
            this.Shown += (s, e) => {
                LoadDuLieu();
                KhoaDieuKhien(true);
            };
            dgvDanhMuc.CellClick += DgvDanhMuc_CellClick;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLuu.Click += BtnLuu_Click;
        }

        // Khóa hoặc mở khóa các ô nhập liệu & trạng thái các nút
        private void KhoaDieuKhien(bool khoa)
        {
            txtMaDanhMuc.Enabled = !khoa && dangThemMoi; // Chỉ mở ô mã khi thêm mới
            txtTenDanhMuc.Enabled = !khoa;
            txtMoTa.Enabled = !khoa;
            chkTrangThai.Enabled = !khoa;

            btnThem.Enabled = khoa;
            btnSua.Enabled = khoa;
            btnXoa.Enabled = khoa;
            btnLuu.Enabled = !khoa;
        }

        private void XoaTrangInput()
        {
            txtMaDanhMuc.Clear();
            txtTenDanhMuc.Clear();
            txtMoTa.Clear();
            chkTrangThai.Checked = true;
        }

        private async void LoadDuLieu()
        {
            string sql = "SELECT MaDanhMuc, TenDanhMuc, MoTa, TrangThai FROM DanhMuc";
            try { dgvDanhMuc.DataSource = await this.RunDb(() => DBConnection.ExecuteQuery(sql)); }
            catch (Exception ex) { MessageBox.Show(frmQuanLyXML.Error(ex)); }
        }

        private void DgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow r = dgvDanhMuc.Rows[e.RowIndex];
                txtMaDanhMuc.Text = r.Cells["MaDanhMuc"].Value?.ToString();
                txtTenDanhMuc.Text = r.Cells["TenDanhMuc"].Value?.ToString();
                txtMoTa.Text = r.Cells["MoTa"].Value?.ToString();
                chkTrangThai.Checked = Convert.ToBoolean(r.Cells["TrangThai"].Value ?? true);

                // Khi vừa click chọn dòng, khóa các ô lại để chỉ đọc
                dangThemMoi = false;
                KhoaDieuKhien(true);
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            dangThemMoi = true;
            XoaTrangInput();
            KhoaDieuKhien(false);
            txtMaDanhMuc.Focus();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDanhMuc.Text))
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa dưới bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dangThemMoi = false;
            KhoaDieuKhien(false);
            txtTenDanhMuc.Focus();
        }

        private async void BtnLuu_Click(object sender, EventArgs e)
        {
            string ma = txtMaDanhMuc.Text.Trim();
            string ten = txtTenDanhMuc.Text.Trim();
            string moTa = txtMoTa.Text.Trim();
            bool trangThai = chkTrangThai.Checked;

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Mã và Tên danh mục không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ma.StartsWith("DM")) 
            {
                MessageBox.Show("Mã danh mục phải bắt đầu bằng 'DM' (VD: DM001)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (dangThemMoi)
                {
                    string checkSql = "SELECT COUNT(*) FROM DanhMuc WHERE MaDanhMuc = @Ma";
                    int exists = (int)await this.RunDb(() => DBConnection.ExecuteScalar(checkSql, new[] { new SqlParameter("@Ma", ma) }));
                    if (exists > 0)
                    {
                        MessageBox.Show("Mã danh mục đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string insertSql = "INSERT INTO DanhMuc(MaDanhMuc, TenDanhMuc, MoTa, TrangThai) VALUES(@Ma, @Ten, @MoTa, @TrangThai)";
                    await this.WriteDb(insertSql, new[] {
                        new SqlParameter("@Ma", ma),
                        new SqlParameter("@Ten", ten),
                        new SqlParameter("@MoTa", moTa),
                        new SqlParameter("@TrangThai", trangThai)
                    });
                    MessageBox.Show("Thêm danh mục mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string updateSql = "UPDATE DanhMuc SET TenDanhMuc = @Ten, MoTa = @MoTa, TrangThai = @TrangThai WHERE MaDanhMuc = @Ma";
                    await this.WriteDb(updateSql, new[] {
                        new SqlParameter("@Ten", ten),
                        new SqlParameter("@MoTa", moTa),
                        new SqlParameter("@TrangThai", trangThai),
                        new SqlParameter("@Ma", ma)
                    });
                    MessageBox.Show("Cập nhật danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            string ma = txtMaDanhMuc.Text.Trim();
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng chọn danh mục để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa danh mục {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM DanhMuc WHERE MaDanhMuc = @Ma";
                    await this.WriteDb(sql, new[] { new SqlParameter("@Ma", ma) });
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    XoaTrangInput();
                    LoadDuLieu();
                    KhoaDieuKhien(true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa danh mục này do đã có sản phẩm ràng buộc: " + frmQuanLyXML.Error(ex), "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}