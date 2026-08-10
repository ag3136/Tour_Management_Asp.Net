using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages.Bookings;

public sealed class CreateModel : PageModel
{
    private readonly IBookingService _bookingService;
    private readonly ITourService _tourService;
    public CreateModel(IBookingService bookingService, ITourService tourService)
    {
        _bookingService = bookingService;
        _tourService = tourService;
    }
    [BindProperty] public BookingCreateDto Input { get; set; } = new();
    public TourDto? SelectedTour { get; private set; }
    public async Task<IActionResult> OnGetAsync(int tourId, CancellationToken cancellationToken)
    {
        SelectedTour = await _tourService.GetByIdAsync(tourId, cancellationToken);
        if (SelectedTour is null) return NotFound();
        Input.TourId = tourId;
        Input.Email = User.Identity?.Name ?? string.Empty;
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        SelectedTour = await _tourService.GetByIdAsync(Input.TourId, cancellationToken);
        if (!ModelState.IsValid) return Page();
        Input.CreatedBy = User.Identity?.Name ?? Input.Email;
        await _bookingService.CreateAsync(Input, cancellationToken);
        return RedirectToPage("MyBookings", new { email = Input.Email });
    }
}
