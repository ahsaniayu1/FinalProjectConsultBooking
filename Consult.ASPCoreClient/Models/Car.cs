using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Consult.ASPCoreClient.Models
{
    public class Car
    {
        public int CarId { get; set; }

        public string Model { get; set; }

        public string Type { get; set; }

        public string Color { get; set; }

        public int? Year { get; set; }

        public decimal? BasePrice { get; set; }

    }
}