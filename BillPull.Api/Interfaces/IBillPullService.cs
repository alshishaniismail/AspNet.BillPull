
namespace BillPull.Api.Interfaces
{
    public interface IBillPullService
    {
        Task<MfepBillPullResponse?> GetBillAsync(string billingNo, string billNo);

    }
}
