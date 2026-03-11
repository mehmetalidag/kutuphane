using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using kutuphane.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews()
    // Navigation property'lerin birbirini döngüsel olarak referans etmesini engeller.
    // Örn: Kategori → Kitaplar → Kategori → ... sonsuz döngüsünü kırar.
    .AddJsonOptions(o =>
        o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS yalnızca tarayıcı tabanlı istemcileri etkiler (Flutter web, React vb.).
// Flutter mobil bu kuralın dışındadır, tarayıcı olmadığı için uygulanmaz.
// AllowAnyOrigin → tüm domainlere açık (geliştirme için uygundur).
// Production'da WithOrigins("https://uygulama-domain.com") ile kısıtlanmalıdır.
builder.Services.AddCors(o => o.AddPolicy("Kutuphane", p =>
    p.WithOrigins("http://localhost:5112/api/kategori","https://kutuphane.com", "http://localhost:62524")
     .AllowAnyMethod()
     .AllowAnyHeader()));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
// UseCors, UseRouting'den sonra UseAuthorization'dan önce çağrılmalıdır.
app.UseCors("Kutuphane");
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
