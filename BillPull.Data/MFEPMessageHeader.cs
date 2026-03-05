namespace BillPull.Data
{
    public class MFEPMessageHeader
    {
        
        public Guid Id { get; set; }

        public DateTime TmStmp { get; set; }

        public string? GuidId { get; set; }

        public string? TrsInf { get; set; }

        public int SdrCode { get; set; }

        public int RcvCode { get; set; }

        public string? ResTyp { get; set; }

        public Guid ResultId { get; set; }
        public Result Result { get; set; }

        public Guid MFEPResponseId { get; set; }

        public MfepBillPullResponse MFEPResponse { get; set; }
    }
}