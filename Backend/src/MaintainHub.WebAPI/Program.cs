using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Hangfire;
using MaintainHub.Application;
using MaintainHub.Application.Interfaces;
using MaintainHub.Infrastructure;
using MaintainHub.Infrastructure.BackgroundJobs;
using MaintainHub.Infrastructure.Persistence;
using MaintainHub.Infrastructure.Realtime;
using MaintainHub.WebAPI.Extensions;
using MaintainHub.WebAPI.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day));

var isTesting = builder.Environment.IsEnvironment("Testing");

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, enableBackgroundJobs: !isTesting);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddSwaggerDocumentation();
builder.Services.AddRealtime();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("public", limiterOptions =>
    {
        limiterOptions.PermitLimit = 20;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueLimit = 0;
    });
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

var app = builder.Build();

if (!isTesting)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    await DbSeeder.SeedAsync(context, passwordHasher);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("Default");

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

if (!isTesting)
{
    app.UseHangfireDashboard("/hangfire");

    RecurringJob.AddOrUpdate<PmScheduleGeneratorJob>(
        "generate-due-pm-work-orders", job => job.RunAsync(), Cron.Daily);

    RecurringJob.AddOrUpdate<OverdueNotifierJob>(
        "notify-overdue-work-orders", job => job.RunAsync(), Cron.Hourly);
}

app.MapControllers();
app.MapHub<NotificationsHub>("/hubs/notifications");

app.MapFallbackToFile("index.html");

app.Run();

public partial class Program
{
}
