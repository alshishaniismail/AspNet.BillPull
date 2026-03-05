using BillPull.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillPull.EFCore.Configurations
{
    public class ResultConfiguration : IEntityTypeConfiguration<Result>
    {
        public void Configure(EntityTypeBuilder<Result> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Severity)
                .HasConversion<int>();

            builder.Property(x => x.ErrorDesc)
                .HasMaxLength(250);
        }
    }
}
