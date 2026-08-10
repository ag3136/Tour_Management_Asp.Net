using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Web.Pages.Customers;
public sealed class CreateModel(ICustomerService service) : PageModel { [BindProperty] public CustomerInputModel Input { get; set; } = new(); public void OnGet() { } public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken) { if (!ModelState.IsValid) return Page(); await service.CreateAsync(new CustomerCreateDto(Input.Email, Input.FirstName, Input.LastName, Input.Gender, Input.DateOfBirth, Input.Street, Input.City, Input.State), cancellationToken); return RedirectToPage("Index"); } }
public sealed class CustomerInputModel { [Required, EmailAddress] public string Email { get; set; } = string.Empty; [Required] public string FirstName { get; set; } = string.Empty; [Required] public string LastName { get; set; } = string.Empty; public string? Gender { get; set; } public DateOnly? DateOfBirth { get; set; } public string? Street { get; set; } public string? City { get; set; } public string? State { get; set; } }
