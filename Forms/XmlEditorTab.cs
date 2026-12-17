using System;
using System.Drawing;
using System.IO;
using System.Xml;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;
using QuanLyCuaHangTraiCay.Services;

namespace QuanLyCuaHangTraiCay.Forms
{
    partial class frmQuanLyXML
    {
        readonly RichTextBox source = Code(true);
        readonly TextBox editorFile = new TextBox { ReadOnly = true };
        readonly TreeView tree = new TreeView { Dock = DockStyle.Fill, HideSelection = false };
        readonly RichTextBox details = Code();
        readonly DataGridView records = Grid();
        readonly TabControl editorTabs = new TabControl();
        bool dirty;

        bool CanDiscard() => !dirty || MessageBox.Show(this, "Có nội dung chưa lưu. Bỏ thay đổi?",
            "Trình soạn thảo XML", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        void BuildEditor()
        {
            var search = Box(220);
            var split = new SplitContainer { Size = new Size(940, 450), SplitterDistance = 410 };
            split.Panel1.Controls.Add(tree);
            split.Panel2.Controls.Add(details);
            Page(editorTabs, "Mã nguồn", source, Bar(Note("Tìm"), search, ActionButton("Tìm tiếp", (s,e) =>
            {
                if (search.Text == "") return;
                int index = source.Text.IndexOf(search.Text, source.SelectionStart + source.SelectionLength,
                    StringComparison.CurrentCultureIgnoreCase);
                if (index < 0) index = source.Text.IndexOf(search.Text, StringComparison.CurrentCultureIgnoreCase);
                if (index < 0) { status.Text = "Không tìm thấy."; return; }
                source.Focus();
                source.Select(index, search.Text.Length);
                source.ScrollToCaret();
            }), ActionButton("Sao chép", (s,e) => { if (source.SelectionLength == 0) source.SelectAll(); source.Copy(); })));
            Page(editorTabs, "Cây XML", split);
            Page(editorTabs, "Bảng dữ liệu", MasterDetail(records));
            Page(tabs, "Soạn thảo", editorTabs, Bar(ActionButton("Mở XML", OpenEditor),
                ActionButton("Định dạng", (s,e) => CheckEditor(true)), ActionButton("Kiểm tra XML", (s,e) => CheckEditor(false)),
                ActionButton("Lưu", (s,e) => SaveEditor(false), true), ActionButton("Lưu thành…", (s,e) => SaveEditor(true)),
                ActionButton("Mở thư mục", (s,e) => Launch(editorFile.Text, true)),
                ActionButton("Chuẩn hóa tệp cũ", ConvertLegacy)), editorFile);
            source.TextChanged += (s,e) =>
            {
                dirty = true;
                records.DataSource = null;
                tree.Nodes.Clear();
                details.Clear();
                status.Text = "Nội dung chưa lưu · Ctrl+S để lưu";
            };
            source.KeyDown += (s,e) =>
            {
                if (e.Control && e.KeyCode == Keys.S) { e.SuppressKeyPress = true; SaveEditor(false); }
            };
            editorTabs.SelectedIndexChanged += async (s,e) =>
            {
                int view = editorTabs.SelectedIndex;
                if (view == 0 || source.TextLength == 0) return;
                string xml = source.Text;
                var result = await Run("Xem " + editorTabs.SelectedTab.Text, editorFile.Text, "XML", () =>
                {
                    var doc = XmlDocumentService.Parse(xml);
                    if (view == 2) XmlDocumentService.Normalize(doc);
                    return new { doc, data = view == 2 ? XmlDocumentService.DocumentTable(doc) : null };
                }, x => x.doc.Root.Elements().Count(), x => "Đã tạo " + editorTabs.SelectedTab.Text);
                if (result == null) { editorTabs.SelectedIndex = 0; return; }
                if (view == 2) records.DataSource = result.data;
                else
                {
                    tree.Nodes.Clear();
                    var root = ElementNode(result.doc.Root);
                    tree.Nodes.Add(root);
                    root.Expand();
                }
            };
            tree.BeforeExpand += (s,e) =>
            {
                if (!(e.Node.Tag is XElement element) || e.Node.Nodes.Count != 1 || e.Node.Nodes[0].Tag != null) return;
                e.Node.Nodes.Clear();
                foreach (var a in element.Attributes()) e.Node.Nodes.Add(new TreeNode("@" + a.Name + " = " + a.Value) { Tag = a });
                foreach (var child in element.Nodes())
                    e.Node.Nodes.Add(child is XElement x ? ElementNode(x) : new TreeNode(child.ToString()) { Tag = child });
            };
            tree.AfterSelect += (s,e) => details.Text = e.Node.Tag?.ToString();
        }

        static TreeNode ElementNode(XElement x)
        {
            var node = new TreeNode(x.Name + (x.HasElements ? "" : " = " + x.Value)) { Tag = x };
            if (x.HasAttributes || x.HasElements) node.Nodes.Add("…");
            return node;
        }

        async void OpenEditor(object sender, EventArgs e)
        {
            var path = OpenPath();
            if (path == null || !CanDiscard()) return;
            var result = await Run("Mở XML", path, "XML", () =>
            {
                try
                {
                    var doc = XmlDocumentService.Read(path, true);
                    return new { text = XmlDocumentService.Format(doc, false), count = doc.Root.Elements().Count(), error = "" };
                }
                catch (XmlException ex)
                {
                    // Chỉ hiển thị văn bản thô để sửa, không phân giải DTD hay thực thể.
                    if (new FileInfo(path).Length > 10485760) throw;
                    return new { text = File.ReadAllText(path, XmlDocumentService.Utf8), count = 0, error = Error(ex) };
                }
            }, x => x.count, x => x.error == "" ? "Đã mở " + path : x.error, x => x.error == "");
            if (result == null) return;
            editorTabs.SelectedIndex = 0;
            editorFile.Text = path;
            SetSource(result.text);
            dirty = false;
            status.Text = result.error == "" ? "Đã mở " + path : "Đang hiển thị văn bản để sửa · " + result.error;
        }

        async void ConvertLegacy(object sender, EventArgs e)
        {
            string text = source.Text;
            var doc = await Run("Chuẩn hóa", editorFile.Text, "SanPham", () =>
            {
                var data = XmlDocumentService.Parse(text);
                if (data.Root.Name != "FruitShopData") throw new InvalidDataException("Cần tệp cũ có gốc FruitShopData.");
                XmlDocumentService.RequireValid(data, XmlDocumentService.Normalize(data));
                return data;
            }, d => d.Root.Elements().Count(), d => "Đã chuyển sang DanhSachSanPham");
            if (doc == null) return;
            editorFile.Clear();
            editorTabs.SelectedIndex = 0;
            SetSource(XmlDocumentService.Format(doc));
            dirty = true;
            status.Text = "Đã chuẩn hóa. Chọn Lưu thành để tạo bản XML mới.";
        }

        void SetSource(string xml)
        {
            source.Text = xml;
            if (xml.Length < 24000)
            {
                source.Visible = false;
                foreach (Match m in Regex.Matches(source.Text, @"</?[\w:.-]+|[\w:.-]+(?==)|""[^""]*"""))
                {
                    source.Select(m.Index, m.Length);
                    source.SelectionColor = m.Value[0] == '<' ? Color.RoyalBlue : m.Value[0] == '"' ? Color.SeaGreen : Color.DarkRed;
                }
                source.Select(0, 0);
                source.Visible = true;
            }
        }

        async void CheckEditor(bool format)
        {
            string xml = source.Text;
            var doc = await Run(format ? "Định dạng" : "Kiểm tra cú pháp", editorFile.Text, "XML",
                () => XmlDocumentService.Parse(xml), d => d.Root.Elements().Count(), d => "XML đúng cú pháp. Dùng tab XSD để kiểm tra cấu trúc.");
            if (doc != null && format) { editorTabs.SelectedIndex = 0; SetSource(XmlDocumentService.Format(doc)); }
        }

        async void SaveEditor(bool saveAs)
        {
            string path = saveAs || editorFile.Text == "" ? SavePath("TaiLieu") : editorFile.Text;
            if (path == null) return;
            string xml = source.Text;
            var saved = await Run("Lưu XML", path, "XML", () =>
            {
                var doc = XmlDocumentService.Parse(xml, true);
                XmlDocumentService.Save(path, XmlDocumentService.Format(doc, false));
                return doc;
            }, d => d.Root.Elements().Count(), d => "Đã lưu " + path);
            if (saved != null) { editorFile.Text = path; dirty = false; }
        }
    }
}
