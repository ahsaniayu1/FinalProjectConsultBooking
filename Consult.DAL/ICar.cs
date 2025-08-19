using System;
using Consult.BO.Models;

namespace Consult.DAL
{
    public interface ICar : ICrud<Car>
    {
        IEnumerable<Car> GetByModel(string model);
    }
}
