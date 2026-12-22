using OpacCsharp.Models;
using OpacCsharp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// appsettings.json -> "Site" bölümü (Koha adresleri, iletişim, önizleme bandı)
builder.Services.Configure<SiteOptions>(builder.Configuration.GetSection(SiteOptions.SectionName));

// Sayfa içerikleri (kartlar, kitaplar, istatistikler) tek yerde
builder.Services.AddSingleton<OpacContentService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
