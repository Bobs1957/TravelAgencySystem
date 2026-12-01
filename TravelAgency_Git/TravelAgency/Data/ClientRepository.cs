using System.Collections.Generic;
using System.Data.SqlClient;
using TravelAgency.Models;

namespace TravelAgency.Data
{
    public class ClientRepository
    {
        public List<Client> GetAll()
        {
            var list = new List<Client>();
            const string sql = "SELECT ClientID, FullName, Phone, Email, PassportSeries, PassportNumber FROM Clients";

            using (var conn = DbConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Client
                    {
                        ClientID = (int)reader["ClientID"],
                        FullName = reader["FullName"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        Email = reader["Email"].ToString(),
                        PassportSeries = reader["PassportSeries"].ToString(),
                        PassportNumber = reader["PassportNumber"].ToString()
                    });
                }
            }
            return list;
        }
    }
}