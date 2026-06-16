using Microsoft.EntityFrameworkCore;
using WarehouseApplication.Core.Entities;
using WarehouseApplication.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace WarehouseApplication.Infrastructure.Data
{
    // ApplicationDbContext: Pusat konfigurasi database menggunakan Entity Framework Core.
    public class ApplicationDbContext : DbContext
    {
        private readonly ITenantProvider _tenantProvider;

        // Dependency Injection: ITenantProvider disuntikkan ke sini untuk tahu siapa user yang sedang login.
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantProvider tenantProvider)
            : base(options)
        {
            _tenantProvider = tenantProvider;
        }

        public DbSet<WarehouseSlot> WarehouseSlots { get; set; }
        public DbSet<InboundReceipt> InboundReceipts { get; set; }
        public DbSet<StockItem> StockItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // PILLAR 3: EF CORE OPTIMIZATION (Global Query Filter)
            // Baris ini sangat penting! Setiap kali kita melakukan 'SELECT', EF Core otomatis 
            // menambahkan 'WHERE TenantId = ...'. Jadi data antar tenant tidak akan pernah tercampur.
            modelBuilder.Entity<WarehouseSlot>().HasQueryFilter(x => x.TenantId == _tenantProvider.GetTenantId());
            modelBuilder.Entity<InboundReceipt>().HasQueryFilter(x => x.TenantId == _tenantProvider.GetTenantId());
            modelBuilder.Entity<StockItem>().HasQueryFilter(x => x.TenantId == _tenantProvider.GetTenantId());

            // Optimasi Konkurensi: Menandai RowVersion sebagai token pengunci.
            modelBuilder.Entity<WarehouseSlot>()
                .Property(w => w.RowVersion)
                .IsRowVersion();
        }

        // SaveChangesAsync: Override fungsi simpan bawaan.
        // Sebelum data disimpan ke DB, kita otomatis mengisi 'TenantId' berdasarkan user yang aktif.
        // Ini mencegah developer lupa mengisi TenantId secara manual.
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.TenantId = _tenantProvider.GetTenantId();
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
