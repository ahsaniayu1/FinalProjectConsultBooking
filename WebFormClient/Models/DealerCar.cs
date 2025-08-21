using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFormClient.Models
{
    public class DealerCar
    {
        public int? DealerId { get; set; }

        public int? CarId { get; set; }

        public int? Stock { get; set; }

        public decimal? Tax { get; set; }

        public string Model { get; set; }

        public string Type { get; set; }

    }
}