using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using QuanLyCuaHangTraiCay.Database;
using QuanLyCuaHangTraiCay.Utils;

namespace QuanLyCuaHangTraiCay.Services
{
    internal enum Change { Add, Update, Same, Invalid, Conflict }

    internal sealed class ImportRow
    {
        public XElement Source;
        public DataRow Before;
        public Dictionary<string, object> Values = new Dictionary<string, object>();
        public string Id, Name, Message = "";
        public Change State;
        public bool Selected;
        public bool Allowed(int mode) => (State == Change.Add && mode != 1) || (State == Change.Update && mode != 0);
        public bool Failed => State == Change.Invalid || State == Change.Conflict;
        public void Fail(string error, bool conflict = false)
        {
            if (!Failed || !conflict) State = conflict ? Change.Conflict : Change.Invalid;
            Message += (Message.Length == 0 ? "" : Environment.NewLine) + error;
        }
    }

    internal sealed class ImportPlan
    {
        public string Type;
        public bool Stock;
        public List<ImportRow> Rows = new List<ImportRow>();
        public XDocument Errors() => new XDocument(new XElement("DanhSachLoi",
            Rows.Where(r => r.Failed).Select(r => new XElement("Loi",
                new XElement("NoiDung", r.Message), new XElement(r.Source)))));
    }

    internal static class XmlImportService
    {
        // Chỉ dùng các tên bảng, cột có trong danh sách cố định này để xây dựng SQL.
        private static readonly Dictionary<string, string> Columns = new Dictionary<string, string>
        {
            ["SanPham"] = "MaSanPham,TenSanPham,MaDanhMuc,MaNCC,GiaBan,GiaNhap,SoLuongTon,HinhAnh,MoTa,NgayNhap,TrangThai",
            ["DanhMuc"] = "MaDanhMuc,TenDanhMuc,MoTa,TrangThai",
            ["NhaCungCap"] = "MaNCC,TenNCC,SoDienThoai,DiaChi,Email,TrangThai",
            ["KhachHang"] = "MaKhachHang,HoTen,SoDienThoai,DiaChi,Email,NgayDangKy"
        };
        static readonly StringComparer Compare = StringComparer.OrdinalIgnoreCase;

        public static ImportPlan Preview(string path, bool stock)
        {
            var doc = XmlDocumentService.Read(path);
            var type = XmlDocumentService.Normalize(doc);
            if (type == null || !Columns.ContainsKey(type))
                throw new InvalidDataException("Chỉ nhập sản phẩm, danh mục, nhà cung cấp và khách hàng.");
            var errors = XmlDocumentService.Validate(doc, type);
            var structure = errors.FirstOrDefault(e => e.Record == null || e.Record.Name != type);
            if (structure != null) throw new InvalidDataException("Lỗi XSD · " + structure);
            var byRecord = errors.ToLookup(e => e.Record);
            var plan = new ImportPlan { Type = type, Stock = stock };
            var fields = Columns[type].Split(',');
            foreach (var x in doc.Root.Elements())
            {
                var row = new ImportRow { Source = x, Id = (string)x.Element(fields[0]) ?? "",
                    Name = (string)x.Element(fields[1]) ?? "" };
                plan.Rows.Add(row);
                foreach (var issue in byRecord[x]) row.Fail("XSD · " + issue);
                if (row.Id != row.Id.Trim() || string.IsNullOrWhiteSpace(row.Name))
                    row.Fail("Mã có khoảng trắng ở đầu/cuối hoặc tên rỗng.");
            }
            foreach (var group in plan.Rows.GroupBy(r => r.Id, Compare).Where(g => g.Count() > 1))
                foreach (var row in group) row.Fail("Trùng mã trong tệp XML.");
            if (plan.Rows.Any(r => !r.Failed))
                using (var connection = DBConnection.GetConnection())
                {
                    connection.Open();
                    CheckDatabase(plan, connection, null);
                }
            return plan;
        }

        static DataTable Query(SqlConnection connection, SqlTransaction tx, string sql)
        {
            using (var cmd = new SqlCommand(sql, connection, tx))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var data = new DataTable();
                adapter.Fill(data);
                return data;
            }
        }

