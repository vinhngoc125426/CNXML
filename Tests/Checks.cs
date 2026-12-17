using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using QuanLyCuaHangTraiCay.Forms;
using QuanLyCuaHangTraiCay.Services;
using QuanLyCuaHangTraiCay.Database;

partial class Checks
{
    static readonly string Dir = AppDomain.CurrentDomain.BaseDirectory;
    static string Sample(string name, bool valid = true) =>
        Path.Combine(Dir, "Samples", valid ? "Valid" : "Invalid", name + ".xml");
    static string temp = Path.Combine(Dir, "kiểm thử.xml");
    static void Assert(bool pass, string name)
    {
        if (!pass) throw new Exception("FAIL " + name);
        Console.WriteLine("OK " + name);
    }
    static void Reject<T>(Action work, string name) where T : Exception
    {
        try { work(); }
        catch (T e) { Console.WriteLine("OK rejected " + name + " " + e.GetType().Name); return; }
        throw new Exception("Expected rejection " + name);
    }

    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
            Application.EnableVisualStyles();
            foreach (var form in new Form[] { new frmMain(), new frmDanhMuc(), new frmKhachHang(), new frmNhaCungCap(),
                new frmSanPham(), new frmLapDonHang(), new frmThongKe(), new frmQuanLyXML() })
            using (form)
            {
                form.CreateControl();
                form.PerformLayout();
                Assert(form.Controls.Count > 0, form.GetType().Name);
            }
            foreach (string file in Directory.GetFiles(Path.Combine(Dir, "Samples", "Valid")))
            {
                var doc = XmlDocumentService.Read(file);
                string type = XmlDocumentService.Normalize(doc);
                XmlDocumentService.RequireValid(doc, type);
                string text = XmlDocumentService.Format(doc);
                XmlDocumentService.Save(temp, text);
                var copy = XmlDocumentService.Read(temp);
                Assert(XNode.DeepEquals(doc.Root, copy.Root) && text.Contains("utf-8"), Path.GetFileName(file));
            }
            XmlExportService.Save(XmlDocumentService.Read(Sample("SanPhamMoi")), temp, true);
            Assert(File.ReadAllText(Path.ChangeExtension(temp, "xsd")) ==
                File.ReadAllText(XmlDocumentService.SchemaPath("SanPham")), "schema copy");
            var legacy = XmlDocumentService.Read(@"DataXML\sanpham.xml");
            XmlDocumentService.RequireValid(legacy, XmlDocumentService.Normalize(legacy));
            Assert(legacy.Root.Elements().Count() == 13, "FruitShopData");
            Reject<XmlException>(() => XmlDocumentService.Read(Sample("SaiCuPhap", false)), "syntax");
            Reject<XmlException>(() => XmlDocumentService.Parse("<!DOCTYPE foo [<!ENTITY e 'a'>]><foo>&e;</foo>"), "DTD");
            foreach (var name in new[] { "GiaAm", "ThieuTen", "TonAm", "TrungMa", "SaiKieu", "VuotSoLe" })
            {
                var errors = XmlDocumentService.Validate(XmlDocumentService.Read(Sample(name, false)), "SanPham");
                Assert(errors.Any(e => e.Dong > 0 && e.ViTri > 0 && e.Record != null), name);
            }
            Reject<InvalidDataException>(() => XmlDocumentService.RequireValid(XmlDocumentService.Parse("<Wrong/>"), "SanPham"), "root");
            XmlDocumentService.Save(temp, "");
            Reject<InvalidDataException>(() => XmlDocumentService.Read(temp), "empty");
            Reject<InvalidDataException>(() => XmlDocumentService.Parse(new string('x', 10485761)), "size");
            var products = XmlDocumentService.Read(Sample("XPath_XSLT"));
            var orders = XmlDocumentService.Read(Sample("DonHang_XSLT"));
            Assert(XPathService.Evaluate(products, "//SanPham[GiaBan > 100000]").Rows.Count == 1, "XPath nodes");
            Assert(XPathService.Evaluate(products, "sum(//SoLuongTon)").Rows[0][1].ToString() == "112", "XPath number");
            Assert(XPathService.Evaluate(products, "string(//TenSanPham)").Rows[0][1].ToString().Contains("Xoài"), "XPath string");
            Assert(XPathService.Evaluate(products, "boolean(//SanPham)").Rows[0][1].ToString() == "True", "XPath boolean");
            Reject<XPathException>(() => XPathService.Evaluate(products, "///["), "XPath syntax");
            foreach (var name in XsltService.Names)
            {
                string html = XsltService.Render(name == "HoaDon" || name == "BaoCaoDoanhThu" ? orders : products, name);
                XmlDocumentService.Save(Path.Combine(Dir, name + ".html"), html);
                Assert(html.Contains("FRUIT STORE") && html.Contains(name == "BaoCaoDoanhThu" ? "430.000" :
                    name == "HoaDon" ? "215.000" : name == "BaoCaoTonKho" ? "10.100.000" : "Ổi &amp; lê"), name);
            }
            if (args.Length == 1)
            {
                DatabaseChecks(args[0]);
                CheckForms();
            }
            return 0;
        }
        catch (Exception ex) { Console.WriteLine(ex); return 1; }
    }

    static int Stock() => (int)DBConnection.ExecuteScalar("SELECT SoLuongTon FROM SanPham WHERE MaSanPham='SP001'");
    static ImportPlan Select(string path, bool stock = false)
    {
        var plan = XmlImportService.Preview(path, stock);
        foreach (var row in plan.Rows) row.Selected = row.Allowed(2);
        return plan;
    }

    static void DatabaseChecks(string name)
    {
        using (var db = DBConnection.GetConnection())
        {
            Assert(db.DataSource.Equals(@"(localdb)\MSSQLLocalDB", StringComparison.OrdinalIgnoreCase)
                && db.Database == name && name.StartsWith("FruitXmlTest_"), "isolated test database");
        }
        foreach (var type in XmlDocumentService.Types)
        {
            var doc = XmlExportService.Fetch(new ExportFilter { Type = type });
            XmlDocumentService.Save(temp, XmlDocumentService.Format(doc));
            if (type == "DonHang")
            {
                Assert(doc.Root.Elements().Count() == 5 && doc.Descendants("ChiTietDonHang").Count() == 7, "orders");
                Reject<InvalidDataException>(() => Select(temp), "no order import");
            }
            else Assert(Select(temp).Rows.All(r => r.State == Change.Same), "roundtrip " + type);
        }
        var filtered = XmlExportService.Fetch(new ExportFilter { Category = "DM001", Supplier = "NCC004", Min = 50000, Max = 90000 });
        Assert(filtered.Root.Elements().Single().Element("MaSanPham").Value == "SP001", "product filters");
        Assert(XmlExportService.Fetch(new ExportFilter { Type = "DonHang", Status = "ACTIVE", From = new DateTime(2024,12,5),
            To = new DateTime(2024,12,13), Ids = "DH001,DH002,DH003,DH005" }).Root.Elements().Count() == 2, "order filters");
        foreach (string bad in new[] { "GiaAm", "BanDuoiGiaNhap", "KhoaNgoai", "TrungMa", "TrungTenSQL", "TonAm", "ThieuTen" })
            Assert(Select(Sample(bad, false)).Rows.All(r => r.Failed), "preview " + bad);
        var contact = XmlDocumentService.Read(Sample("KhachHang"));
        contact.Root.Element("KhachHang").SetElementValue("SoDienThoai", "0901234567");
        XmlDocumentService.Save(temp, XmlDocumentService.Format(contact));
        Assert(Select(temp).Rows.Single().State == Change.Conflict, "duplicate phone");
        contact.Root.Element("KhachHang").SetElementValue("SoDienThoai", "0900000001");
        contact.Root.Element("KhachHang").SetElementValue("Email", "an.nguyen@gmail.com");
        XmlDocumentService.Save(temp, XmlDocumentService.Format(contact));
        Assert(Select(temp).Rows.Single().State == Change.Conflict, "duplicate email");
        var mixed = Select(Sample("HonHop", false));
        Assert(mixed.Errors().Root.Elements().Count() == 2 && mixed.Rows.Single(r => r.Selected).State == Change.Add, "mixed file");
        Assert(Select(Sample("KhongDoi")).Rows.Single().State == Change.Same, "same");
        var update = Select(Sample("CapNhat"));
        var prior = update.Rows[0].Before;
        Reject<InvalidDataException>(() => XmlImportService.Commit(update, 0), "add mode");
        XmlImportService.Commit(update, 1);
        var after = Select(Sample("CapNhat")).Rows[0].Before;
        Assert(Stock() == 200 && Equals(prior["NgayNhap"], after["NgayNhap"]) && Equals(prior["HinhAnh"], after["HinhAnh"]), "protect stock/date/image");
        XmlImportService.Commit(Select(Sample("CapNhat"), true), 2);
        Assert(Stock() == 888, "explicit stock");
        var legacy = Select(@"DataXML\sanpham.xml");
        Assert(legacy.Rows[0].State == Change.Update && legacy.Rows.Last().State == Change.Add, "legacy read");
        legacy.Rows.ForEach(r => r.Selected = r.Id == "SP001");
        XmlImportService.Commit(legacy, 2);
        Assert(Stock() == 888 && (int)DBConnection.ExecuteScalar("SELECT COUNT(*) FROM SanPham") == 12, "legacy subset");
        foreach (string entity in new[] { "DanhMuc", "KhachHang", "NhaCungCap", "SanPhamMoi" })
        {
            var plan = Select(Sample(entity));
            Reject<InvalidDataException>(() => XmlImportService.Commit(plan, 1), "update mode");
            XmlImportService.Commit(plan, 0);
            Assert(Select(Sample(entity)).Rows.Single().State == Change.Same, "insert " + entity);
        }

        var stale = Select(Sample("CapNhat"));
        var lines = new DataTable();
        lines.Columns.Add("MaSanPham");
        lines.Columns.Add("SoLuong", typeof(int));
        lines.Columns.Add("DonGia", typeof(decimal));
        lines.Rows.Add("SP001", 2, 65000m);
        frmLapDonHang.SaveOrder("DH006","KH001","DA_GIAO","",DBNull.Value,lines);
        Assert(Stock() == 886 && (decimal)DBConnection.ExecuteScalar("SELECT TongTien FROM DonHang WHERE MaDonHang='DH006'") == 130000m, "order total/stock");
        Reject<InvalidOperationException>(() => XmlImportService.Commit(stale, 2), "stale preview");
        lines.Rows.Add("SP002", 50000, 120000m);
        Reject<DataException>(() => frmLapDonHang.SaveOrder("DH007","KH001","DA_GIAO","",DBNull.Value,lines), "stock rollback");
        Assert(Stock() == 886 && (int)DBConnection.ExecuteScalar("SELECT COUNT(*) FROM DonHang WHERE MaDonHang='DH007'") == 0, "order rollback");
        var stats = frmThongKe.ReadReport(new DateTime(2024,12,1), new DateTime(2025,1,1));
        Assert(stats.Tables.Count == 3 && stats.Tables[0].Rows.Count == 4, "statistics");
        var batch = XmlDocumentService.Read(Sample("SanPhamMoi"));
        var row = batch.Root.Element("SanPham");
        row.SetElementValue("MaSanPham","SPROLL1");
        row.SetElementValue("TenSanPham","Rollback 1");
        var second = new XElement(row);
        second.SetElementValue("MaSanPham","SPROLL2");
        second.SetElementValue("TenSanPham","Rollback 2");
        batch.Root.Add(second);
        XmlDocumentService.Save(temp, XmlDocumentService.Format(batch));
        var two = Select(temp);
        Assert(two.Rows.All(r => r.Selected), "two selected");
        DBConnection.ExecuteNonQuery("ALTER TABLE SanPham ADD CONSTRAINT TestFailure CHECK(MaSanPham <> 'SPROLL2')");
        Reject<InvalidOperationException>(() => XmlImportService.Commit(two, 2), "rollback second insert");
        Assert((int)DBConnection.ExecuteScalar("SELECT COUNT(*) FROM SanPham WHERE MaSanPham LIKE 'SPROLL%'") == 0, "atomic batch");
    }
}
