using Consult.BL.DTO;
using System;

namespace Consult.BL;

public interface IDealerBL
{
    IEnumerable<DealerDTO> GetDealers();
    DealerDTO GetById(int id);
}