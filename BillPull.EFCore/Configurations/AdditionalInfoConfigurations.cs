using BillPull.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillPull.EFCore.Configurations
{
    public class AdditionalInfoConfigurations : IEntityTypeConfiguration<AdditionalInfo>
    {
        public void Configure(EntityTypeBuilder<AdditionalInfo> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FreeText)
                .HasMaxLength(50);

            builder.HasOne(x => x.Customer)
                .WithMany(x => x.AdditionalInfos)
                .HasForeignKey(x => x.CustomerId);
        }
    }
}
