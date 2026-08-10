using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages.Bookings;

public sealed class MyBookingsModel : PageModel
{
    private readonly IBookingService _bookingService;
    public MyBookingsModel(IBookingService bookingService) => _bookingService = bookingService;
    [BindProperty(SupportsGet = true)] public string? Email { get; set; }
    public IReadOnlyList<BookingDto> Bookings { get; private set; } = Array.Empty<BookingDto>();
    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var email = string.IsNullOrWhiteSpace(Email) ? User.Identity?.Name : Email;
        if (!string.IsNullOrWhiteSpace(email)) Bookings = await _bookingService.GetByEmailAsync(email, cancellationToken);
    }
}
