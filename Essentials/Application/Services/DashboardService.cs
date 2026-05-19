using Essentials.Core.DTOs;
using Essentials.Core.Entities;
using Essentials.Core.Interfaces;
using Essentials.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace Essentials.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
        {
            var banks = await _unitOfWork.Repository<BankMaster>().GetAllAsync();
            var servers = await _unitOfWork.Repository<ServerDetails>().GetAllAsync();
            var services = await _unitOfWork.Repository<BankServices>().GetAllAsync();
            var environments = await _unitOfWork.Repository<EnvironmentMaster>().GetAllAsync();
            var dataCenters = await _unitOfWork.Repository<DataCenterMaster>().GetAllAsync();

            var prodEnvIds = environments.Where(e => e.environmenttype == "Production").Select(e => e.environmentid).ToList();
            var uatEnvIds = environments.Where(e => e.environmenttype == "UAT").Select(e => e.environmentid).ToList();

            return new DashboardStatisticsDto
            {
                TotalBanks = banks.Count(b => b.isactive),
                ProductionBanks = banks.Count(b => b.isproduction && b.isactive),
                UATBanks = banks.Count(b => b.isuat && b.isactive),
                ProductionServers = servers.Count(s => s.isactive && prodEnvIds.Contains(s.environmentid)),
                UATServers = servers.Count(s => s.isactive && uatEnvIds.Contains(s.environmentid)),
                ActiveServices = services.Count(s => s.isactive),
                RunningServices = services.Count(s => s.isactive && s.servicestatus == "Running"),
                StoppedServices = services.Count(s => s.isactive && s.servicestatus != "Running"),
                StatesWithBanks = banks.Where(b => b.isactive).Select(b => b.stateid).Distinct().Count(),
                TotalDataCenters = dataCenters.Count(dc => dc.isactive)
            };
        }

        public async Task<IEnumerable<StatewiseBankDistributionDto>> GetStatewiseBankDistributionAsync()
        {
            var states = await _unitOfWork.Repository<StateMaster>().GetAllAsync();
            var banks = await _unitOfWork.Repository<BankMaster>().GetAllAsync();

            var distribution = states.Select(s => new StatewiseBankDistributionDto
            {
                StateId = s.stateid,
                StateName = s.statename,
                StateCode = s.statecode,
                TotalBanks = banks.Count(b => b.stateid == s.stateid),
                ProductionBanks = banks.Count(b => b.stateid == s.stateid && b.isproduction),
                UATBanks = banks.Count(b => b.stateid == s.stateid && b.isuat),
                ActiveBanks = banks.Count(b => b.stateid == s.stateid && b.isactive),
                InactiveBanks = banks.Count(b => b.stateid == s.stateid && !b.isactive)
            })
            .Where(d => d.TotalBanks > 0)
            .OrderByDescending(d => d.TotalBanks)
            .ToList();

            return distribution;
        }

        public async Task<IEnumerable<ServiceAnalyticsDto>> GetServiceAnalyticsAsync()
        {
            var services = await _unitOfWork.Repository<ServiceMaster>().GetAllAsync();
            var bankServices = await _unitOfWork.Repository<BankServices>().GetAllAsync();

            var analytics = services.Select(s => new ServiceAnalyticsDto
            {
                ServiceId = s.serviceid,
                ServiceName = s.servicename,
                ServiceCode = s.servicecode,
                ServiceType = s.servicetype,
                ServiceCategory = s.servicecategory,
                TotalDeployments = bankServices.Count(bs => bs.serviceid == s.serviceid && bs.isactive),
                RunningInstances = bankServices.Count(bs => bs.serviceid == s.serviceid && bs.isactive && bs.servicestatus == "Running"),
                StoppedInstances = bankServices.Count(bs => bs.serviceid == s.serviceid && bs.isactive && bs.servicestatus != "Running"),
                SSLEnabledInstances = bankServices.Count(bs => bs.serviceid == s.serviceid && bs.isactive && bs.issslenabled),
                BanksUsing = bankServices.Where(bs => bs.serviceid == s.serviceid && bs.isactive).Select(bs => bs.bankid).Distinct().Count(),
                EarliestSSLExpiry = bankServices.Where(bs => bs.serviceid == s.serviceid && bs.isactive && bs.sslcertificateexpiry.HasValue)
                    .Select(bs => bs.sslcertificateexpiry).OrderBy(d => d).FirstOrDefault(),
                EarliestLicenseExpiry = bankServices.Where(bs => bs.serviceid == s.serviceid && bs.isactive && bs.licenseexpirydate.HasValue)
                    .Select(bs => bs.licenseexpirydate).OrderBy(d => d).FirstOrDefault()
            })
            .Where(a => a.TotalDeployments > 0)
            .OrderByDescending(a => a.TotalDeployments)
            .ToList();

            return analytics;
        }

        public async Task<IEnumerable<RecentActivityDto>> GetRecentActivitiesAsync(int count = 10)
        {
            var auditLogs = await _unitOfWork.Repository<AuditLog>().GetAllAsync();

            var activities = auditLogs
                .OrderByDescending(a => a.actiondate)
                .Take(count)
                .Select(a => new RecentActivityDto
                {
                    AuditId = a.auditid,
                    UserName = a.username,
                    ActionType = a.actiontype,
                    Description = a.description,
                    ActionDate = a.actiondate,
                    TimeAgo = GetTimeAgo(a.actiondate)
                })
                .ToList();

            return activities;
        }

        public async Task<IEnumerable<ExpiringItemDto>> GetExpiringItemsAsync(int daysThreshold = 90)
        {
            var bankServices = await _unitOfWork.Repository<BankServices>().GetAllAsync();
            var banks = await _unitOfWork.Repository<BankMaster>().GetAllAsync();
            var services = await _unitOfWork.Repository<ServiceMaster>().GetAllAsync();

            var expiringItems = new List<ExpiringItemDto>();

            var cutoffDate = DateTime.UtcNow.AddDays(daysThreshold);

            foreach (var bs in bankServices.Where(bs => bs.isactive))
            {
                var bank = banks.FirstOrDefault(b => b.bankid == bs.bankid);
                var service = services.FirstOrDefault(s => s.serviceid == bs.serviceid);

                if (bs.sslcertificateexpiry.HasValue && bs.sslcertificateexpiry.Value <= cutoffDate)
                {
                    expiringItems.Add(new ExpiringItemDto
                    {
                        ItemType = "SSL Certificate",
                        BankName = bank?.bankname ?? "Unknown",
                        ServiceName = service?.servicename ?? "Unknown",
                        InstanceName = bs.serviceinstancename,
                        ExpiryDate = bs.sslcertificateexpiry.Value,
                        DaysUntilExpiry = (bs.sslcertificateexpiry.Value - DateTime.UtcNow).Days,
                        Status = GetExpiryStatus(bs.sslcertificateexpiry.Value)
                    });
                }

                if (bs.licenseexpirydate.HasValue && bs.licenseexpirydate.Value <= cutoffDate)
                {
                    expiringItems.Add(new ExpiringItemDto
                    {
                        ItemType = "Service License",
                        BankName = bank?.bankname ?? "Unknown",
                        ServiceName = service?.servicename ?? "Unknown",
                        InstanceName = bs.serviceinstancename,
                        ExpiryDate = bs.licenseexpirydate.Value,
                        DaysUntilExpiry = (bs.licenseexpirydate.Value - DateTime.UtcNow).Days,
                        Status = GetExpiryStatus(bs.licenseexpirydate.Value)
                    });
                }
            }

            return expiringItems.OrderBy(e => e.ExpiryDate).ToList();
        }

        private string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.UtcNow - dateTime;

            if (timeSpan.TotalMinutes < 1)
                return "Just now";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes} minutes ago";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours} hours ago";
            if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays} days ago";
            if (timeSpan.TotalDays < 30)
                return $"{(int)(timeSpan.TotalDays / 7)} weeks ago";

            return dateTime.ToString("MMM dd, yyyy");
        }

        private string GetExpiryStatus(DateTime expiryDate)
        {
            var daysUntilExpiry = (expiryDate - DateTime.UtcNow).Days;

            if (daysUntilExpiry < 0)
                return "Expired";
            if (daysUntilExpiry < 30)
                return "Critical";
            if (daysUntilExpiry < 90)
                return "Warning";

            return "Active";
        }
    }
}
