using BillPull.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillPull.EFCore.Configurations
{
    public class BillRecConfigurations : IEntityTypeConfiguration<BillRec>
    
    {
        public void Configure(EntityTypeBuilder<BillRec> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.DueAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.ServiceType)
                .HasConversion<int>();

            builder.Property(x => x.BillType)
                .HasConversion<int>();

            builder.Property(x => x.BillStatus)
                .HasConversion<int>();

            builder.HasOne(x => x.MsgBody)
                .WithMany(x => x.BillRecs)
                .HasForeignKey(x => x.MsgBodyId);

            builder.HasOne(x => x.AcctInfo)
                .WithOne(x => x.BillRec)
                .HasForeignKey<AcctInfo>(x => x.BillRecId);

            builder.HasOne(x => x.AdditionalInfo)
                .WithOne(x => x.BillRec)
                .HasForeignKey<AdditionalInfo>(x => x.BillRecId);

            builder.HasOne(x => x.PmtConst)
                .WithOne(x => x.BillRec)
                .HasForeignKey<PmtConst>(x => x.BillRecId);

            builder.HasOne(x => x.Result)
                .WithOne(x => x.BillRec)
                .HasForeignKey<Result>(x => x.BillRecId);

            builder.HasMany(x => x.Payments)
                .WithOne()
                .HasForeignKey(p => p.BillId);
        }
    }
}
