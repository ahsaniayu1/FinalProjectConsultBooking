using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Consult.ASPCoreClient.Models
{
    public class ConsultHistoryInsert
    {
        public int? SalesPersonId { get; set; }
        public int? CarId { get; set; }
        public int? DealerCarId { get; set; }
        public DateTime? ConsultDate { get; set; }
        public int? GuestId { get; set; }
        public string Status { get; set; } = "Booked"; // Default status is "Booked"


    }
}