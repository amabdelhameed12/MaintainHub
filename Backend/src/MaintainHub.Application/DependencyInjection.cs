using FluentValidation;
using MaintainHub.Application.Interfaces;
using MaintainHub.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MaintainHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining(typeof(DependencyInjection));

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ISiteService, SiteService>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IAssetCategoryService, AssetCategoryService>();
        services.AddScoped<IAssetService, AssetService>();
        services.AddScoped<IWorkOrderService, WorkOrderService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IPmScheduleService, PmScheduleService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
