using Essentials.Core.DTOs;

namespace Essentials.Core.Interfaces.Services
{
    public interface IBankService
    {
        Task<IEnumerable<BankDto>> GetAllBanksAsync();
        Task<BankDto?> GetBankByIdAsync(int bankId);
        Task<BankDto?> GetBankByCodeAsync(string bankCode);
        Task<BankDto> CreateBankAsync(CreateBankDto dto, int createdBy);
        Task<BankDto> UpdateBankAsync(UpdateBankDto dto, int modifiedBy);
        Task<bool> DeleteBankAsync(int bankId, int userId);
        Task<IEnumerable<BankDto>> SearchBanksAsync(string? bankName, string? bankCode, int? stateId, bool? isProduction, bool? isActive);

        Task<IEnumerable<ServerDto>> GetServersByBankIdAsync(int bankId);
        Task<ServerDto> CreateServerAsync(CreateServerDto dto, int createdBy);

        Task<IEnumerable<ServiceDeploymentDto>> GetServicesByBankIdAsync(int bankId);
        Task<ServiceDeploymentDto> CreateServiceDeploymentAsync(CreateServiceDeploymentDto dto, int createdBy);
    }
}
