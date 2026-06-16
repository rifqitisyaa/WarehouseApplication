using Microsoft.EntityFrameworkCore;
using WarehouseApplication.Application.Services;
using WarehouseApplication.Core.Interfaces;
using WarehouseApplication.Infrastructure.Data;
using WarehouseApplication.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// PILLAR 1: DEPENDENCY INJECTION (DI)
// Bagian ini adalah 'pabrik' tempat kita mendaftarkan semua komponen sistem.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// IHttpContextAccessor: Supaya kita bisa membaca Header HTTP (untuk TenantId).
builder.Services.AddHttpContextAccessor();

// Scoped: Komponen akan dibuat satu kali per request API.
// ITenantProvider didaftarkan agar bisa dipakai oleh DbContext.
builder.Services.AddScoped<ITenantProvider, TenantProvider>();

// Konfigurasi Database (PostgreSQL).
// Mengambil Connection String dari appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Daftarkan Service Bisnis.
// InboundService akan disuntikkan ke InboundController.
builder.Services.AddScoped<IInboundService, InboundService>();

var app = builder.Build();

// Jalankan Swagger (Dokumentasi API) jika di mode Development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// INITIAL SEEDING: Mengisi 500 lapak kosong saat aplikasi pertama kali jalan.
// Hanya untuk contoh agar database tidak kosong.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    // Abaikan Filter Tenant sementara untuk cek apakah tabel sudah terisi.
    if (!context.WarehouseSlots.IgnoreQueryFilters().Any())
    {
        for (int i = 1; i <= 500; i++)
        {
            context.WarehouseSlots.Add(new WarehouseApplication.Core.Entities.WarehouseSlot
            {
                SlotNumber = $"SLOT-{i:D3}",
                IsOccupied = false,
                TenantId = "Default" // Lapak awal diberikan ke tenant Default
            });
        }
        context.SaveChanges();
    }
}

app.Run();
