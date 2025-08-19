using System;


namespace Consult.BL.DTO
{
    public class ConsultHistoryInsertDTO
    {
        public int DealerId { get; set; }
        public int CarId { get; set; }
        public DateTime ConsultDate { get; set; }
    }

}
