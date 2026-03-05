namespace BillPull.Data
{
    public class PmtConst
    {
        
        public Guid Id { get; set; } 

        public bool AllowPart { get; set; }

        public decimal Upper { get; set; }

        public decimal Lower { get; set; }

        public Guid BillRecId { get; set; }

        public BillRec BillRec { get; set; }

    }
}