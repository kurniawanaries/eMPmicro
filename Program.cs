using BareskrimApp.Data;
using BareskrimApp.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Add Entity Framework Core
builder.Services.AddDbContext<BareskrimDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services
builder.Services.AddScoped<ILaporanService, LaporanService>();
builder.Services.AddScoped<IKasusService, KasusService>();
builder.Services.AddScoped<IDokumenService, DokumenService>();
builder.Services.AddScoped<IWorkflowService, WorkflowService>();
builder.Services.AddScoped<ICaseDetailService, CaseDetailService>();

// Register new utility and state management services
builder.Services.AddScoped<IUIUtilityService, UIUtilityService>();
builder.Services.AddScoped<IComponentStateService, ComponentStateService>();
builder.Services.AddScoped<INavigationService, NavigationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/App/AppShell/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/App/AppShell/_Host");

// Initialize database with seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BareskrimDbContext>();
    await DbInitializer.InitializeAsync(context);
}

app.Run();
