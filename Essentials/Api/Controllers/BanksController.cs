using Essentials.Core.DTOs;
using Essentials.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Essentials.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BanksController : ControllerBase
    {
        private readonly IBankService _bankService;

        public BanksController(IBankService bankService)
        {
            _bankService = bankService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var banks = await _bankService.GetAllBanksAsync();
            return Ok(banks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var bank = await _bankService.GetBankByIdAsync(id);
            if (bank == null)
                return NotFound(new { message = "Bank not found" });

            return Ok(bank);
        }

        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var bank = await _bankService.GetBankByCodeAsync(code);
            if (bank == null)
                return NotFound(new { message = "Bank not found" });

            return Ok(bank);
        }

        [HttpPost]
        [Authorize(Roles = "Super Admin,Admin,Manager")]
        public async Task<IActionResult> Create([FromBody] CreateBankDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var bank = await _bankService.CreateBankAsync(dto, userId);
                return CreatedAtAction(nameof(GetById), new { id = bank.BankId }, bank);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Super Admin,Admin,Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBankDto dto)
        {
            if (id != dto.BankId)
                return BadRequest(new { message = "ID mismatch" });

            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var bank = await _bankService.UpdateBankAsync(dto, userId);
                return Ok(bank);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Super Admin,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var result = await _bankService.DeleteBankAsync(id, userId);

            if (!result)
                return NotFound(new { message = "Bank not found" });

            return Ok(new { message = "Bank deactivated successfully" });
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? bankName,
            [FromQuery] string? bankCode,
            [FromQuery] int? stateId,
            [FromQuery] bool? isProduction,
            [FromQuery] bool? isActive)
        {
            var banks = await _bankService.SearchBanksAsync(bankName, bankCode, stateId, isProduction, isActive);
            return Ok(banks);
        }

        [HttpGet("{id}/servers")]
        public async Task<IActionResult> GetServers(int id)
        {
            var servers = await _bankService.GetServersByBankIdAsync(id);
            return Ok(servers);
        }

        [HttpGet("{id}/services")]
        public async Task<IActionResult> GetServices(int id)
        {
            var services = await _bankService.GetServicesByBankIdAsync(id);
            return Ok(services);
        }
    }
}
