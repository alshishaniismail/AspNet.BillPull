
namespace BillPull.Api.DTOs.MFEP
{
    public class MfepBillPullResponse
    {
        public MFEPResponseDto MFEP { get; set; } = new();

    }

    public class MFEPResponseDto
    {
        public MsgHeaderDto MsgHeader { get; set; } = new();
        public MsgBodyDto MsgBody { get; set; } = new();
    }

    public class MsgHeaderDto
    {
        public DateTime TmStmp { get; set; }
        public string GUID { get; set; } = default!;
    }

    public class MsgBodyDto
    {
        public int RecCount { get; set; }
        public List<BillRecDto> BillRec { get; set; } = new();
    }

    public class BillRecDto
    {
        public string ServiceType { get; set; } = default!;
        public decimal DueAmount { get; set; }
        public string BillType { get; set; } = default!;
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }

        public AcctInfoDto AcctInfo { get; set; } = new();
        public AdditionalInfoDto AdditionalInfo { get; set; } = new();
    }

    public class AdditionalInfoDto
    {
        public string CustName { get; set; } = default!;
    }
}
