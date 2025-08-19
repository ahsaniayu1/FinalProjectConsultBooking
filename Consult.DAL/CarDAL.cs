using System;
using Microsoft.EntityFrameworkCore;
using Consult.BO.Models;

namespace Consult.DAL
{
    public class CarDAL : ICar
    {
        private readonly AutomotiveConsultContext _context;
        public CarDAL(AutomotiveConsultContext context)
        {
            _context = context;
        }

        public Car Create(Car item)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Car> GetAll()
        {
            //var cars = _context.Car.OrderByDescending(c => c.Model).ThenByDescending(c => c.Color).ToList();
            var cars = from c in _context.Cars
                       orderby c.Model descending, c.Color descending
                       select c;

            return cars;
        }

        public Car GetById(int id)
        {
            var result = _context.Cars.Where(c => c.CarId == id).FirstOrDefault();
            if (result == null)
            {
                throw new Exception("Car not found");
            }
            return result;
        }

        public IEnumerable<Car> GetByModel(string model)
        {
            var results = _context.Cars.Where(c => c.Model.Contains(model)
            || c.Color.Contains(model) || c.Type.Contains(model)).ToList();
            if (results == null || !results.Any())
            {
                throw new Exception("No cars found with the specified model");
            }
            return results;
        }

        public Car Update(Car item)
        {
            throw new NotImplementedException();
        }
    }
}
