using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consult.BL.DTO
{
    public class ConsultHistoryDTO
    {
        public int ConsultId { get; set; }

        public int? SalesPersonId { get; set; }

        public int? CarId { get; set; }
        public int? DealerCarId { get; set; }
        public DateTime? ConsultDate { get; set; }

        public string Notes { get; set; }

        public int? GuestId { get; set; }

        public string Status { get; set; }
        public string GuestName { get; set; }
        public string? CarModel { get; set; }
        public string SalesPersonName { get; set; }
        public string? DealerName { get; set; }
        public string BookingCode { get; set; }

        public SalesPersonDTO SalesPerson { get; set; }
        public CarDTO Car { get; set; }
        public GuestDTO Guest { get; set; }
    }
}
