using System;
using System.Collections.Generic;

namespace WarehouseApplication.Application.DTOs
{
    // InboundRequestDto: Data transfer object untuk menerima input dari client.
    public record InboundRequestDto(
        string SupplierName,
        List<InboundItemDto> Items
    );

    // InboundItemDto: Detail item barang yang dikirim dalam request.
    public record InboundItemDto(
        string SKU,
        string ProductName,
        int Quantity
    );

    // InboundResponseDto: Data yang dikembalikan ke client setelah proses selesai.
    public record InboundResponseDto(
        Guid ReceiptId,
        string ReceiptNumber,
        List<AllocationResultDto> Allocations
    );

    // AllocationResultDto: Informasi lapak mana yang didapat oleh barang tersebut.
    public record AllocationResultDto(
        string SKU,
        string SlotNumber
    );
}
