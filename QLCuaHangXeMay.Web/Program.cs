using Microsoft.AspNetCore.Authentication.Cookies;
using QLCuaHangXeMay.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "QLCuaHangXeMay.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});

// Đăng ký các service dùng chung từ QLCuaHangXeMay.Core (cùng logic với bản WinForms).
builder.Services.AddScoped<XmlDataService>();
builder.Services.AddScoped<XmlValidatorService>();
builder.Services.AddScoped<XsltReportService>();
builder.Services.AddScoped<RssFeedService>();
builder.Services.AddScoped<ThongKeService>();
builder.Services.AddScoped<DatabaseSyncService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
