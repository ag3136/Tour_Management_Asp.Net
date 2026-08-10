using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages.Tours;

public sealed class IndexModel : PageModel
{
    private readonly ITourService _tourService;
    public IndexModel(ITourService tourService) => _tourService = tourService;
    public IReadOnlyList<TourDto> Tours { get; private set; } = Array.Empty<TourDto>();
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Tours = string.IsNullOrWhiteSpace(Search)
            ? await _tourService.GetAllAsync(cancellationToken)
            : await _tourService.SearchAsync(Search, cancellationToken);
    }
}
