using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using QuanLyCuaHangTraiCay.Database;

namespace QuanLyCuaHangTraiCay.Services
{
    internal sealed class ExportFilter
    {
        public string Type = "SanPham";
        public string Category, Supplier, Status, Ids;
        public decimal? Min, Max;
        public DateTime? From, To;
        public string[] Selected;
    }

    internal static class XmlExportService
    {
        public static void Save(XDocument doc, string path, bool includeSchema)
        {
            var type = XmlDocumentService.Normalize(doc);
            XmlDocumentService.RequireValid(doc, type);
            string xml = XmlDocumentService.Format(doc);
            if (includeSchema)
            {
                var original = XmlDocumentService.SchemaPath(type);
                var target = Path.ChangeExtension(path, "xsd");
                if (!string.Equals(Path.GetFullPath(original), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase))
                {
                    string schemas = Path.GetDirectoryName(original);
                    if (string.Equals(schemas, Path.GetDirectoryName(Path.GetFullPath(target)), StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Chọn thư mục bên ngoài Schemas để bảo vệ XSD của ứng dụng.");
                    XmlDocumentService.Save(target, File.ReadAllText(original));
                }
            }
            XmlDocumentService.Save(path, xml);
        }

        public static XDocument Fetch(ExportFilter filter)
        {
            var type = filter.Type;
            var root = new XElement("DanhSach" + type);
            var doc = new XDocument(root);
            string sql;
            var args = new List<SqlParameter>();
            switch (type)
            {
                case "SanPham":
                    if (filter.Min > filter.Max) throw new InvalidDataException("Giá tối thiểu vượt giá tối đa.");
                    sql = @"SELECT MaSanPham,TenSanPham,MaDanhMuc,MaNCC,GiaBan,GiaNhap,SoLuongTon,
                            HinhAnh,MoTa,NgayNhap,TrangThai FROM SanPham WHERE 1=1";
                    if (!string.IsNullOrEmpty(filter.Category))
                    {
                        sql += " AND MaDanhMuc=@dm";
                        args.Add(new SqlParameter("@dm", filter.Category));
                    }
                    if (!string.IsNullOrEmpty(filter.Supplier))
                    {
                        sql += " AND MaNCC=@ncc";
                        args.Add(new SqlParameter("@ncc", filter.Supplier));
                    }
                    if (filter.Min.HasValue) { sql += " AND GiaBan>=@min"; args.Add(new SqlParameter("@min", filter.Min.Value)); }
                    if (filter.Max.HasValue) { sql += " AND GiaBan<=@max"; args.Add(new SqlParameter("@max", filter.Max.Value)); }
                    break;
                case "DanhMuc": sql = "SELECT MaDanhMuc,TenDanhMuc,MoTa,TrangThai FROM DanhMuc"; break;
                case "NhaCungCap": sql = "SELECT MaNCC,TenNCC,SoDienThoai,DiaChi,Email,TrangThai FROM NhaCungCap"; break;
                case "KhachHang": sql = "SELECT MaKhachHang,HoTen,SoDienThoai,DiaChi,Email,NgayDangKy FROM KhachHang"; break;
                case "DonHang":
                    if (filter.From > filter.To) throw new InvalidDataException("Khoảng ngày không hợp lệ.");
                    sql = @"SELECT d.MaDonHang,d.MaKhachHang,k.HoTen,k.SoDienThoai,k.DiaChi,d.NgayDat,
                            d.NgayGiao,d.TongTien,d.TrangThai,d.GhiChu,c.MaSanPham,s.TenSanPham,
                            c.SoLuong,c.DonGia,c.ThanhTien FROM DonHang d
                            JOIN KhachHang k ON k.MaKhachHang=d.MaKhachHang
                            LEFT JOIN ChiTietDonHang c ON c.MaDonHang=d.MaDonHang
                            LEFT JOIN SanPham s ON s.MaSanPham=c.MaSanPham WHERE 1=1";
                    if (filter.From.HasValue)
                    {
                        sql += " AND d.NgayDat>=@tu";
                        args.Add(new SqlParameter("@tu", filter.From.Value.Date));
                        root.SetAttributeValue("tuNgay", filter.From.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
                    }
                    if (filter.To.HasValue)
                    {
                        sql += " AND d.NgayDat<@den";
                        args.Add(new SqlParameter("@den", filter.To.Value.Date.AddDays(1)));
                        root.SetAttributeValue("denNgay", filter.To.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
                    }
                    if (filter.Status == "ACTIVE") sql += " AND d.TrangThai <> 'DA_HUY'";
                    else if (!string.IsNullOrEmpty(filter.Status))
                    {
                        sql += " AND d.TrangThai=@tt";
                        args.Add(new SqlParameter("@tt", filter.Status));
                    }
                    break;
                default: throw new InvalidDataException("Loại dữ liệu không hợp lệ.");
            }

            var ids = filter.Selected ?? (filter.Ids ?? "").Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var selected = new HashSet<string>(ids, StringComparer.OrdinalIgnoreCase);
            if (filter.Selected != null && selected.Count == 0) throw new InvalidDataException("Chưa chọn dòng.");
            // Tránh tải toàn bộ đơn hàng khi in hóa đơn. Với danh sách lớn, lọc trong bộ nhớ
            // để không vượt giới hạn số tham số của SQL Server.
            if (selected.Count > 0 && selected.Count <= 1000 && (type == "SanPham" || type == "DonHang"))
            {
                var names = new List<string>();
                foreach (string id in selected)
                {
                    string parameter = "@ma" + names.Count;
                    names.Add(parameter);
                    args.Add(new SqlParameter(parameter, id));
                }
                sql += " AND " + (type == "SanPham" ? "MaSanPham" : "d.MaDonHang") +
                    " IN (" + string.Join(",", names) + ")";
            }
            var table = DBConnection.ExecuteQuery(sql + " ORDER BY 1", args.ToArray());
            foreach (var group in table.AsEnumerable().GroupBy(r => r[0].ToString()))
            {
                if (selected.Count > 0 && !selected.Contains(group.Key)) continue;
                var record = Fields(type, group.First(), 0, type == "DonHang" ? 10 : table.Columns.Count);
                if (type == "DonHang")
                    record.Add(new XElement("ChiTiet", group.Where(r => !r.IsNull("MaSanPham"))
                        .Select(r => Fields("ChiTietDonHang", r, 10, table.Columns.Count))));
                root.Add(record);
            }
            if (!root.HasElements) throw new InvalidDataException("Không có dữ liệu phù hợp với bộ lọc.");
            XmlDocumentService.RequireValid(doc, type);
            return doc;
        }

        // XElement dùng kiểu CLR để định dạng số, ngày và boolean theo chuẩn XML.
        private static XElement Fields(string name, DataRow row, int start, int end)
        {
            var item = new XElement(name);
            for (int i = start; i < end; i++)
                if (!row.IsNull(i)) item.Add(new XElement(row.Table.Columns[i].ColumnName, row[i]));
            return item;
        }
    }
}
