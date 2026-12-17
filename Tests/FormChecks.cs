using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyCuaHangTraiCay.Database;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCuaHangTraiCay.Forms;
using QuanLyCuaHangTraiCay.Services;

partial class Checks
{
    static async Task Ready(Form f)
    {
        var timer = Stopwatch.StartNew();
        do
        {
            await Task.Delay(50);
            if (timer.Elapsed.TotalSeconds > 15) throw new TimeoutException(f.Name);
        } while (!f.Enabled);
    }

    static async Task Crud(Form f, string key, string label, string id)
    {
        var grid = f.Controls.OfType<DataGridView>().Single();
        var initial = grid.Rows.Count;
        ((Button)f.Controls["btnThem"]).PerformClick();
        f.Controls.Find("txt" + key, true)[0].Text = id;
        var title = f.Controls.Find("txt" + label, true)[0];
        title.Text = "Tên thử nghiệm";
        if (f is frmSanPham)
        {
            f.Controls.Find("txtGiaBan", true)[0].Text = "50000";
            f.Controls.Find("txtGiaNhap", true)[0].Text = "30000";
            f.Controls.Find("txtSoLuongTon", true)[0].Text = "8";
        }
        if (f is frmKhachHang || f is frmNhaCungCap)
        {
            f.Controls.Find("txtEmail", true)[0].Text = "test@example.org";
            f.Controls.Find("txtSoDienThoai", true)[0].Text = "0910000111";
        }
        ((Button)f.Controls["btnLuu"]).PerformClick();
        await Ready(f);
        Assert(grid.Rows.Count == initial + 1, "add " + id);
        ((Button)f.Controls["btnSua"]).PerformClick();
        title.Text = "Tên đã sửa";
        ((Button)f.Controls["btnLuu"]).PerformClick();
        await Ready(f);
        Assert(grid.Rows.Cast<DataGridViewRow>().Any(r => r.Cells[label].Value.ToString() == "Tên đã sửa"), "edit " + id);
        ((Button)f.Controls["btnXoa"]).PerformClick();
        await Ready(f);
        Assert(grid.Rows.Count == initial, "delete " + id);
    }

    static void CheckForms()
    {
        Exception failure = null;
        Control.CheckForIllegalCrossThreadCalls = true;
        using (var main = new frmMain { Opacity = 0, ShowInTaskbar = false })
        {
            main.Shown += async (s,e) =>
            {
                try
                {
                    var connection = new SqlConnectionStringBuilder(DBConnection.GetConnection().ConnectionString);
                    connection.ConnectTimeout = 2;
                    connection.InitialCatalog += "_missing";
                    try
                    {
                        await main.RunDb(() =>
                        {
                            using (var failed = new SqlConnection(connection.ConnectionString)) failed.Open();
                            return true;
                        });
                        throw new Exception("Unexpected database");
                    }
                    catch (SqlException) { Assert(main.Enabled && !main.UseWaitCursor, "recover after SQL connection failure"); }

                    foreach (var f in new Form[] { new frmDanhMuc(), new frmKhachHang(), new frmNhaCungCap(),
                        new frmSanPham(), new frmLapDonHang(), new frmThongKe() })
                    using (f)
                    {
                        f.Opacity = 0;
                        f.ShowInTaskbar = false;
                        f.Show(main);
                        await Ready(f);
                        if (f is frmDanhMuc) await Crud(f, "MaDanhMuc", "TenDanhMuc", "DMUITEST");
                        if (f is frmKhachHang) await Crud(f, "MaKhachHang", "HoTen", "KHUITEST");
                        if (f is frmNhaCungCap) await Crud(f, "MaNCC", "TenNCC", "NCCUITEST");
                        if (f is frmSanPham)
                        {
                            await Crud(f, "MaSanPham", "TenSanPham", "SPUITEST");
                            var grid = (DataGridView)f.Controls["dgvSanPham"];
                            Assert(grid.Rows.Count == 13, "products grid");
                            f.Controls.Find("txtTimKiem", true)[0].Text = "Xoai";
                            await Task.Delay(500);
                            await Ready(f);
                            Assert(grid.Rows.Count == 2, "search without accents");
                        }
                        else if (f is frmLapDonHang)
                        {
                            var add = (Button)f.Controls.Find("btnThemVaoDon", true)[0];
                            add.PerformClick();
                            Assert(((DataGridView)f.Controls["dgvChiTietDonTam"]).Rows.Count == 1, "order line");
                            ((Button)f.Controls["btnHuyDong"]).PerformClick();
                            Assert(((DataGridView)f.Controls["dgvChiTietDonTam"]).Rows.Count == 0, "remove line");
                        }
                        else if (f is frmThongKe)
                            Assert(((DataGridView)f.Controls.Find("dgvDoanhThu",true)[0]).DataSource != null, "stats form");
                        else Assert(f.Controls.OfType<DataGridView>().Single().Rows.Count > 0, "data " + f.Name);
                        f.Close();
                    }

                    var log = new XmlHistoryService(Path.Combine(Dir, "history.xml"));
                    using (var center = new frmQuanLyXML(null, historyService: log) { Opacity = 0, ShowInTaskbar = false })
                    {
                        center.Show(main);
                        var example = XmlDocumentService.Read(Sample("HonHop", false));
                        var first = example.Root.Elements().First();
                        first.SetElementValue("MaSanPham", "SPUITEST");
                        first.SetElementValue("TenSanPham", "Ổi xanh kiểm thử");
                        XmlDocumentService.Save(temp, XmlDocumentService.Format(example));
                        await center.Exercise(temp);
                        center.Close();
                    }
                    Assert(log.Read().Root.Elements().Count() >= 2, "history");
                }
                catch (Exception ex) { failure = ex; }
                finally { main.Close(); }
            };
            Application.Run(main);
        }
        if (failure != null) throw failure;
    }
}

