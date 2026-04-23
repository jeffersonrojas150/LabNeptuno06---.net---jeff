using Microsoft.Data.SqlClient;

namespace LabNeptuno06
{
    public class DatabaseHelper
    {
        private static string connectionString =
            "Data Source=LAPTOP-CV3RB2JL\\SQLEXPRESS02;Initial Catalog=Neptuno06DB;User Id=hugo;Password=123;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}