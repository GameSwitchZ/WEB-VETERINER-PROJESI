
using VeterinerKlinikTakip.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikTakip.Mcp;
using VeterinerKlinikTakip.Security;
using VeterinerKlinikTakip.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.AspNetCore;
using ModelContextProtocol.Server;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


// SQLite veritabanı bağlantısı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// ASP.NET Core Identity yapılandırması
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Ortak servisler
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<VaccinationService>();

// MCP için Bearer token doğrulaması
builder.Services
    .AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpTokenAuthenticationHandler>(
        "McpBearer",
        options => { }
    );

builder.Services.AddAuthorization();

// MCP HTTP sunucusu
builder.Services
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.SessionMode = HttpServerSessionMode.Stateless;
    })
    .AddAuthorizationFilters()
    .WithTools<ManusVetMcpTools>();

// Giriş ve erişim reddi yönlendirmeleri
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
});


var app = builder.Build();

// Varsayılan Identity rollerini oluşturmak için gerekli

using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;

    // Önce roller oluşturulur.
    await IdentityRoleSeeder.SeedAsync(serviceProvider);

    // Ardından Admin hesabı oluşturulur.
    await AdminSeeder.SeedAsync(
        serviceProvider,
        app.Configuration
    );
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); //In Between these two/bu ikisinin arasına yoksa hatalı olur.Öylesine yorum yazıyorum.<3

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


// MCP Streamable HTTP endpoint
app.MapMcp("/mcp")
    .RequireAuthorization(new AuthorizeAttribute
    {
        AuthenticationSchemes = "McpBearer"
    });

app.Run();
