using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyCuaHangTraiCay.Database
{
    public static class DBConnection
    {
        private static string strConn => ConfigurationManager.ConnectionStrings["FruitShopDB"]?.ConnectionString
            ?? throw new ConfigurationErrorsException("Thiếu cấu hình FruitShopDB.");

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(strConn);
        }

        // Lấy DataTable qua SqlDataAdapter (dùng cho CRUD, ComboBox, DataGridView)
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // Thực thi Insert, Update, Delete
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteNonQuery();
            }   
        }

        // Đếm hoặc lấy giá trị đơn (Scalar)
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteScalar();
            }
        }
    }
}