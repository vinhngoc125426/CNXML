using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using QuanLyCuaHangTraiCay.Services;

namespace QuanLyCuaHangTraiCay.Forms
{
    partial class frmQuanLyXML
    {
        readonly ComboBox kind = Choice(155, "Sản phẩm", "Danh mục", "Nhà cung cấp", "Khách hàng", "Đơn hàng");
        readonly TextBox category = Box(92), supplier = Box(92), min = Box(110), max = Box(110), codes = Box(220);
        readonly DateTimePicker from = DateBox(), to = DateBox();
        readonly ComboBox orderStatus = Choice(155, "Tất cả", "Chờ xử lý", "Đang giao", "Đã giao", "Đã hủy", "Trừ đơn hủy");
        readonly string[] statuses = { "", "CHO_XU_LY", "DANG_GIAO", "DA_GIAO", "DA_HUY", "ACTIVE" };
        readonly Label exportInfo = Note("Chọn bộ lọc rồi bấm Xem trước. Có thể chọn nhiều dòng bằng Ctrl hoặc Shift.");
        readonly CheckBox schema = new CheckBox { Text = "Kèm XSD", AutoSize = true, Margin = new Padding(6, 9, 6, 4) };
        readonly DataGridView exportGrid = Grid();
        readonly RichTextBox exportCode = Code();
        XDocument exported;
        string savedXml;
        string[] selection;

