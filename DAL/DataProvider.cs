
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DataProvider
    {
        // Database 1: Quản lý nhân viên, tài khoản
        private static readonly string connectionString =
            @"Data Source=localhost;Initial Catalog=QuanLyKhoClickbuy;Integrated Security=True;TrustServerCertificate=True";

        // Database 2: Quản lý sản phẩm, nhà cung cấp, kho hàng
        private static readonly string connectionStringSP =
            @"Data Source=localhost;Initial Catalog=QuanLyKhoClickbuy1;Integrated Security=True;TrustServerCertificate=True";

        // ================= DATABASE 1 =================

        // Lấy dữ liệu
        public static DataTable ExecuteQuery(
            string query,
            SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        // Thêm, sửa, xóa dữ liệu
        public static int ExecuteNonQuery(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    return command.ExecuteNonQuery();
                }
            }
        }

        // Lấy một giá trị
        public static object? ExecuteScalar(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    return command.ExecuteScalar();
                }
            }
        }

        // ================= DATABASE 2 =================

        // Lấy dữ liệu sản phẩm, nhà cung cấp
        public static DataTable ExecuteQuerySP(
            string query,
            SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(connectionStringSP))
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        // Thêm, sửa, xóa dữ liệu sản phẩm
        public static int ExecuteNonQuerySP(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionStringSP))
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    return command.ExecuteNonQuery();
                }
            }
        }

        // Lấy một giá trị từ database sản phẩm
        public static object? ExecuteScalarSP(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionStringSP))
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    return command.ExecuteScalar();
                }
            }
        }

        // ================= KẾT NỐI DATABASE 2 =================

        // Dùng cho Transaction trong nhập kho, xuất kho
        public static SqlConnection GetConnectionSP()
        {
            return new SqlConnection(connectionStringSP);
        }
    }
}
