using Microsoft.AspNetCore.Mvc.RazorPages;
using FlightBookingApp.Models;
using FlightBookingApp.Services;

public class IndexModel : PageModel
{
    private readonly FlightService _service;
    public List<Flight> Flights { get; set; }

    public IndexModel(FlightService service)
    {
        _service = service;
    }

    public void OnGet()
    {
        Flights = _service.GetFlights();
    }
}
