using Common.Interfaces;
using DataAccess.Context;
using DataAccess.Repositories;
using DataAccess.Seed;
using Microsoft.EntityFrameworkCore;
using Presentation.Services.DocumentGeneration;
using Presentation.Services.DocumentStorage;
using Presentation.Services.PosterLayouts;

var builder = WebApplication.CreateBuilder(args);
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<EventFlowDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IEventRepository, EventDbRepository>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddKeyedScoped<IDocumentStorage, NoSaveDocumentStorage>("NoSave");
builder.Services.AddKeyedScoped<IDocumentStorage, HostedDocumentStorage>("Hosted");

builder.Services.AddScoped<EventDocumentFactory>();

builder.Services.AddKeyedScoped<IPosterLayoutStrategy, ProfessionalLayoutStrategy>("professional");
builder.Services.AddKeyedScoped<IPosterLayoutStrategy, MinimalLayoutStrategy>("minimal");
builder.Services.AddKeyedScoped<IPosterLayoutStrategy, ConferenceLayoutStrategy>("conference");

string storageMode = builder.Configuration["DocumentStorage:Mode"]
    ?? throw new InvalidOperationException("DocumentStorage:Mode is missing from appsettings.json");

if (storageMode != "NoSave" && storageMode != "Hosted")
    throw new InvalidOperationException($"Unknown DocumentStorage:Mode '{storageMode}'");

builder.Services.AddScoped<IDocumentStorage>(sp =>
    sp.GetRequiredKeyedService<IDocumentStorage>(storageMode));

builder.Services.AddScoped<DocumentGenerationService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EventFlowDbContext>();
    db.Database.Migrate();   // applies migrations (useful on the hosted DB too)
    DbSeeder.Seed(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();