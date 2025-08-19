using System;


namespace Consult.BL.DTO
{
    public class SalesPersonDTO
    {
        public int SalesPersonId { get; set; }

        public int? DealerId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public DealerDTO Dealer { get; set; } = null!;
    }
}
