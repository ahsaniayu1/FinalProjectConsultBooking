using System;
using Consult.BL.DTO;

namespace Consult.BL
{
    public interface IDealerCarBL
    {
        IEnumerable<DealerCarDTO> GetAllDealerCars();
        DealerCarDTO GetDealerCarById(int id);
    }
}
