using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Tour_Management.Application.Services;
using Tour_Management.Domain.Interfaces;
using Tour_Management.Infrastructure.Data;
using Tour_Management.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console());

builder.WebHost.UseWebRoot("src/Tour_Management.Web/wwwroot");

builder.Services.AddRazorPages(options =>
{
    options.RootDirectory = "/src/Tour_Management.Web/Pages";
    options.Conventions.AuthorizeFolder("/Admin", "RequireAdministrator");
    options.Conventions.AuthorizePage("/Bookings/MyBookings");
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=tour-management.db";
if (builder.Environment.IsDevelopment() && connectionString.EndsWith(".db", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddDbContext<TourManagementDbContext>(options => options.UseInMemoryDatabase("TourManagementDevelopment"));
}
else
{
    builder.Services.AddDbContext<TourManagementDbContext>(options => options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));
}

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireNonAlphanumeric = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<TourManagementDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdministrator", policy => policy.RequireRole("Administrator"));
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITourRepository, TourRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ITourService, TourService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseSeeder");
    try
    {
        await DatabaseSeeder.SeedAsync(services, app.Configuration, app.Environment, CancellationToken.None);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to seed the application database.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", application = "Tour Management", targetFramework = ".NET 8" }));
app.Run();

public partial class Program { }
