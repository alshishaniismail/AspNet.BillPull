using BillPull.Api.DTOs.Contracts;
using BillPull.Api.Interfaces;
using BillPull.Data;
using BillPull.EFCore;
using BillPull.Utilities;
using Microsoft.EntityFrameworkCore;

namespace BillPull.Api.Interfaces
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;

        public PaymentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> PayAsync(PaymentRequestDto request)
        {
            var bill = await _context.BillRecs
                .Include(x => x.AcctInfo)
                .FirstOrDefaultAsync(x =>
                    x.AcctInfo.BillingNo == request.BillingNo ||
                    x.AcctInfo.BillNo == request.BillNo);

            if (bill == null)
                return false;

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                BillId = bill.Id,
                CustomerId = Guid.Empty,
                Amount = request.Amount,
                PaidAt = DateTime.UtcNow,
                ServiceType = bill.ServiceType,
                PaymentStatus = PaymentStatus.paid
            };

            _context.Payments.Add(payment);

            bill.BillStatus = BillStatus.BillPaid;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
