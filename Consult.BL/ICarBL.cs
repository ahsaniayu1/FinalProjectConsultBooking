using Consult.BL.DTO;
using System;

namespace Consult.BL;

public interface ICarBL
{
    IEnumerable<CarDTO> GetCars();
    CarDTO GetById(int id);
    IEnumerable<CarDTO> GetCarsBySearch(string searchTerm);
}