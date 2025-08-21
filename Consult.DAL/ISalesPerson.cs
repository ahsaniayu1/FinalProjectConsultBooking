using System;
using Consult.BO.Models;

namespace Consult.DAL
{
    public interface ISalesPerson : ICrud<SalesPerson>
    {
        SalesPerson GetByDealerId(int dealerId);
    }
}
