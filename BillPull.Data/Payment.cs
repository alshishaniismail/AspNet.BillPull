using BillPull.Utilities;

namespace BillPull.Data
{
    public class Payment
    {
        
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = default!;

        public Guid BillId { get; set; }



        public ServiceType ServiceType { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaidAt { get; set; }

        public PaymentStatus PaymentStatus { get; set; }


    }
}