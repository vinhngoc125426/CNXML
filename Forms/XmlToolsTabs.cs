using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using QuanLyCuaHangTraiCay.Services;

namespace QuanLyCuaHangTraiCay.Forms
{
    partial class frmQuanLyXML
    {
        static Button Browse(TextBox path) => ActionButton("Chọn XML", (s,e) =>
        {
            var file = OpenPath();
            if (file != null) path.Text = file;
        });

        void BuildValidation()
        {
            var path = new TextBox { ReadOnly = true };
            var schemas = Choice(210, new[] { "Tự nhận diện" }.Concat(XmlDocumentService.Types.Select(t => t + ".xsd")).ToArray());
            var grid = Grid();
            var label = Note("Chọn XML. Ứng dụng chỉ dùng XSD đi kèm, bỏ qua schema nhúng của FruitShopData.");
            path.TextChanged += (s,e) => { grid.DataSource = null; label.Text = "Chưa kiểm tra."; };
            schemas.SelectedIndexChanged += (s,e) => { grid.DataSource = null; label.Text = "Chưa kiểm tra."; };
            var info = Code();
            var split = new SplitContainer { Orientation = Orientation.Horizontal, Size = new System.Drawing.Size(900, 400), SplitterDistance = 280 };
            grid.Dock = DockStyle.Fill;
            split.Panel1.Controls.Add(grid);
            split.Panel2.Controls.Add(info);
            grid.SelectionChanged += (s,e) => info.Text = grid.CurrentRow?.DataBoundItem?.ToString();
            Page(tabs, "Kiểm tra XSD", split, Bar(Browse(path), schemas,
                ActionButton("✓ Kiểm tra", async (s,e) =>
                {
                    string file = path.Text;
                    if (file == "") { MessageBox.Show("Chọn tệp XML trước."); return; }
                    grid.DataSource = null;
                    int index = schemas.SelectedIndex;
                    var report = await Run("Kiểm tra XSD", file, schemas.Text, () =>
                    {
                        var doc = XmlDocumentService.Read(file);
                        string type = XmlDocumentService.Normalize(doc);
                        if (index > 0) type = XmlDocumentService.Types[index - 1];
                        return new { type, errors = XmlDocumentService.Validate(doc, type), count = doc.Root.Elements().Count() };
                    }, x => x.count, x => x.errors.Count == 0 ? $"XML hợp lệ theo {x.type}.xsd · {x.count} dòng" :
                        $"XML đúng cú pháp nhưng không khớp XSD · {x.errors.Count} lỗi", x => x.errors.Count == 0);
                    label.Text = report == null ? "Không thể xác thực. Xem thông báo lỗi phía dưới." : status.Text;
                    if (report != null) grid.DataSource = report.errors;
                }, true)), path, Bar(label));
        }

        void BuildXPath()
        {
            var path = new TextBox { ReadOnly = true };
            var query = new TextBox { Text = "//SanPham", Font = new System.Drawing.Font("Consolas", 11f) };
            var examples = Choice(330, "//SanPham", "//SanPham[GiaBan > 100000]", "//SanPham[MaDanhMuc='DM001']",
                "//SanPham[SoLuongTon = 0]", "//SanPham[SoLuongTon < 20]", "//SanPham[MaSanPham='SP001']",
                "//SanPham[contains(TenSanPham, 'Xoài')]", "//SanPham/GiaBan", "count(//SanPham)",
                "sum(//SanPham/SoLuongTon)", "string(//SanPham[1]/TenSanPham)", "boolean(//SanPham[SoLuongTon=0])",
                "//DonHang/ChiTiet/ChiTietDonHang", "sum(//DonHang[TrangThai!='DA_HUY']/TongTien)");
            var grid = Grid();
            examples.SelectionChangeCommitted += (s,e) => query.Text = examples.SelectedItem.ToString();
            path.TextChanged += (s,e) => grid.DataSource = null;
            query.TextChanged += (s,e) => grid.DataSource = null;
            Page(tabs, "XPath", grid, Bar(Browse(path), Note("Mẫu"), examples,
                ActionButton("▶ Thực thi", async (s,e) =>
                {
                    string file = path.Text, expression = query.Text;
                    if (file == "") { MessageBox.Show("Chọn tệp XML trước."); return; }
                    var timer = Stopwatch.StartNew();
                    var result = await Run("XPath", file, "XML", () =>
                    {
                        var doc = XmlDocumentService.Read(file);
                        var data = XPathService.Evaluate(doc, expression);
                        timer.Stop();
                        return data;
                    }, d => d.Rows.Count, d => (d.Rows.Count == 0 ? "Không có kết quả" : d.Rows.Count + " kết quả") +
                        $" · {timer.Elapsed.TotalMilliseconds:N1} ms (gồm đọc tệp)");
                    grid.DataSource = result;
                }, true), ActionButton("Xóa", (s,e) => query.Clear())), path, Bar(Note("Biểu thức XPath 1.0")), query);
        }

