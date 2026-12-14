using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;
using InternTrack.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Register MVC (every page needs a login unless it is marked [AllowAnonymous])
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter());
});

// 2. Read database connection
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string not found.");

// 3. Register MySQL database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString));

// 4. Register cookie login
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
    });

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// 5. Register Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IProposalService, ProposalService>();
builder.Services.AddScoped<IAssistanceService, AssistanceService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IRequirementService, RequirementService>();
builder.Services.AddScoped<IDeploymentService, DeploymentService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IWeeklyReportService, WeeklyReportService>();
builder.Services.AddScoped<IEvaluationService, EvaluationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IReportService, ReportService>();

// 6. Register the automatic logout (background service)
builder.Services.AddHostedService<AutoLogoutService>();

var app = builder.Build();

// 7. Create the first administrator when the application starts
app.Lifetime.ApplicationStarted.Register(() =>
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<User>>();

    DbSeeder.SeedAsync(context, hasher).GetAwaiter().GetResult();
});

// 8. Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Login must come before authorization
app.UseAuthentication();
app.UseAuthorization();

// 9. Default route (the Dashboard is the first page)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();