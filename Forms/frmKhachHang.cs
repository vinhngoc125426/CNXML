using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCuaHangTraiCay.Database;
using QuanLyCuaHangTraiCay.Utils;

namespace QuanLyCuaHangTraiCay.Forms
{
    public partial class frmKhachHang : Form
    {
        private bool dangThemMoi = false;

        public frmKhachHang()
        {
            InitializeComponent();
            frmQuanLyXML.StyleGrid(dgvKhachHang);
            DangKySuKien();
        }

        private void DangKySuKien()
        {
            this.Shown += (s, e) => {
                LoadDuLieu();
                KhoaDieuKhien(true);
            };
            dgvKhachHang.CellClick += DgvKhachHang_CellClick;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLuu.Click += BtnLuu_Click;
        }

        private void KhoaDieuKhien(bool khoa)
        {
            txtMaKhachHang.Enabled = !khoa && dangThemMoi;
            txtHoTen.Enabled = !khoa;
            txtSoDienThoai.Enabled = !khoa;
            txtDiaChi.Enabled = !khoa;
            txtEmail.Enabled = !khoa;
            dtpNgayDangKy.Enabled = !khoa;

            btnThem.Enabled = khoa;
            btnSua.Enabled = khoa;
            btnXoa.Enabled = khoa;
            btnLuu.Enabled = !khoa;
        }

        private void XoaTrangInput()
        {
            txtMaKhachHang.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            dtpNgayDangKy.Value = DateTime.Now;
        }

        private async void LoadDuLieu()
        {
            string sql = "SELECT MaKhachHang, HoTen, SoDienThoai, DiaChi, Email, NgayDangKy FROM KhachHang";
            try { dgvKhachHang.DataSource = await this.RunDb(() => DBConnection.ExecuteQuery(sql)); }
            catch (Exception ex) { MessageBox.Show(frmQuanLyXML.Error(ex)); }
        }

        private void DgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow r = dgvKhachHang.Rows[e.RowIndex];
                txtMaKhachHang.Text = r.Cells["MaKhachHang"].Value?.ToString();
                txtHoTen.Text = r.Cells["HoTen"].Value?.ToString();
                txtSoDienThoai.Text = r.Cells["SoDienThoai"].Value?.ToString();
                txtDiaChi.Text = r.Cells["DiaChi"].Value?.ToString();
                txtEmail.Text = r.Cells["Email"].Value?.ToString();
                if (DateTime.TryParse(r.Cells["NgayDangKy"].Value?.ToString(), out DateTime ngayDK))
                {
                    dtpNgayDangKy.Value = ngayDK;
                }

                dangThemMoi = false;
                KhoaDieuKhien(true);
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            dangThemMoi = true;
            XoaTrangInput();
            KhoaDieuKhien(false);
            txtMaKhachHang.Focus();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKhachHang.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dangThemMoi = false;
            KhoaDieuKhien(false);
            txtHoTen.Focus();
        }

        private async void BtnLuu_Click(object sender, EventArgs e)
        {
            string ma = txtMaKhachHang.Text.Trim();
            string ten = txtHoTen.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string email = txtEmail.Text.Trim();
            DateTime ngayDangKy = dtpNgayDangKy.Value;

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Vui lòng điền đủ Mã KH, Họ tên và Số điện thoại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ma.StartsWith("KH")) 
            {
                MessageBox.Show("Mã khách hàng phải bắt đầu bằng 'KH' (VD: KH001)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidationHelper.IsPhoneNumber(sdt))
            {
                MessageBox.Show("Số điện thoại không hợp lệ (9-11 ký tự chữ số)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrEmpty(email) && !ValidationHelper.IsEmail(email))
            {
                MessageBox.Show("Email không đúng chuẩn định dạng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (dangThemMoi)
                {
                    string sql = @"INSERT INTO KhachHang(MaKhachHang, HoTen, SoDienThoai, DiaChi, Email, NgayDangKy) 
                                   VALUES(@Ma, @Ten, @SDT, @DiaChi, @Email, @NgayDangKy)";
                    await this.WriteDb(sql, new[] {
                        new SqlParameter("@Ma", ma),
                        new SqlParameter("@Ten", ten),
                        new SqlParameter("@SDT", sdt),
                        new SqlParameter("@DiaChi", diaChi),
                        new SqlParameter("@Email", email == "" ? (object)DBNull.Value : email),
                        new SqlParameter("@NgayDangKy", ngayDangKy)
                    });
                    MessageBox.Show("Thêm mới khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string sql = @"UPDATE KhachHang 
                                   SET HoTen = @Ten, SoDienThoai = @SDT, DiaChi = @DiaChi, Email = @Email, NgayDangKy = @NgayDangKy 
                                   WHERE MaKhachHang = @Ma";
                    await this.WriteDb(sql, new[] {
                        new SqlParameter("@Ten", ten),
                        new SqlParameter("@SDT", sdt),
                        new SqlParameter("@DiaChi", diaChi),
                        new SqlParameter("@Email", email == "" ? (object)DBNull.Value : email),
                        new SqlParameter("@NgayDangKy", ngayDangKy),
                        new SqlParameter("@Ma", ma)
                    });
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            string ma = txtMaKhachHang.Text.Trim();
            if (string.IsNullOrEmpty(ma)) return;

            if (MessageBox.Show($"Xác nhận xóa khách hàng {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    await this.WriteDb("DELETE FROM KhachHang WHERE MaKhachHang = @Ma", new[] { new SqlParameter("@Ma", ma) });
                    MessageBox.Show("Đã xóa khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    XoaTrangInput();
                    LoadDuLieu();
                    KhoaDieuKhien(true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa khách hàng đã có đơn mua hàng: " + frmQuanLyXML.Error(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}