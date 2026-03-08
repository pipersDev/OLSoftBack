using IntegralTest.Application.Interfaces;
using IntegralTest.Domain.Entities;
using IntegralTest.Infrastructure.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;
using System.Text;

namespace IntegralTest.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MerchantsController(AppDbContext context, IMerchants merchants) : ControllerBase
    {
        private readonly AppDbContext _context = context;
        private readonly IMerchants _IMerchants = merchants;

        // GET: api/Merchants
        [HttpGet]
        public Task<IEnumerable<Merchant>> GetMerchants()
        {
            return _IMerchants.GetMerchants();
        }

        // GET: api/Merchants/Municipalities
        [HttpGet("Municipalities")]
        public async Task<ActionResult<IEnumerable<string>>> GetMerchantsWithMunicipalities()
        {
            var municipalities = await _IMerchants.GetMerchantsWithMunicipalities();

            return Ok(municipalities);
        }

        // GET: api/Merchants/Report
        [HttpGet("Report")]
        public async Task<ActionResult<IEnumerable<object>>> GetMerchantsReport()
        {
            var bytes = await _IMerchants.GetMerchantsReport();
            return File((Stream)bytes, "text/csv", "ReporteComerciantes.csv");

        }

        // GET: api/Merchants/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Merchant>> GetMerchant(int id)
        {
            var merchant = await _IMerchants.GetMerchantById(id);
            if (merchant == null)
            {
                return NotFound();
            }

            return Ok(merchant);
        }

        // PUT: api/Merchants/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMerchant(int id, [FromBody] Merchant merchant)
        {
            var merchantUPD = await _IMerchants.UpdateMerchant(id, merchant);
            return merchantUPD != null ? Ok(merchantUPD) : NotFound();
        }

        // POST: api/Merchants
        [HttpPost]
        public async Task<ActionResult<Merchant>> PostMerchant([FromBody] Merchant merchant)
        {
            var createdMerchant = await _IMerchants.CreateMerchant(new User { Role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? "Administrador" }, merchant);
            if (createdMerchant != null)
            {
                return CreatedAtAction(nameof(GetMerchant), new { id = createdMerchant.MerchantId }, createdMerchant);
            }
            return Ok(merchant);
        }

        // DELETE: api/Merchants/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteMerchant(int id)
        {
            var merchant = await _IMerchants.DeleteMerchant(id);
            return merchant != null ? Ok(merchant) : NotFound();
        }
    }
}
