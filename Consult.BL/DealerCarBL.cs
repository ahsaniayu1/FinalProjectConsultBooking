using AutoMapper;
using System;
using Consult.BL.DTO;
using Consult.DAL;

namespace Consult.BL
{
    public class DealerCarBL : IDealerCarBL
    {
        private readonly IDealerCar _dealerCarDAL;
        private readonly IMapper _mapper;

        public DealerCarBL(IDealerCar dealerCarDAL, IMapper mapper)
        {
            _dealerCarDAL = dealerCarDAL;
            _mapper = mapper;
        }

        public IEnumerable<DealerCarDTO> GetAllDealerCars()
        {
            var dealerCars = _dealerCarDAL.GetAll();
            var dealerCarDTOs = _mapper.Map<IEnumerable<DealerCarDTO>>(dealerCars);
            return dealerCarDTOs;
        }

        public DealerCarDTO GetDealerCarById(int id)
        {
            var dealerCar = _dealerCarDAL.GetById(id);
            if (dealerCar == null)
            {
                throw new ArgumentException($"DealerCar with ID {id} not found.");
            }
            var dealerCarDTO = _mapper.Map<DealerCarDTO>(dealerCar);
            return dealerCarDTO;
        }

        public IEnumerable<DealerCarDTO> GetDealerCarsByDealerId(int dealerId)
        {
            var dealerCars = _dealerCarDAL.GetAll().Where(dc => dc.DealerId == dealerId);
            var dealerCarDTOs = _mapper.Map<IEnumerable<DealerCarDTO>>(dealerCars);
            return dealerCarDTOs;
        }
    }
}
