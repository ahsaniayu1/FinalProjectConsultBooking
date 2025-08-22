namespace Consult.ASPCoreClient.Models
{
    public class SalesPerson
    {
        public int SalesPersonId { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
        public Dealer Dealer { get; set; }
    }
}
