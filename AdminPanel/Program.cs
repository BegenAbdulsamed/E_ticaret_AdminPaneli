using AdminPanel.Services;
using Google.Cloud.Firestore;
using Microsoft.EntityFrameworkCore;
using AdminPanel.Data;
using AdminPanel.Models;

var builder = WebApplication.CreateBuilder(args);

Environment.SetEnvironmentVariable(
    "GOOGLE_APPLICATION_CREDENTIALS",
    Path.Combine(builder.Environment.ContentRootPath, "firebase-service-account.json")
);

builder.Services.AddSingleton(provider =>
{
    string projectId = "YOUR ID";
    return FirestoreDb.Create(projectId);
});

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient("ShopierApi", client =>
{
    client.BaseAddress = new Uri("https://sametbegen.com.tr/");
});

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.CheckConsentNeeded = context => false;
    options.MinimumSameSitePolicy = SameSiteMode.Lax;
});

builder.Services.AddDbContext<DataContext>(options =>
{
    string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlite(connectionString);
});

builder.Services.AddScoped<FirestoreUserService>();
builder.Services.AddScoped<FirestoreProductService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseCookiePolicy();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();