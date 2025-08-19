using System;
using Consult.BL.DTO;

namespace Consult.BL;

public interface ISalesPersonBL
{
    IEnumerable<SalesPersonDTO> GetSalesPersons();
    SalesPersonDTO GetSalesPersonById(int id);
}

