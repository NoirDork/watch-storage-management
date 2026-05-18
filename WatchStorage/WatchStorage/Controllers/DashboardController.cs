using Microsoft.AspNetCore.Mvc;
using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Dashboard;
using WatchStorage.Services;

namespace WatchStorage.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<DashboardResponse>>> GetDashboard(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var dashboard = await _dashboardService.GetDashboardAsync(fromDate, toDate);
        return Ok(ApiResponse<DashboardResponse>.Ok(dashboard));
    }
}
