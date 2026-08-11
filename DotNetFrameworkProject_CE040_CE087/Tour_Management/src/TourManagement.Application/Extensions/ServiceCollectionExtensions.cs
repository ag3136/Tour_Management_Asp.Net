namespace TourManagement.Application.Extensions;

using Microsoft.Extensions.DependencyInjection;
using TourManagement.Application.Services;
using TourManagement.Domain.Interfaces.Services;

/// <summary>
/// Extension methods for registering application services
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register AutoMapper
        services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

        // Register services
        services.AddScoped<ITourService, TourService>();
        services.AddScoped<IUserInfoService, UserInfoService>();
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }
}
