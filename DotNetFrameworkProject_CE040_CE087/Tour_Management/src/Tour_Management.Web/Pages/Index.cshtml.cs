using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages;

public sealed class IndexModel : PageModel
{
    private readonly ITourService _tourService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ITourService tourService, ILogger<IndexModel> logger)
    {
        _tourService = tourService;
        _logger = logger;
    }

    public IReadOnlyList<TourDto> FeaturedTours { get; private set; } = Array.Empty<TourDto>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        try
        {
            FeaturedTours = (await _tourService.GetAllAsync(cancellationToken)).Take(6).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load featured tours.");
            FeaturedTours = Array.Empty<TourDto>();
        }
    }
}
