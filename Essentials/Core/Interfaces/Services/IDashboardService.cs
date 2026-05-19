using Essentials.Core.DTOs;

namespace Essentials.Core.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
        Task<IEnumerable<StatewiseBankDistributionDto>> GetStatewiseBankDistributionAsync();
        Task<IEnumerable<ServiceAnalyticsDto>> GetServiceAnalyticsAsync();
        Task<IEnumerable<RecentActivityDto>> GetRecentActivitiesAsync(int count = 10);
        Task<IEnumerable<ExpiringItemDto>> GetExpiringItemsAsync(int daysThreshold = 90);
    }
}
