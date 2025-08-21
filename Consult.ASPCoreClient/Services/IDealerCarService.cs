using Consult.ASPCoreClient.Models;

namespace Consult.ASPCoreClient.Services
{
    public interface IDealerCarService
    {
        Task<IEnumerable<DealerCar>> GetAllDealerCarsAsync();
    }
}