        static DateTimePicker DateBox() => new DateTimePicker { Width = 145, Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy", ShowCheckBox = true, Checked = false, Margin = new Padding(4, 6, 4, 4) };

        void BuildExport(ExportFilter preset)
        {
            kind.SelectedIndex = Array.IndexOf(XmlDocumentService.Types, preset.Type);
            if (preset.From.HasValue) { from.Value = preset.From.Value; from.Checked = true; }
            if (preset.To.HasValue) { to.Value = preset.To.Value; to.Checked = true; }
            orderStatus.SelectedIndex = Math.Max(0, Array.IndexOf(statuses, preset.Status));
            selection = preset.Selected;
            codes.Text = preset.Ids;
            var products = Bar(Note("Mã danh mục"), category, Note("Mã NCC"), supplier, Note("Giá bán từ"), min, Note("đến"), max, Note("VNĐ"));
            var orders = Bar(Note("Từ"), from, Note("đến"), to, Note("Trạng thái"), orderStatus);
            var idsBar = Bar(Note("Danh sách mã (cách nhau bằng dấu phẩy)"), codes,
                ActionButton("Chỉ lấy dòng chọn", async (s, e) =>
                {
                    var ids = exportGrid.SelectedRows.Cast<DataGridViewRow>().Select(r => r.Cells[0].Value.ToString()).ToArray();
                    if (ids.Length == 0) { MessageBox.Show("Hãy chọn dòng trên bảng xem trước."); return; }
                    codes.Text = "";
                    selection = ids;
                    await PreviewExport();
                }), ActionButton("Bỏ giới hạn mã", (s, e) => { selection = null; codes.Clear(); InvalidatePreview(); }));
            var views = new TabControl();
            Page(views, "Bảng dữ liệu", MasterDetail(exportGrid));
            Page(views, "Mã XML", exportCode);
            var htmlButton = ActionButton("Tạo HTML", async (s, e) =>
                await ReportExport(kind.SelectedIndex == 4 ? "HoaDon" : "DanhSachSanPham"));
            var actions = Bar(kind, ActionButton("↻ Xem trước", async (s, e) => await PreviewExport()),
                schema, ActionButton("↓ Lưu XML", SaveExport, true), ActionButton("Mở tệp", (s, e) => Launch(savedXml)),
                ActionButton("Mở thư mục", (s, e) => Launch(savedXml, true)),
                htmlButton);
            Page(tabs, "Xuất XML", views, actions, products, orders, idsBar, Bar(exportInfo));
            Action display = () =>
            {
                products.Visible = kind.SelectedIndex == 0;
                orders.Visible = kind.SelectedIndex == 4;
                htmlButton.Visible = kind.SelectedIndex == 0 || kind.SelectedIndex == 4;
                idsBar.Visible = kind.SelectedIndex == 0 || kind.SelectedIndex == 4;
            };
            display();
            kind.SelectedIndexChanged += (s, e) => { selection = null; codes.Clear(); display(); InvalidatePreview(); };
            codes.TextChanged += (s, e) => { selection = null; InvalidatePreview(); };
            foreach (var input in new[] { category, supplier, min, max }) input.TextChanged += (s, e) => InvalidatePreview();
            from.ValueChanged += (s, e) => InvalidatePreview();
            to.ValueChanged += (s, e) => InvalidatePreview();
            orderStatus.SelectedIndexChanged += (s, e) => InvalidatePreview();
        }

        void InvalidatePreview()
        {
            exported = null;
            exportGrid.DataSource = null;
            exportCode.Clear();
            exportInfo.Text = "Bấm Xem trước để áp dụng bộ lọc" + (selection == null ? "." : " cho " + selection.Length + " mã đang chọn.");
        }

        static decimal? Price(string value)
        {
            if (value == "") return null;
            decimal price;
            if (!decimal.TryParse(value.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price))
                throw new FormatException("Nhập giá bằng chữ số, không dùng dấu phân nhóm.");
            return price;
        }

        async Task PreviewExport()
        {
            InvalidatePreview();
            var type = XmlDocumentService.Types[kind.SelectedIndex];
            var filter = new ExportFilter { Type = type, Category = category.Text.Trim(), Supplier = supplier.Text.Trim(),
                From = from.Checked ? from.Value.Date : (DateTime?)null, To = to.Checked ? to.Value.Date : (DateTime?)null,
                Status = statuses[orderStatus.SelectedIndex], Selected = selection, Ids = codes.Text.Trim() };
            string low = min.Text.Trim(), high = max.Text.Trim();
            string description = kind.Text + (type == "SanPham" ?
                $" · DM {OrAll(filter.Category)} · NCC {OrAll(filter.Supplier)} · Giá {OrAll(low)} – {OrAll(high)}" :
                type == "DonHang" ? $" · {filter.From:dd/MM/yyyy} – {filter.To:dd/MM/yyyy} · {orderStatus.Text}" : "");
            if (selection != null) description += $" · {selection.Length} mã chọn";
            else if (filter.Ids != "") description += " · " + filter.Ids;
            var result = await Run("Xem trước xuất", "", type, () =>
            {
                if (type == "SanPham") { filter.Min = Price(low); filter.Max = Price(high); }
                var doc = XmlExportService.Fetch(filter);
                var xml = XmlDocumentService.Format(doc);
                if (XmlDocumentService.Utf8.GetByteCount(xml) > 10485760)
                    throw new InvalidDataException("Vượt 10 MiB. Hãy thu hẹp bộ lọc để có thể nhập lại.");
                return new { doc, xml, data = XmlDocumentService.DocumentTable(doc) };
            }, x => x.data.Rows.Count, x => x.data.Rows.Count + " bản ghi · " + description);
            if (result == null) return;
            exported = result.doc;
            exportGrid.DataSource = result.data;
            exportCode.Text = result.xml;
            exportInfo.MaximumSize = new System.Drawing.Size(Math.Max(640, tabs.Width - 65), 0);
            exportInfo.Text = status.Text.Length > 160 ? status.Text.Substring(0, 160) + "…" : status.Text;
            exportGrid.ClearSelection();
        }

        static string OrAll(string text) => text == "" ? "bất kỳ" : text;

        async void SaveExport(object sender, EventArgs e)
        {
            if (exported == null) { MessageBox.Show("Hãy xem trước dữ liệu."); return; }
            string type = XmlDocumentService.Normalize(exported);
            string path = SavePath(type);
            if (path == null) return;
            bool include = schema.Checked;
            string xsd = Path.ChangeExtension(path, "xsd");
            if (include && File.Exists(xsd) && MessageBox.Show("Ghi đè " + xsd + "?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            var doc = exported;
            string saved = await Run("Xuất XML", path, type, () =>
            {
                XmlExportService.Save(doc, path, include);
                return path;
            }, p => doc.Root.Elements().Count(), p => $"Đã xuất {doc.Root.Elements().Count()} bản ghi · {p}");
            if (saved != null) { savedXml = saved; MessageBox.Show(status.Text, "Xuất thành công"); }
        }
    }
}
