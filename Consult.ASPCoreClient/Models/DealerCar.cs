using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Consult.ASPCoreClient.Models
{
    public class DealerCar
    {
        public int DealerCarId { get; set; }
        public int? DealerId { get; set; }

        public int? CarId { get; set; }

        public string Model { get; set; }

        public string Type { get; set; }
        public Car Car { get; set; }
        public Dealer Dealer { get; set; }

    }
}