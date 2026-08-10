using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Web.Pages.Tours;
public sealed class EditModel(ITourPackageService service, ILogger<EditModel> logger) : PageModel
{
    [BindProperty] public TourInputModel Input { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken) { var tour = await service.GetByIdAsync(id, cancellationToken); Input = new TourInputModel { Name = tour.Name, Place = tour.Place, Days = tour.Days, Price = tour.Price, Locations = tour.Locations, Description = tour.Description, ImageFileName = tour.ImageFileName }; return Page(); }
    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken) { if (!ModelState.IsValid) return Page(); try { await service.UpdateAsync(id, new TourPackageUpdateDto(Input.Name, Input.Place, Input.Days, Input.Price, Input.Locations, Input.Description, Input.ImageFileName), cancellationToken); return RedirectToPage("Index"); } catch (Exception ex) { logger.LogError(ex, "Unable to update tour {Id}", id); ModelState.AddModelError(string.Empty, "Unable to update the tour."); return Page(); } }
}
