using System;
using Consult.BL.DTO;

namespace Consult.BL;
public interface IConsultHistoryBL
{
    IEnumerable<ConsultHistoryDTO> GetConsultHistories();
    ConsultHistoryDTO GetConsultHistoryById(int id);
    ConsultHistoryDTO AddConsultHistory(ConsultHistoryInsertDTO consultHistoryInsert);
    ConsultHistoryDTO UpdateConsultHistory(ConsultHistoryDTO consultHistory);
    void DeleteConsultHistory(int id);
}

