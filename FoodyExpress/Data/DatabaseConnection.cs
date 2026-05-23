using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace FoodyExpress.Data
{
    public class DatabaseConnection
    {
        // Connection string - Change this to your SQL Server connection
        private static readonly string ConnectionString = 
            "Server=localhost;Database=FoodyExpressDB;Integrated Security=true;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    conn.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Database Connection Error: {ex.Message}", "Error");
                return false;
            }
        }

        public static DataTable ExecuteQuery(string query)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Query Error: {ex.Message}", "Error");
                return null;
            }
        }

        public static bool ExecuteNonQuery(string query)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Execute Error: {ex.Message}", "Error");
                return false;
            }
        }

        public static object ExecuteScalar(string query)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    return cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Scalar Error: {ex.Message}", "Error");
                return null;
            }
        }
    }
}
