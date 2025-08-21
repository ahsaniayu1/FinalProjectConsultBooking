using System;


namespace Consult.BL.DTO;

public class DealerCarDTO
{
    public int? DealerId { get; set; }

    public int? CarId { get; set; }

    public int? Stock { get; set; }

    public decimal? Tax { get; set; }

    public string? Model { get; set; }
    
    public string Type { get; set; }

    public CarDTO Car { get; set; }

    public DealerDTO Dealer { get; set; }
}
