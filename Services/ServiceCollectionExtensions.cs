using Microsoft.Extensions.DependencyInjection;

namespace StudentPortal.Diagnostics.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStudentPortalServices(
        this IServiceCollection services)
    {
        // Регистрируем сервис времени
        services.AddTransient<IDateTimeService, DateTimeService>();
        
        // Регистрируем сервис отчётов
        services.AddScoped<IEnvironmentReportService, EnvironmentReportService>();
        
        return services;
    }
}