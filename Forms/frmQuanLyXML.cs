using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;
using QuanLyCuaHangTraiCay.Services;

namespace QuanLyCuaHangTraiCay.Forms
{
    public partial class frmQuanLyXML : Form
    {
        readonly DataGridView history = Grid();
        readonly XmlHistoryService log;
        bool busy;
        public bool Imported { get; private set; }

        public frmQuanLyXML() : this(null) { }

        internal frmQuanLyXML(ExportFilter filter, bool import = false, string template = null, XmlHistoryService historyService = null)
        {
            log = historyService ?? new XmlHistoryService();
            InitializeComponent();
            BuildExport(filter ?? new ExportFilter());
            BuildImport();
            BuildEditor();
            BuildValidation();
            BuildXPath();
            BuildReports();
            Page(tabs, "Lịch sử", history, Bar(Note("500 thao tác gần nhất trên máy này")));
            if (import) tabs.SelectedIndex = 1;
            FormClosing += (s, e) => e.Cancel = busy || !CanDiscard();
            Shown += async (s, e) =>
            {
                busy = true;
                tabs.Enabled = false;
                try { history.DataSource = await Task.Run(() => XmlDocumentService.Table(log.Read().Root.Elements())); }
                catch (Exception ex) { status.Text = "Không đọc được lịch sử · " + ex.Message; }
                finally { tabs.Enabled = true; busy = false; }
                if (IsDisposed || filter == null || import) return;
                await PreviewExport();
                if (template != null && exported != null) await ReportExport(template);
            };
        }

        static Label Note(string text) => new Label { AutoSize = true, Text = text,
            Margin = new Padding(5, 9, 5, 6), UseMnemonic = false };
        static TextBox Box(int width) => new TextBox { Width = width, Margin = new Padding(4, 6, 4, 4) };
        static ComboBox Choice(int width, params string[] options)
        {
            var box = new ComboBox { Width = width, DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(4, 6, 4, 4) };
            box.Items.AddRange(options);
            box.SelectedIndex = 0;
            return box;
        }

        static Button ActionButton(string name, EventHandler click, bool primary = false)
        {
            var button = new Button { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Text = name, Padding = new Padding(9, 3, 9, 3), FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, BackColor = primary ? Color.FromArgb(6, 119, 87) : Color.FromArgb(29, 103, 155) };
            button.FlatAppearance.BorderSize = 0;
            button.Click += click;
            return button;
        }

        static FlowLayoutPanel Bar(params Control[] controls)
        {
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(0, 2, 0, 3) };
            bar.Controls.AddRange(controls);
            return bar;
        }

        static TabPage Page(TabControl parent, string name, Control body, params Control[] bars)
        {
            var page = new TabPage(name) { Padding = new Padding(10), BackColor = Color.White, AutoScroll = true };
            body.Dock = DockStyle.Fill;
            page.Controls.Add(body);
            foreach (Control bar in bars.Reverse()) { bar.Dock = DockStyle.Top; page.Controls.Add(bar); }
            parent.TabPages.Add(page);
            return page;
        }

        static RichTextBox Code(bool edit = false) => new RichTextBox { Dock = DockStyle.Fill,
            ReadOnly = !edit, DetectUrls = false, WordWrap = false, Font = new Font("Consolas", 10.5f),
            BackColor = Color.FromArgb(248, 251, 253), ForeColor = Color.FromArgb(21, 70, 102),
            BorderStyle = BorderStyle.FixedSingle, HideSelection = false };

