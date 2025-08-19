using Consult.BO.Models;
using Microsoft.EntityFrameworkCore;

namespace Consult.DAL
{
    public class DealerCarDAL : IDealerCar
    {
        private readonly AutomotiveConsultContext _context;
        public DealerCarDAL(AutomotiveConsultContext context)
        {
            _context = context;
        }

        public IEnumerable<DealerCar> GetAll()
        {
            var results = _context.DealerCars.Include(c => c.Car).Include(d => d.Dealer).AsNoTracking()
                                              .ToList();

            return results;
        }

        public DealerCar GetById(int id)
        {
            var result = _context.DealerCars.Include(c => c.Car).Include(d => d.Dealer)
                                        .FirstOrDefault(dc => dc.DealerCarId == id);

            if (result == null)
                throw new Exception($"DealerCar with ID {id} not found.");

            return result;
        }
        public DealerCar Create(DealerCar item)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public DealerCar Update(DealerCar item)
        {
            throw new NotImplementedException();
        }
    }
}
