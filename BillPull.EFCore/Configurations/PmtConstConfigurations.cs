using BillPull.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillPull.EFCore.Configurations
{
    public class PmtConstConfiguration : IEntityTypeConfiguration<PmtConst>
    {
        public void Configure(EntityTypeBuilder<PmtConst> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Upper)
                .HasPrecision(18, 2);

            builder.Property(x => x.Lower)
                .HasPrecision(18, 2);
        }
    }
}
