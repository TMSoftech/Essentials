using Essentials.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Essentials.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var stats = await _dashboardService.GetDashboardStatisticsAsync();
            return Ok(stats);
        }

        [HttpGet("statewise-distribution")]
        public async Task<IActionResult> GetStatewiseDistribution()
        {
            var distribution = await _dashboardService.GetStatewiseBankDistributionAsync();
            return Ok(distribution);
        }

        [HttpGet("service-analytics")]
        public async Task<IActionResult> GetServiceAnalytics()
        {
            var analytics = await _dashboardService.GetServiceAnalyticsAsync();
            return Ok(analytics);
        }

        [HttpGet("recent-activities")]
        public async Task<IActionResult> GetRecentActivities([FromQuery] int count = 10)
        {
            var activities = await _dashboardService.GetRecentActivitiesAsync(count);
            return Ok(activities);
        }

        [HttpGet("expiring-items")]
        public async Task<IActionResult> GetExpiringItems([FromQuery] int daysThreshold = 90)
        {
            var items = await _dashboardService.GetExpiringItemsAsync(daysThreshold);
            return Ok(items);
        }
    }
}
