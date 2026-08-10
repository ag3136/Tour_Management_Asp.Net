using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages.Admin.Tours;

public sealed class EditModel : PageModel
{
    private readonly ITourService _tourService;
    public EditModel(ITourService tourService) => _tourService = tourService;
    [BindProperty] public TourUpdateDto Input { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var tour = await _tourService.GetByIdAsync(id, cancellationToken);
        if (tour is null) return NotFound();
        Input = new TourUpdateDto { Name = tour.Name, Place = tour.Place, Days = tour.Days, Price = tour.Price, Locations = tour.Locations, Description = tour.Description, ImageFileName = tour.ImageFileName, IsActive = tour.IsActive };
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return Page();
        Input.ModifiedBy = User.Identity?.Name ?? "admin";
        await _tourService.UpdateAsync(id, Input, cancellationToken);
        return RedirectToPage("Details", new { id });
    }
}
