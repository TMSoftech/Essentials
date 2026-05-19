using Essentials.Core.DTOs;
using Essentials.Core.Entities;
using Essentials.Core.Interfaces;
using Essentials.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace Essentials.Application.Services
{
    public class BankService : IBankService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BankService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BankDto>> GetAllBanksAsync()
        {
            var banks = await _unitOfWork.Repository<BankMaster>().GetAllAsync();
            var states = await _unitOfWork.Repository<StateMaster>().GetAllAsync();

            return banks.Select(b => MapToDto(b, states.FirstOrDefault(s => s.stateid == b.stateid)));
        }

        public async Task<BankDto?> GetBankByIdAsync(int bankId)
        {
            var bank = await _unitOfWork.Repository<BankMaster>().GetByIdAsync(bankId);
            if (bank == null)
                return null;

            var state = await _unitOfWork.Repository<StateMaster>().GetByIdAsync(bank.stateid);
            return MapToDto(bank, state);
        }

        public async Task<BankDto?> GetBankByCodeAsync(string bankCode)
        {
            var bank = await _unitOfWork.Repository<BankMaster>()
                .FirstOrDefaultAsync(b => b.bankcode == bankCode);

            if (bank == null)
                return null;

            var state = await _unitOfWork.Repository<StateMaster>().GetByIdAsync(bank.stateid);
            return MapToDto(bank, state);
        }

        public async Task<BankDto> CreateBankAsync(CreateBankDto dto, int createdBy)
        {
            var existingBank = await _unitOfWork.Repository<BankMaster>()
                .FirstOrDefaultAsync(b => b.bankcode == dto.BankCode);

            if (existingBank != null)
                throw new InvalidOperationException($"Bank with code '{dto.BankCode}' already exists.");

            var bank = new BankMaster
            {
                bankname = dto.BankName,
                bankcode = dto.BankCode,
                bankshortname = dto.BankShortName,
                stateid = dto.StateId,
                city = dto.City,
                address = dto.Address,
                contactperson = dto.ContactPerson,
                contactemail = dto.ContactEmail,
                contactphone = dto.ContactPhone,
                ifsccode = dto.IFSCCode,
                banktype = dto.BankType,
                isproduction = dto.IsProduction,
                isuat = dto.IsUAT,
                golivedate = dto.GoLiveDate,
                contractstartdate = dto.ContractStartDate,
                contractenddate = dto.ContractEndDate,
                annuallicensefee = dto.AnnualLicenseFee,
                isactive = true,
                createdby = createdBy,
                createddate = DateTime.UtcNow
            };

            await _unitOfWork.Repository<BankMaster>().AddAsync(bank);

            var auditLog = new AuditLog
            {
                userid = createdBy,
                tablename = "BankMaster",
                recordid = bank.bankid,
                actiontype = "INSERT",
                newvalue = $"Created bank: {bank.bankname}",
                description = $"New bank '{bank.bankname}' created with code '{bank.bankcode}'",
                actiondate = DateTime.UtcNow
            };
            await _unitOfWork.Repository<AuditLog>().AddAsync(auditLog);

            await _unitOfWork.SaveChangesAsync();

            var state = await _unitOfWork.Repository<StateMaster>().GetByIdAsync(bank.stateid);
            return MapToDto(bank, state);
        }

        public async Task<BankDto> UpdateBankAsync(UpdateBankDto dto, int modifiedBy)
        {
            var bank = await _unitOfWork.Repository<BankMaster>().GetByIdAsync(dto.BankId);
            if (bank == null)
                throw new InvalidOperationException($"Bank with ID {dto.BankId} not found.");

            var existingBank = await _unitOfWork.Repository<BankMaster>()
                .FirstOrDefaultAsync(b => b.bankcode == dto.BankCode && b.bankid != dto.BankId);

            if (existingBank != null)
                throw new InvalidOperationException($"Bank with code '{dto.BankCode}' already exists.");

            var oldValue = $"BankName: {bank.bankname}, City: {bank.city}";

            bank.bankname = dto.BankName;
            bank.bankcode = dto.BankCode;
            bank.bankshortname = dto.BankShortName;
            bank.stateid = dto.StateId;
            bank.city = dto.City;
            bank.address = dto.Address;
            bank.contactperson = dto.ContactPerson;
            bank.contactemail = dto.ContactEmail;
            bank.contactphone = dto.ContactPhone;
            bank.ifsccode = dto.IFSCCode;
            bank.banktype = dto.BankType;
            bank.isproduction = dto.IsProduction;
            bank.isuat = dto.IsUAT;
            bank.golivedate = dto.GoLiveDate;
            bank.contractstartdate = dto.ContractStartDate;
            bank.contractenddate = dto.ContractEndDate;
            bank.annuallicensefee = dto.AnnualLicenseFee;
            bank.isactive = dto.IsActive;
            bank.modifiedby = modifiedBy;
            bank.modifieddate = DateTime.UtcNow;

            await _unitOfWork.Repository<BankMaster>().UpdateAsync(bank);

            var newValue = $"BankName: {bank.bankname}, City: {bank.city}";

            var auditLog = new AuditLog
            {
                userid = modifiedBy,
                tablename = "BankMaster",
                recordid = bank.bankid,
                actiontype = "UPDATE",
                oldvalue = oldValue,
                newvalue = newValue,
                description = $"Updated bank '{bank.bankname}'",
                actiondate = DateTime.UtcNow
            };
            await _unitOfWork.Repository<AuditLog>().AddAsync(auditLog);

            await _unitOfWork.SaveChangesAsync();

            var state = await _unitOfWork.Repository<StateMaster>().GetByIdAsync(bank.stateid);
            return MapToDto(bank, state);
        }

        public async Task<bool> DeleteBankAsync(int bankId, int userId)
        {
            var bank = await _unitOfWork.Repository<BankMaster>().GetByIdAsync(bankId);
            if (bank == null)
                return false;

            bank.isactive = false;
            bank.modifiedby = userId;
            bank.modifieddate = DateTime.UtcNow;

            await _unitOfWork.Repository<BankMaster>().UpdateAsync(bank);

            var auditLog = new AuditLog
            {
                userid = userId,
                tablename = "BankMaster",
                recordid = bankId,
                actiontype = "DELETE",
                description = $"Deactivated bank '{bank.bankname}'",
                actiondate = DateTime.UtcNow
            };
            await _unitOfWork.Repository<AuditLog>().AddAsync(auditLog);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<BankDto>> SearchBanksAsync(string? bankName, string? bankCode, int? stateId, bool? isProduction, bool? isActive)
        {
            var banks = await _unitOfWork.Repository<BankMaster>().GetAllAsync();
            var states = await _unitOfWork.Repository<StateMaster>().GetAllAsync();

            var query = banks.AsEnumerable();

            if (!string.IsNullOrEmpty(bankName))
                query = query.Where(b => b.bankname.Contains(bankName, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(bankCode))
                query = query.Where(b => b.bankcode.Equals(bankCode, StringComparison.OrdinalIgnoreCase));

            if (stateId.HasValue)
                query = query.Where(b => b.stateid == stateId.Value);

            if (isProduction.HasValue)
                query = query.Where(b => b.isproduction == isProduction.Value);

            if (isActive.HasValue)
                query = query.Where(b => b.isactive == isActive.Value);

            return query.Select(b => MapToDto(b, states.FirstOrDefault(s => s.stateid == b.stateid)));
        }

        public async Task<IEnumerable<ServerDto>> GetServersByBankIdAsync(int bankId)
        {
            var servers = await _unitOfWork.Repository<ServerDetails>().FindAsync(s => s.bankid == bankId);
            var banks = await _unitOfWork.Repository<BankMaster>().GetAllAsync();
            var environments = await _unitOfWork.Repository<EnvironmentMaster>().GetAllAsync();

            return servers.Select(s => new ServerDto
            {
                ServerId = s.serverid,
                BankId = s.bankid,
                BankName = banks.FirstOrDefault(b => b.bankid == s.bankid)?.bankname ?? "",
                ServerName = s.servername,
                ServerType = s.servertype,
                IPAddress = s.ipaddress,
                OperatingSystem = s.operatingsystem,
                OSVersion = s.osversion,
                CPUCores = s.cpucores,
                RAMSizeGB = s.ramsizegb,
                DiskSizeGB = s.disksizegb,
                ServerRole = s.serverrole,
                EnvironmentName = environments.FirstOrDefault(e => e.environmentid == s.environmentid)?.environmentname ?? "",
                MonitoringEnabled = s.monitoringenabled,
                BackupEnabled = s.backupenabled,
                LastPatchedDate = s.lastpatcheddate,
                WarrantyExpiryDate = s.warrantyexpirydate,
                IsActive = s.isactive
            });
        }

        public async Task<ServerDto> CreateServerAsync(CreateServerDto dto, int createdBy)
        {
            var server = new ServerDetails
            {
                bankid = dto.BankId,
                infraid = dto.InfraId,
                environmentid = dto.EnvironmentId,
                servername = dto.ServerName,
                servertype = dto.ServerType,
                hostname = dto.HostName,
                ipaddress = dto.IPAddress,
                privateipaddress = dto.PrivateIPAddress,
                operatingsystem = dto.OperatingSystem,
                osversion = dto.OSVersion,
                cpucores = dto.CPUCores,
                ramsizegb = dto.RAMSizeGB,
                disksizegb = dto.DiskSizeGB,
                serverrole = dto.ServerRole,
                monitoringenabled = dto.MonitoringEnabled,
                backupenabled = dto.BackupEnabled,
                isactive = true,
                createdby = createdBy,
                createddate = DateTime.UtcNow
            };

            await _unitOfWork.Repository<ServerDetails>().AddAsync(server);
            await _unitOfWork.SaveChangesAsync();

            var bank = await _unitOfWork.Repository<BankMaster>().GetByIdAsync(server.bankid);
            var environment = await _unitOfWork.Repository<EnvironmentMaster>().GetByIdAsync(server.environmentid);

            return new ServerDto
            {
                ServerId = server.serverid,
                BankId = server.bankid,
                BankName = bank?.bankname ?? "",
                ServerName = server.servername,
                ServerType = server.servertype,
                IPAddress = server.ipaddress,
                OperatingSystem = server.operatingsystem,
                OSVersion = server.osversion,
                CPUCores = server.cpucores,
                RAMSizeGB = server.ramsizegb,
                DiskSizeGB = server.disksizegb,
                ServerRole = server.serverrole,
                EnvironmentName = environment?.environmentname ?? "",
                MonitoringEnabled = server.monitoringenabled,
                BackupEnabled = server.backupenabled,
                IsActive = server.isactive
            };
        }

        public async Task<IEnumerable<ServiceDeploymentDto>> GetServicesByBankIdAsync(int bankId)
        {
            var services = await _unitOfWork.Repository<BankServices>().FindAsync(s => s.bankid == bankId);
            var banks = await _unitOfWork.Repository<BankMaster>().GetAllAsync();
            var serviceMasters = await _unitOfWork.Repository<ServiceMaster>().GetAllAsync();
            var servers = await _unitOfWork.Repository<ServerDetails>().GetAllAsync();
            var environments = await _unitOfWork.Repository<EnvironmentMaster>().GetAllAsync();

            return services.Select(s => new ServiceDeploymentDto
            {
                BankServiceId = s.bankserviceid,
                BankName = banks.FirstOrDefault(b => b.bankid == s.bankid)?.bankname ?? "",
                ServiceName = serviceMasters.FirstOrDefault(sm => sm.serviceid == s.serviceid)?.servicename ?? "",
                ServiceType = serviceMasters.FirstOrDefault(sm => sm.serviceid == s.serviceid)?.servicetype,
                ServerName = servers.FirstOrDefault(sv => sv.serverid == s.serverid)?.servername ?? "",
                ServiceIP = s.ipaddress,
                Port = s.port,
                ServiceURL = s.serviceurl,
                EnvironmentName = environments.FirstOrDefault(e => e.environmentid == s.environmentid)?.environmentname ?? "",
                IsSSLEnabled = s.issslenabled,
                SSLCertificateExpiry = s.sslcertificateexpiry,
                ServiceStatus = s.servicestatus,
                DeploymentDate = s.deploymentdate,
                IsActive = s.isactive
            });
        }

        public async Task<ServiceDeploymentDto> CreateServiceDeploymentAsync(CreateServiceDeploymentDto dto, int createdBy)
        {
            var service = new BankServices
            {
                bankid = dto.BankId,
                serverid = dto.ServerId,
                serviceid = dto.ServiceId,
                environmentid = dto.EnvironmentId,
                serviceinstancename = dto.ServiceInstanceName,
                ipaddress = dto.IPAddress,
                port = dto.Port,
                serviceurl = dto.ServiceURL,
                apiendpoint = dto.APIEndpoint,
                issslenabled = dto.IsSSLEnabled,
                sslcertificateexpiry = dto.SSLCertificateExpiry,
                servicestatus = dto.ServiceStatus,
                isactive = true,
                createdby = createdBy,
                createddate = DateTime.UtcNow
            };

            await _unitOfWork.Repository<BankServices>().AddAsync(service);
            await _unitOfWork.SaveChangesAsync();

            var bank = await _unitOfWork.Repository<BankMaster>().GetByIdAsync(service.bankid);
            var serviceMaster = await _unitOfWork.Repository<ServiceMaster>().GetByIdAsync(service.serviceid);
            var server = await _unitOfWork.Repository<ServerDetails>().GetByIdAsync(service.serverid);
            var environment = await _unitOfWork.Repository<EnvironmentMaster>().GetByIdAsync(service.environmentid);

            return new ServiceDeploymentDto
            {
                BankServiceId = service.bankserviceid,
                BankName = bank?.bankname ?? "",
                ServiceName = serviceMaster?.servicename ?? "",
                ServiceType = serviceMaster?.servicetype,
                ServerName = server?.servername ?? "",
                ServiceIP = service.ipaddress,
                Port = service.port,
                ServiceURL = service.serviceurl,
                EnvironmentName = environment?.environmentname ?? "",
                IsSSLEnabled = service.issslenabled,
                SSLCertificateExpiry = service.sslcertificateexpiry,
                ServiceStatus = service.servicestatus,
                IsActive = service.isactive
            };
        }

        private BankDto MapToDto(BankMaster bank, StateMaster? state)
        {
            return new BankDto
            {
                BankId = bank.bankid,
                BankName = bank.bankname,
                BankCode = bank.bankcode,
                BankShortName = bank.bankshortname,
                StateId = bank.stateid,
                StateName = state?.statename ?? "",
                City = bank.city,
                Address = bank.address,
                ContactPerson = bank.contactperson,
                ContactEmail = bank.contactemail,
                ContactPhone = bank.contactphone,
                IFSCCode = bank.ifsccode,
                BankType = bank.banktype,
                IsProduction = bank.isproduction,
                IsUAT = bank.isuat,
                GoLiveDate = bank.golivedate,
                ContractStartDate = bank.contractstartdate,
                ContractEndDate = bank.contractenddate,
                AnnualLicenseFee = bank.annuallicensefee,
                IsActive = bank.isactive
            };
        }
    }
}
