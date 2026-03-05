using AutoMapper;
using BillPull.Api.DTOs.MFEP;
using BillPull.Api.Interfaces;
using BillPull.Data;
using BillPull.EFCore;
using Microsoft.EntityFrameworkCore;

namespace BillPull.Api.Services
{

    public class BillPullService : IBillPullService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public BillPullService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<MfepBillPullResponse?> GetBillAsync(string billingNo, string billNo)
        {
            var bill = await _context.BillRecs
                .Include(x => x.AcctInfo)
                .Include(x => x.AdditionalInfo)
                    .ThenInclude(x => x.Customer)
                .FirstOrDefaultAsync(x =>
                    x.AcctInfo.BillingNo == billingNo ||
                    x.AcctInfo.BillNo == billNo);

            if (bill == null)
                return null;

            var dto = _mapper.Map<BillRecDto>(bill);

            return new MfepBillPullResponse
            {
                MFEP = MFEPResponseDto
                    {
                    MsgHeader = new MsgHeaderDto
                    {
                        GUID = Guid.NewGuid().ToString(),
                        TmStmp = DateTime.UtcNow
                    },
                    MsgBody = new MsgBodyDto
                    {
                        RecCount = 1,
                        BillRec = new List<BillRecDto> { dto }
                    }
                }
            };
        }
    }

}
