using Microsoft.AspNetCore.Mvc;
using Registry_Web_Server.Data;
using Registry_Web_Server.Models;
using Microsoft.EntityFrameworkCore;
using SharedDtos;

namespace Registry_Web_Server.Controllers
{
    [Route("api/clients")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly SwarmDbContext _db;
        public ClientsController(SwarmDbContext db) { _db = db; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] ClientInfo dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.ClientId)) return BadRequest();
            var existing = await _db.Clients.FirstOrDefaultAsync(c => c.ClientId == dto.ClientId);
            if (existing == null)
            {
                dto.LastSeenUtc = DateTime.UtcNow;
                _db.Clients.Add(dto);
            }
            else
            {
                existing.Ip = dto.Ip;
                existing.Port = dto.Port;
                existing.LastSeenUtc = DateTime.UtcNow;
            }
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int maxIdleSeconds = 120)
        {
            var cutoff = DateTime.UtcNow.AddSeconds(-maxIdleSeconds);
            var list = await _db.Clients.Where(c => c.LastSeenUtc >= cutoff).ToListAsync();
            return Ok(list);
        }
    }

}
