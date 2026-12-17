using System;
using System.Windows.Forms;

namespace QuanLyCuaHangTraiCay.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            GanSuKienMenu();
        }

        private void GanSuKienMenu()
        {
            btnXML.Click += (s, e) => { using (var form = new frmQuanLyXML()) form.ShowDialog(this); };
            btnDanhMuc.Click += (s, e) => { using (var form = new frmDanhMuc()) form.ShowDialog(this); };
            btnNhaCungCap.Click += (s, e) => { using (var form = new frmNhaCungCap()) form.ShowDialog(this); };
            btnSanPham.Click += (s, e) => { using (var form = new frmSanPham()) form.ShowDialog(this); };
            btnKhachHang.Click += (s, e) => { using (var form = new frmKhachHang()) form.ShowDialog(this); };
            btnLapDonHang.Click += (s, e) => { using (var form = new frmLapDonHang()) form.ShowDialog(this); };
            btnThongKe.Click += (s, e) => { using (var form = new frmThongKe()) form.ShowDialog(this); };
        }
    }
}