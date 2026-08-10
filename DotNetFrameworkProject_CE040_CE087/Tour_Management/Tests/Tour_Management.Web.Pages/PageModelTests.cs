using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Interfaces;
using Xunit;
using AdminBookingsModel = Tour_Management.Web.Pages.Admin.BookingsModel;
using AdminTourCreateModel = Tour_Management.Web.Pages.Admin.Tours.CreateModel;
using AdminTourDeleteModel = Tour_Management.Web.Pages.Admin.Tours.DeleteModel;
using AdminTourDetailsModel = Tour_Management.Web.Pages.Admin.Tours.DetailsModel;
using AdminTourEditModel = Tour_Management.Web.Pages.Admin.Tours.EditModel;
using AdminTourIndexModel = Tour_Management.Web.Pages.Admin.Tours.IndexModel;
using BookingCreateModel = Tour_Management.Web.Pages.Bookings.CreateModel;
using LoginPageModel = Tour_Management.Web.Pages.Account.LoginModel;
using LogoutPageModel = Tour_Management.Web.Pages.Account.LogoutModel;
using RegisterPageModel = Tour_Management.Web.Pages.Account.RegisterModel;
using TourDetailsModel = Tour_Management.Web.Pages.Tours.DetailsModel;
using TourIndexModel = Tour_Management.Web.Pages.Tours.IndexModel;

namespace Tour_Management.Web.Pages;

