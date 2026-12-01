using System.Data.SqlClient;

namespace TravelAgency.Data
{
    public static class DbConnection
    {
        private static readonly string ConnectionString =
    @"Data Source=localhost\SQLEXPRESS;Initial Catalog=TravelAgencyDB;User ID=app_user;Password=Travel123!;";

        public static SqlConnection GetConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}