        static object Value(string field, string text)
        {
            switch (field)
            {
                case "GiaBan": case "GiaNhap": return XmlConvert.ToDecimal(text.Trim());
                case "SoLuongTon": return XmlConvert.ToInt32(text.Trim());
                case "TrangThai": return XmlConvert.ToBoolean(text.Trim());
                case "NgayNhap": case "NgayDangKy":
                    var date = XmlConvert.ToDateTime(text.Trim(), XmlDateTimeSerializationMode.Unspecified);
                    if (date < SqlDateTime.MinValue.Value || date > SqlDateTime.MaxValue.Value)
                        throw new FormatException("Ngày ngoài phạm vi DATETIME.");
                    return new SqlDateTime(date).Value;
                default: return text;
            }
        }

        static Encoding DatabaseEncoding(SqlConnection db, SqlTransaction tx)
        {
            const string sql = @"SELECT CONVERT(int,COLLATIONPROPERTY(
                CONVERT(nvarchar(128),DATABASEPROPERTYEX(DB_NAME(),'Collation')), 'CodePage'))";
            using (var cmd = new SqlCommand(sql, db, tx))
                return Encoding.GetEncoding((int)cmd.ExecuteScalar(), EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        }

        // VARCHAR bị giới hạn theo byte và có thể làm mất ký tự Unicode.
        static void CheckVarchar(ImportRow row, string field, string text, Encoding encoding)
        {
            int size;
            switch (field)
            {
                case "MaDanhMuc": case "MaSanPham": case "MaNCC": case "MaKhachHang": size = 10; break;
                case "Email": size = 100; break;
                case "HinhAnh": size = 255; break;
                default: return;
            }
            try
            {
                if (encoding.GetByteCount(text) > size) row.Fail(field + " vượt " + size + " byte của cột VARCHAR.");
            }
            catch (EncoderFallbackException) { row.Fail(field + " chứa ký tự không thể lưu nguyên vẹn trong VARCHAR."); }
        }

        static void CheckDatabase(ImportPlan plan, SqlConnection db, SqlTransaction tx)
        {
            string type = plan.Type;
            var fields = Columns[type].Split(',');
            var encoding = DatabaseEncoding(db, tx);
            var data = Query(db, tx, "SELECT " + Columns[type] + " FROM " + type +
                (tx == null ? "" : " WITH (UPDLOCK,HOLDLOCK)"));
            var current = data.AsEnumerable().ToDictionary(r => r[0].ToString(), Compare);
            var categories = new HashSet<string>(Compare);
            var suppliers = new HashSet<string>(Compare);
            if (type == "SanPham")
            {
                categories.UnionWith(Query(db, tx, "SELECT MaDanhMuc FROM DanhMuc").AsEnumerable().Select(r => (string)r[0]));
                suppliers.UnionWith(Query(db, tx, "SELECT MaNCC FROM NhaCungCap").AsEnumerable().Select(r => (string)r[0]));
            }
            foreach (var row in plan.Rows)
            {
                current.TryGetValue(row.Id, out row.Before);
                if (row.Failed) continue;
                try
                {
                    foreach (string field in fields)
                    {
                        var x = row.Source.Element(field);
                        if (x == null) continue; // SQL DEFAULT khi thêm, giữ cột cũ khi sửa
                        if (x.Value.Length > data.Columns[field].MaxLength && data.Columns[field].MaxLength > 0)
                            row.Fail("Vượt độ dài SQL của " + field);
                        CheckVarchar(row, field, x.Value, encoding);
                        row.Values[field] = Value(field, x.Value);
                    }
                    if (type == "SanPham")
                    {
                        if (!categories.Contains((string)row.Values["MaDanhMuc"])) row.Fail("Mã danh mục không tồn tại.");
                        if (!suppliers.Contains((string)row.Values["MaNCC"])) row.Fail("Mã nhà cung cấp không tồn tại.");
                        if ((decimal)row.Values["GiaBan"] < (decimal)row.Values["GiaNhap"]) row.Fail("Giá bán thấp hơn giá nhập.");
                    }
                    if (row.Values.ContainsKey("Email") && !ValidationHelper.IsEmail((string)row.Values["Email"]))
                        row.Fail("Email không hợp lệ.");
                }
                catch (Exception e) when (e is FormatException || e is OverflowException || e is SqlTypeException)
                {
                    row.Fail("Giá trị ngoài phạm vi SQL · " + e.Message);
                }
                if (row.Failed) continue;
                if (row.Before == null) { row.State = Change.Add; continue; }

                row.Values.Remove(fields[0]);
                row.Values.Remove("NgayNhap");
                if (!plan.Stock) row.Values.Remove("SoLuongTon");
                foreach (string k in row.Values.Keys.ToList())
                    if (Equals(row.Before[k], row.Values[k])) row.Values.Remove(k);
                row.State = row.Values.Count == 0 ? Change.Same : Change.Update;
                row.Message = string.Join(Environment.NewLine, row.Values.Select(p =>
                    $"{p.Key} · {row.Before[p.Key]} → {p.Value}"));
                if (!plan.Stock && type == "SanPham")
                    row.Message += "\r\nGiữ tồn kho SQL.";
            }

            var unique = type == "DanhMuc" || type == "SanPham" ? new[] { fields[1] } : new[] { "SoDienThoai", "Email" };
            foreach (var field in unique)
            {
                // UNIQUE của SQL Server chỉ nhận một NULL cho mỗi cột Email.
                var owners = data.AsEnumerable().ToLookup(r => r[field].ToString().TrimEnd(), Compare);
                var groups = plan.Rows.Where(r => r.State != Change.Invalid).GroupBy(r =>
                    ((string)r.Source.Element(field) ?? r.Before?[field].ToString() ?? "").TrimEnd(), Compare);
                foreach (var group in groups)
                {
                    bool repeated = group.Count() > 1;
                    foreach (var row in group)
                    {
                        if (repeated) row.Fail("Trùng " + field + " trong tệp.", true);
                        if (owners[group.Key].Any(r => r != row.Before))
                            row.Fail("SQL đã có " + field + " này" + (group.Key == "" ? " (NULL)" : "") + ".", true);
                    }
                }
            }
        }

        public static string Commit(ImportPlan plan, int mode)
        {
            var chosen = plan.Rows.Where(r => r.Selected).ToList();
            if (mode < 0 || mode > 2 || chosen.Count == 0 || chosen.Any(r => !r.Allowed(mode)))
                throw new InvalidDataException("Lựa chọn không hợp lệ. Hãy xem trước lại.");
            var check = new ImportPlan { Type = plan.Type, Stock = plan.Stock };
            foreach (var row in chosen)
                check.Rows.Add(new ImportRow { Id = row.Id, Source = new XElement(row.Source) });
            XmlDocumentService.RequireValid(new XDocument(new XElement("DanhSach" + plan.Type,
                check.Rows.Select(r => r.Source))), plan.Type);
            using (var db = DBConnection.GetConnection())
            {
                db.Open();
                using (var tx = db.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        CheckDatabase(check, db, tx);
                        for (int i = 0; i < chosen.Count; i++)
                        {
                            var old = chosen[i];
                            var fresh = check.Rows[i];
                            if (fresh.State != old.State || fresh.Failed ||
                                (old.Before != null && !old.Before.ItemArray.SequenceEqual(fresh.Before.ItemArray)))
                                throw new InvalidDataException("Xung đột ở " + old.Id + ". Dữ liệu đã thay đổi, hãy xem trước lại.");
                            Write(db, tx, plan.Type, fresh);
                        }
                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        try { tx.Rollback(); }
                        catch (Exception rollback)
                        {
                            throw new InvalidOperationException("Chưa xác định được trạng thái giao dịch. Kiểm tra SQL trước khi thử lại.", rollback);
                        }
                        throw new InvalidOperationException("Đã rollback, không lưu dòng nào. " + ex.Message, ex);
                    }
                }
            }
            int added = chosen.Count(r => r.State == Change.Add);
            int errors = plan.Rows.Count(r => r.Failed);
            return $"Đã commit {chosen.Count}/{plan.Rows.Count} dòng · Thêm {added} · Cập nhật {chosen.Count - added}" +
                   $" · Bỏ qua {plan.Rows.Count - chosen.Count - errors} · Lỗi/xung đột {errors}";
        }

        static void Write(SqlConnection db, SqlTransaction tx, string type, ImportRow row)
        {
            string key = Columns[type].Split(',')[0];
            var keys = row.Values.Keys;
            string sql = row.State == Change.Add
                ? $"INSERT INTO {type} ({string.Join(",", keys)}) VALUES ({string.Join(",", keys.Select(k => "@" + k))})"
                : $"UPDATE {type} SET {string.Join(",", keys.Select(k => k + "=@" + k))} WHERE {key}=@id";
            using (var cmd = new SqlCommand(sql, db, tx))
            {
                if (row.State == Change.Update) cmd.Parameters.AddWithValue("@id", row.Before[key]);
                foreach (var pair in row.Values) cmd.Parameters.AddWithValue("@" + pair.Key, pair.Value);
                if (cmd.ExecuteNonQuery() != 1) throw new DataException("Không ghi được đúng một dòng " + row.Id);
            }
        }
    }
}
