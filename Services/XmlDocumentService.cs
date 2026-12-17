using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Collections.Generic;

namespace QuanLyCuaHangTraiCay.Services
{
    internal sealed class XmlIssue
    {
        public int Dong { get; set; }
        public int ViTri { get; set; }
        public string PhanTu { get; set; }
        public string NoiDung { get; set; }
        internal XElement Record;
        public override string ToString() => $"Dòng {Dong}, cột {ViTri} · {PhanTu} · {NoiDung}";
    }

    internal static class XmlDocumentService
    {
        public static readonly string[] Types = { "SanPham", "DanhMuc", "NhaCungCap", "KhachHang", "DonHang" };
        public static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
        const int Limit = 10 * 1024 * 1024;

        internal static XmlReaderSettings Settings() => new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null,
            MaxCharactersInDocument = Limit, MaxCharactersFromEntities = 1024
        };

        public static XDocument Read(string path, bool preserve = false)
        {
            using (var stream = File.OpenRead(path))
            {
                if (stream.Length == 0 || stream.Length > Limit)
                    throw new InvalidDataException("Tệp rỗng hoặc vượt quá 10 MiB.");
                using (var reader = XmlReader.Create(stream, Settings()))
                    return Load(reader, preserve);
            }
        }

        public static XDocument Parse(string source, bool preserve = false)
        {
            if (Utf8.GetByteCount(source) > Limit) throw new InvalidDataException("XML vượt quá 10 MiB.");
            using (var reader = XmlReader.Create(new StringReader(source), Settings()))
                return Load(reader, preserve);
        }

        private static XDocument Load(XmlReader reader, bool preserve)
        {
            var doc = XDocument.Load(reader, LoadOptions.SetLineInfo |
                (preserve ? LoadOptions.PreserveWhitespace : LoadOptions.None));
            // Giới hạn trước khi duyệt đệ quy, xác thực hoặc đưa lên TreeView.
            int count = 0;
            foreach (var e in doc.Descendants())
                if (++count > 200000 || e.Ancestors().Skip(63).Any())
                    throw new InvalidDataException("Tài liệu vượt quá 200.000 phần tử hoặc 64 cấp.");
            return doc;
        }

        // Chỉ chuẩn hoá bản trong bộ nhớ. Giữ thông tin dòng của từng phần tử.
        public static string Normalize(XDocument doc)
        {
            if (doc.Root.Name == "FruitShopData")
            {
                doc.Root.Elements(XName.Get("schema", XmlSchema.Namespace)).Remove();
                doc.Root.Name = "DanhSachSanPham";
            }
            return Types.FirstOrDefault(t => doc.Root.Name == "DanhSach" + t);
        }

        public static string Format(XDocument doc, bool indent = true)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = XmlWriter.Create(stream, new XmlWriterSettings {
                    Encoding = Utf8, Indent = indent, NewLineHandling = NewLineHandling.Entitize }))
                    doc.Save(writer);
                return Utf8.GetString(stream.ToArray());
            }
        }

        public static void Save(string path, string text)
        {
            var temp = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path)), Path.GetRandomFileName());
            try
            {
                File.WriteAllText(temp, text, Utf8);
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        public static string SchemaPath(string type)
        {
            if (!Types.Contains(type)) throw new InvalidDataException("Phần tử gốc không thuộc 5 loại XML hỗ trợ.");
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Schemas", type + ".xsd");
        }

        public static List<XmlIssue> Validate(XDocument doc, string type)
        {
            var issues = new List<XmlIssue>();
            if (!Types.Contains(type) || doc.Root.Name != "DanhSach" + type)
            {
                var line = (IXmlLineInfo)doc.Root;
                issues.Add(new XmlIssue { Dong = line.LineNumber, ViTri = line.LinePosition,
                    PhanTu = doc.Root.Name.ToString(), NoiDung = "Gốc không khớp. Cần " +
                    (type == null ? string.Join(", ", Types.Select(t => "DanhSach" + t)) : "DanhSach" + type) });
                return issues;
            }
            var schemas = new XmlSchemaSet { XmlResolver = null };
            using (var reader = XmlReader.Create(SchemaPath(type), Settings()))
                schemas.Add(null, reader);
            schemas.Compile();
            ValidationEventHandler handler = (sender, args) =>
            {
                var node = sender as XObject;
                var el = node as XElement ?? node?.Parent;
                var info = node as IXmlLineInfo;
                issues.Add(new XmlIssue {
                    Dong = info?.LineNumber ?? args.Exception.LineNumber,
                    ViTri = info?.LinePosition ?? args.Exception.LinePosition,
                    PhanTu = el?.Name.ToString(), NoiDung = args.Message,
                    Record = el?.AncestorsAndSelf().FirstOrDefault(x => x.Parent == doc.Root)
                });
            };
            doc.Validate(schemas, handler);
            return issues;
        }

        public static void RequireValid(XDocument doc, string type)
        {
            var errors = Validate(doc, type);
            if (errors.Count > 0) throw new InvalidDataException("Lỗi XSD · " + errors[0]);
        }

        public static DataTable DocumentTable(XDocument doc)
        {
            var table = Table(doc.Root.Elements());
            if (doc.Root.Name == "DanhSachDonHang")
                table.ExtendedProperties["ChiTiet"] = doc.Root.Elements()
                    .Select(x => Table(x.Elements("ChiTiet").Elements("ChiTietDonHang"))).ToArray();
            return table;
        }

        public static DataTable Table(IEnumerable<XElement> records)
        {
            var table = new DataTable();
            foreach (var record in records)
            {
                var row = table.NewRow();
                foreach (var field in record.Elements().GroupBy(e => e.Name.ToString()))
                {
                    if (!table.Columns.Contains(field.Key))
                    {
                        if (table.Columns.Count >= 128) throw new InvalidDataException("Quá nhiều cột. Hãy dùng dạng cây.");
                        table.Columns.Add(field.Key);
                    }
                    row[field.Key] = string.Join(" | ", field.Select(e => e.HasElements ?
                        e.ToString(SaveOptions.DisableFormatting) : e.Value));
                }
                if (!record.HasElements)
                {
                    if (!table.Columns.Contains("Giá trị")) table.Columns.Add("Giá trị");
                    row["Giá trị"] = record.Value;
                }
                table.Rows.Add(row);
            }
            return table;
        }
    }
}
