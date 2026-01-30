namespace FlightBookingApp.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string PassengerName { get; set; } = "";
        public Flight Flight { get; set; } = new Flight();
    }
}
