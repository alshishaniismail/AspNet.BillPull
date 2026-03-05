using BillPull.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillPull.EFCore.Configurations
{
    public class MFEPResponseConfiguration : IEntityTypeConfiguration<MfepBillPullResponse>
    {
        public void Configure(EntityTypeBuilder<MfepBillPullResponse> builder)
        {
            builder.HasKey(x => x.Id);
        }
    }
}
