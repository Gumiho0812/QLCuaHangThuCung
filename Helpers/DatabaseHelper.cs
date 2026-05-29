using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QLCuaHangThuCung.Helpers
{
    public static class DatabaseHelper
    {
        // CHÚ Ý: Thay đổi tên Server của của máy ở mục Data Source (Ví dụ: .\SQLEXPRESS hoặc HELLOBABY)
        private static readonly string ConnectionString = @"Data Source=HELLOBABY\SQLLEARNING;Initial Catalog=QL_CuaHangThuCung;Integrated Security=True;TrustServerCertificate=True;";

        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        connection.Open();
                        adapter.Fill(dataTable);
                    }
                }
            }
            return dataTable;
        }

        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null, bool isStoredProcedure = false)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (isStoredProcedure)
                    {
                        command.CommandType = CommandType.StoredProcedure;
                    }
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
        }
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}