using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Consult.ASPCoreClient.Models
{
    public class ConsultHistory
    {
        public int ConsultId { get; set; }
        public int SalesPersonId { get; set; }
        public int? GuestId { get; set; }
        public DateTime? ConsultDate { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; } = "Booked";
        public string BookingCode { get; set; }

        // Flat properties that API sends directly
        public string GuestName { get; set; }
        public string SalesPersonName { get; set; }
        public string DealerName { get; set; }
        public string CarModel { get; set; }

        // You can keep these if you want, but API doesn't return nested objects fully
        public Guest Guest { get; set; }
        public SalesPerson SalesPerson { get; set; }
        public DealerCar DealerCar { get; set; }
        public Car Car { get; set; }
    }


}