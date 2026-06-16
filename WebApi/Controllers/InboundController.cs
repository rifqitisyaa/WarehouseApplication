using Microsoft.AspNetCore.Mvc;
using WarehouseApplication.Application.DTOs;
using WarehouseApplication.Application.Services;
using System.Threading.Tasks;

namespace WarehouseApplication.WebApi.Controllers
{
    // InboundController: Gerbang utama API untuk menerima data dari luar.
    [ApiController]
    [Route("api/[controller]")]
    public class InboundController : ControllerBase
    {
        private readonly IInboundService _inboundService;

        // Dependency Injection: Menyuntikkan IInboundService.
        // Controller tidak perlu tahu BAGAIMANA cara simpan ke DB, dia cukup panggil Service.
        public InboundController(IInboundService inboundService)
        {
            _inboundService = inboundService;
        }

        // Endpoint: POST api/inbound/receive
        [HttpPost("receive")]
        public async Task<IActionResult> ReceiveInbound([FromBody] InboundRequestDto request)
        {
            // Validasi input sederhana
            if (request == null || request.Items.Count == 0)
                return BadRequest("Data inbound tidak valid atau item kosong.");

            // Panggil logika bisnis di layer Application
            var result = await _inboundService.ProcessInboundAsync(request);
            
            // Return status 200 OK beserta hasil alokasi lapak
            return Ok(result);
        }
    }
}