namespace QuanLyCuaHangTraiCay.Forms
{
    // Chỉ có trong Checks.exe. Không tự động xác nhận hộp thoại của ứng dụng thật.
    internal static class MessageBox
    {
        public static DialogResult Show(params object[] args)
        {
            string message = string.Join(" ", args.OfType<string>());
            Console.WriteLine("Test dialog · " + message);
            return message.Contains("UITEST") && message.Contains("xóa") ? DialogResult.Yes : DialogResult.No;
        }
    }

    partial class frmQuanLyXML
    {
        internal async Task Exercise(string path)
        {
            await WaitForRun();
            foreach (int width in new[] { 840, 1130 })
            {
                Size = new Size(width, 620);
                for (int i = 0; i < tabs.TabCount; i++)
                {
                    tabs.SelectedIndex = i;
                    var page = tabs.SelectedTab;
                    page.PerformLayout();
                    var body = page.Controls[0];
                    Console.WriteLine("{0} {1} {2}", width, page.Text, body.Bounds);
                    if (body.Height < 90 || body.Right > page.Width) throw new Exception("Layout " + page.Text);
                }
            }
            tabs.SelectedIndex = 0;
            await PreviewExport();
            if (exportGrid.Rows.Count != 13) throw new Exception("Export grid");
            kind.SelectedIndex = 4;
            await PreviewExport();
            if (exportGrid.Rows.Count != 6 || exportGrid.Columns["ChiTiet"].Visible)
                throw new Exception("Master-detail grid");
            await ReportExport("HoaDon");
            if (html == null || browser == null || !html.Contains("DH006")) throw new Exception("HTML preview");
            tabs.SelectedIndex = 1;
            importFile.Text = path;
            PreviewImport();
            await WaitForRun();
            SelectRows(true);
            Console.WriteLine(totals.Text);
            if (incoming.Rows.Count != 3 || plan.Rows.Count(r => r.Selected) != 1 ||
                !incoming.Rows[1].Cells[0].ReadOnly) throw new Exception("Selection mode");
            ConfirmImport(null, EventArgs.Empty);
            if (Imported || busy || !plan.Rows[0].Selected) throw new Exception("Cancel import");
            mode.SelectedIndex = 1;
            SelectRows(true);
            if (plan.Rows.Any(r => r.Selected)) throw new Exception("update-only selection");
            tabs.SelectedIndex = 2;
            source.Text = "<Rows><Row id='a'><Col>Ổi</Col></Row></Rows>";
            editorTabs.SelectedIndex = 1;
            await WaitForRun();
            if (tree.Nodes[0].Nodes[0].Text != "Row") throw new Exception("Tree");
            editorTabs.SelectedIndex = 2;
            await WaitForRun();
            if (records.Rows.Count != 1 || !dirty) throw new Exception("Editor table");
            editorTabs.SelectedIndex = 0;
            source.Text = File.ReadAllText(@"DataXML\sanpham.xml");
            ConvertLegacy(null, EventArgs.Empty);
            await WaitForRun();
            if (!source.Text.Contains("<DanhSachSanPham>") || editorFile.Text.Length != 0)
                throw new Exception("Legacy editor");
            editorFile.Text = path;
            SaveEditor(false);
            await WaitForRun();
            if (dirty || XmlDocumentService.Read(path).Root.Name != "DanhSachSanPham") throw new Exception("Editor save");
            Console.WriteLine("OK XML form, selection, editor, tree");
        }

        async Task WaitForRun()
        {
            do { await Task.Delay(80); } while (busy);
        }
    }
}
