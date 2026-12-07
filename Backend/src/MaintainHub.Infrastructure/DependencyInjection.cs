using Hangfire;
using Hangfire.SqlServer;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Repositories;
using MaintainHub.Infrastructure.BackgroundJobs;
using MaintainHub.Infrastructure.FileStorage;
using MaintainHub.Infrastructure.Identity;
using MaintainHub.Infrastructure.Persistence;
using MaintainHub.Infrastructure.Persistence.Interceptors;
using MaintainHub.Infrastructure.Persistence.Repositories;
using MaintainHub.Infrastructure.QrCode;
using MaintainHub.Infrastructure.Realtime;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MaintainHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration, bool enableBackgroundJobs = true)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>((sp, options) =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                   .AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>()));

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<LocalFileStorageOptions>(configuration.GetSection(LocalFileStorageOptions.SectionName));
        services.Configure<PublicUrlOptions>(configuration.GetSection(PublicUrlOptions.SectionName));

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IQrCodeService, QrCodeService>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<IPublicUrlProvider, PublicUrlProvider>();
        services.AddScoped<INotificationPublisher, SignalRNotificationPublisher>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
        services.AddScoped<IPmScheduleRepository, PmScheduleRepository>();

        services.AddScoped<PmScheduleGeneratorJob>();
        services.AddScoped<OverdueNotifierJob>();

        if (enableBackgroundJobs)
        {
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
                {
                    CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                    QueuePollInterval = TimeSpan.Zero,
                    UseRecommendedIsolationLevel = true,
                    DisableGlobalLocks = true
                }));
            services.AddHangfireServer();
        }

        return services;
    }
}
