using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlightBookingApp.Models;
using FlightBookingApp.Services;

public class BookFlightModel : PageModel
{
    private readonly FlightService _service;

    [BindProperty]
    public string PassengerName { get; set; }
    public Flight Flight { get; set; }

    public BookFlightModel(FlightService service)
    {
        _service = service;
    }

    public void OnGet(int id)
    {
        Flight = _service.GetFlights().FirstOrDefault(f => f.Id == id);
    }

    public IActionResult OnPost(int id)
    {
        _service.BookFlight(PassengerName, id);
        return RedirectToPage("/MyBookings");
    }
}
