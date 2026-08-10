using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Web.Pages.Bookings;
public sealed class EditModel(IBookingService service) : PageModel { [BindProperty] public BookingInputModel Input { get; set; } = new(); public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken) { var booking = await service.GetByIdAsync(id, cancellationToken); Input = new BookingInputModel { TourPackageId = booking.TourPackageId, CustomerId = booking.CustomerId, TourName = booking.TourName, Place = booking.Place, Email = booking.Email, FirstName = booking.FirstName }; return Page(); } public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken) { if (!ModelState.IsValid) return Page(); await service.UpdateAsync(id, new BookingUpdateDto(Input.TourPackageId, Input.CustomerId, Input.TourName, Input.Place, Input.Email, Input.FirstName), cancellationToken); return RedirectToPage("Index"); } }
