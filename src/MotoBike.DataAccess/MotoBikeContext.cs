using Microsoft.EntityFrameworkCore;
using MotoBike.DataAccess.Seed;
using MotoBike.Entities;

namespace MotoBike.DataAccess;

public class MotoBikeContext(DbContextOptions<MotoBikeContext> options) : DbContext(options)
{
    public DbSet<Marka> Markalar => Set<Marka>();
    public DbSet<AracModeli> Modeller => Set<AracModeli>();
    public DbSet<Arac> Araclar => Set<Arac>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Satis> Satislar => Set<Satis>();
    public DbSet<Alis> Alislar => Set<Alis>();
    public DbSet<EvrakTipi> EvrakTipleri => Set<EvrakTipi>();
    public DbSet<SatisEvrak> SatisEvraklari => Set<SatisEvrak>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<StokHareketi> StokHareketleri => Set<StokHareketi>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<string>().HaveMaxLength(250);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Marka>(e =>
        {
            e.ToTable("Markalar");
            e.Property(x => x.Ad).HasMaxLength(50);
            e.HasIndex(x => x.Ad).IsUnique();
        });

        // Tüm araç tipleri tek tabloda tutulur (TPH); ModelTipi sütunu hangi alt sınıf olduğunu belirtir.
        modelBuilder.Entity<AracModeli>(e =>
        {
            e.ToTable("Modeller");
            e.HasDiscriminator<string>("ModelTipi")
                .HasValue<BenzinliMotosiklet>("Benzinli")
                .HasValue<ElektrikliMotosiklet>("ElektrikliMotosiklet")
                .HasValue<ElektrikliBisiklet>("ElektrikliBisiklet");
            e.Property("ModelTipi").HasMaxLength(30);
            e.Property(x => x.Ad).HasMaxLength(80);
            e.HasIndex(x => new { x.MarkaId, x.Ad }).IsUnique();
            e.HasOne(x => x.Marka).WithMany(m => m.Modeller).HasForeignKey(x => x.MarkaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // İki elektrikli tipte de bulunan motor gücü aynı sütunu paylaşır.
        modelBuilder.Entity<ElektrikliMotosiklet>().Property(x => x.MotorGucuW).HasColumnName("MotorGucuW");
        modelBuilder.Entity<ElektrikliBisiklet>().Property(x => x.MotorGucuW).HasColumnName("MotorGucuW");

        modelBuilder.Entity<Arac>(e =>
        {
            e.ToTable("Araclar");
            e.Property(x => x.SasiNo).HasMaxLength(30);
            e.HasIndex(x => x.SasiNo).IsUnique();
            e.Property(x => x.MotorNo).HasMaxLength(30);
            e.Property(x => x.Renk).HasMaxLength(30);
            e.Property(x => x.Durum).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Model).WithMany(m => m.Araclar).HasForeignKey(x => x.ModelId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Musteri>(e =>
        {
            e.ToTable("Musteriler");
            e.Property(x => x.AdSoyad).HasMaxLength(100);
            e.Property(x => x.TcKimlikNo).HasMaxLength(11).IsFixedLength();
            e.HasIndex(x => x.TcKimlikNo).IsUnique().HasFilter("[TcKimlikNo] IS NOT NULL");
            e.Property(x => x.Telefon).HasMaxLength(20);
            e.Property(x => x.Email).HasMaxLength(100);
        });

        modelBuilder.Entity<Satis>(e =>
        {
            e.ToTable("Satislar");
            e.Property(x => x.OdemeTipi).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Arac).WithMany(a => a.Satislar).HasForeignKey(x => x.AracId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Musteri).WithMany(m => m.Satislar).HasForeignKey(x => x.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Alis>(e =>
        {
            e.ToTable("Alislar");
            e.HasOne(x => x.Arac).WithMany(a => a.Alislar).HasForeignKey(x => x.AracId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Musteri).WithMany(m => m.Alislar).HasForeignKey(x => x.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EvrakTipi>(e =>
        {
            e.ToTable("EvrakTipleri");
            e.Property(x => x.Ad).HasMaxLength(60);
            e.HasIndex(x => x.Ad).IsUnique();
        });

        modelBuilder.Entity<SatisEvrak>(e =>
        {
            e.ToTable("SatisEvraklari");
            e.HasKey(x => new { x.SatisId, x.EvrakTipiId });
            e.HasOne(x => x.Satis).WithMany(s => s.Evraklar).HasForeignKey(x => x.SatisId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.EvrakTipi).WithMany(t => t.SatisEvraklari).HasForeignKey(x => x.EvrakTipiId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Kategori>(e =>
        {
            e.ToTable("Kategoriler");
            e.Property(x => x.Ad).HasMaxLength(50);
            e.HasIndex(x => x.Ad).IsUnique();
        });

        modelBuilder.Entity<Urun>(e =>
        {
            e.ToTable("Urunler");
            e.Property(x => x.StokKodu).HasMaxLength(30);
            e.HasIndex(x => x.StokKodu).IsUnique();
            e.Property(x => x.Ad).HasMaxLength(100);
            e.HasOne(x => x.Kategori).WithMany(k => k.Urunler).HasForeignKey(x => x.KategoriId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Marka).WithMany(m => m.Urunler).HasForeignKey(x => x.MarkaId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<StokHareketi>(e =>
        {
            e.ToTable("StokHareketleri");
            e.Property(x => x.Tip).HasConversion<string>().HasMaxLength(10);
            e.HasOne(x => x.Urun).WithMany(u => u.Hareketler).HasForeignKey(x => x.UrunId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        BaslangicVerisi.Uygula(modelBuilder);
    }
}
