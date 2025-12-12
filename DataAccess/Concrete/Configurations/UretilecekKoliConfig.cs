using Entities.Concrete.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Concrete.Configurations;

public class UretilecekKoliConfig: IEntityTypeConfiguration<UretilecekKoli>
{
    public void Configure(EntityTypeBuilder<UretilecekKoli> builder)
    {
        builder
            .HasNoKey()
            .ToView("_URETILECEK_KOLI");

        builder.Property(e => e.Ciid).HasColumnName("CIID");
        builder.Property(e => e.Did).HasColumnName("DID");
        builder.Property(e => e.Value).HasColumnName("VALUE");
    }
}