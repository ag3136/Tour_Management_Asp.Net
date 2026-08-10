using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages.Admin.Tours;

public sealed class IndexModel : PageModel
{
    private readonly ITourService _tourService;
    public IndexModel(ITourService tourService) => _tourService = tourService;
    public IReadOnlyList<TourDto> Tours { get; private set; } = Array.Empty<TourDto>();
    public async Task OnGetAsync(CancellationToken cancellationToken) => Tours = await _tourService.GetAllAsync(cancellationToken);
}