        internal static void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 86, 127);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(241, 248, 251);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(203, 229, 247);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 60, 90);
            grid.RowTemplate.Height = 30;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    string label;
                    if (Labels.TryGetValue(col.DataPropertyName, out label)) col.HeaderText = label;
                    if (col.Width > 390) { col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; col.Width = 390; }
                }
            };
            grid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex < 0 || e.Value == null) return;
                var field = grid.Columns[e.ColumnIndex].DataPropertyName;
                if (field == "TrangThai" && e.Value is string)
                {
                    switch ((string)e.Value)
                    {
                        case "DA_HUY": e.Value = "Đã hủy"; break;
                        case "CHO_XU_LY": e.Value = "Chờ xử lý"; break;
                        case "DA_GIAO": e.Value = "Đã giao"; break;
                        case "DANG_GIAO": e.Value = "Đang giao"; break;
                        case "true": case "1": e.Value = "Hoạt động"; break;
                        case "false": case "0": e.Value = "Ngừng hoạt động"; break;
                    }
                    return;
                }
                if (!Money.Contains(field)) return;
                decimal value;
                if (e.Value is decimal) value = (decimal)e.Value;
                else if (!decimal.TryParse(e.Value.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return;
                e.Value = value.ToString("#,##0.##", CultureInfo.GetCultureInfo("vi-VN")) + " ₫";
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                e.FormattingApplied = true;
            };
        }
        static readonly string[] Money = { "GiaBan", "GiaNhap", "TongTien", "ThanhTien", "DonGia", "DoanhThu", "TongThu", "TongChi" };
        static readonly System.Collections.Generic.Dictionary<string, string> Labels =
            new System.Collections.Generic.Dictionary<string, string> {
                ["MaSanPham"]="Mã SP", ["TenSanPham"]="Sản phẩm", ["MaNCC"]="Mã NCC", ["TenNCC"]="Nhà cung cấp",
                ["MaDanhMuc"]="Mã DM", ["TenDanhMuc"]="Danh mục", ["MaKhachHang"]="Mã KH", ["HoTen"]="Họ tên",
                ["DiaChi"]="Địa chỉ", ["SoDienThoai"]="Điện thoại", ["NgayDangKy"]="Ngày đăng ký",
                ["GiaNhap"]="Giá nhập", ["GiaBan"]="Giá bán", ["SoLuongTon"]="Tồn kho", ["MoTa"]="Mô tả",
                ["HinhAnh"]="Hình ảnh", ["TrangThai"]="Trạng thái", ["NgayNhap"]="Ngày nhập", ["NgayDat"]="Ngày đặt",
                ["NgayGiao"]="Ngày giao", ["MaDonHang"]="Mã đơn", ["GhiChu"]="Ghi chú", ["TongTien"]="Tổng tiền",
                ["ChiTiet"]="Chi tiết", ["SoLuong"]="Số lượng", ["DonGia"]="Đơn giá", ["ThanhTien"]="Thành tiền", ["ThoiGian"]="Thời gian", ["Tep"]="Tệp", ["Loai"]="Loại",
                ["ThaoTac"]="Thao tác", ["SoDong"]="Số dòng", ["KetQua"]="Kết quả", ["ThongBao"]="Thông báo",
                ["Dong"]="Dòng", ["ViTri"]="Vị trí", ["PhanTu"]="Phần tử", ["NoiDung"]="Nội dung",
                ["Ngay"]="Ngày", ["SoDon"]="Số đơn", ["DoanhThu"]="Doanh thu", ["DaBan"]="Đã bán",
                ["TongThu"]="Tổng thu", ["SoDonDaMua"]="Số đơn mua", ["TongChi"]="Tổng chi"
            };

        static DataGridView Grid()
        {
            var grid = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            StyleGrid(grid);
            return grid;
        }

        // Giữ thứ tự dòng bằng DataRow gốc ngay cả khi lưới cha được sắp xếp.
        static SplitContainer MasterDetail(DataGridView grid)
        {
            var detail = Grid();
            var split = new SplitContainer { Orientation = Orientation.Horizontal, Size = new Size(940, 390),
                SplitterDistance = 225, Panel2Collapsed = true };
            grid.Dock = detail.Dock = DockStyle.Fill;
            split.Panel1.Controls.Add(grid);
            split.Panel2.Controls.Add(detail);
            Action display = () =>
            {
                var parent = grid.CurrentRow?.DataBoundItem as DataRowView;
                var children = parent?.Row.Table.ExtendedProperties["ChiTiet"] as DataTable[];
                split.Panel2Collapsed = children == null;
                if (children != null)
                {
                    if (grid.Columns.Contains("ChiTiet")) grid.Columns["ChiTiet"].Visible = false;
                    detail.DataSource = children[parent.Row.Table.Rows.IndexOf(parent.Row)];
                }
                else detail.DataSource = null;
            };
            grid.CurrentCellChanged += (s,e) => display();
            grid.DataBindingComplete += (s,e) => display();
            return split;
        }

        static string OpenPath()
        {
            using (var dialog = new OpenFileDialog { Filter = "Tài liệu XML|*.xml", CheckFileExists = true })
                return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        static string SavePath(string name, string ext = "xml")
        {
            using (var dialog = new SaveFileDialog { FileName = name + DateTime.Now.ToString("_yyyyMMdd_HHmmss.") + ext,
                Filter = ext.ToUpperInvariant() + "|*." + ext, DefaultExt = ext, OverwritePrompt = true })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return null;
                if (Path.GetExtension(dialog.FileName).Equals("." + ext, StringComparison.OrdinalIgnoreCase)) return dialog.FileName;
                MessageBox.Show("Cần lưu với đuôi ." + ext);
                return null;
            }
        }

        static void Launch(string path, bool folder = false)
        {
            try
            {
                if (!File.Exists(path)) throw new FileNotFoundException("Hãy lưu hoặc mở tệp trước.");
                Process.Start(new ProcessStartInfo(folder ? Path.GetDirectoryName(path) : path) { UseShellExecute = true });
            }
            catch (Exception e) { MessageBox.Show("Không mở được · " + e.Message); }
        }

        internal static string Error(Exception ex)
        {
            var sql = ex as SqlException;
            if (sql != null) return (sql.Number == -2 || sql.Number == 53 || sql.Number == 18456 || sql.Class >= 20
                ? "Không kết nối được SQL Server. Kiểm tra dịch vụ và FruitShopDB." : "Lỗi SQL · " + sql.Message) + " (" + sql.Number + ")";
            if (ex is XmlException) return "Sai cú pháp XML hoặc cấu hình đọc không cho phép · " + ex.Message;
            if (ex is XmlSchemaException) return "Lỗi XSD · " + ex.Message;
            if (ex is XPathException) return "Lỗi XPath · " + ex.Message;
            if (ex is XsltException) return "Lỗi XSLT · " + ex.Message;
            if (ex is System.Configuration.ConfigurationException) return "Kiểm tra cấu hình FruitShopDB trong App.config.";
            return ex.Message;
        }

        // Chỉ gọi work trên luồng nền. Cập nhật control và hộp thoại sau await.
        async Task<T> Run<T>(string action, string path, string type, Func<T> work,
            Func<T, int> count, Func<T, string> summary, Func<T, bool> valid = null) where T : class
        {
            if (busy) return null;
            busy = progress.Visible = true;
            tabs.Enabled = false;
            status.Text = "Đang xử lý · " + action;
            try
            {
                T result = null;
                bool ok = false;
                int number = 0;
                string message;
                try
                {
                    result = await Task.Run(work);
                    if (result is ImportPlan imported) type = imported.Type;
                    number = count(result);
                    ok = valid == null || valid(result);
                    message = summary(result);
                }
                catch (Exception ex)
                {
                    result = null;
                    message = Error(ex);
                    MessageBox.Show(this, message, action, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                status.Text = message;
                try
                {
                    history.DataSource = await Task.Run(() => log.Record(path, type, action, number, ok, message));
                }
                catch (Exception ex) { MessageBox.Show("Không ghi được lịch sử · " + Error(ex)); }
                return result;
            }
            finally { busy = progress.Visible = false; tabs.Enabled = true; }
        }
    }
}
