
namespace BillPull.Api.DTOs.MFEP
{
    public class MfepBillPullRequest
    {
        public MFEPRequest MFEP { get; set; } = new();
    }

    public class MFEPRequest
    {
        public MsgHeader MsgHeader { get; set; } = new();
        public MsgBody MsgBody { get; set; } = new();
    }

    public class MsgHeader
    {
        public DateTime TmStmp { get; set; }
        public string GUID { get; set; } = default!;
        public int SdrCode { get; set; }
        public int RcvCode { get; set; }
    }

    public class MsgBody
    {
        public AcctInfoDto AcctInfo { get; set; } = new();
    }
    public class AcctInfoDto
    {
        public string BillingNo { get; set; } = default!;
        public string BillNo { get; set; } = default!;
    }
}
