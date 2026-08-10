using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages.Admin.Tours;

public sealed class DeleteModel : PageModel
{
    private readonly ITourService _tourService;
    public DeleteModel(ITourService tourService) => _tourService = tourService;
    public TourDto? Tour { get; private set; }
    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        Tour = await _tourService.GetByIdAsync(id, cancellationToken);
        return Tour is null ? NotFound() : Page();
    }
    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        await _tourService.DeleteAsync(id, cancellationToken);
        return RedirectToPage("Index");
    }
}