public sealed class PageModelTests
{
    [Fact]
    public async Task IndexModel_OnGetAsync_LoadsFirstSixTours()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Enumerable.Range(1, 8).Select(TourDto).ToList());
        var model = new IndexModel(service.Object, NullLogger<IndexModel>.Instance);
        await model.OnGetAsync(CancellationToken.None);
        Assert.Equal(6, model.FeaturedTours.Count);
    }

    [Fact]
    public async Task IndexModel_OnGetAsync_WhenServiceThrows_UsesEmptyTours()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException());
        var model = new IndexModel(service.Object, NullLogger<IndexModel>.Instance);
        await model.OnGetAsync(CancellationToken.None);
        Assert.Empty(model.FeaturedTours);
    }

    [Fact]
    public void ErrorModel_OnGet_LogsWithoutThrowing()
    {
        var model = new ErrorModel(NullLogger<ErrorModel>.Instance);
        model.OnGet();
        Assert.NotNull(model);
    }

    [Fact]
    public async Task PublicToursIndex_OnGetAsync_WithoutSearch_LoadsAllTours()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { TourDto(1) });
        var model = new TourIndexModel(service.Object);
        await model.OnGetAsync(CancellationToken.None);
        Assert.Single(model.Tours);
    }

    [Fact]
    public async Task PublicToursIndex_OnGetAsync_WithSearch_UsesSearchService()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.SearchAsync("goa", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { TourDto(2) });
        var model = new TourIndexModel(service.Object) { Search = "goa" };
        await model.OnGetAsync(CancellationToken.None);
        Assert.Equal(2, model.Tours[0].Id);
    }

    [Fact]
    public async Task PublicTourDetails_OnGetAsync_LoadsTour()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(TourDto(3));
        var model = new TourDetailsModel(service.Object);
        await model.OnGetAsync(3, CancellationToken.None);
        Assert.Equal(3, model.Tour!.Id);
    }

    [Fact]
    public async Task AdminBookings_OnGetAsync_LoadsBookings()
    {
        var service = new Mock<IBookingService>();
        service.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { BookingDto(1) });
        var model = new AdminBookingsModel(service.Object);
        await model.OnGetAsync(CancellationToken.None);
        Assert.Single(model.Bookings);
    }

    [Fact]
    public async Task AdminToursIndex_OnGetAsync_LoadsTours()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { TourDto(1) });
        var model = new AdminTourIndexModel(service.Object);
        await model.OnGetAsync(CancellationToken.None);
        Assert.Single(model.Tours);
    }

    [Fact]
    public async Task AdminTourDetails_OnGetAsync_LoadsTour()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.GetByIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(TourDto(4));
        var model = new AdminTourDetailsModel(service.Object);
        await model.OnGetAsync(4, CancellationToken.None);
        Assert.Equal(4, model.Tour!.Id);
    }

    [Fact]
    public async Task AdminTourCreate_OnPostAsync_InvalidModel_ReturnsPage()
    {
        var service = new Mock<ITourService>();
        var model = WithUser(new AdminTourCreateModel(service.Object), "admin@example.com");
        model.ModelState.AddModelError("Name", "Required");
        var result = await model.OnPostAsync(CancellationToken.None);
        Assert.IsType<PageResult>(result);
    }

    [Fact]
    public async Task AdminTourCreate_OnPostAsync_ValidModel_RedirectsToDetails()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.CreateAsync(It.IsAny<TourCreateDto>(), It.IsAny<CancellationToken>())).ReturnsAsync(TourDto(10));
        var model = WithUser(new AdminTourCreateModel(service.Object), "admin@example.com");
        var result = await model.OnPostAsync(CancellationToken.None);
        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("Details", redirect.PageName);
        Assert.Equal("admin@example.com", model.Input.CreatedBy);
    }

    [Fact]
    public async Task AdminTourEdit_OnGetAsync_WhenMissing_ReturnsNotFound()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((TourDto?)null);
        var result = await new AdminTourEditModel(service.Object).OnGetAsync(99, CancellationToken.None);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task AdminTourEdit_OnGetAsync_WhenFound_PopulatesInputAndReturnsPage()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(TourDto(5));
        var model = new AdminTourEditModel(service.Object);
        var result = await model.OnGetAsync(5, CancellationToken.None);
        Assert.IsType<PageResult>(result);
        Assert.Equal("Tour 5", model.Input.Name);
    }

    [Fact]
    public async Task AdminTourEdit_OnPostAsync_InvalidModel_ReturnsPage()
    {
        var model = new AdminTourEditModel(new Mock<ITourService>().Object);
        model.ModelState.AddModelError("Name", "Required");
        Assert.IsType<PageResult>(await model.OnPostAsync(1, CancellationToken.None));
    }

    [Fact]
    public async Task AdminTourEdit_OnPostAsync_ValidModel_UpdatesAndRedirects()
    {
        var service = new Mock<ITourService>();
        var model = WithUser(new AdminTourEditModel(service.Object), "admin@example.com");
        var result = await model.OnPostAsync(6, CancellationToken.None);
        Assert.IsType<RedirectToPageResult>(result);
        service.Verify(s => s.UpdateAsync(6, It.Is<TourUpdateDto>(d => d.ModifiedBy == "admin@example.com"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AdminTourDelete_OnGetAsync_WhenMissing_ReturnsNotFound()
    {
        var service = new Mock<ITourService>();
        service.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((TourDto?)null);
        var result = await new AdminTourDeleteModel(service.Object).OnGetAsync(1, CancellationToken.None);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task AdminTourDelete_OnPostAsync_DeletesAndRedirects()
    {
        var service = new Mock<ITourService>();
        var result = await new AdminTourDeleteModel(service.Object).OnPostAsync(3, CancellationToken.None);
        Assert.IsType<RedirectToPageResult>(result);
        service.Verify(s => s.DeleteAsync(3, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task BookingCreate_OnGetAsync_WhenTourMissing_ReturnsNotFound()
    {
        var model = new BookingCreateModel(new Mock<IBookingService>().Object, new Mock<ITourService>().Object);
        var result = await model.OnGetAsync(1, CancellationToken.None);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task BookingCreate_OnGetAsync_WhenTourFound_PopulatesInputAndReturnsPage()
    {
        var tours = new Mock<ITourService>();
        tours.Setup(s => s.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(TourDto(2));
        var model = WithUser(new BookingCreateModel(new Mock<IBookingService>().Object, tours.Object), "user@example.com");
        var result = await model.OnGetAsync(2, CancellationToken.None);
        Assert.IsType<PageResult>(result);
        Assert.Equal(2, model.Input.TourId);
        Assert.Equal("user@example.com", model.Input.Email);
    }

    [Fact]
    public async Task BookingCreate_OnPostAsync_InvalidModel_ReturnsPageAfterLoadingTour()
    {
        var tours = new Mock<ITourService>();
        tours.Setup(s => s.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(TourDto(2));
        var model = new BookingCreateModel(new Mock<IBookingService>().Object, tours.Object) { Input = { TourId = 2 } };
        model.ModelState.AddModelError("Email", "Required");
        Assert.IsType<PageResult>(await model.OnPostAsync(CancellationToken.None));
        Assert.NotNull(model.SelectedTour);
    }

    [Fact]
    public async Task BookingCreate_OnPostAsync_ValidModel_CreatesAndRedirects()
    {
        var bookings = new Mock<IBookingService>();
        var tours = new Mock<ITourService>();
        tours.Setup(s => s.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(TourDto(2));
        var model = WithUser(new BookingCreateModel(bookings.Object, tours.Object), "user@example.com");
        model.Input.TourId = 2;
        model.Input.Email = "book@example.com";
        var result = await model.OnPostAsync(CancellationToken.None);
        Assert.IsType<RedirectToPageResult>(result);
        bookings.Verify(s => s.CreateAsync(It.Is<BookingCreateDto>(d => d.CreatedBy == "user@example.com"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MyBookings_OnGetAsync_UsesExplicitEmailWhenProvided()
    {
        var service = new Mock<IBookingService>();
        service.Setup(s => s.GetByEmailAsync("explicit@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { BookingDto(1) });
        var model = WithUser(new Bookings.MyBookingsModel(service.Object) { Email = "explicit@example.com" }, "user@example.com");
        await model.OnGetAsync(CancellationToken.None);
        Assert.Single(model.Bookings);
    }

    [Fact]
    public async Task MyBookings_OnGetAsync_NoEmailButAuthenticatedUser_UsesUserIdentity()
    {
        var service = new Mock<IBookingService>();
        service.Setup(s => s.GetByEmailAsync("user@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { BookingDto(2) });
        var model = WithUser(new Bookings.MyBookingsModel(service.Object), "user@example.com");
        await model.OnGetAsync(CancellationToken.None);
        Assert.Single(model.Bookings);
        service.Verify(s => s.GetByEmailAsync("user@example.com", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Login_OnPostAsync_InvalidModel_ReturnsPage()
    {
        var model = new LoginPageModel(MockSignInManager().Object, NullLogger<LoginPageModel>.Instance);
        model.ModelState.AddModelError("Email", "Required");
        Assert.IsType<PageResult>(await model.OnPostAsync("/Index"));
    }

    [Fact]
    public async Task Login_OnPostAsync_Success_ReturnsLocalRedirect()
    {
        var signIn = MockSignInManager();
        signIn.Setup(s => s.PasswordSignInAsync("a@example.com", "Password1!", false, true)).ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        var model = new LoginPageModel(signIn.Object, NullLogger<LoginPageModel>.Instance) { Input = { Email = "a@example.com", Password = "Password1!" } };
        var result = await model.OnPostAsync("/Index");
        Assert.IsType<LocalRedirectResult>(result);
    }

    [Fact]
    public async Task Login_OnPostAsync_Failure_AddsModelErrorAndReturnsPage()
    {
        var signIn = MockSignInManager();
        signIn.Setup(s => s.PasswordSignInAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), true)).ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);
        var model = new LoginPageModel(signIn.Object, NullLogger<LoginPageModel>.Instance) { Input = { Email = "a@example.com", Password = "bad" } };
        Assert.IsType<PageResult>(await model.OnPostAsync("/Index"));
        Assert.False(model.ModelState.IsValid);
    }

    [Fact]
    public async Task Logout_OnPostAsync_SignsOutAndRedirects()
    {
        var signIn = MockSignInManager();
        var result = await new LogoutPageModel(signIn.Object).OnPostAsync();
        Assert.IsType<RedirectToPageResult>(result);
        signIn.Verify(s => s.SignOutAsync(), Times.Once);
    }

    [Fact]
    public async Task Register_OnPostAsync_InvalidModel_ReturnsPage()
    {
        var model = new RegisterPageModel(MockUserManager().Object, MockSignInManager().Object, new Mock<ICustomerService>().Object);
        model.ModelState.AddModelError("Email", "Required");
        Assert.IsType<PageResult>(await model.OnPostAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Register_OnPostAsync_CreateFailure_AddsErrorsAndReturnsPage()
    {
        var users = MockUserManager();
        users.Setup(u => u.CreateAsync(It.IsAny<IdentityUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "bad" }));
        var model = new RegisterPageModel(users.Object, MockSignInManager().Object, new Mock<ICustomerService>().Object) { Input = { Email = "a@example.com", Password = "bad" } };
        Assert.IsType<PageResult>(await model.OnPostAsync(CancellationToken.None));
        Assert.False(model.ModelState.IsValid);
    }

    [Fact]
    public async Task Register_OnPostAsync_Success_CreatesCustomerSignsInAndRedirects()
    {
        var users = MockUserManager();
        users.Setup(u => u.CreateAsync(It.IsAny<IdentityUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
        var signIn = MockSignInManager();
        var customers = new Mock<ICustomerService>();
        var model = new RegisterPageModel(users.Object, signIn.Object, customers.Object) { Input = { Email = "a@example.com", Password = "Password1!", FirstName = "Ada", LastName = "Lovelace" } };
        var result = await model.OnPostAsync(CancellationToken.None);
        Assert.IsType<RedirectToPageResult>(result);
        customers.Verify(s => s.CreateAsync(model.Input, It.IsAny<CancellationToken>()), Times.Once);
        signIn.Verify(s => s.SignInAsync(It.IsAny<IdentityUser>(), false, null), Times.Once);
    }

    private static T WithUser<T>(T model, string userName) where T : PageModel
    {
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, userName) }, "Test");
        model.PageContext = new PageContext { HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) } };
        return model;
    }

    private static TourDto TourDto(int id) => new(id, $"Tour {id}", "Goa", 5, 100m, "Loc", "Desc", "img.jpg", true);
    private static BookingDto BookingDto(int id) => new(id, 2, $"Tour {id}", "Goa", "a@example.com", "Ada", DateTime.UtcNow, true);

    private static Mock<UserManager<IdentityUser>> MockUserManager()
    {
        var store = new Mock<IUserStore<IdentityUser>>();
        return new Mock<UserManager<IdentityUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private static Mock<SignInManager<IdentityUser>> MockSignInManager()
    {
        var userManager = MockUserManager();
        var contextAccessor = new Mock<IHttpContextAccessor>();
        var claimsFactory = new Mock<IUserClaimsPrincipalFactory<IdentityUser>>();
        return new Mock<SignInManager<IdentityUser>>(userManager.Object, contextAccessor.Object, claimsFactory.Object, null!, null!, null!, null!);
    }
}
