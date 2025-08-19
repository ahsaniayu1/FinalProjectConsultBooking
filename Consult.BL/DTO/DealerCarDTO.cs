using System;


namespace Consult.BL.DTO;

public class DealerCarDTO
{
    public int? DealerId { get; set; }

    public int? CarId { get; set; }

    public int? Stock { get; set; }

    public decimal? Tax { get; set; }

    public CarDTO Car { get; set; } = null!;

    public DealerDTO Dealer { get; set; } = null!;
}
