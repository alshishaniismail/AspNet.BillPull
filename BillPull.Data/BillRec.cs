
using BillPull.Utilities;

namespace BillPull.Data
{
    public class BillRec
    {
        
        public Guid Id { get; set; }

        public ServiceType ServiceType { get; set; }
        public decimal DueAmount { get; set; }


        public BillType BillType { get; set; }
        public DateTime IssueDate { get; set; }


        public BillStatus BillStatus { get; set; }
        public DateTime DueDate { get; set; }

        public Guid MsgBodyId { get; set; }
        public MFEPMessageBody MsgBody { get; set; }


        public PmtConst PmtConst { get; set; }
        public Result Result { get; set; }
        public AcctInfo AcctInfo { get; set; }
        public AdditionalInfo AdditionalInfo { get; set; }
        // Internal Payments
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}