using QLCuaHangXeMay.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
