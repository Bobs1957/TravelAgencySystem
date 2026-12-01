using System;

namespace TravelAgency.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int ApplicationID { get; set; }
        public string PaymentType { get; set; }
        public decimal Amount { get; set; }
        public decimal AgencyFee { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
    }
}