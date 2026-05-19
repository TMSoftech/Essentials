namespace Essentials.Core.DTOs
{
    public class DashboardStatisticsDto
    {
        public long TotalBanks { get; set; }
        public long ProductionBanks { get; set; }
        public long UATBanks { get; set; }
        public long ProductionServers { get; set; }
        public long UATServers { get; set; }
        public long ActiveServices { get; set; }
        public long RunningServices { get; set; }
        public long StoppedServices { get; set; }
        public long StatesWithBanks { get; set; }
        public long TotalDataCenters { get; set; }
    }

    public class StatewiseBankDistributionDto
    {
        public int StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public string StateCode { get; set; } = string.Empty;
        public int TotalBanks { get; set; }
        public int ProductionBanks { get; set; }
        public int UATBanks { get; set; }
        public int ActiveBanks { get; set; }
        public int InactiveBanks { get; set; }
    }

    public class ServiceAnalyticsDto
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string ServiceCode { get; set; } = string.Empty;
        public string? ServiceType { get; set; }
        public string? ServiceCategory { get; set; }
        public int TotalDeployments { get; set; }
        public int RunningInstances { get; set; }
        public int StoppedInstances { get; set; }
        public int SSLEnabledInstances { get; set; }
        public int BanksUsing { get; set; }
        public DateTime? EarliestSSLExpiry { get; set; }
        public DateTime? EarliestLicenseExpiry { get; set; }
    }

    public class RecentActivityDto
    {
        public int AuditId { get; set; }
        public string? UserName { get; set; }
        public string? ActionType { get; set; }
        public string? Description { get; set; }
        public DateTime ActionDate { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
    }

    public class ExpiringItemDto
    {
        public string ItemType { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public string? InstanceName { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int DaysUntilExpiry { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
