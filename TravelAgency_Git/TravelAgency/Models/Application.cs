using System;

namespace TravelAgency.Models
{
    public class Application
    {
        public int ApplicationID { get; set; }
        public int ClientID { get; set; }
        public int TourID { get; set; }
        public int ManagerID { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Comment { get; set; }

        // Для удобного отображения в таблице
        public string ClientName { get; set; }
        public string TourName { get; set; }
    }
}