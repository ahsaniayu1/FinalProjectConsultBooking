using System;
using Consult.BL.DTO;
using Consult.BO.Models;
using Consult.DAL;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Consult.BL
{
    public class CarBL : ICarBL
    {
        private readonly ICar _carDAL;
        public CarBL(ICar carDAL)
        {
            _carDAL = carDAL;
        }

        public CarDTO GetById(int id)
        {
            var car = _carDAL.GetById(id);
            if (car == null)
            {
                throw new ArgumentException($"Car with id {id} not found.");
            }
            return new CarDTO
            {
                CarId = car.CarId,
                Model = car.Model,
                Color = car.Color,
                Type = car.Type,
                Year = (int)car.Year,
                BasePrice = (double?)car.BasePrice
            };
        }

        public IEnumerable<CarDTO> GetCars()
        {
            var carDtos = new List<CarDTO>();
            var cars = _carDAL.GetAll();
            foreach (var car in cars)
            {
                carDtos.Add(new CarDTO
                {
                    CarId = car.CarId,
                    Model = car.Model,
                    Type = car.Type,
                    Color = car.Color,
                    Year = (int)car.Year,
                    BasePrice = (double?)car.BasePrice
                });
            }
            return carDtos;
        }

        public IEnumerable<CarDTO> GetCarsBySearch(string searchTerm)
        {
            var carDtos = new List<CarDTO>();
            var cars = _carDAL.GetByModel(searchTerm);
            foreach (var car in cars)
            {
                carDtos.Add(new CarDTO
                {
                    CarId = car.CarId,
                    Model = car.Model,
                    Type = car.Type,
                    Color = car.Color,
                    Year = (int)car.Year,
                    BasePrice = (double?)car.BasePrice
                });
            }
            return carDtos;
        }
    }
}
