using System;


namespace Consult.BL.DTO
{
    public class ConsultHistoryUpdateDTO
    {
        public int ConsultId { get; set; }
        public int? SalesPersonId { get; set; }

        public int? CarId { get; set; }
        public int? DealerCarId { get; set; }

        public DateTime? ConsultDate { get; set; }

        public string Notes { get; set; }

        public int? GuestId { get; set; }

        public string Status { get; set; }
    }
}
