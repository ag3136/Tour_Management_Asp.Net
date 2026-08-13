using Microsoft.AspNetCore.Mvc;
using TourManagement.Application.DTOs;
using TourManagement.Application.Services;

namespace TourManagement.Web.Controllers;

/// <summary>
/// Controller for booking management operations
/// </summary>
public class BookingController : Controller
{
    private readonly BookingService _bookingService;
    private readonly TourService _tourService;
    private readonly ILogger<BookingController> _logger;

    public BookingController(BookingService bookingService, TourService tourService, ILogger<BookingController> logger)
    {
        _bookingService = bookingService;
        _tourService = tourService;
        _logger = logger;
    }

    // GET: Booking/Index
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return View(bookings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bookings");
            return View("Error");
        }
    }

    // GET: Booking/MyBookings
    [HttpGet]
    public async Task<IActionResult> MyBookings()
    {
        try
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            var bookings = await _bookingService.GetUserBookingsAsync(userId.Value);
            return View(bookings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user bookings");
            return View("Error");
        }
    }

    // GET: Booking/Create
    [HttpGet]
    public async Task<IActionResult> Create(int tourId)
    {
        try
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            var tour = await _tourService.GetTourByIdAsync(tourId);
            if (tour == null)
            {
                return NotFound();
            }

            ViewBag.Tour = tour;
            var model = new BookingDto
            {
                TourId = tourId,
                UserId = userId.Value
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading booking form for tour {TourId}", tourId);
            return View("Error");
        }
    }

    // POST: Booking/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingDto model)
    {
        try
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            if (!ModelState.IsValid)
            {
                var tour = await _tourService.GetTourByIdAsync(model.TourId);
                ViewBag.Tour = tour;
                return View(model);
            }

            model.UserId = userId.Value;
            await _bookingService.CreateBookingAsync(model);
            
            _logger.LogInformation("Booking created successfully for user {UserId} and tour {TourId}", 
                model.UserId, model.TourId);
            
            TempData["SuccessMessage"] = "Booking created successfully";
            return RedirectToAction("MyBookings");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking");
            ModelState.AddModelError("", "An error occurred while creating the booking");
            
            var tour = await _tourService.GetTourByIdAsync(model.TourId);
            ViewBag.Tour = tour;
            return View(model);
        }
    }

    // GET: Booking/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving booking details for ID {BookingId}", id);
            return View("Error");
        }
    }

    // GET: Booking/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var model = new BookingDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                TourId = booking.TourId,
                NumberOfPeople = booking.NumberOfPeople,
                TotalAmount = booking.TotalAmount,
                Status = booking.Status,
                Notes = booking.Notes
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading booking for edit with ID {BookingId}", id);
            return View("Error");
        }
    }

    // POST: Booking/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookingDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _bookingService.UpdateBookingAsync(id, model);
            _logger.LogInformation("Booking updated successfully with ID {BookingId}", id);
            
            TempData["SuccessMessage"] = "Booking updated successfully";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking with ID {BookingId}", id);
            ModelState.AddModelError("", "An error occurred while updating the booking");
            return View(model);
        }
    }

    // GET: Booking/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading booking for delete with ID {BookingId}", id);
            return View("Error");
        }
    }

    // POST: Booking/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _bookingService.DeleteBookingAsync(id);
            TempData["SuccessMessage"] = "Booking deleted successfully";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting booking with ID {BookingId}", id);
            TempData["ErrorMessage"] = "An error occurred while deleting the booking";
            return RedirectToAction("Index");
        }
    }
}