        readonly TextBox reportFile = new TextBox { ReadOnly = true };
        readonly ComboBox templateChoice = Choice(215, "Danh sách sản phẩm", "Báo cáo tồn kho", "Hóa đơn", "Báo cáo doanh thu");
        readonly Panel htmlPreview = new Panel();
        XDocument reportSource;
        WebBrowser browser;
        string html, savedHtml;
        int reportCount;

        void BuildReports()
        {
            Page(tabs, "XSLT · HTML", htmlPreview, Bar(ActionButton("Chọn XML", (s,e) =>
            {
                string path = OpenPath();
                if (path == null) return;
                reportSource = null;
                reportFile.Text = path;
                ResetReport();
            }), templateChoice, ActionButton("Xem trước", async (s,e) => await RenderReport()),
                ActionButton("↓ Lưu HTML", SaveReport, true), ActionButton("Mở trình duyệt", (s,e) => Launch(savedHtml))), reportFile,
                Bar(Note("Chọn XML hoặc dùng Tạo HTML ở tab Xuất XML. Lưu HTML để mở bằng trình duyệt và in.")));
            templateChoice.SelectedIndexChanged += (s,e) => ResetReport();
        }

        void ResetReport()
        {
            savedHtml = html = null;
            if (browser != null) browser.DocumentText = "";
        }

        async Task ReportExport(string template)
        {
            if (exported == null) { MessageBox.Show("Hãy xem trước dữ liệu."); return; }
            var type = XmlDocumentService.Normalize(exported);
            if (type != "SanPham" && type != "DonHang")
            { MessageBox.Show("Có mẫu HTML cho sản phẩm và đơn hàng."); return; }
            reportSource = exported;
            reportFile.Text = "Bản xem trước · " + exportInfo.Text;
            templateChoice.SelectedIndex = Array.IndexOf(XsltService.Names, template);
            tabs.SelectedIndex = 5;
            await RenderReport();
        }

        async Task RenderReport()
        {
            ResetReport();
            var input = reportSource;
            string path = reportFile.Text, template = XsltService.Names[templateChoice.SelectedIndex];
            if (path == "") { MessageBox.Show("Chọn tệp XML trước."); return; }
            var report = await Run("Chuyển đổi XSLT", input == null ? path : "", template, () =>
            {
                var doc = input ?? XmlDocumentService.Read(path);
                return new { text = XsltService.Render(doc, template), count = doc.Root.Elements().Count() };
            }, r => r.count, r => $"Đã tạo HTML · {r.count} bản ghi đầu vào");
            if (report == null) return;
            html = report.text;
            reportCount = report.count;
            try
            {
                if (browser == null)
                {
                    browser = new WebBrowser { Dock = DockStyle.Fill, AllowWebBrowserDrop = false,
                        IsWebBrowserContextMenuEnabled = false, WebBrowserShortcutsEnabled = false };
                    htmlPreview.Controls.Add(browser);
                }
                browser.DocumentText = html;
            }
            catch (Exception ex) { MessageBox.Show("Không xem trước được. Có thể lưu HTML và mở bằng trình duyệt. " + ex.Message); }
        }

        async void SaveReport(object sender, EventArgs e)
        {
            if (html == null) { MessageBox.Show("Hãy chuyển đổi bằng nút Xem trước."); return; }
            string template = XsltService.Names[templateChoice.SelectedIndex];
            string path = SavePath(template, "html");
            if (path == null) return;
            savedHtml = await Run("Lưu HTML", path, template, () =>
            {
                XmlDocumentService.Save(path, html);
                return path;
            }, p => reportCount, p => "Đã lưu " + p);
        }
    }
}
