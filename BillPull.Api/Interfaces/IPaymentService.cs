using BillPull.Api.DTOs.Contracts;

namespace BillPull.Api.Interfaces
{
    public class IPaymentService
    {
        Task<bool> PayAsync(PaymentRequestDto request);
    }
}
