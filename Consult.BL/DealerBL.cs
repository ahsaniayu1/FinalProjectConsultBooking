using AutoMapper;
using Consult.BL.DTO;
using Consult.DAL;
using Consult.BO.Models;
using System;

namespace Consult.BL;

public class DealerBL : IDealerBL
{
    private readonly IMapper _mapper;
    private readonly IDealer _dealerDAL;
    public DealerBL(IMapper mapper, IDealer dealerDAL)
    {
        _mapper = mapper;
        _dealerDAL = dealerDAL;
    }

    public DealerDTO GetById(int id)
    {
        var dealer = _dealerDAL.GetById(id);
        if (dealer == null)
        {
            throw new ArgumentException($"Dealer with ID {id} not found.");
        }
        var dealerDto = _mapper.Map<DealerDTO>(dealer);
        return dealerDto;
    }

    public IEnumerable<DealerDTO> GetDealers()
    {
        var dealers = _dealerDAL.GetAll();
        var dealerDtos = _mapper.Map<IEnumerable<DealerDTO>>(dealers);
        if (dealerDtos == null)
        {
            throw new ArgumentException("No dealers found.");
        }
        return dealerDtos;
    }
}
