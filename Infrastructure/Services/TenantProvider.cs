using Microsoft.AspNetCore.Http;
using WarehouseApplication.Core.Interfaces;

namespace WarehouseApplication.Infrastructure.Services
{
    // TenantProvider: Implementasi cara mendapatkan ID Penyewa.
    public class TenantProvider : ITenantProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Fungsi ini membaca Header HTTP bernama 'X-Tenant-Id'.
        // Contoh: Jika klien mengirim request dengan header 'X-Tenant-Id: Tenant_A', 
        // maka database hanya akan menampilkan data milik Tenant_A.
        public string GetTenantId()
        {
            var tenantId = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].ToString();
            
            // Jika header kosong, kita berikan nilai 'Default' (bisa disesuaikan dengan kebutuhan bisnis).
            return string.IsNullOrEmpty(tenantId) ? "Default" : tenantId;
        }
    }
}
