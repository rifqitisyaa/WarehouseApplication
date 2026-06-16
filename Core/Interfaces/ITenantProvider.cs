namespace WarehouseApplication.Core.Interfaces
{
    // ITenantProvider: Kontrak untuk mengambil ID Penyewa (Tenant).
    // Dibuat sebagai Interface agar kita bisa mengganti cara pengambilan ID
    // (misal dari Token JWT, Header, atau API Key) tanpa mengubah kode bisnis.
    public interface ITenantProvider
    {
        string GetTenantId();
    }
}
