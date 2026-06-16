using Microsoft.EntityFrameworkCore;
using WarehouseApplication.Application.DTOs;
using WarehouseApplication.Core.Entities;
using WarehouseApplication.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WarehouseApplication.Application.Services
{
    // InboundService: Berisi logika bisnis utama untuk proses barang datang.
    public class InboundService : IInboundService
    {
        private readonly ApplicationDbContext _context;

        public InboundService(ApplicationDbContext context)
        {
            _context = context;
        }

        // PILLAR 2: ASYNC/AWAIT
        // Menggunakan Task agar server tidak 'hang' saat menunggu operasi Database.
        public async Task<InboundResponseDto> ProcessInboundAsync(InboundRequestDto request)
        {
            // Transaction: Memastikan jika pengisian lapak gagal di tengah jalan, 
            // data penerimaan barang juga batal (tidak ada data menggantung).
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var receipt = new InboundReceipt
                {
                    ReceiptNumber = $"RCV-{DateTime.UtcNow.Ticks}",
                    SupplierName = request.SupplierName,
                    Items = new List<StockItem>()
                };

                var allocations = new List<AllocationResultDto>();

                // EF CORE OPTIMIZATION: 
                // Mencari lapak yang kosong (!IsOccupied) sesuai jumlah item yang dikirim.
                // Filter TenantId sudah berjalan otomatis di background berkat DbContext.
                var availableSlots = await _context.WarehouseSlots
                    .Where(s => !s.IsOccupied)
                    .OrderBy(s => s.SlotNumber)
                    .Take(request.Items.Count)
                    .ToListAsync();

                if (availableSlots.Count < request.Items.Count)
                {
                    throw new InvalidOperationException("Maaf, slot gudang tidak cukup untuk mengalokasikan semua item.");
                }

                for (int i = 0; i < request.Items.Count; i++)
                {
                    var itemRequest = request.Items[i];
                    var slot = availableSlots[i];

                    var stockItem = new StockItem
                    {
                        SKU = itemRequest.SKU,
                        ProductName = itemRequest.ProductName,
                        Quantity = itemRequest.Quantity,
                        AssignedSlotId = slot.Id
                    };

                    // Tandai lapak sebagai 'Terisi' agar tidak diambil oleh proses lain.
                    slot.IsOccupied = true;
                    slot.CurrentStockItemId = stockItem.Id;

                    receipt.Items.Add(stockItem);
                    allocations.Add(new AllocationResultDto(itemRequest.SKU, slot.SlotNumber));
                }

                _context.InboundReceipts.Add(receipt);

                // Eksekusi simpan ke database.
                // Jika saat SaveChangesAsync ternyata lapak sudah diisi orang lain (RowVersion berubah),
                // maka akan muncul DbUpdateConcurrencyException.
                await _context.SaveChangesAsync();
                
                // Jika sampai sini sukses, simpan permanen.
                await transaction.CommitAsync();

                return new InboundResponseDto(receipt.Id, receipt.ReceiptNumber, allocations);
            }
            catch (DbUpdateConcurrencyException)
            {
                // Terjadi tabrakan data (Concurrency Conflict).
                await transaction.RollbackAsync();
                throw new Exception("Lapak gudang sedang diakses proses lain. Silakan coba sesaat lagi.");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
