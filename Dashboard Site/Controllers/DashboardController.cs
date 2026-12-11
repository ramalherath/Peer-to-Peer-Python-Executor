using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Dashboard_Site.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly ILogger<DashboardController> _logger;
        public DashboardController(IHttpClientFactory httpFactory, ILogger<DashboardController> logger)
        {
            _httpFactory = httpFactory;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Route("dashboard/clients")]
        public async Task<IActionResult> GetClients()
        {
            try
            {
                var client = _httpFactory.CreateClient("registry");
                var resp = await client.GetAsync($"/api/clients?maxIdleSeconds=120");
                resp.EnsureSuccessStatusCode();
                var json = await resp.Content.ReadAsStringAsync();
                return Content(json, "application/json");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error fetching clients from registry");
                return StatusCode(500, new { error = "Cannot contact registry" });
            }
        }

        [HttpGet]
        [Route("dashboard/jobresults")]
        public async Task<IActionResult> GetJobResults()
        {
            try
            {
                var client = _httpFactory.CreateClient("registry");
                var resp = await client.GetAsync($"/api/jobresults");
                resp.EnsureSuccessStatusCode();
                var json = await resp.Content.ReadAsStringAsync();
                return Content(json, "application/json");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error fetching job results from registry");
                return StatusCode(500, new { error = "Cannot contact registry" });
            }
        }
    }
}
