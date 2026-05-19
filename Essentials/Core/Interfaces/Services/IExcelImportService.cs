using Essentials.Core.DTOs;

namespace Essentials.Core.Interfaces.Services
{
    public interface IExcelImportService
    {
        Task<(bool Success, string Message, int RecordsImported)> ImportFromExcelAsync(string filePath, int userId);
        Task<byte[]> ExportBanksToExcelAsync();
        Task<byte[]> ExportServersToExcelAsync();
        Task<byte[]> ExportServicesToExcelAsync();
    }
}
