using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace QuanLyCuaHangTraiCay.Services
{
    internal static class XPathService
    {
        public static DataTable Evaluate(XDocument doc, string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length > 1024)
                throw new InvalidDataException("Biểu thức XPath cần từ 1 đến 1.024 ký tự.");
            object value = doc.CreateNavigator().Evaluate(query);
            var result = new DataTable();
            if (value is XPathNodeIterator nodes)
            {
                var elements = new System.Collections.Generic.List<XElement>();
                result.Columns.Add("Nút");
                result.Columns.Add("Giá trị");
                long size = 0;
                while (nodes.MoveNext())
                {
                    var n = nodes.Current;
                    var content = n.Value;
                    if ((size += content.Length) > 10000000 || result.Rows.Count >= 50000)
                        throw new InvalidDataException("Kết quả quá lớn. Hãy thu hẹp truy vấn.");
                    if (n.UnderlyingObject is XElement x && x.HasElements) elements.Add(x);
                    result.Rows.Add(n.Name, content);
                }
                if (elements.Count > 0 && elements.Count == result.Rows.Count)
                    return XmlDocumentService.Table(elements);
            }
            else
            {
                result.Columns.Add("Kiểu");
                result.Columns.Add("Giá trị");
                result.Rows.Add(value is bool ? "Boolean" : value is double ? "Number" : "String",
                    Convert.ToString(value, CultureInfo.InvariantCulture));
            }
            return result;
        }
    }

    internal static class XsltService
    {
        public static readonly string[] Names = { "DanhSachSanPham", "BaoCaoTonKho", "HoaDon", "BaoCaoDoanhThu" };

        public static string Render(XDocument doc, string name)
        {
            if (!Names.Contains(name)) throw new InvalidDataException("Mẫu XSLT không hợp lệ.");
            string type = XmlDocumentService.Normalize(doc);
            if (type != (name == "HoaDon" || name == "BaoCaoDoanhThu" ? "DonHang" : "SanPham"))
                throw new InvalidDataException("Mẫu XSLT và loại dữ liệu XML không khớp.");
            XmlDocumentService.RequireValid(doc, type);
            var transform = new XslCompiledTransform();
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", name + ".xslt");
            using (var reader = XmlReader.Create(path, XmlDocumentService.Settings()))
                transform.Load(reader, new XsltSettings(false, false), null);
            var args = new XsltArgumentList();
            // XPath 1.0 không hỗ trợ sum(GiaNhap * SoLuongTon) trên tập nút.
            if (name == "BaoCaoTonKho")
                args.AddParam("giaTri", "", doc.Root.Elements().Sum(p =>
                    (decimal)p.Element("GiaNhap") * (int)p.Element("SoLuongTon")).ToString("#,##0.##", CultureInfo.GetCultureInfo("vi-VN")));
            using (var stream = new MemoryStream())
            {
                var options = transform.OutputSettings.Clone();
                options.Encoding = XmlDocumentService.Utf8;
                using (var output = XmlWriter.Create(stream, options))
                using (var input = doc.CreateReader())
                    transform.Transform(input, args, output, null);
                return XmlDocumentService.Utf8.GetString(stream.ToArray());
            }
        }
    }

    internal sealed class XmlHistoryService
    {
        private readonly string PathName;

        public XmlHistoryService(string file = null)
        {
            PathName = file ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FruitStore", "LichSu.xml");
        }

        public XDocument Read() => File.Exists(PathName)
            ? XmlDocumentService.Read(PathName) : new XDocument(new XElement("LichSu"));

        public DataTable Record(string path, string type, string operation, int count, bool ok, string message)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(PathName));
            var doc = Read();
            doc.Root.AddFirst(new XElement("LanXuLy",
                new XElement("ThoiGian", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")),
                new XElement("Tep", Path.GetFileName(path)), new XElement("Loai", type),
                new XElement("ThaoTac", operation), new XElement("SoDong", count),
                new XElement("KetQua", ok ? "Thành công" : "Thất bại"),
                new XElement("ThongBao", message.Length <= 1000 ? message : message.Substring(0, 1000))));
            doc.Root.Elements().Skip(500).Remove();
            XmlDocumentService.Save(PathName, XmlDocumentService.Format(doc));
            return XmlDocumentService.Table(doc.Root.Elements());
        }
    }
}
