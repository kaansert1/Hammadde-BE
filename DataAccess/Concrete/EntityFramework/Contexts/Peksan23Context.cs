using DataAccess.Concrete.Configurations;
using Entities.Concrete;
using Entities.Concrete.Entrance;
using Entities.Concrete.Hygiene;
using Entities.Concrete.Material;
using Entities.Concrete.Product;
using Entities.Concrete.Stock;
using Entities.Concrete.WorkOrder;
using Entities.Dtos.Materials.Print;
using Entities.Dtos.Netsis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DataAccess.Concrete.EntityFramework.Contexts;

public partial class Peksan23Context: ProjectDbContext
{
    public Peksan23Context(DbContextOptions<Peksan23Context> options, IConfiguration configuration)
        : base(options, configuration)
    {
    }


    public virtual DbSet<Esnekyapilandirma> Esnekyapilandirmas { get; set; }

    public virtual DbSet<Tblstsabit> Tblstsabits { get; set; }
    public virtual DbSet<WorkOrderDetail> Tblisemris { get; set; }

    public virtual DbSet<WorkOrderRecipe> Tblisemrirecs { get; set; }

    public virtual DbSet<Machine> Machines { get; set; }

    public virtual DbSet<Staff> Staffs { get; set; }

    public virtual DbSet<PaintUse> PaintUses { get; set; }

    public virtual DbSet<Paint> Paints { get; set; }

    public virtual DbSet<RawMaterialUse> RawMaterialUses { get; set; }

    public virtual DbSet<Answer> Answers { get; set; }
    public DbSet<WorkOrderInfo> WorkOrderInfos { get; set; }
    public DbSet<WorkOrderDispatch> WorkOrderDispatches { get; set; }

    public virtual DbSet<Question> Questions { get; set; }
    public virtual DbSet<RawMaterial> RawMaterials { get; set; }
    public DbSet<StockSerialInfo> StockSerialInfos { get; set; }
    public DbSet<GetDatNo> DatNo { get; set; }

    public DbSet<PaintPrint> PaintPrints { get; set; }
    public DbSet<RawMaterialPrint> RawMaterialPrints { get; set; }
    public DbSet<PaintList> PaintLists { get; set; }
    public DbSet<RpUretimSeri> RpUretimSeris { get; set; }
    public DbSet<UretilecekKoli> UretilecekKolis { get; set; }
    public DbSet<GetLot> GetLots { get; set; }

