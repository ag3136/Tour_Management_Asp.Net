using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Web.Pages.Tours;
public sealed class IndexModel(ITourPackageService service, ILogger<IndexModel> logger) : PageModel
{
    public IReadOnlyList<TourPackageDto> Tours { get; private set; } = Array.Empty<TourPackageDto>();
    [BindProperty(SupportsGet = true)] public string? SearchTerm { get; set; }
    public async Task OnGetAsync(CancellationToken cancellationToken) { try { Tours = string.IsNullOrWhiteSpace(SearchTerm) ? await service.GetAllAsync(cancellationToken) : await service.SearchAsync(SearchTerm, cancellationToken); } catch (Exception ex) { logger.LogError(ex, "Unable to load tours"); Tours = Array.Empty<TourPackageDto>(); } }
}
