using System;
using Consult.BO.Models;

namespace Consult.DAL;

public interface IConsultHistory : ICrud<ConsultHistory>
{
    IEnumerable<ConsultHistory> GetByConsultDate(DateTime consultDate);
    IEnumerable<ConsultHistory> GetByGuestId(int guestId);
    IEnumerable<ConsultHistory> GetBySalesPersonId(int salesPersonId);
    IEnumerable<ConsultHistory> GetByStatus(string status);
}
