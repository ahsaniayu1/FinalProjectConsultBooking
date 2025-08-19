using AutoMapper;
using System;
using Consult.BL.DTO;
using Consult.BO.Models;
using Consult.DAL;

namespace Consult.BL
{
    public class DealerCarBL : IDealerCarBL
    {
        private readonly IDealerCar _dealerCaDAL;
        private readonly IMapper _mapper;

        public DealerCarBL(IDealerCar dealerCarDAL, IMapper mapper)
        {
            _dealerCaDAL = dealerCarDAL;
            _mapper = mapper;
        }

        public IEnumerable<DealerCarDTO> GetAllDealerCars()
        {
            var dealerCars = _dealerCaDAL.GetAll();
            var dealerCarDTOs = _mapper.Map<IEnumerable<DealerCarDTO>>(dealerCars);
            return dealerCarDTOs;
        }

        public DealerCarDTO GetDealerCarById(int id)
        {
            var dealerCar = _dealerCaDAL.GetById(id);
            if (dealerCar == null)
            {
                throw new ArgumentException($"DealerCar with ID {id} not found.");
            }
            var dealerCarDTO = _mapper.Map<DealerCarDTO>(dealerCar);
            return dealerCarDTO;
        }
    }
}
