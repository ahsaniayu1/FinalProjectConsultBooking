using Consult.BL.DTO;
using Consult.BO.Models;
using System;

namespace Consult.BL
{
    public interface IGuestBL
    {
        IEnumerable<GuestDTO> GetGuests();
        GuestDTO GetById(int id);
        IEnumerable<GuestDTO> GetByName(string name);
    }
}
