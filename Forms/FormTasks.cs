using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCuaHangTraiCay.Database;

namespace QuanLyCuaHangTraiCay.Forms
{
    internal static class FormTasks
    {
        public static async Task<T> RunDb<T>(this Form form, Func<T> work)
        {
            string title = form.Text;
            form.Text = title + "  ·  Đang xử lý…";
            form.UseWaitCursor = true;
            form.Enabled = false;
            FormClosingEventHandler preventClose = (s, e) => e.Cancel = true;
            form.FormClosing += preventClose;
            try { return await Task.Run(work); }
            finally
            {
                form.FormClosing -= preventClose;
                form.Text = title;
                form.UseWaitCursor = false;
                form.Enabled = true;
            }
        }

        public static Task<int> WriteDb(this Form form, string sql, SqlParameter[] parameters) =>
            form.RunDb(() => DBConnection.ExecuteNonQuery(sql, parameters));
    }
}
