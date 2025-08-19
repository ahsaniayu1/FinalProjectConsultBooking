using AutoMapper;
using System;
using Consult.BL.DTO;
using Consult.DAL;
using Consult.BO.Models;

namespace Consult.BL
{
    public class SalesPersonBL : ISalesPersonBL
    {
        private readonly ISalesPerson _salesPersonDAL;
        private readonly IMapper _mapper;

        public SalesPersonDTO GetSalesPersonById(int id)
        {
            var salesPerson = _salesPersonDAL.GetById(id);
            if (salesPerson == null)
            {
                throw new ArgumentException($"Sales Person with ID {id} not found.");
            }
            var salesPersonDTO = _mapper.Map<SalesPersonDTO>(salesPerson);
            return salesPersonDTO;
        }

        public IEnumerable<SalesPersonDTO> GetSalesPersons()
        {
            var salesPersons = _salesPersonDAL.GetAll();
            var salesPersonsDTO = _mapper.Map<IEnumerable<SalesPersonDTO>>(salesPersons);
            return salesPersonsDTO;
        }
    }
}
