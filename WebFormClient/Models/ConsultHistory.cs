using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFormClient.Models
{
    public class ConsultHistory
    {
        public int ConsultId { get; set; }

        public int? GuestId { get; set; }

        public int? SalesPersonId { get; set; }

        public int? CarId { get; set; }
        public int DealerCarId { get; set; }

        public DateTime? ConsultDate { get; set; }

        public string Notes { get; set; }
        public string BookingCode { get; set; }
        public string Status { get; set; } = "Booked";

    }
}