using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Web.Pages.Tours;
public sealed class CreateModel(ITourPackageService service, ILogger<CreateModel> logger) : PageModel
{
    [BindProperty] public TourInputModel Input { get; set; } = new();
    public void OnGet() { }
    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken) { if (!ModelState.IsValid) return Page(); try { await service.CreateAsync(new TourPackageCreateDto(Input.Name, Input.Place, Input.Days, Input.Price, Input.Locations, Input.Description, Input.ImageFileName), cancellationToken); return RedirectToPage("Index"); } catch (Exception ex) { logger.LogError(ex, "Unable to create tour"); ModelState.AddModelError(string.Empty, "Unable to save the tour."); return Page(); } }
}
public sealed class TourInputModel { [Required, StringLength(150)] public string Name { get; set; } = string.Empty; [Required, StringLength(150)] public string Place { get; set; } = string.Empty; [Range(1, 365)] public int Days { get; set; } = 1; [Range(0.01, 1000000)] public decimal Price { get; set; } [Required, StringLength(1000)] public string Locations { get; set; } = string.Empty; [Required, StringLength(4000)] public string Description { get; set; } = string.Empty; [StringLength(255)] public string? ImageFileName { get; set; } }
