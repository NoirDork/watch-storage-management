using WatchStorage.Contracts.Dashboard;

namespace WatchStorage.Services;

public interface IDashboardService
{
    Task<DashboardResponse> GetDashboardAsync(DateTime? fromDate, DateTime? toDate);
}
