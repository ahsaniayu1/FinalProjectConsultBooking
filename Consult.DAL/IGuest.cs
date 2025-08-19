using System;
using Consult.BO.Models;

namespace Consult.DAL;

public interface IGuest : ICrud<Guest>
{
    IEnumerable<Guest> GetByName(string name);
}