using AcaiShop.Components;
//  (POLICY-BASED AUTH)
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
// servicio de almacenamiento y el servicio de Asistencia,Producto,Venta
builder.Services.AddScoped<AcaiShop.Services.AsistenciaService>();
builder.Services.AddScoped<AcaiShop.Services.ProductoService>();
builder.Services.AddScoped<AcaiShop.Services.VentaService>();

// PARA .NET 8 / 9: Reparte la sesión a todas las pantallas automáticamente
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<AuthenticationStateProvider, AcaiShop.Services.CustomAuthStateProvider>();
builder.Services.AddAuthorizationCore(options =>
{
    // creamos la politica: Solo los que tengan el Claim de Role = "Admin" pueden pasar
    options.AddPolicy("RequiereAdmin", policy => policy.RequireClaim(System.Security.Claims.ClaimTypes.Role, "Admin"));
});
//fin investigacon

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
