using Microsoft.AspNetCore.Mvc;
using TourManagement.Application.DTOs;
using TourManagement.Application.Services;

namespace TourManagement.Web.Controllers;

/// <summary>
/// Controller for tour management operations
/// </summary>
public class TourController : Controller
{
    private readonly TourService _tourService;
    private readonly ILogger<TourController> _logger;
    private readonly IWebHostEnvironment _environment;

    public TourController(TourService tourService, ILogger<TourController> logger, IWebHostEnvironment environment)
    {
        _tourService = tourService;
        _logger = logger;
        _environment = environment;
    }

    // GET: Tour/Index
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var tours = await _tourService.GetAllToursAsync();
            return View(tours);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tours");
            return View("Error");
        }
    }

    // GET: Tour/Display
    [HttpGet]
    public async Task<IActionResult> Display()
    {
        try
        {
            var tours = await _tourService.GetActiveToursAsync();
            return View(tours);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active tours");
            return View("Error");
        }
    }

    // GET: Tour/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var tour = await _tourService.GetTourByIdAsync(id);
            if (tour == null)
            {
                return NotFound();
            }

            return View(tour);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tour details for ID {TourId}", id);
            return View("Error");
        }
    }

    // GET: Tour/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Tour/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TourDto model, IFormFile? pictureFile)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Handle file upload
            if (pictureFile != null && pictureFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "tour_pics");
                Directory.CreateDirectory(uploadsFolder);
                
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + pictureFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await pictureFile.CopyToAsync(fileStream);
                }
                
                model.PictureFileName = uniqueFileName;
            }

            await _tourService.CreateTourAsync(model);
            _logger.LogInformation("Tour created successfully: {TourName}", model.TourName);
            
            TempData["SuccessMessage"] = "Tour created successfully";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating tour");
            ModelState.AddModelError("", "An error occurred while creating the tour");
            return View(model);
        }
    }

    // GET: Tour/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var tour = await _tourService.GetTourByIdAsync(id);
            if (tour == null)
            {
                return NotFound();
            }

            var model = new TourDto
            {
                Id = tour.Id,
                TourName = tour.TourName,
                Place = tour.Place,
                Days = tour.Days,
                Price = tour.Price,
                Locations = tour.Locations,
                TourInfo = tour.TourInfo,
                PictureFileName = tour.PictureFileName
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading tour for edit with ID {TourId}", id);
            return View("Error");
        }
    }

    // POST: Tour/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TourDto model, IFormFile? pictureFile)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Handle file upload
            if (pictureFile != null && pictureFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "tour_pics");
                Directory.CreateDirectory(uploadsFolder);
                
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + pictureFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await pictureFile.CopyToAsync(fileStream);
                }
                
                model.PictureFileName = uniqueFileName;
            }

            await _tourService.UpdateTourAsync(id, model);
            _logger.LogInformation("Tour updated successfully with ID {TourId}", id);
            
            TempData["SuccessMessage"] = "Tour updated successfully";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating tour with ID {TourId}", id);
            ModelState.AddModelError("", "An error occurred while updating the tour");
            return View(model);
        }
    }

    // GET: Tour/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var tour = await _tourService.GetTourByIdAsync(id);
            if (tour == null)
            {
                return NotFound();
            }

            return View(tour);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading tour for delete with ID {TourId}", id);
            return View("Error");
        }
    }

    // POST: Tour/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _tourService.DeleteTourAsync(id);
            TempData["SuccessMessage"] = "Tour deleted successfully";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting tour with ID {TourId}", id);
            TempData["ErrorMessage"] = "An error occurred while deleting the tour";
            return RedirectToAction("Index");
        }
    }

    // GET: Tour/Search
    [HttpGet]
    public async Task<IActionResult> Search(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return RedirectToAction("Display");
            }

            var tours = await _tourService.SearchToursAsync(searchTerm);
            ViewBag.SearchTerm = searchTerm;
            return View("Display", tours);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching tours with term {SearchTerm}", searchTerm);
            return View("Error");
        }
    }
}
