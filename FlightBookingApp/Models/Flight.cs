namespace FlightBookingApp.Models
{
    public class Flight
    {
        public int Id { get; set; }
        public string Airline { get; set; } = "";
        public string From { get; set; } = "";
        public string To { get; set; } = "";
        public DateTime Date { get; set; }
    }
}
