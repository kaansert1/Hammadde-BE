using Entities.Concrete.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Concrete.Configurations;

public class RpUretimSeriConfig: IEntityTypeConfiguration<RpUretimSeri>
{
    public void Configure(EntityTypeBuilder<RpUretimSeri> builder)
    {
        builder.ToTable("_RP_URETIM_SERI");

        builder.HasIndex(e => e.SeriNo, "UQ___RP_URET__C9285C883A46FB6E").IsUnique();

        builder.Property(e => e.Id).HasColumnName("ID");
        builder.Property(e => e.Adet).HasColumnType("decimal(10, 2)").HasColumnName("ADET");
        builder.Property(e => e.BAgirlik).HasColumnType("decimal(10, 2)").HasColumnName("B_AGIRLIK");
        builder.Property(e => e.Brut).HasColumnType("decimal(10, 2)").HasColumnName("BRUT");
        builder.Property(e => e.Ciid).HasMaxLength(10).HasColumnName("CIID");
        builder.Property(e => e.Created).HasColumnType("datetime").HasColumnName("CREATED");
        builder.Property(e => e.Dara).HasColumnType("decimal(10, 2)").HasColumnName("DARA");
        builder.Property(e => e.EskiId).HasColumnName("ESKI_ID");
        builder.Property(e => e.HataliLot).HasMaxLength(25).IsUnicode(false).HasColumnName("HATALI_LOT");
        builder.Property(e => e.IsemriNo).IsRequired().HasMaxLength(15).HasColumnName("ISEMRI_NO");
        builder.Property(e => e.LotNo).HasMaxLength(50).HasColumnName("LOT_NO");
        builder.Property(e => e.MakId).HasColumnName("MAK_ID");
        builder.Property(e => e.Net).HasColumnType("decimal(10, 2)").HasColumnName("NET");
        builder.Property(e => e.PersonelId).HasColumnName("PERSONEL_ID");
        builder.Property(e => e.SeriNo).IsRequired().HasMaxLength(50).HasColumnName("SERI_NO");
        builder.Property(e => e.SipNo).HasMaxLength(15).HasColumnName("SIP_NO");
        builder.Property(e => e.Siralama).HasDefaultValueSql("((0))").HasColumnName("SIRALAMA");
        builder.Property(e => e.StokKodu).IsRequired().HasMaxLength(35).HasColumnName("STOK_KODU");
        builder.Property(e => e.SuskHata).HasDefaultValueSql("((0))").HasColumnName("SUSK_HATA");
        builder.Property(e => e.SuskHataMsg).HasMaxLength(200).HasColumnName("SUSK_HATA_MSG");
        builder.Property(e => e.SuskNo).HasMaxLength(15).HasColumnName("SUSK_NO");
        builder.Property(e => e.Tarih)
            .HasDefaultValueSql("(getdate())")
            .HasColumnType("datetime")
            .HasColumnName("TARIH");
        builder.Property(e => e.Terazi).HasMaxLength(50).HasColumnName("TERAZI");
        builder.Property(e => e.UretTip).HasColumnName("URET_TIP");
        builder.Property(e => e.Uretildi).HasColumnName("URETILDI");
        builder.Property(e => e.UretimNo).HasColumnName("URETIM_NO");
        builder.Property(e => e.Vardiya).HasMaxLength(50).HasColumnName("VARDIYA");
        builder.Property(e => e.YapKod).IsRequired().HasMaxLength(15).HasColumnName("YAP_KOD");
    }
}