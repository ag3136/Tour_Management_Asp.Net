using Microsoft.AspNetCore.Mvc.RazorPages;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Web.Pages.Admin.Tours;

public sealed class DetailsModel : PageModel
{
    private readonly ITourService _tourService;
    public DetailsModel(ITourService tourService) => _tourService = tourService;
    public TourDto? Tour { get; private set; }
    public async Task OnGetAsync(int id, CancellationToken cancellationToken) => Tour = await _tourService.GetByIdAsync(id, cancellationToken);
}
