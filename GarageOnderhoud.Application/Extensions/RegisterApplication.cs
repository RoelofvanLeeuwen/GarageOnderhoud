using GarageOnderhoud.Application.Interfaces;
using GarageOnderhoud.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GarageOnderhoud.Application.Extensions;

/// <summary>
/// Extension methods for registering application services.
/// </summary>
public static class RegisterApplication
{
    /// <summary>
    /// Registers application layer services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register services
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IMaintenanceRecordService, MaintenanceRecordService>();
        services.AddScoped<IUserPreferenceService, UserPreferenceService>();
        services.AddScoped<ISessionStorageService, SessionStorageService>();
        
        // Register Dutch license plate formatter as singleton (stateless, thread-safe)
        services.AddSingleton<IDutchLicensePlateFormatter, DutchLicensePlateFormatter>();
        
        return services;
    }
}
