using AutoMapper;
using Consult.BL.DTO;
using Consult.BO;
using Consult.BO.Models;
using Consult.DAL;
using System;

namespace Consult.BL;
public class GuestBL : IGuestBL
{
    private readonly IMapper _mapper;
    private readonly IGuest _guestDAL;
    public GuestBL(IMapper mapper, IGuest guestDAL)
    {
        _mapper = mapper;
        _guestDAL = guestDAL;
    }

    public GuestDTO AddGuest(GuestInsertDTO guestInsertDto)
    {
        try
        {
            var newGuest = _mapper.Map<Guest>(guestInsertDto);
            _guestDAL.Create(newGuest);
            var result = _mapper.Map<GuestDTO>(newGuest);
            return result;
        }
        catch (Exception ex)
        {
            // Log the exception (not shown here)
            throw new ArgumentException($"An error occurred while adding the guest. {ex.Message}", ex);
        }
    }

    public GuestDTO GetById(int id)
    {
        var guest = _guestDAL.GetById(id);
        if (guest == null)
        {
            throw new KeyNotFoundException($"Guest with ID {id} not found.");
        }
        var guestDTO = _mapper.Map<GuestDTO>(guest);
        return guestDTO;
    }

    public IEnumerable<GuestDTO> GetByName(string name)
    {
        var guests = _guestDAL.GetByName(name);
        var guestDtos = _mapper.Map<IEnumerable<GuestDTO>>(guests);
        if (guestDtos == null || !guestDtos.Any())
        {
            throw new Exception("No guests found with the specified name.");
        }
        return guestDtos;  // This is the required return
    }


    public IEnumerable<GuestDTO> GetGuests()
    {
        var guests = _guestDAL.GetAll();
        var guestDtos = _mapper.Map<IEnumerable<GuestDTO>>(guests);
        if (guestDtos == null || !guestDtos.Any())
        {
            throw new Exception("No guests found.");
        }
        return guestDtos;
    }
}