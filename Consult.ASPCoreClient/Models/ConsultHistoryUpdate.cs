namespace Consult.ASPCoreClient.Models
{
    public class ConsultHistoryUpdate
    {
        public int ConsultId { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

        // Display-only props
        public string GuestName { get; set; }
        public string DealerName { get; set; }
        public string SalesPersonName { get; set; }
        public string CarModel { get; set; }
        public DateTime? ConsultDate { get; set; }
        public string BookingCode { get; set; }
    }


}
