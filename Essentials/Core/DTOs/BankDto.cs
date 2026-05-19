namespace Essentials.Core.DTOs
{
    public class BankDto
    {
        public int BankId { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string BankCode { get; set; } = string.Empty;
        public string? BankShortName { get; set; }
        public int StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? IFSCCode { get; set; }
        public string? BankType { get; set; }
        public bool IsProduction { get; set; }
        public bool IsUAT { get; set; }
        public DateTime? GoLiveDate { get; set; }
        public DateTime? ContractStartDate { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public decimal? AnnualLicenseFee { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateBankDto
    {
        public string BankName { get; set; } = string.Empty;
        public string BankCode { get; set; } = string.Empty;
        public string? BankShortName { get; set; }
        public int StateId { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? IFSCCode { get; set; }
        public string? BankType { get; set; }
        public bool IsProduction { get; set; }
        public bool IsUAT { get; set; }
        public DateTime? GoLiveDate { get; set; }
        public DateTime? ContractStartDate { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public decimal? AnnualLicenseFee { get; set; }
    }

    public class UpdateBankDto : CreateBankDto
    {
        public int BankId { get; set; }
        public bool IsActive { get; set; }
    }

    public class ServerDto
    {
        public int ServerId { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string ServerName { get; set; } = string.Empty;
        public string? ServerType { get; set; }
        public string IPAddress { get; set; } = string.Empty;
        public string? OperatingSystem { get; set; }
        public string? OSVersion { get; set; }
        public int? CPUCores { get; set; }
        public int? RAMSizeGB { get; set; }
        public int? DiskSizeGB { get; set; }
        public string? ServerRole { get; set; }
        public string EnvironmentName { get; set; } = string.Empty;
        public bool MonitoringEnabled { get; set; }
        public bool BackupEnabled { get; set; }
        public DateTime? LastPatchedDate { get; set; }
        public DateTime? WarrantyExpiryDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateServerDto
    {
        public int BankId { get; set; }
        public int InfraId { get; set; }
        public int EnvironmentId { get; set; }
        public string ServerName { get; set; } = string.Empty;
        public string? ServerType { get; set; }
        public string? HostName { get; set; }
        public string IPAddress { get; set; } = string.Empty;
        public string? PrivateIPAddress { get; set; }
        public string? OperatingSystem { get; set; }
        public string? OSVersion { get; set; }
        public int? CPUCores { get; set; }
        public int? RAMSizeGB { get; set; }
        public int? DiskSizeGB { get; set; }
        public string? ServerRole { get; set; }
        public bool MonitoringEnabled { get; set; }
        public bool BackupEnabled { get; set; }
    }

    public class ServiceDeploymentDto
    {
        public int BankServiceId { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public string? ServiceType { get; set; }
        public string ServerName { get; set; } = string.Empty;
        public string? ServiceIP { get; set; }
        public int? Port { get; set; }
        public string? ServiceURL { get; set; }
        public string EnvironmentName { get; set; } = string.Empty;
        public bool IsSSLEnabled { get; set; }
        public DateTime? SSLCertificateExpiry { get; set; }
        public string? ServiceStatus { get; set; }
        public DateTime? DeploymentDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateServiceDeploymentDto
    {
        public int BankId { get; set; }
        public int ServerId { get; set; }
        public int ServiceId { get; set; }
        public int EnvironmentId { get; set; }
        public string? ServiceInstanceName { get; set; }
        public string? IPAddress { get; set; }
        public int? Port { get; set; }
        public string? ServiceURL { get; set; }
        public string? APIEndpoint { get; set; }
        public bool IsSSLEnabled { get; set; }
        public DateTime? SSLCertificateExpiry { get; set; }
        public string? ServiceStatus { get; set; }
    }
}
