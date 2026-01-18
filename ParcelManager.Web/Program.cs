using Microsoft.EntityFrameworkCore;
using ParcelManager.DAL.EF;
using ParcelManager.Services.Configuration.Profiles;
using ParcelManager.Services.ConcreteServices;
using ParcelManager.Services.Interfaces;

// =========================
// [ZADANIE 4.2] Konfiguracja Web API + Swagger + DI + EF Core
// =========================
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddAutoMapper(typeof(MainProfile));

builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IParcelService, ParcelService>();

builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
