using System;
using Consult.BO.Models;
using Microsoft.EntityFrameworkCore;


namespace Consult.DAL;

public class SalesPersonDAL : ISalesPerson
{
    private readonly AutomotiveConsultContext _context;
    public SalesPersonDAL(AutomotiveConsultContext context)
    {
        _context = context;
    }

    public SalesPerson Create(SalesPerson item)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<SalesPerson> GetAll()
    {
        var results = _context.SalesPersons.OrderBy(sp => sp.FullName).ToList();
        return results;
    }
    public SalesPerson GetById(int id)
    {
        var result = _context.SalesPersons
            .FirstOrDefault(sp => sp.SalesPersonId == id);
        if (result == null)
        {
            throw new KeyNotFoundException($"SalesPerson with ID {id} not found.");
        }
        return result;
    }

    public SalesPerson Update(SalesPerson item)
    {
        throw new NotImplementedException();
    }

    public SalesPerson GetByDealerId(int dealerId)
    {
        return _context.SalesPersons.FirstOrDefault(sp => sp.DealerId == dealerId);
    }
}
