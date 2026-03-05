namespace BillPull.Data
{
    public class AcctInfo
    {
        public Guid Id { get; set; }

        public string BillingNo { get; set; }

        public string BillNo { get; set; }

        public Guid BillRecId { get; set; }
        public BillRec BillRec { get; set; }
    }
}