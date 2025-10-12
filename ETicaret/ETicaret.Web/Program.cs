using Microsoft.AspNetCore.Authentication.Cookies;
using System.Net.Http;
using App.Services.Abstract;
using App.Services.Concrete;
using App.Data.Interfaces;
using App.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add UnitOfWork
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add HttpClient for API calls
builder.Services.AddHttpClient("DataAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:DataApiUrl"] ?? "https://localhost:7001/");
});

builder.Services.AddHttpClient("FileAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:FileApiUrl"] ?? "https://localhost:7002/");
});

// Add HttpClientFactory
builder.Services.AddHttpClient();

// Service registrations
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IProfileService, ProfileService>();

// Add Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
    });

// Add Authorization
builder.Services.AddAuthorization(options =>
{
    // Buyer role policies
    options.AddPolicy("BuyerOnly", policy => policy.RequireRole("Buyer"));
    
    // Seller role policies
    options.AddPolicy("SellerOnly", policy => policy.RequireRole("Seller"));
    
    // Admin role policies
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    
    // Combined policies
    options.AddPolicy("BuyerOrSeller", policy => policy.RequireRole("Buyer", "Seller"));
    options.AddPolicy("SellerOrAdmin", policy => policy.RequireRole("Seller", "Admin"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
