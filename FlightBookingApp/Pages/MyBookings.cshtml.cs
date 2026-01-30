using Microsoft.AspNetCore.Mvc.RazorPages;
using FlightBookingApp.Models;
using FlightBookingApp.Services;

public class MyBookingsModel : PageModel
{
    private readonly FlightService _service;
    public List<Booking> Bookings { get; set; }

    public MyBookingsModel(FlightService service)
    {
        _service = service;
    }

    public void OnGet()
    {
        Bookings = _service.GetBookings();
    }
}
