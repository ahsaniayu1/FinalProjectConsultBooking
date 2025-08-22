using System;
using Consult.BL.DTO;

namespace Consult.BL;
public interface IConsultHistoryBL
{
    IEnumerable<ConsultHistoryDTO> GetConsultHistories();
    ConsultHistoryDTO GetById(int id);
    IEnumerable<ConsultHistoryDTO> GetConsultHistoryByGuestId(int guestId);
    ConsultHistoryDTO AddConsultHistory(ConsultHistoryInsertDTO consultHistoryInsert);
    //ConsultHistoryDTO UpdateConsultHistory(ConsultHistoryUpdateDTO consultHistoryUpdate);
    ConsultHistoryDTO UpdateConsultHistory(int id, string notes, string status);
    void DeleteConsultHistory(int id);
    object GetByBookingCode(string code);
}

