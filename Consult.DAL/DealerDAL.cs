using Consult.BO.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Consult.DAL;
public class DealerDAL : IDealer
{
    private readonly AutomotiveConsultContext _context;
    public DealerDAL(AutomotiveConsultContext context)
    {
        _context = context;
    }

    public Dealer Create(Dealer item)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Dealer> GetAll()
    {
        var results = _context.Dealers.OrderBy(d => d.DealerName).ToList();
        return results;
    }

    public Dealer GetById(int id)
    {
        var result = _context.Dealers
            .FirstOrDefault(d => d.DealerId == id);
        if (result == null)
        {
            throw new KeyNotFoundException($"Dealer with ID {id} not found.");
        }
        return result;
    }

    public Dealer Update(Dealer item)
    {
        throw new NotImplementedException();
    }
}

