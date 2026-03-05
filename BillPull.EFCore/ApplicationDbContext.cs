using BillPull.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BillPull.EFCore
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<AcctInfo> AcctInfos => Set<AcctInfo>();
        public DbSet<AdditionalInfo> AdditionalInfos => Set<AdditionalInfo>();


        public DbSet<BillRec> BillRecs => Set<BillRec>();

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<MFEPMessageBody> MFEPMessageBodies => Set<MFEPMessageBody>();
        public DbSet<MFEPMessageHeader> MFEPMessageHeaders => Set<MFEPMessageHeader>();
        public DbSet<MfepBillPullResponse> MFEPResponses => Set<MfepBillPullResponse>();

        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<PmtConst> PmtConsts => Set<PmtConst>();
        public DbSet<Result> Results => Set<Result>();


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}