using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Port belirleme - sadece HTTP kullan (HTTPS sertifika sorununu önlemek için)
builder.WebHost.UseUrls("http://localhost:5000");

// Add services to the container.
builder.Services.AddControllersWithViews();

// KelimeService'i IWebHostEnvironment ile inject et
builder.Services.AddSingleton<KelimeBulmaca.Services.KelimeService>(serviceProvider =>
{
    var environment = serviceProvider.GetRequiredService<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>();
    return new KelimeBulmaca.Services.KelimeService(environment);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// HTTPS yönlendirmesini devre dışı bırak (sadece HTTP kullanıyoruz)
// app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

Console.WriteLine("\n=========================================");
Console.WriteLine("Kelime Bulmaca Tüyo Sistemi Başlatılıyor...");
Console.WriteLine("=========================================\n");

// Uygulama başladıktan sonra URL'leri yazdır
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine("\n✓ Uygulama başarıyla başlatıldı!");
    Console.WriteLine("Tarayıcınızda aşağıdaki adreslerden birini açın:");
    Console.WriteLine("  - http://localhost:5000");
    Console.WriteLine("  - https://localhost:5001");
    Console.WriteLine("  - http://localhost:8080 (eğer --urls ile belirtildiyse)");
    Console.WriteLine();
});

app.Run();