    public virtual DbSet<RPStokSevk> RPStokSevks { get; set; }
    public virtual DbSet<Tblseritra> Tblseritras { get; set; }
    public virtual DbSet<VarilOnay> VarilOnays { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseSqlServer(Configuration.GetConnectionString("DArchMsContext"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new RpUretimSeriConfig());
        modelBuilder.ApplyConfiguration(new UretilecekKoliConfig());
        modelBuilder.ApplyConfiguration(new SeritraConfig());

        modelBuilder.Entity<Esnekyapilandirma>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("_ESNEKYAPILANDIRMA");

            entity.Property(e => e.Degeracik)
                .HasMaxLength(4000)
                .HasColumnName("DEGERACIK");
            entity.Property(e => e.Degerkod)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("DEGERKOD");
            entity.Property(e => e.EngDesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ENG_DESC");
            entity.Property(e => e.Ozacik)
                .HasMaxLength(4000)
                .HasColumnName("OZACIK");
            entity.Property(e => e.Ozkod)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("OZKOD");
            entity.Property(e => e.StokKodu)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("STOK_KODU");
            entity.Property(e => e.Yapkod)
                .IsRequired()
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("YAPKOD");
        });

        modelBuilder.Entity<Tblstsabit>(entity =>
        {
            entity.HasKey(e => e.StokKodu).HasName("TBLSTSABIT_PKEY");

            entity.ToTable("TBLSTSABIT", tb =>
            {
                tb.HasTrigger("NTR_STSABITD_EVRAK");
                tb.HasTrigger("NTR_STSABITD_HAMMADDE");
                tb.HasTrigger("NTR_STSABITI");
                tb.HasTrigger("TNF_STSABITFIYATDEGISIM");
                tb.HasTrigger("_TBLSTSABIT_D");
                tb.HasTrigger("_TBLSTSABIT_IU");
            });

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.Barkod1
            }, "TBLSTSABIT_IND_BARKD1");

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.Barkod2
            }, "TBLSTSABIT_IND_BARKD2");

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.Barkod3
            }, "TBLSTSABIT_IND_BARKD3");

            entity.HasIndex(e => new
                {
                    e.IsletmeKodu,
                    e.SubeKodu,
                    e.GrupKodu,
                    e.StokKodu
                }, "TBLSTSABIT_IND_GRPKOD")
                .IsUnique();

            entity.HasIndex(e => new
                {
                    e.IsletmeKodu,
                    e.SubeKodu,
                    e.StokKodu
                }, "TBLSTSABIT_IND_KOD")
                .IsUnique();

            entity.HasIndex(e => new
                {
                    e.IsletmeKodu,
                    e.SubeKodu,
                    e.Kod1,
                    e.StokKodu
                }, "TBLSTSABIT_IND_KOD1")
                .IsUnique();

            entity.HasIndex(e => new
                {
                    e.IsletmeKodu,
                    e.SubeKodu,
                    e.Kod2,
                    e.StokKodu
                }, "TBLSTSABIT_IND_KOD2")
                .IsUnique();

            entity.HasIndex(e => new
                {
                    e.IsletmeKodu,
                    e.SubeKodu,
                    e.Kod3,
                    e.StokKodu
                }, "TBLSTSABIT_IND_KOD3")
                .IsUnique();

            entity.HasIndex(e => new
                {
                    e.IsletmeKodu,
                    e.SubeKodu,
                    e.Kod4,
                    e.StokKodu
                }, "TBLSTSABIT_IND_KOD4")
                .IsUnique();

            entity.HasIndex(e => new
                {
                    e.IsletmeKodu,
                    e.SubeKodu,
                    e.Kod5,
                    e.StokKodu
                }, "TBLSTSABIT_IND_KOD5")
                .IsUnique();

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.OncekiKod
            }, "TBLSTSABIT_IND_ONCKOD");

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.SaticiKodu
            }, "TBLSTSABIT_IND_SATKOD");

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.SonrakiKod
            }, "TBLSTSABIT_IND_SNRKOD");

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.StokAdi
            }, "TBLSTSABIT_IND_STKADI");

            entity.HasIndex(e => new
                {
                    e.IsletmeKodu,
                    e.SubeKodu,
                    e.UpdateKodu,
                    e.StokKodu
                }, "TBLSTSABIT_IND_UPDKOD")
                .IsUnique();

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.Onaytipi,
                e.Onaynum
            }, "TBLSTSABIT_IND_WKRTIP");

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.Onaynum
            }, "TBLSTSABIT_IND_WRKON");

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.SYedek2
            }, "TBLSTSAIBT_IND_HACIM");

            entity.HasIndex(e => new
            {
                e.IsletmeKodu,
                e.SubeKodu,
                e.UreticiKodu
            }, "TBLSTSAIBT_IND_URTKOD");

            entity.Property(e => e.StokKodu)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("STOK_KODU");
            entity.Property(e => e.Abckodu)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("ABCKODU");
            entity.Property(e => e.Alfkod)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ALFKOD");
            entity.Property(e => e.AlisDovTip)
                .HasDefaultValueSql("((0))")
                .HasColumnName("ALIS_DOV_TIP");
            entity.Property(e => e.AlisFiat1)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ALIS_FIAT1");
            entity.Property(e => e.AlisFiat2)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ALIS_FIAT2");
            entity.Property(e => e.AlisFiat3)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ALIS_FIAT3");
            entity.Property(e => e.AlisFiat4)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ALIS_FIAT4");
            entity.Property(e => e.AlisKdvKodu)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("ALIS_KDV_KODU");
            entity.Property(e => e.Alistaltekkilit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("ALISTALTEKKILIT");
            entity.Property(e => e.AsgariStok)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ASGARI_STOK");
            entity.Property(e => e.AtikUrun)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("ATIK_URUN");
            entity.Property(e => e.AzamiStok)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("AZAMI_STOK");
            entity.Property(e => e.BYedek7).HasColumnName("B_YEDEK7");
            entity.Property(e => e.Baglistokkod)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("BAGLISTOKKOD");
            entity.Property(e => e.Barkod1)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("BARKOD1");
            entity.Property(e => e.Barkod2)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("BARKOD2");
            entity.Property(e => e.Barkod3)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("BARKOD3");
            entity.Property(e => e.BilesenOpKodu)
                .HasDefaultValueSql("((0))")
                .HasColumnName("BILESEN_OP_KODU");
            entity.Property(e => e.Bilesenmi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("BILESENMI");
            entity.Property(e => e.BirimAgirlik)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("BIRIM_AGIRLIK");
            entity.Property(e => e.Boy)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("BOY");
            entity.Property(e => e.CYedek5)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("C_YEDEK5");
            entity.Property(e => e.CYedek6)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("C_YEDEK6");
            entity.Property(e => e.CikisSeri)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CIKIS_SERI");
            entity.Property(e => e.DYedek10)
                .HasColumnType("datetime")
                .HasColumnName("D_YEDEK10");
            entity.Property(e => e.DepoKodu)
                .HasDefaultValueSql("((0))")
                .HasColumnName("DEPO_KODU");
            entity.Property(e => e.DovAlisFiat)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("DOV_ALIS_FIAT");
            entity.Property(e => e.DovMalFiat)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("DOV_MAL_FIAT");
            entity.Property(e => e.DovSatisFiat)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("DOV_SATIS_FIAT");
            entity.Property(e => e.DovTur)
                .HasDefaultValueSql("((0))")
                .HasColumnName("DOV_TUR");
            entity.Property(e => e.EczaciKari)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ECZACI_KARI");
            entity.Property(e => e.EkonSipMiktar)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("EKON_SIP_MIKTAR");
            entity.Property(e => e.EldeBulMal)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ELDE_BUL_MAL");
            entity.Property(e => e.En)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("EN");
            entity.Property(e => e.EskiRecete)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ESKI_RECETE");
            entity.Property(e => e.FYedek3)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("F_YEDEK3");
            entity.Property(e => e.FYedek4)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("F_YEDEK4");
            entity.Property(e => e.FiatBirimi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('1')")
                .IsFixedLength()
                .HasColumnName("FIAT_BIRIMI");
            entity.Property(e => e.FiktifMam)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("FIKTIF_MAM");
            entity.Property(e => e.Fiyatkodu)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("FIYATKODU");
            entity.Property(e => e.Fiyatsirasi).HasColumnName("FIYATSIRASI");
            entity.Property(e => e.FormulToplami)
                .HasDefaultValueSql("((1))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("FORMUL_TOPLAMI");
            entity.Property(e => e.Genislik)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("GENISLIK");
            entity.Property(e => e.GirisSeri)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("GIRIS_SERI");
            entity.Property(e => e.GrupKodu)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GRUP_KODU");
            entity.Property(e => e.Gumruktarifekodu)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("GUMRUKTARIFEKODU");
            entity.Property(e => e.IYedek8).HasColumnName("I_YEDEK8");
            entity.Property(e => e.IsletmeKodu).HasColumnName("ISLETME_KODU");
            entity.Property(e => e.KdvOrani)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("KDV_ORANI");
            entity.Property(e => e.KdvTenzilOran)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("KDV_TENZIL_ORAN");
            entity.Property(e => e.Kilit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("KILIT");
            entity.Property(e => e.Kod1)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("KOD_1");
            entity.Property(e => e.Kod2)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("KOD_2");
            entity.Property(e => e.Kod3)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("KOD_3");
            entity.Property(e => e.Kod4)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("KOD_4");
            entity.Property(e => e.Kod5)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("KOD_5");
            entity.Property(e => e.Kodturu)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("KODTURU");
            entity.Property(e => e.KulMik)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("KUL_MIK");
            entity.Property(e => e.LYedek9).HasColumnName("L_YEDEK9");
            entity.Property(e => e.LotSize)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("LOT_SIZE");
            entity.Property(e => e.LotSizecustomer)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("LOT_SIZECUSTOMER");
            entity.Property(e => e.MalFazlasi)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("MAL_FAZLASI");
            entity.Property(e => e.Mamulmu)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MAMULMU");
            entity.Property(e => e.MaxIskonto)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("MAX_ISKONTO");
            entity.Property(e => e.Miktar)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("MIKTAR");
            entity.Property(e => e.MinSipMiktar)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("MIN_SIP_MIKTAR");
            entity.Property(e => e.MinSipMiktarcustomer)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("MIN_SIP_MIKTARCUSTOMER");
            entity.Property(e => e.MuhDetaykodu)
                .HasDefaultValueSql("((0))")
                .HasColumnName("MUH_DETAYKODU");
            entity.Property(e => e.Musterisipkilit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("MUSTERISIPKILIT");
            entity.Property(e => e.NakliyetTut)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("NAKLIYET_TUT");
            entity.Property(e => e.OlcuBr1)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("OLCU_BR1");
            entity.Property(e => e.OlcuBr2)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("OLCU_BR2");
            entity.Property(e => e.OlcuBr3)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("OLCU_BR3");
            entity.Property(e => e.Onaynum)
                .HasDefaultValueSql("((0))")
                .HasColumnName("ONAYNUM");
            entity.Property(e => e.Onaytipi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('A')")
                .IsFixedLength()
                .HasColumnName("ONAYTIPI");
            entity.Property(e => e.OncekiKod)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("ONCEKI_KOD");
            entity.Property(e => e.OpsiyonKodu1)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OPSIYON_KODU1");
            entity.Property(e => e.OpsiyonKodu2)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OPSIYON_KODU2");
            entity.Property(e => e.OpsiyonKodu3)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OPSIYON_KODU3");
            entity.Property(e => e.OpsiyonKodu4)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OPSIYON_KODU4");
            entity.Property(e => e.OpsiyonKodu5)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OPSIYON_KODU5");
            entity.Property(e => e.OtomatikUretim)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("OTOMATIK_URETIM");
            entity.Property(e => e.Otvtevkifat)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("OTVTEVKIFAT");
            entity.Property(e => e.OzellikKodu1)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OZELLIK_KODU1");
            entity.Property(e => e.OzellikKodu2)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OZELLIK_KODU2");
            entity.Property(e => e.OzellikKodu3)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OZELLIK_KODU3");
            entity.Property(e => e.OzellikKodu4)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OZELLIK_KODU4");
            entity.Property(e => e.OzellikKodu5)
                .HasDefaultValueSql("((0))")
                .HasColumnName("OZELLIK_KODU5");
            entity.Property(e => e.Pay1)
                .HasDefaultValueSql("((1))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("PAY_1");
            entity.Property(e => e.Pay2)
                .HasDefaultValueSql("((1))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("PAY2");
            entity.Property(e => e.Payda1)
                .HasDefaultValueSql("((1))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("PAYDA_1");
            entity.Property(e => e.Payda2)
                .HasDefaultValueSql("((1))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("PAYDA2");
            entity.Property(e => e.Performanskodu)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("PERFORMANSKODU");
            entity.Property(e => e.Planlanacak)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('E')")
                .IsFixedLength()
                .HasColumnName("PLANLANACAK");
            entity.Property(e => e.RiskSuresi)
                .HasDefaultValueSql("((0))")
                .HasColumnName("RISK_SURESI");
            entity.Property(e => e.SYedek1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("S_YEDEK1");
            entity.Property(e => e.SYedek2)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("S_YEDEK2");
            entity.Property(e => e.SYedek3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("S_YEDEK3");
            entity.Property(e => e.SabitSipAralik)
                .HasDefaultValueSql("((0))")
                .HasColumnName("SABIT_SIP_ARALIK");
            entity.Property(e => e.Safkod)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SAFKOD");
            entity.Property(e => e.SatDovTip)
                .HasDefaultValueSql("((0))")
                .HasColumnName("SAT_DOV_TIP");
            entity.Property(e => e.SaticiKodu)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SATICI_KODU");
            entity.Property(e => e.Saticisipkilit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("SATICISIPKILIT");
            entity.Property(e => e.Satinalmakilit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("SATINALMAKILIT");
            entity.Property(e => e.SatisFiat1)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("SATIS_FIAT1");
            entity.Property(e => e.SatisFiat2)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("SATIS_FIAT2");
            entity.Property(e => e.SatisFiat3)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("SATIS_FIAT3");
            entity.Property(e => e.SatisFiat4)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("SATIS_FIAT4");
            entity.Property(e => e.Satiskilit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("SATISKILIT");
            entity.Property(e => e.Satistaltekkilit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("SATISTALTEKKILIT");
            entity.Property(e => e.Sbomvarmi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("SBOMVARMI");
            entity.Property(e => e.SeriBak)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SERI_BAK");
            entity.Property(e => e.SeriBaslangic)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("SERI_BASLANGIC");
            entity.Property(e => e.SeriCikOt)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SERI_CIK_OT");
            entity.Property(e => e.SeriGirOt)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SERI_GIR_OT");
            entity.Property(e => e.SeriMik)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SERI_MIK");
            entity.Property(e => e.Seribarkod)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("SERIBARKOD");
            entity.Property(e => e.SipPolitikasi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SIP_POLITIKASI");
            entity.Property(e => e.SipVerMal)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("SIP_VER_MAL");
            entity.Property(e => e.Siplimitvar)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("SIPLIMITVAR");
            entity.Property(e => e.SonrakiKod)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("SONRAKI_KOD");
            entity.Property(e => e.Sonstokkodu)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("SONSTOKKODU");
            entity.Property(e => e.StokAdi)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STOK_ADI");
            entity.Property(e => e.Stokmevzuat).HasColumnName("STOKMEVZUAT");
            entity.Property(e => e.SubeKodu).HasColumnName("SUBE_KODU");
            entity.Property(e => e.TeminSuresi)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("TEMIN_SURESI");
            entity.Property(e => e.UpdateKodu)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("UPDATE_KODU");
            entity.Property(e => e.UretOlcuBr)
                .HasDefaultValueSql("((0))")
                .HasColumnName("URET_OLCU_BR");
            entity.Property(e => e.UreticiKodu)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("URETICI_KODU");
            entity.Property(e => e.Yapilandir)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("YAPILANDIR");
            entity.Property(e => e.Yapkod)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("YAPKOD");
            entity.Property(e => e.YilTahKulMik)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("YIL_TAH_KUL_MIK");
            entity.Property(e => e.ZamanBirimi)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("ZAMAN_BIRIMI");
        });


        modelBuilder.Entity<WorkOrderDetail>(entity =>
        {
            entity.HasKey(e => e.Isemrino).HasName("TBLISEMRI_PKEY");

            entity.ToTable("TBLISEMRI", tb =>
            {
                tb.HasTrigger("NTR_TBLISEMRIBAGLANTI");
                tb.HasTrigger("NTR_TBLISEMRIREF");
                tb.HasTrigger("NTR_TBLISEMRI_IU_USTISEMRI");
                tb.HasTrigger("NTR_TBLISEMRI_IU_YAPKOD");
                tb.HasTrigger("_TET_TBLISEMRIEK_D");
            });

            entity.HasIndex(e => new
            {
                e.Yapkod,
                e.StokKodu
            }, "TBLISEMRI_IDX_YAPKOD1");

            entity.HasIndex(e => new
            {
                e.Tarih,
                e.Isemrino
            }, "TBLISEMRI_IND_1");

            entity.HasIndex(e => e.StokKodu, "TBLISEMRI_IND_2");

            entity.HasIndex(e => new
            {
                e.TeslimTarihi,
                e.StokKodu
            }, "TBLISEMRI_IND_3");

            entity.HasIndex(e => new
            {
                e.StokKodu,
                e.Yapkod,
                e.Tepetarih,
                e.Tepemam,
                e.Tepeyapkod,
                e.Tepesipno,
                e.Tepesipkont
            }, "TBLISEMRI_IND_4");

            entity.HasIndex(e => e.Onaynum, "TBLISEMRI_IND_ONUM");

            entity.HasIndex(e => e.Onaytipi, "TBLISEMRI_IND_OTIP");

            entity.Property(e => e.Isemrino)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ISEMRINO");
            entity.Property(e => e.Aciklama)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasColumnName("ACIKLAMA");
            entity.Property(e => e.Asortikod)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ASORTIKOD");
            entity.Property(e => e.BaslayabilecegiTarih)
                .HasColumnType("datetime")
                .HasColumnName("BASLAYABILECEGI_TARIH");
            entity.Property(e => e.Calismazamani)
                .HasColumnType("datetime")
                .HasColumnName("CALISMAZAMANI");
            entity.Property(e => e.CikisDepoKodu)
                .HasDefaultValueSql("((0))")
                .HasColumnName("CIKIS_DEPO_KODU");
            entity.Property(e => e.DepoKodu)
                .HasDefaultValueSql("((0))")
                .HasColumnName("DEPO_KODU");
            entity.Property(e => e.Duzeltmetarihi)
                .HasColumnType("datetime")
                .HasColumnName("DUZELTMETARIHI");
            entity.Property(e => e.Duzeltmeyapankul)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("DUZELTMEYAPANKUL");
            entity.Property(e => e.Fasoncari)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FASONCARI");
            entity.Property(e => e.HatKodu)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("HAT_KODU");
            entity.Property(e => e.IsemriSira)
                .HasDefaultValueSql("((0))")
                .HasColumnName("ISEMRI_SIRA");
            entity.Property(e => e.Kapali)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("KAPALI");
            entity.Property(e => e.Kayittarihi)
                .HasColumnType("datetime")
                .HasColumnName("KAYITTARIHI");
            entity.Property(e => e.Kayityapankul)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("KAYITYAPANKUL");
            entity.Property(e => e.Miktar)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("MIKTAR");
            entity.Property(e => e.Onaynum)
                .HasDefaultValueSql("((0))")
                .HasColumnName("ONAYNUM");
            entity.Property(e => e.Onaytipi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('A')")
                .IsFixedLength()
                .HasColumnName("ONAYTIPI");
            entity.Property(e => e.Oncelik)
                .HasDefaultValueSql("((0))")
                .HasColumnName("ONCELIK");
            entity.Property(e => e.ProjeKodu)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PROJE_KODU");
            entity.Property(e => e.Refisemrino)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("REFISEMRINO");
            entity.Property(e => e.Revno)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("REVNO");
            entity.Property(e => e.Rework)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("REWORK");
            entity.Property(e => e.RezervasyonStatus)
                .IsRequired()
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('Y')")
                .IsFixedLength()
                .HasColumnName("REZERVASYON_STATUS");
            entity.Property(e => e.Serino)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SERINO");
            entity.Property(e => e.Serino2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SERINO2");
            entity.Property(e => e.SiparisNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SIPARIS_NO");
            entity.Property(e => e.Sipkont)
                .HasDefaultValueSql("((0))")
                .HasColumnName("SIPKONT");
            entity.Property(e => e.SiraOncelik)
                .HasDefaultValueSql("((0))")
                .HasColumnName("SIRA_ONCELIK");
            entity.Property(e => e.StokKodu)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("STOK_KODU");
            entity.Property(e => e.Subekodu).HasColumnName("SUBEKODU");
            entity.Property(e => e.Tarih)
                .HasColumnType("datetime")
                .HasColumnName("TARIH");
            entity.Property(e => e.Tepemam)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("TEPEMAM");
            entity.Property(e => e.Tepesipkont)
                .HasDefaultValueSql("((0))")
                .HasColumnName("TEPESIPKONT");
            entity.Property(e => e.Tepesipno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("TEPESIPNO");
            entity.Property(e => e.Tepetarih)
                .HasColumnType("datetime")
                .HasColumnName("TEPETARIH");
            entity.Property(e => e.Tepeyapkod)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("TEPEYAPKOD");
            entity.Property(e => e.TeslimTarihi)
                .HasColumnType("datetime")
                .HasColumnName("TESLIM_TARIHI");
            entity.Property(e => e.UskStatus)
                .IsRequired()
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('Y')")
                .IsFixedLength()
                .HasColumnName("USK_STATUS");
            entity.Property(e => e.UstisemriId).HasColumnName("USTISEMRI_ID");
            entity.Property(e => e.Yapkod)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("YAPKOD");
            entity.Property(e => e.Yedek1)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("YEDEK1");
            entity.Property(e => e.Yedek2)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("YEDEK2");
            entity.Property(e => e.Yedek3)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("YEDEK3");
            entity.Property(e => e.Yedek4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("YEDEK4");
            entity.Property(e => e.Yedek5)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("YEDEK5");
            entity.HasQueryFilter(x => x.Kapali != "E");
        });

        modelBuilder.Entity<WorkOrderRecipe>(entity =>
        {
            entity.HasKey(e => e.Inckeyno).HasName("TBLISEMRIREC_PKEY");

            entity.ToTable("TBLISEMRIREC");

            entity.HasIndex(e => new
            {
                e.Mamyapkod,
                e.MamulKodu
            }, "TBLISEMRIREC_IDX_YAPKOD1");

            entity.HasIndex(e => new
            {
                e.Hamyapkod,
                e.HamKodu
            }, "TBLISEMRIREC_IDX_YAPKOD2");

            entity.HasIndex(e => new
                {
                    e.Isemrino,
                    e.GecFlag,
                    e.MamulKodu,
                    e.HamKodu,
                    e.KayitTarihi,
                    e.Opno,
                    e.UstReceteId
                }, "TBLISEMRIREC_IND_1")
                .IsUnique();

            entity.HasIndex(e => new
                {
                    e.Isemrino,
                    e.GecFlag,
                    e.MamulKodu,
                    e.KayitTarihi,
                    e.Opno,
                    e.UstReceteId
                }, "TBLISEMRIREC_IND_2")
                .IsUnique();

            entity.HasIndex(e => e.HamKodu, "TBLISEMRIREC_IND_5");

            entity.Property(e => e.Inckeyno).HasColumnName("INCKEYNO");
            entity.Property(e => e.Aciklama)
                .HasColumnType("text")
                .HasColumnName("ACIKLAMA");
            entity.Property(e => e.AlternatifPolitikasiAcf)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("ALTERNATIF_POLITIKASI_ACF");
            entity.Property(e => e.AlternatifPolitikasiDat)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("ALTERNATIF_POLITIKASI_DAT");
            entity.Property(e => e.AlternatifPolitikasiMrp)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("ALTERNATIF_POLITIKASI_MRP");
            entity.Property(e => e.AlternatifPolitikasiUsk)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("ALTERNATIF_POLITIKASI_USK");
            entity.Property(e => e.BYedek1).HasColumnName("B_YEDEK1");
            entity.Property(e => e.BYedek2).HasColumnName("B_YEDEK2");
            entity.Property(e => e.BaslangicTarihi)
                .HasColumnType("datetime")
                .HasColumnName("BASLANGIC_TARIHI");
            entity.Property(e => e.BilesenAlternatifKodu).HasColumnName("BILESEN_ALTERNATIF_KODU");
            entity.Property(e => e.CYedek1)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("C_YEDEK1");
            entity.Property(e => e.CYedek2)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("C_YEDEK2");
            entity.Property(e => e.DYedek1)
                .HasColumnType("datetime")
                .HasColumnName("D_YEDEK1");
            entity.Property(e => e.DYedek2)
                .HasColumnType("datetime")
                .HasColumnName("D_YEDEK2");
            entity.Property(e => e.DepoKodu)
                .HasDefaultValueSql("((0))")
                .HasColumnName("DEPO_KODU");
            entity.Property(e => e.Digermal)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("DIGERMAL");
            entity.Property(e => e.FYedek1)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("F_YEDEK1");
            entity.Property(e => e.FYedek2)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("F_YEDEK2");
            entity.Property(e => e.GecFlag).HasColumnName("GEC_FLAG");
            entity.Property(e => e.GecSonBilesen)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("GEC_SON_BILESEN");
            entity.Property(e => e.GecSonMiktar)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("GEC_SON_MIKTAR");
            entity.Property(e => e.GecerlilikTarihi)
                .HasColumnType("datetime")
                .HasColumnName("GECERLILIK_TARIHI");
            entity.Property(e => e.Gecissure)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("GECISSURE");
            entity.Property(e => e.Gecsonbilyapkod)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("GECSONBILYAPKOD");
            entity.Property(e => e.Genelmal)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("GENELMAL");
            entity.Property(e => e.HamKodu)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("HAM_KODU");
            entity.Property(e => e.Hamyapkod)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("HAMYAPKOD");
            entity.Property(e => e.IYedek1).HasColumnName("I_YEDEK1");
            entity.Property(e => e.IYedek2).HasColumnName("I_YEDEK2");
            entity.Property(e => e.Iscilikmal)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ISCILIKMAL");
            entity.Property(e => e.Isemrino)
                .IsRequired()
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ISEMRINO");
            entity.Property(e => e.IstasyonKapasite)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ISTASYON_KAPASITE");
            entity.Property(e => e.Istkodu)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ISTKODU");
            entity.Property(e => e.KayitTarihi)
                .HasColumnType("datetime")
                .HasColumnName("KAYIT_TARIHI");
            entity.Property(e => e.Makinckeyno).HasColumnName("MAKINCKEYNO");
            entity.Property(e => e.MaliyetYuzdesi)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("MALIYET_YUZDESI");
            entity.Property(e => e.MamulKodu)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("MAMUL_KODU");
            entity.Property(e => e.Mamyapkod)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("MAMYAPKOD");
            entity.Property(e => e.Miktar)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("MIKTAR");
            entity.Property(e => e.Miktarsabitle)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MIKTARSABITLE");
            entity.Property(e => e.Oncelik)
                .HasDefaultValueSql("('0')")
                .HasColumnName("ONCELIK");
            entity.Property(e => e.OperasyonUak)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("OPERASYON_UAK");
            entity.Property(e => e.Opkodu)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("OPKODU");
            entity.Property(e => e.Opmik)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("OPMIK");
            entity.Property(e => e.Opno)
                .IsRequired()
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("OPNO");
            entity.Property(e => e.OprBil)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('B')")
                .IsFixedLength()
                .HasColumnName("OPR_BIL");
            entity.Property(e => e.Overlapmik)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("OVERLAPMIK");
            entity.Property(e => e.PlanlamaOrani)
                .HasDefaultValueSql("('0')")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("PLANLAMA_ORANI");
            entity.Property(e => e.ProjeKodu)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PROJE_KODU");
            entity.Property(e => e.SYedek1)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("S_YEDEK1");
            entity.Property(e => e.SYedek2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("S_YEDEK2");
            entity.Property(e => e.SYedek3)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("S_YEDEK3");
            entity.Property(e => e.SYedek4)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("S_YEDEK4");
            entity.Property(e => e.SarfedilenMamul)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("SARFEDILEN_MAMUL");
            entity.Property(e => e.Serino)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SERINO");
            entity.Property(e => e.Setupsure)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("SETUPSURE");
            entity.Property(e => e.SonOperasyon)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('H')")
                .IsFixedLength()
                .HasColumnName("SON_OPERASYON");
            entity.Property(e => e.StokMaliyet)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("STOK_MALIYET");
            entity.Property(e => e.Uretsure)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("URETSURE");
            entity.Property(e => e.UstReceteId).HasColumnName("UST_RECETE_ID");

            entity.HasOne(d => d.IsemrinoNavigation)
                .WithMany(p => p.Tblisemrirecs)
                .HasForeignKey(d => d.Isemrino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TBLISEMRIREC_FKEY");
        });
        modelBuilder.Entity<Machine>(entity =>
        {
            entity
                .ToView("ANC_TBLMACHINE");
            entity.HasKey(x => x.Id);

            entity.Property(e => e.Code)
                .HasMaxLength(4)
                .HasColumnName("CODE");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION1");
            entity.Property(e => e.Type)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION2");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MachineId)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MACHINE_CODE");
            entity.Property(e => e.ProductionArea)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCTION_AREA");
            entity.HasQueryFilter(x => x.Type == "E");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity
                .ToView("ANC_TBLSTAFF");
            entity.HasKey(x => x.Id);
            entity.Property(e => e.WorkPlace).HasMaxLength(5);
            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("FIRST_NAME");
            entity.Property(e => e.Glasses)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("GOZLUK");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.LastName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("LAST_NAME");
            entity.Property(e => e.StaffId)
                .IsRequired()
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("STAFF_CODE");
            entity.Property(e => e.MobilePhone)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TELEFON");
            entity.Property(e => e.IsActive)
                .HasColumnName("IsActive");
            entity.HasQueryFilter(x => x.IsActive == true);
        });

        modelBuilder.Entity<PaintUse>(entity =>
        {
            entity.ToTable("_ERY_BOYA_KULLANIMI");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACIK1");
            entity.Property(e => e.ExitWareHouse).HasColumnName("CIKIS_DEPO");
            entity.Property(e => e.Datno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DATNO");
            entity.Property(e => e.EntranceWareHouse).HasColumnName("GIRIS_DEPO");
            entity.Property(e => e.WorkOrder)
                .IsRequired()
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ISEMRINO");
            entity.Property(e => e.MachineId).HasColumnName("MAKINA_ID");
            entity.Property(e => e.Ratio)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ORAN");
            entity.Property(e => e.StaffId).HasColumnName("PERSONEL_ID");
            entity.Property(e => e.RecipeChange).HasColumnName("RECETE_DEGISIM");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SERI_NO");
            entity.Property(e => e.StharGcmik)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("STHAR_GCMIK");
            entity.Property(e => e.StockCode)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("STOK_KODU");
            entity.Property(e => e.SuskHata)
                .HasMaxLength(50)
                .HasColumnName("SUSK_HATA");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("TARIH");
            entity.Property(e => e.Shift).HasColumnName("VARDIYA");
            entity.Property(e => e.BarrelId).HasColumnName("VARIL_ID");
        });

        modelBuilder.Entity<Paint>(entity =>
        {
            entity.ToTable("_ERY_BOYA_SERI");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACIK1");
            entity.Property(e => e.Spent)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(18, 8)")
                .HasColumnName("HARCANAN");
            entity.Property(e => e.WorkOrder)
                .IsRequired()
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ISEMRINO");
            entity.Property(e => e.Ratio)
                .HasColumnType("decimal(18, 8)")
                .HasColumnName("ORAN");
            entity.Property(e => e.SerialNo)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SERI_NO");
            entity.Property(e => e.StharGcmik)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("STHAR_GCMIK");
            entity.Property(e => e.StockCode)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("STOK_KODU");
            entity.Property(e => e.UretId).HasColumnName("URET_ID");
            entity.Property(e => e.BarrelId).HasColumnName("VARIL_ID");
        });

        modelBuilder.Entity<RawMaterialUse>(entity =>
        {
            entity.ToTable("_ERY_HAMMADDE_KULLANIMI");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACIK1");
            entity.Property(e => e.ExitWareHouse).HasColumnName("CIKIS_DEPO");
            entity.Property(e => e.Datno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DATNO");
            entity.Property(e => e.EntranceWareHouse).HasColumnName("GIRIS_DEPO");
            entity.Property(e => e.WorkOrder)
                .IsRequired()
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ISEMRINO");
            entity.Property(e => e.MachineId).HasColumnName("MAKINA_ID");
            entity.Property(e => e.Ratio)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("ORAN");
            entity.Property(e => e.StaffId).HasColumnName("PERSONEL_ID");
            entity.Property(e => e.ReceteDegisim).HasColumnName("RECETE_DEGISIM");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SERI_NO");
            entity.Property(e => e.StharGcmik)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("STHAR_GCMIK");
            entity.Property(e => e.StockCode)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("STOK_KODU");
            entity.Property(e => e.SuskHata)
                .HasMaxLength(50)
                .HasColumnName("SUSK_HATA");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("TARIH");
            entity.Property(e => e.Shift).HasColumnName("VARDIYA");
            entity.Property(e => e.BarrelId).HasColumnName("VARIL_ID");
        });

        modelBuilder.Entity<Answer>(entity =>
        {
            entity.ToTable("_ERY_MAKINE_TEMIZLIK");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IsClear).HasColumnName("CLEAR");
            entity.Property(e => e.Desc).HasColumnName("DESC");
            entity.Property(e => e.MachineId).HasColumnName("MACHINE");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("OPENTIME");
            entity.Property(e => e.Query).HasColumnName("QUERY");
            entity.Property(e => e.QuestionId).HasColumnName("QUESTION");
            entity.Property(e => e.StaffId).HasColumnName("STAFF");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.ToTable("_ERY_MAKINE_TEMIZLIK_SORU");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.WorkPlace).HasColumnName("CALISMA_YERI");
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(300)
                .HasColumnName("SORU");
            entity.Property(e => e.QuestionId).HasColumnName("SORU_ID");
        });


        modelBuilder.Entity<RawMaterial>(entity =>
        {
            entity.ToTable("_ERY_HAMMADDE_VARILSERI");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACIK1");
            entity.Property(e => e.Spent)
                .HasDefaultValueSql("((0))")
                .HasColumnType("decimal(18, 8)")
                .HasColumnName("HARCANAN");
            entity.Property(e => e.WorkOrder)
                .IsRequired()
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ISEMRINO");
            entity.Property(e => e.Ratio)
                .HasColumnType("decimal(18, 8)")
                .HasColumnName("ORAN");
            entity.Property(e => e.SerialNo)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SERI_NO");
            entity.Property(e => e.StharGcmik)
                .HasColumnType("decimal(28, 8)")
                .HasColumnName("STHAR_GCMIK");
            entity.Property(e => e.StockCode)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("STOK_KODU");
            entity.Property(e => e.UretId).HasColumnName("URET_ID");
            entity.Property(e => e.BarrelId).HasColumnName("VARIL_ID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}