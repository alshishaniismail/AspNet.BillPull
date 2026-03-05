namespace BillPull.Data
{
    public class MfepBillPullResponse
    {
        
        public Guid Id { get; set; }

        public MFEPMessageHeader? MsgHeader { get; set; }

        public MFEPMessageBody? MsgBody { get; set; }
    }
}