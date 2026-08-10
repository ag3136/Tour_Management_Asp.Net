using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages.Admin.Tours;

public sealed class CreateModel : PageModel
{
    private readonly ITourService _tourService;
    public CreateModel(ITourService tourService) => _tourService = tourService;
    [BindProperty] public TourCreateDto Input { get; set; } = new();
    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return Page();
        Input.CreatedBy = User.Identity?.Name ?? "admin";
        var tour = await _tourService.CreateAsync(Input, cancellationToken);
        return RedirectToPage("Details", new { id = tour.Id });
    }
}
