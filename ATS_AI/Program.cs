using ATS_AI.Abstract;
using ATS_AI.Context;
using ATS_AI.Models;
using ATS_AI.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MyContext>(options=>options.UseSqlServer(connectionString));

builder.Services.AddIdentity<AppUser, IdentityRole<int>>().AddEntityFrameworkStores<MyContext>().AddDefaultTokenProviders();
builder.Services.AddHttpClient<IGeminiService, GeminiAIService>();
builder.Services.AddScoped<IGeminiService, GeminiAIService>();
builder.Services.AddScoped<IPdfService, PdfService>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login"; // Yetkisiz giri�te y�nlenecek sayfa
    options.AccessDeniedPath = "/Account/AccessDenied"; // Yetkisi yetmedi�inde gidecek sayfa
    options.ExpireTimeSpan = TimeSpan.FromDays(7); // Giri� ne kadar s�re ge�erli?
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

// Veritabanını otomatik doldur (Seed)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<AppUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
    var context = services.GetRequiredService<MyContext>();
    await DbSeeder.SeedDefaultUserAsync(userManager, roleManager, context);
}

app.Run();
