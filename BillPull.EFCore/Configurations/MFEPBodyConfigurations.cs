using BillPull.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillPull.EFCore.Configurations
{
    public class MFEPBodyConfiguration : IEntityTypeConfiguration<MFEPMessageBody>
    {
        public void Configure(EntityTypeBuilder<MFEPMessageBody> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.MFEPResponse)
                .WithOne(x => x.MsgBody)
                .HasForeignKey<MFEPMessageBody>(x => x.MFEPResponseId);
        }
    }
}
