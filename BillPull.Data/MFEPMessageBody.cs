namespace BillPull.Data
{
    public class MFEPMessageBody
    {
        
        public Guid Id { get; set; }

        public int RecCount { get; set; }

        public Guid MFEPResponseId { get; set; }
        public MfepBillPullResponse MFEPResponse { get; set; }


        public Guid MFEPRequestId { get; set; }
        public MFEPRequest MFEPRequest { get; set; }

        public List<BillRec> BillRecs { get; set; }
    }
}