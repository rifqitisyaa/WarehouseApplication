using System;
using System.Collections.Generic;

namespace WarehouseApplication.Core.Entities
{
    // BaseEntity: Kelas dasar untuk semua entitas.
    // Semua tabel akan memiliki kolom ini secara otomatis.
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        // TenantId: Kunci utama untuk isolasi data. 
        // Digunakan oleh EF Core Global Filter di ApplicationDbContext untuk memastikan
        // satu penyewa (tenant) tidak bisa melihat data penyewa lain.
        public string TenantId { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // WarehouseSlot: Merepresentasikan lokasi fisik di gudang (lapak).
    public class WarehouseSlot : BaseEntity
    {
        public string SlotNumber { get; set; } = string.Empty; // Contoh: 'A-01'
        public bool IsOccupied { get; set; } // Status apakah lapak terisi atau kosong
        public Guid? CurrentStockItemId { get; set; }
        
        // RowVersion: Digunakan sebagai 'Concurrency Token'.
        // Jika ada 2 proses yang mencoba mengisi slot yang sama secara bersamaan,
        // sistem akan mendeteksi perubahan versi ini dan membatalkan salah satunya.
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }

    // InboundReceipt: Bukti penerimaan barang (surat jalan masuk).
    public class InboundReceipt : BaseEntity
    {
        public string ReceiptNumber { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        
        // Relasi: Satu penerimaan bisa berisi banyak item barang.
        public List<StockItem> Items { get; set; } = new();
    }

    // StockItem: Detail barang yang masuk dan disimpan di gudang.
    public class StockItem : BaseEntity
    {
        public string SKU { get; set; } = string.Empty; // Kode unik barang (Stock Keeping Unit)
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        
        // AssignedSlotId: Menunjukkan lapak mana yang digunakan untuk menyimpan barang ini.
        public Guid? AssignedSlotId { get; set; }
        public WarehouseSlot? AssignedSlot { get; set; }
    }
}
