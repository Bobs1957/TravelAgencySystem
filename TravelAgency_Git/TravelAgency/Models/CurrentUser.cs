namespace TravelAgency.Models
{
    public class CurrentUser
    {
        public int UserID { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
    }
}