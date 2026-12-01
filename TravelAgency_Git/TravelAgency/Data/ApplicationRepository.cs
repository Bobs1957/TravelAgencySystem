using System.Collections.Generic;
using System.Data.SqlClient;
using TravelAgency.Models;

namespace TravelAgency.Data
{
    public class ApplicationRepository
    {
        public List<Application> GetAll()
        {
            var list = new List<Application>();
            const string sql = @"
                SELECT a.ApplicationID, a.ClientID, a.TourID, a.ManagerID,
                       a.Status, a.CreatedDate, a.TotalAmount, a.Comment,
                       c.FullName AS ClientName, t.TourName
                FROM Applications a
                JOIN Clients c ON a.ClientID = c.ClientID
                JOIN Tours t ON a.TourID = t.TourID
                ORDER BY a.CreatedDate DESC";

            using (var conn = DbConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Application
                    {
                        ApplicationID = (int)reader["ApplicationID"],
                        ClientID = (int)reader["ClientID"],
                        TourID = (int)reader["TourID"],
                        ManagerID = (int)reader["ManagerID"],
                        Status = reader["Status"].ToString(),
                        CreatedDate = (System.DateTime)reader["CreatedDate"],
                        TotalAmount = (decimal)reader["TotalAmount"],
                        Comment = reader["Comment"] as string,
                        ClientName = reader["ClientName"].ToString(),
                        TourName = reader["TourName"].ToString()
                    });
                }
            }
            return list;
        }
    }

}