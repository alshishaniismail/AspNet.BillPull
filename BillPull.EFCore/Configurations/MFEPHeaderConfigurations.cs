using BillPull.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillPull.EFCore.Configurations
{
    public class MFEPHeaderConfiguration : IEntityTypeConfiguration<MFEPMessageHeader>
    {
        public void Configure(EntityTypeBuilder<MFEPMessageHeader> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.MFEPResponse)
                .WithOne(x => x.MsgHeader)
                .HasForeignKey<MFEPMessageHeader>(x => x.MFEPResponseId);

            builder.HasOne(x => x.Result)
                .WithMany()
                .HasForeignKey(x => x.ResultId);
        }
    }
}
