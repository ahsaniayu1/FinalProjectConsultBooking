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

        public DateTime? ConsultDate { get; set; }

        public string Notes { get; set; }

        public int? GuestId { get; set; }

        public string Status { get; set; }
        public SalesPersonDTO SalesPerson { get; set; } = null!;
        public CarDTO Car { get; set; } = null!;
        public GuestDTO Guest { get; set; } = null!;
    }
}
