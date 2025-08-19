using Consult.BO.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Consult.DAL;
public class GuestDAL : IGuest
{
    private readonly AutomotiveConsultContext _context;
    public GuestDAL(AutomotiveConsultContext context)
    {
        _context = context;
    }

    public Guest Create(Guest item)
    {
        try
        {
            _context.Guests.Add(item);
            _context.SaveChanges();
            return item;
        }
        catch (Exception ex)
        {
            throw new Exception("Error: " + ex.Message);
        }
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Guest> GetAll()
    {
        var results = _context.Guests.OrderBy(g => g.FullName).ToList();
        return results;
    }
    public Guest GetById(int id)
    {
        var result = _context.Guests
            .FirstOrDefault(g => g.GuestId == id);
        if (result == null)
        {
            throw new KeyNotFoundException($"Guest with ID {id} not found.");
        }
        return result;
    }
    public IEnumerable<Guest> GetByName(string name)
    {
        var results = _context.Guests
            .Where(g => g.FullName.Contains(name)
                     || g.Email.Contains(name)
                     || g.Phone.Contains(name)
                     || g.Address.Contains(name))
            .ToList();

        if (results == null || !results.Any())
        {
            throw new Exception("No guests found with the specified name.");
        }

        return results;
    }

    public Guest Update(Guest item)
    {
        throw new NotImplementedException();
    }
}

