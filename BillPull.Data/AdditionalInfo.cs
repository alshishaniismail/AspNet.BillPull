
namespace BillPull.Data
{
    public class AdditionalInfo
    {
        
        public Guid Id { get; set; }

        public string FreeText { get; set; }

        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }



        public Guid BillRecId { get; set; }
        public BillRec BillRec { get; set; }

    
    }
}