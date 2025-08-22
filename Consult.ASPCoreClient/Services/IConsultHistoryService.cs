using Consult.ASPCoreClient.Models;

namespace Consult.ASPCoreClient.Services
{
    public interface IConsultHistoryService
    {
        Task<IEnumerable<ConsultHistory>> GetAllConsultHistoriesAsync();
        Task<ConsultHistory> CreateConsultHistoryAsync(ConsultHistoryInsert consultHistoryInsert);
        Task<ConsultHistory> GetConsultHistoryByIdAsync(int id);
        Task<ConsultHistory> UpdateConsultHistoryAsync(int id, string notes, string status);
        Task DeleteConsultHistoryAsync(int id);
        Task<ConsultHistory> GetConsultHistoryByBookingCodeAsync(string bookingCode);

    }
}
