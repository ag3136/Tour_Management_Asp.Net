using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Web.Pages;

public sealed class ErrorModel : PageModel
{
    private readonly ILogger<ErrorModel> _logger;

    public ErrorModel(ILogger<ErrorModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        _logger.LogWarning("Error page displayed.");
    }
}
