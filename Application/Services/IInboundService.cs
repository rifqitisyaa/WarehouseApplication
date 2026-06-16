using System.Threading.Tasks;
using WarehouseApplication.Application.DTOs;

namespace WarehouseApplication.Application.Services
{
    // IInboundService: Kontrak (Interface) untuk layanan Inbound.
    // Dipakai oleh Controller agar tidak bergantung langsung pada implementasi (InboundService).
    public interface IInboundService
    {
        // Fungsi untuk memproses penerimaan barang secara asynchronous.
        Task<InboundResponseDto> ProcessInboundAsync(InboundRequestDto request);
    }
}
