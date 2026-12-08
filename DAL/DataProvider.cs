
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DataProvider
    {
  
        private static readonly string connectionString =
            @"Data Source=localhost;Initial Catalog=QuanLyKhoClickbuy;Integrated Security=True;TrustServerCertificate=True";

        
        private static readonly string connectionStringSP =
            @"Data Source=localhost;Initial Catalog=QuanLyKhoClickbuy1;Integrated Security=True;TrustServerCertificate=True";

      
        private static readonly string connectionStringPN =
            @"Data Source=localhost;Initial Catalog=QuanLyKhoClickbuy2;Integrated Security=True;TrustServerCertificate=True";


       

        public static DataTable ExecuteQuery(
            string query,
            SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        public static int ExecuteNonQuery(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteNonQuery();
                }
            }
        }

        public static object? ExecuteScalar(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteScalar();
                }
            }
        }



        public static DataTable ExecuteQuerySP(
            string query,
            SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionStringSP))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        public static int ExecuteNonQuerySP(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionStringSP))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteNonQuery();
                }
            }
        }

        public static object? ExecuteScalarSP(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionStringSP))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteScalar();
                }
            }
        }

        public static SqlConnection GetConnectionSP()
        {
            return new SqlConnection(connectionStringSP);
        }



        public static DataTable ExecuteQueryPN(
            string query,
            SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionStringPN))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        public static int ExecuteNonQueryPN(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionStringPN))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteNonQuery();
                }
            }
        }

        public static object? ExecuteScalarPN(
            string query,
            SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionStringPN))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteScalar();
                }
            }
        }

        public static SqlConnection GetConnectionPN()
        {
            return new SqlConnection(connectionStringPN);
        }
    }
}
