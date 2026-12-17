using QuanLyCuaHangTraiCay.Services;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCuaHangTraiCay.Database;

namespace QuanLyCuaHangTraiCay.Forms
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
            DangKySuKien();
        }

        private void DangKySuKien()
        {
            frmQuanLyXML.StyleGrid(dgvDoanhThu);
            frmQuanLyXML.StyleGrid(dgvTopSanPham);
            frmQuanLyXML.StyleGrid(dgvTopKhachHang);
            btnBaoCaoXml.Click += (s,e) => BaoCao(false);
            btnBaoCaoHtml.Click += (s,e) => BaoCao(true);
            this.Shown += (s, e) => {
                dtpTuNgay.Value = DateTime.Now.AddDays(-30);
                dtpDenNgay.Value = DateTime.Now;
                TaiThongKe();
            };

            btnXemThongKe.Click += (s, e) => TaiThongKe();
        }

        private void BaoCao(bool html)
        {
            var filter = new ExportFilter { Type = "DonHang", From = dtpTuNgay.Value.Date,
                To = dtpDenNgay.Value.Date, Status = "ACTIVE" };
            using (var form = new frmQuanLyXML(filter, false, html ? "BaoCaoDoanhThu" : null))
            {
                form.ShowDialog(this);
                if (form.Imported) TaiThongKe();
            }
        }

        private async void TaiThongKe()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1);

            if (tuNgay >= denNgay)
            {
                MessageBox.Show("Từ ngày không thể lớn hơn đến ngày!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var result = await this.RunDb(() => ReadReport(tuNgay, denNgay));
                dgvDoanhThu.DataSource = result.Tables[0];
                dgvTopSanPham.DataSource = result.Tables[1];
                dgvTopKhachHang.DataSource = result.Tables[2];
                decimal total = 0;
                foreach (DataRow row in result.Tables[0].Rows) total += (decimal)row["DoanhThu"];
                lblTongDoanhThu.Text = $"{total:N0} VNĐ";
            }
            catch (Exception ex) { MessageBox.Show(frmQuanLyXML.Error(ex)); }
        }

        internal static DataSet ReadReport(DateTime tuNgay, DateTime denNgay)
        {
            SqlParameter[] prms = new[] {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay)
            };

            // 1. Thống kê Doanh thu theo từng ngày
            string sqlDoanhThu = @"SELECT CAST(NgayDat AS DATE) AS [Ngay], COUNT(MaDonHang) AS [SoDon], SUM(TongTien) AS [DoanhThu]
                                   FROM DonHang
                                   WHERE NgayDat >= @TuNgay AND NgayDat < @DenNgay AND TrangThai != 'DA_HUY'
                                   GROUP BY CAST(NgayDat AS DATE)
                                   ORDER BY [Ngay] DESC";
            DataTable dtDoanhThu = DBConnection.ExecuteQuery(sqlDoanhThu, prms);

            // 2. Top 5 sản phẩm bán chạy nhất
            string sqlTopSP = @"SELECT TOP 5 sp.TenSanPham, SUM(ct.SoLuong) AS [DaBan], SUM(ct.ThanhTien) AS [TongThu]
                                FROM ChiTietDonHang ct
                                JOIN DonHang dh ON ct.MaDonHang = dh.MaDonHang
                                JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                                WHERE dh.NgayDat >= @TuNgay AND dh.NgayDat < @DenNgay AND dh.TrangThai != 'DA_HUY'
                                GROUP BY sp.MaSanPham, sp.TenSanPham
                                ORDER BY [DaBan] DESC";
            DataTable dtTopSP = DBConnection.ExecuteQuery(sqlTopSP, new[] {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay)
            });

            // 3. Khách hàng chi tiêu nhiều nhất
            string sqlTopKH = @"SELECT TOP 5 kh.HoTen, kh.SoDienThoai, COUNT(dh.MaDonHang) AS [SoDonDaMua], SUM(dh.TongTien) AS [TongChi]
                                FROM DonHang dh
                                JOIN KhachHang kh ON dh.MaKhachHang = kh.MaKhachHang
                                WHERE dh.NgayDat >= @TuNgay AND dh.NgayDat < @DenNgay AND dh.TrangThai != 'DA_HUY'
                                GROUP BY kh.MaKhachHang, kh.HoTen, kh.SoDienThoai
                                ORDER BY [TongChi] DESC";
            DataTable dtTopKH = DBConnection.ExecuteQuery(sqlTopKH, new[] {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay)
            });

            var result = new DataSet();
            result.Tables.AddRange(new[] { dtDoanhThu, dtTopSP, dtTopKH });
            return result;
        }
    }
}
