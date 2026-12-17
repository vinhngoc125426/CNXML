using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCuaHangTraiCay.Database;
using QuanLyCuaHangTraiCay.Utils;

namespace QuanLyCuaHangTraiCay.Forms
{
    public partial class frmNhaCungCap : Form
    {
        private bool dangThemMoi = false;

        public frmNhaCungCap()
        {
            InitializeComponent();
            frmQuanLyXML.StyleGrid(dgvNhaCungCap);
            DangKySuKien();
        }

        private void DangKySuKien()
        {
            this.Shown += (s, e) => {
                LoadDuLieu();
                KhoaDieuKhien(true);
            };
            dgvNhaCungCap.CellClick += DgvNhaCungCap_CellClick;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLuu.Click += BtnLuu_Click;

            txtSoDienThoai.Leave += KiemTraDauVao;
            txtEmail.Leave += KiemTraDauVao;
        }

        private void KiemTraDauVao(object sender, EventArgs e)
        {
            lblCanhBao.Text = "";
            if (!string.IsNullOrWhiteSpace(txtSoDienThoai.Text) && !ValidationHelper.IsPhoneNumber(txtSoDienThoai.Text))
            {
                lblCanhBao.Text = "SĐT không hợp lệ (9-11 số)!";
            }
            else if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !ValidationHelper.IsEmail(txtEmail.Text))
            {
                lblCanhBao.Text = "Email không đúng định dạng!";
            }
        }

        private void KhoaDieuKhien(bool khoa)
        {
            txtMaNCC.Enabled = !khoa && dangThemMoi;
            txtTenNCC.Enabled = !khoa;
            txtSoDienThoai.Enabled = !khoa;
            txtDiaChi.Enabled = !khoa;
            txtEmail.Enabled = !khoa;
            chkTrangThai.Enabled = !khoa;

            btnThem.Enabled = khoa;
            btnSua.Enabled = khoa;
            btnXoa.Enabled = khoa;
            btnLuu.Enabled = !khoa;
        }

        private void XoaTrangInput()
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            chkTrangThai.Checked = true;
            lblCanhBao.Text = "";
        }

        private async void LoadDuLieu()
        {
            string sql = "SELECT MaNCC, TenNCC, SoDienThoai, DiaChi, Email, TrangThai FROM NhaCungCap";
            try { dgvNhaCungCap.DataSource = await this.RunDb(() => DBConnection.ExecuteQuery(sql)); }
            catch (Exception ex) { MessageBox.Show(frmQuanLyXML.Error(ex)); }
        }

        private void DgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow r = dgvNhaCungCap.Rows[e.RowIndex];
                txtMaNCC.Text = r.Cells["MaNCC"].Value?.ToString();
                txtTenNCC.Text = r.Cells["TenNCC"].Value?.ToString();
                txtSoDienThoai.Text = r.Cells["SoDienThoai"].Value?.ToString();
                txtDiaChi.Text = r.Cells["DiaChi"].Value?.ToString();
                txtEmail.Text = r.Cells["Email"].Value?.ToString();
                chkTrangThai.Checked = Convert.ToBoolean(r.Cells["TrangThai"].Value ?? true);
                lblCanhBao.Text = "";

                dangThemMoi = false;
                KhoaDieuKhien(true);
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            dangThemMoi = true;
            XoaTrangInput();
            KhoaDieuKhien(false);
            txtMaNCC.Focus();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dangThemMoi = false;
            KhoaDieuKhien(false);
            txtTenNCC.Focus();
        }

        private async void BtnLuu_Click(object sender, EventArgs e)
        {
            string ma = txtMaNCC.Text.Trim();
            string ten = txtTenNCC.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string email = txtEmail.Text.Trim();
            bool trangThai = chkTrangThai.Checked;

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Mã NCC, Tên NCC và SĐT không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ma.StartsWith("NCC"))
            {
                MessageBox.Show("Mã NCC phải bắt đầu bằng 'NCC' (VD: NCC001)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidationHelper.IsPhoneNumber(sdt))
            {
                MessageBox.Show("Số điện thoại không đúng định dạng số (9-11 ký tự)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrEmpty(email) && !ValidationHelper.IsEmail(email))
            {
                MessageBox.Show("Định dạng Email không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (dangThemMoi)
                {
                    string insertSql = "INSERT INTO NhaCungCap(MaNCC, TenNCC, SoDienThoai, DiaChi, Email, TrangThai) VALUES(@Ma, @Ten, @SDT, @DiaChi, @Email, @TrangThai)";
                    await this.WriteDb(insertSql, new[] {
                        new SqlParameter("@Ma", ma),
                        new SqlParameter("@Ten", ten),
                        new SqlParameter("@SDT", sdt),
                        new SqlParameter("@DiaChi", diaChi),
                        new SqlParameter("@Email", email == "" ? (object)DBNull.Value : email),
                        new SqlParameter("@TrangThai", trangThai)
                    });
                    MessageBox.Show("Thêm mới nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string updateSql = "UPDATE NhaCungCap SET TenNCC = @Ten, SoDienThoai = @SDT, DiaChi = @DiaChi, Email = @Email, TrangThai = @TrangThai WHERE MaNCC = @Ma";
                    await this.WriteDb(updateSql, new[] {
                        new SqlParameter("@Ten", ten),
                        new SqlParameter("@SDT", sdt),
                        new SqlParameter("@DiaChi", diaChi),
                        new SqlParameter("@Email", email == "" ? (object)DBNull.Value : email),
                        new SqlParameter("@TrangThai", trangThai),
                        new SqlParameter("@Ma", ma)
                    });
                    MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            string ma = txtMaNCC.Text.Trim();
            if (string.IsNullOrEmpty(ma)) return;

            if (MessageBox.Show($"Xác nhận xóa nhà cung cấp {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    await this.WriteDb("DELETE FROM NhaCungCap WHERE MaNCC = @Ma", new[] { new SqlParameter("@Ma", ma) });
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    XoaTrangInput();
                    LoadDuLieu();
                    KhoaDieuKhien(true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa do liên kết với bảng Sản phẩm: " + frmQuanLyXML.Error(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}