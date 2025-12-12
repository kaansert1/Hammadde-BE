using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Concrete.Configurations;

public class SeritraConfig: IEntityTypeConfiguration<Tblseritra>
{
    public void Configure(EntityTypeBuilder<Tblseritra> builder)
    {
        builder.HasKey(e => e.SiraNo).HasName("TBLSERITRAPKEY");

        builder.ToTable("TBLSERITRA", tb =>
        {
            tb.HasTrigger("NTR_SERITRAD");
            tb.HasTrigger("TNF_SERITRAEK");
        });

        builder.HasIndex(e => new { e.SubeKodu, e.Depokod }, "SQLTRINX_TBLSERITRA_SUBE_KODU_DEPOKOD_Includes");

        builder.HasIndex(e => e.SeriNo, "TBLSERITRA_IND_1");

        builder.HasIndex(e => new { e.SubeKodu, e.KayitTipi, e.StraInc }, "TBLSERITRA_IND_2");

        builder.HasIndex(e => e.SiraNo, "TBLSERITRA_IND_3").IsUnique();

        builder.HasIndex(e => e.Karsiseri, "TBLSERITRA_IND_4");

        builder.HasIndex(e => new { e.SubeKodu, e.KayitTipi, e.StokKodu, e.SeriNo, e.Gckod, e.SiraNo },
            "TBLSERITRA_IND_5").IsUnique();

        builder.HasIndex(e => new { e.SubeKodu, e.KayitTipi, e.Gckod, e.Belgetip, e.Belgeno, e.Haracik },
            "TBLSERITRA_IND_6");

        builder.HasIndex(e => e.StokKodu, "TBLSERITRA_IND_7");

        builder.HasIndex(e => e.Yedek1, "TBLSERITRA_IND_8");

        builder.HasIndex(e => new { e.StokKodu, e.Depokod, e.Gckod }, "TBLSERITRA_IND_9");

        builder.HasIndex(e => e.Onaynum, "TBLSERITRA_IND_ONUM");

        builder.HasIndex(e => e.Onaytipi, "TBLSERITRA_IND_OTIP");

        builder.Property(e => e.SiraNo).HasColumnName("SIRA_NO");
        builder.Property(e => e.Acik1)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("ACIK1");
        builder.Property(e => e.Acik2)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("ACIK2");
        builder.Property(e => e.Acik3)
            .HasMaxLength(100)
            .IsUnicode(false)
            .HasColumnName("ACIK3");
        builder.Property(e => e.Aciklama4)
            .HasMaxLength(100)
            .IsUnicode(false)
            .HasColumnName("ACIKLAMA_4");
        builder.Property(e => e.Aciklama5)
            .HasMaxLength(100)
            .IsUnicode(false)
            .HasColumnName("ACIKLAMA_5");
        builder.Property(e => e.AktarilanMiktar)
            .HasColumnType("decimal(28, 8)")
            .HasColumnName("AKTARILAN_MIKTAR");
        builder.Property(e => e.Barkod)
            .HasMaxLength(35)
            .IsUnicode(false)
            .HasColumnName("BARKOD");
        builder.Property(e => e.Belgeno)
            .HasMaxLength(15)
            .IsUnicode(false)
            .HasColumnName("BELGENO");
        builder.Property(e => e.Belgetip)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength()
            .HasColumnName("BELGETIP");
        builder.Property(e => e.Cikiskontrol)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength()
            .HasColumnName("CIKISKONTROL");
        builder.Property(e => e.Depokod)
            .HasDefaultValueSql("((0))")
            .HasColumnName("DEPOKOD");
        builder.Property(e => e.Gckod)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength()
            .HasColumnName("GCKOD");
        builder.Property(e => e.Haracik)
            .HasMaxLength(35)
            .IsUnicode(false)
            .HasColumnName("HARACIK");
        builder.Property(e => e.InitMiktar)
            .HasColumnType("decimal(28, 8)")
            .HasColumnName("INIT_MIKTAR");
        builder.Property(e => e.Karsiseri)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("KARSISERI");
        builder.Property(e => e.KayitTipi)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength()
            .HasColumnName("KAYIT_TIPI");
        builder.Property(e => e.Miktar)
            .HasDefaultValueSql("((0))")
            .HasColumnType("decimal(28, 8)")
            .HasColumnName("MIKTAR");
        builder.Property(e => e.Miktar2)
            .HasDefaultValueSql("((0))")
            .HasColumnType("decimal(28, 8)")
            .HasColumnName("MIKTAR2");
        builder.Property(e => e.Onaynum).HasColumnName("ONAYNUM");
        builder.Property(e => e.Onaytipi)
            .IsRequired()
            .HasMaxLength(1)
            .IsUnicode(false)
            .HasDefaultValueSql("('A')")
            .IsFixedLength()
            .HasColumnName("ONAYTIPI");
        builder.Property(e => e.ParentId).HasColumnName("PARENT_ID");
        builder.Property(e => e.SeriNo)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("SERI_NO");
        builder.Property(e => e.SeriNo3)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("SERI_NO_3");
        builder.Property(e => e.SeriNo4)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("SERI_NO_4");
        builder.Property(e => e.Sipno)
            .HasMaxLength(15)
            .IsUnicode(false)
            .HasColumnName("SIPNO");
        builder.Property(e => e.SonKullanmaTarihi)
            .HasColumnType("datetime")
            .HasColumnName("SON_KULLANMA_TARIHI");
        builder.Property(e => e.StokKodu)
            .HasMaxLength(35)
            .IsUnicode(false)
            .HasColumnName("STOK_KODU");
        builder.Property(e => e.StraInc).HasColumnName("STRA_INC");
        builder.Property(e => e.SubeKodu).HasColumnName("SUBE_KODU");
        builder.Property(e => e.Tarih)
            .HasColumnType("datetime")
            .HasColumnName("TARIH");
        builder.Property(e => e.Yedek1)
            .HasMaxLength(30)
            .IsUnicode(false)
            .HasColumnName("YEDEK1");
        builder.Property(e => e.Yedek2)
            .HasColumnType("datetime")
            .HasColumnName("YEDEK2");
        builder.Property(e => e.Yedek3)
            .HasColumnType("decimal(28, 8)")
            .HasColumnName("YEDEK3");
        builder.Property(e => e.Yedek4).HasColumnName("YEDEK4");
        builder.Property(e => e.Yedek5).HasColumnName("YEDEK5");
        builder.Property(e => e.Yedek6).HasColumnName("YEDEK6");
        builder.Property(e => e.Yedek7)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength()
            .HasColumnName("YEDEK7");
        builder.Property(e => e.Yedek8)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength()
            .HasColumnName("YEDEK8");
    }
}