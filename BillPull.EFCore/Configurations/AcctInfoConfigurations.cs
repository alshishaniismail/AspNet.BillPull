using BillPull.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillPull.EFCore.Configurations
{
    public class AcctInfoConfigurations : IEntityTypeConfiguration<AcctInfo>
    {
        public void Configure(EntityTypeBuilder<AcctInfo> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.BillingNo)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.BillNo)
                .HasMaxLength(100)
                .IsRequired();
        }
    }
}