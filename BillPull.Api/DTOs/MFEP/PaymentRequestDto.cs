namespace BillPull.Api.DTOs.MFEP
{
    public class PaymentRequestDto
    {
        public string BillingNo { get; set; } = default!;
        public string BillNo { get; set; } = default!;
        public decimal Amount { get; set; }
    }
}