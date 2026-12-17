using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using QuanLyCuaHangTraiCay.Services;

namespace QuanLyCuaHangTraiCay.Forms
{
    partial class frmQuanLyXML
    {
        readonly ComboBox mode = Choice(200, "Chỉ thêm mới", "Chỉ cập nhật", "Thêm mới và cập nhật");
        readonly CheckBox stock = new CheckBox { Text = "Cho ghi đè tồn kho", AutoSize = true,
            ForeColor = Color.Firebrick, Margin = new Padding(6, 9, 6, 3) };
        readonly DataGridView incoming = Grid();
        readonly Label totals = Note("Hỗ trợ sản phẩm, danh mục, nhà cung cấp và khách hàng. Không nhập đơn hàng.");
        readonly TextBox importFile = new TextBox { ReadOnly = true };
        readonly RichTextBox changes = Code();
        ImportPlan plan;
        bool committed, selecting;
        readonly string[] states = { "Thêm mới", "Cập nhật", "Không thay đổi", "Không hợp lệ", "Xung đột" };
        readonly Color[] colors = { Color.Honeydew, Color.AliceBlue, Color.Gainsboro, Color.MistyRose, Color.PeachPuff };

        void BuildImport()
        {
            var split = new SplitContainer { Orientation = Orientation.Horizontal, Size = new Size(900, 420), SplitterDistance = 290 };
            incoming.Dock = DockStyle.Fill;
            split.Panel1.Controls.Add(incoming);
            split.Panel2.Controls.Add(changes);
            Page(tabs, "Nhập XML", split,
                Bar(ActionButton("Chọn XML", (s,e) =>
                {
                    var path = OpenPath();
                    if (path == null) return;
                    importFile.Clear();
                    stock.Checked = false;
                    importFile.Text = path;
                    PreviewImport();
                }), ActionButton("↻ Đối chiếu lại", (s,e) => PreviewImport()), mode, stock),
                importFile, Bar(ActionButton("Chọn hợp lệ", (s,e) => SelectRows(true)),
                ActionButton("Bỏ chọn", (s,e) => SelectRows(false)), ActionButton("Xuất lỗi XML", SaveErrors),
                ActionButton("✓ Xác nhận nhập", ConfirmImport, true)), Bar(totals));
            stock.CheckedChanged += (s,e) => { if (importFile.Text != "") PreviewImport(); };
            mode.SelectedIndexChanged += (s,e) => SelectRows(false);
            incoming.CurrentCellDirtyStateChanged += (s,e) =>
            {
                if (incoming.IsCurrentCellDirty) incoming.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            incoming.CellValueChanged += (s,e) =>
            {
                if (selecting || e.RowIndex < 0 || e.ColumnIndex != 0 || plan == null) return;
                var row = plan.Rows[e.RowIndex];
                row.Selected = !committed && row.Allowed(mode.SelectedIndex) &&
                    Equals(incoming.Rows[e.RowIndex].Cells[0].Value, true);
                Summary();
            };
            incoming.SelectionChanged += (s,e) =>
            {
                if (plan == null || incoming.CurrentRow == null) return;
                var row = plan.Rows[incoming.CurrentRow.Index];
                changes.Text = $"{row.Id}  ·  {states[(int)row.State]}\n{row.Message}\n\n{row.Source}";
            };
        }

        async void PreviewImport()
        {
            var path = importFile.Text;
            if (path == "") { MessageBox.Show("Hãy chọn tệp XML."); return; }
            plan = null;
            committed = false;
            incoming.DataSource = null;
            changes.Clear();
            totals.Text = "Chưa đối chiếu.";
            bool allow = stock.Checked;
            plan = await Run("Đối chiếu", path, "Tự nhận diện", () => XmlImportService.Preview(path, allow),
                p => p.Rows.Count, p => $"{p.Type} · {p.Rows.Count} dòng · {p.Rows.Count(r => r.Failed)} lỗi/xung đột",
                p => p.Rows.All(r => !r.Failed));
            if (plan == null) return;
            var data = new DataTable();
            data.Columns.Add("Chọn", typeof(bool));
            foreach (string name in new[] { "STT", "Mã", "Tên", "Xử lý", "Tồn SQL", "Tồn XML", "GiaNhap", "GiaBan", "Lỗi hoặc thay đổi" })
                data.Columns.Add(name);
            foreach (var row in plan.Rows)
            {
                var x = row.Source;
                data.Rows.Add(false, data.Rows.Count + 1, row.Id, row.Name, states[(int)row.State],
                    plan.Type == "SanPham" ? row.Before?["SoLuongTon"] : null, (string)x.Element("SoLuongTon"),
                    (string)x.Element("GiaNhap"), (string)x.Element("GiaBan"), row.Message.Trim());
            }
            selecting = true;
            incoming.ReadOnly = false;
            incoming.DataSource = data;
            foreach (DataGridViewColumn col in incoming.Columns)
            {
                col.ReadOnly = col.Index != 0;
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (col.Index >= 5 && col.Index <= 8) col.Visible = plan.Type == "SanPham";
            }
            incoming.Columns[0].Frozen = true;
            SelectRows(false);
        }

        void SelectRows(bool select)
        {
            if (plan == null) return;
            selecting = true;
            foreach (DataGridViewRow line in incoming.Rows)
            {
                var row = plan.Rows[line.Index];
                var check = line.Cells[0];
                check.ReadOnly = committed || !row.Allowed(mode.SelectedIndex);
                row.Selected = !check.ReadOnly && select;
                check.Value = row.Selected;
                line.DefaultCellStyle.BackColor = colors[(int)row.State];
                check.ToolTipText = check.ReadOnly ? "Không thể chọn dòng này trong chế độ hiện tại." : "Chọn để nhập";
            }
            selecting = false;
            Summary();
        }

        void Summary()
        {
            var rows = plan.Rows;
            totals.Text = $"Tổng {rows.Count}   ·   " + string.Join("   ·   ",
                states.Select((name, i) => name + " " + rows.Count(r => (int)r.State == i))) +
                $"   ·   Đã chọn {rows.Count(r => r.Selected)}";
        }

        async void ConfirmImport(object sender, EventArgs e)
        {
            incoming.EndEdit();
            if (plan == null || committed || !plan.Rows.Any(r => r.Selected))
            { MessageBox.Show("Chọn dòng phù hợp với chế độ nhập trước."); return; }
            int count = plan.Rows.Count(r => r.Selected);
            int overwrite = plan.Rows.Count(r => r.Selected && r.State == Change.Update && r.Values.ContainsKey("SoLuongTon"));
            string warning = overwrite == 0 ? "Giữ nguyên tồn kho của sản phẩm đã có." :
                $"CẢNH BÁO! Ghi đè tồn kho của {overwrite} sản phẩm. XML cũ có thể làm sai số lượng sau bán hàng.";
            if (MessageBox.Show($"Ghi {count} dòng vào SQL Server?\n" + (plan.Type == "SanPham" ? warning : ""),
                "Xác nhận nhập", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            int index = mode.SelectedIndex;
            string result = await Run("Nhập XML", importFile.Text, plan.Type, () => XmlImportService.Commit(plan, index),
                x => count, x => x);
            committed = true; // Kể cả khi lỗi, phải đối chiếu lại trước khi thử tiếp.
            SelectRows(false);
            if (result == null) { totals.Text = "Chưa xác nhận được kết quả ghi. Vui lòng đối chiếu lại."; return; }
            Imported = true;
            InvalidatePreview();
            totals.Text = result;
            MessageBox.Show(result, "Kết quả nhập");
        }

        async void SaveErrors(object sender, EventArgs e)
        {
            if (plan == null || plan.Rows.All(r => !r.Failed)) { MessageBox.Show("Không có dòng lỗi."); return; }
            string path = SavePath("LoiNhap");
            if (path == null) return;
            await Run("Xuất lỗi", path, plan.Type, () =>
            {
                XmlDocumentService.Save(path, XmlDocumentService.Format(plan.Errors()));
                return path;
            }, p => plan.Rows.Count(r => r.Failed), p => "Đã lưu " + p);
        }
    }
}
