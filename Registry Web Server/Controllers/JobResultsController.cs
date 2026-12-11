using Microsoft.AspNetCore.Mvc;
using Registry_Web_Server.Data;
using Registry_Web_Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Registry_Web_Server.Controllers
{
    [Route("api/jobresults")]
    [ApiController]
    public class JobResultsController : ControllerBase
    {
        private readonly SwarmDbContext _db;
        public JobResultsController(SwarmDbContext db) { _db = db; }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] JobResult dto)
        {
            dto.SubmittedAtUtc = DateTime.UtcNow;
            _db.JobResults.Add(dto);

            if (!string.IsNullOrEmpty(dto.FromClientId))
            {
                var cl = await _db.Clients.FirstOrDefaultAsync(c => c.ClientId == dto.FromClientId);
                if (cl != null) { cl.JobsCompleted += 1; }
            }

            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.JobResults.OrderByDescending(j => j.SubmittedAtUtc).Take(200).ToListAsync());
    }

}
