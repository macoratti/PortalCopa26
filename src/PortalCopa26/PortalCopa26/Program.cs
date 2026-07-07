using Microsoft.EntityFrameworkCore;
using PortalCopa26.Components;
using PortalCopa26.Data;
using PortalCopa26.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ILandingPageService, LandingPageService>();
builder.Services.AddScoped<JogosService>();
builder.Services.AddScoped<SimuladorService>();
builder.Services.AddScoped<GruposService>();
builder.Services.AddScoped<SelecaoService>();
builder.Services.AddScoped<IRankingService, RankingService>();
builder.Services.AddScoped<FaseEliminatoriaService>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await SeedData.InitializeAsync(app.Services);

app.Run();
