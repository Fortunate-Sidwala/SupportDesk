using Microsoft.Data.SqlClient;

namespace SupportDesk
{
    public static class DatabaseConnection
    {
        private static string connectionString =
            @"Server=localhost\SQLEXPRESS;Database=SupportDeskDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
