using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using CetECommerce.Data;
using CetECommerce.Models; // Kategorileri kod içinde tanıyabilmesi için eklendi

var builder = WebApplication.CreateBuilder(args);

// Mac ve SQLite için DbContext Servis Kaydı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Manuel Çerez Tabanlı Kimlik Doğrulama (Scaffolding Yok)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // wwwroot altındaki resimler için zorunlu

app.UseRouting();

// Önce Authentication (Kimlik Doğrulama) Sonra Authorization (Yetki)
app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// --- OTOMATİK BAŞLANGIÇ VERİSİ (SEED DATA) KATMANI ---
// Proje her ayağa kalktığında veri tabanını kontrol eder, eğer boşsa kategorileri otomatik yükler.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        // Eğer veri tabanında henüz hiç kategori yoksa başlangıç kategorilerini otomatik ekle
        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new Category { Name = "Teknoloji & Elektronik" },
                new Category { Name = "Kitap & Roman" },
                new Category { Name = "Moda & Giyim" },
                new Category { Name = "Kozmetik & Kişisel Bakım" }
            );
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        // Veri tabanı yüklenirken bir hata oluşursa uygulamanın çökmesini engeller
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Veri tabanına başlangıç verileri yazılırken bir hata oluştu.");
    }
}
// -----------------------------------------------------

app.Run();