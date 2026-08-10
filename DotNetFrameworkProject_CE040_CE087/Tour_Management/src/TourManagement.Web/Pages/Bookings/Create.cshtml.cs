using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Web.Pages.Bookings;
public sealed class CreateModel(IBookingService service) : PageModel { [BindProperty] public BookingInputModel Input { get; set; } = new(); public void OnGet() { } public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken) { if (!ModelState.IsValid) return Page(); await service.CreateAsync(new BookingCreateDto(Input.TourPackageId, Input.CustomerId, Input.TourName, Input.Place, Input.Email, Input.FirstName), cancellationToken); return RedirectToPage("Index"); } }
public sealed class BookingInputModel { [Range(1, int.MaxValue)] public int TourPackageId { get; set; } = 1; public int? CustomerId { get; set; } [Required] public string TourName { get; set; } = string.Empty; [Required] public string Place { get; set; } = string.Empty; [Required, EmailAddress] public string Email { get; set; } = string.Empty; [Required] public string FirstName { get; set; } = string.Empty; }
