
using BillPull.Utilities;

namespace BillPull.Data
{
    public class Result
    {
        
        public Guid Id { get; set; }

        public string? ErrorDesc { get; set; }

        public Severity Severity { get; set; }

        public int ErrorCode { get; set; }

        public Guid BillRecId { get; set; }

        public BillRec BillRec { get; set; }
    }
}