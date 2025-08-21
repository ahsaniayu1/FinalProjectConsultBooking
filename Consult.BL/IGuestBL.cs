using Consult.BL.DTO;
using Consult.BO.Models;
using System;

namespace Consult.BL
{
    public interface IGuestBL
    {
        IEnumerable<GuestDTO> GetGuests();
        GuestDTO GetById(int id);
        GuestDTO AddGuest(GuestInsertDTO guestInsertDto);
        IEnumerable<GuestDTO> GetByName(string name);
    }
}
