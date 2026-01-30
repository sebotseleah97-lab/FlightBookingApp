using FlightBookingApp.Models;

namespace FlightBookingApp.Services
{
    public class FlightService
    {
        private readonly List<Flight> _flights = new();
        private readonly List<Booking> _bookings = new();
        private int _flightId = 1;
        private int _bookingId = 1;

        public FlightService()
        {
            _flights.Add(new Flight { Id = _flightId++, Airline = "Air Cape", From = "Cape Town", To = "Johannesburg", Date = DateTime.Now.AddDays(1) });
            _flights.Add(new Flight { Id = _flightId++, Airline = "SkyFly", From = "Durban", To = "Pretoria", Date = DateTime.Now.AddDays(2) });
        }

        public List<Flight> GetFlights() => _flights;
        public List<Booking> GetBookings() => _bookings;

        public void BookFlight(string passengerName, int flightId)
        {
            var flight = _flights.FirstOrDefault(f => f.Id == flightId);
            if (flight != null)
            {
                _bookings.Add(new Booking { Id = _bookingId++, PassengerName = passengerName, Flight = flight });
            }
        }
    }
}
