using System;

namespace Consult.BL.DTO;

public class CarDTO
{
    public int CarId { get; set; }

    public string Model { get; set; }

    public string Type { get; set; }

    public string Color { get; set; }
    public int Year { get; set; }
    public int? Stock { get; set; }

    public double? BasePrice { get; set; }
}