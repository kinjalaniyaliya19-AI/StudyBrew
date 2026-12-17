using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudyBrew.Data;
using StudyBrew.Hubs; // ✅ <-- Make sure you have your Hub namespace here!
using StudyBrew.Services;
using StudyBrew.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ✅ Register EF Core DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<MoodDetectionService>();
builder.Services.AddScoped<AISummarizeService>();

// ✅ Add HttpClient for Gemini calls
builder.Services.AddHttpClient();

// ✅ Add SignalR!
builder.Services.AddSignalR();

// ✅ Make config available via DI (already is by default)
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// ✅ Add controllers + views + session
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseApiExceptionMiddleware();
app.UseSession();
app.UseRouting();
app.UseAuthorization();

// ✅ Map your Hub endpoint!
app.MapHub<RoomHub>("/roomHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
