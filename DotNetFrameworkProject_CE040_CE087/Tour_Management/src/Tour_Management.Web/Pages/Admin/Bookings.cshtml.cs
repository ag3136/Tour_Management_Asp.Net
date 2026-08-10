using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages.Admin;

public sealed class BookingsModel : PageModel
{
    private readonly IBookingService _bookingService;
    public BookingsModel(IBookingService bookingService) => _bookingService = bookingService;
    public IReadOnlyList<BookingDto> Bookings { get; private set; } = Array.Empty<BookingDto>();
    public async Task OnGetAsync(CancellationToken cancellationToken) => Bookings = await _bookingService.GetAllAsync(cancellationToken);
}
