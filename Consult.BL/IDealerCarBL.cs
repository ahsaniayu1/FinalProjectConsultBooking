using System;
using Consult.BL.DTO;

namespace Consult.BL
{
    public interface IDealerCarBL
    {
        IEnumerable<DealerCarDTO> GetAllDealerCars();
        IEnumerable<DealerCarDTO> GetDealerCarsByDealerId(int dealerId);
        DealerCarDTO GetDealerCarById(int id);
    }
}
