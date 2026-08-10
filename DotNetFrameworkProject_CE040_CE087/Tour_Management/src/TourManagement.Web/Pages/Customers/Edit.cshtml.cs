using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Web.Pages.Customers;
public sealed class EditModel(ICustomerService service) : PageModel { [BindProperty] public CustomerInputModel Input { get; set; } = new(); public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken) { var customer = await service.GetByIdAsync(id, cancellationToken); Input = new CustomerInputModel { Email = customer.Email, FirstName = customer.FirstName, LastName = customer.LastName, Gender = customer.Gender, DateOfBirth = customer.DateOfBirth, Street = customer.Street, City = customer.City, State = customer.State }; return Page(); } public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken) { if (!ModelState.IsValid) return Page(); await service.UpdateAsync(id, new CustomerUpdateDto(Input.Email, Input.FirstName, Input.LastName, Input.Gender, Input.DateOfBirth, Input.Street, Input.City, Input.State), cancellationToken); return RedirectToPage("Index"); } }
