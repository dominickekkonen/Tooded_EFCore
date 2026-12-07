using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Tooded_EFCore;

public class ToodedContext : DbContext
{
    public ToodedContext() { }
    public ToodedContext(DbContextOptions<ToodedContext> seaded) : base(seaded) { }
    public DbSet<Toode> Tooted => Set<Toode>();
    public DbSet<Kategooria> Kategooriad => Set<Kategooria>();
    public DbSet<Kasutaja> Kasutajad => Set<Kasutaja>();
    public DbSet<Tellimus> Tellimused => Set<Tellimus>();
    public DbSet<TellimuseRida> TellimuseRead => Set<TellimuseRida>();

    protected override void OnConfiguring(DbContextOptionsBuilder seaded)
    {
        if (!seaded.IsConfigured)
        {
            Kaustad.Loo();
            seaded.UseSqlite(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
            {
                DataSource = Kaustad.Andmebaas,
                ForeignKeys = true,
                DefaultTimeout = 15
            }.ToString());
        }
    }

    protected override void OnModelCreating(ModelBuilder mudel)
    {
        mudel.Entity<Kategooria>(t =>
        {
            t.Property(x => x.Kategooria_nimetus).HasMaxLength(100).IsRequired();
            t.Property(x => x.Kirjeldus).HasMaxLength(200);
            t.HasIndex(x => x.Kategooria_nimetus).IsUnique();
            t.HasData(
                new Kategooria { Id = 1, Kategooria_nimetus = "Joogid" },
                new Kategooria { Id = 2, Kategooria_nimetus = "Puu- ja köögiviljad" },
                new Kategooria { Id = 3, Kategooria_nimetus = "Maiustused" });
        });
        mudel.Entity<Toode>(t =>
        {
            t.Property(x => x.Tootekood).HasMaxLength(40);
            t.HasIndex(x => x.Tootekood).IsUnique();
            t.Property(x => x.Toodenimetus).HasMaxLength(100).IsRequired();
            t.Property(x => x.Hind).HasPrecision(10, 2);
            t.Property(x => x.Pilt).HasMaxLength(200);
            t.HasOne(x => x.Kategooria).WithMany(x => x.Tooted).HasForeignKey(x => x.KategooriaId)
                .OnDelete(DeleteBehavior.Restrict);
            t.ToTable("Tooted", tabel => tabel.HasCheckConstraint("CK_Tooted_Kogus", "Kogus >= 0"));
        });
        mudel.Entity<Kasutaja>(t =>
        {
            t.Property(x => x.Nimi).HasMaxLength(100).IsRequired();
            t.Property(x => x.Email).HasMaxLength(254).IsRequired();
            t.Property(x => x.ParoolHash).HasMaxLength(200).IsRequired();
            t.Property(x => x.Roll).HasMaxLength(20).IsRequired();
            t.HasIndex(x => x.Email).IsUnique();
        });
        mudel.Entity<Tellimus>(t =>
        {
            t.Property(x => x.OstjaNimi).HasMaxLength(100).IsRequired();
            t.Property(x => x.OstjaEmail).HasMaxLength(254).IsRequired();
            t.Property(x => x.Summa).HasPrecision(10, 2);
            t.HasOne(x => x.Kasutaja).WithMany().HasForeignKey(x => x.KasutajaId).OnDelete(DeleteBehavior.Restrict);
        });
        mudel.Entity<TellimuseRida>(t =>
        {
            t.Property(x => x.ToodeNimi).HasMaxLength(100).IsRequired();
            t.Property(x => x.Hind).HasPrecision(10, 2);
            t.Ignore(x => x.Summa);
            t.HasOne(x => x.Tellimus).WithMany(x => x.Read).HasForeignKey(x => x.TellimusId).OnDelete(DeleteBehavior.Cascade);
            t.HasOne(x => x.Toode).WithMany().HasForeignKey(x => x.ToodeId).OnDelete(DeleteBehavior.SetNull);
            t.ToTable("TellimuseRead", tabel => tabel.HasCheckConstraint("CK_Read_Kogus", "Kogus > 0"));
        });
    }
}

public class ToodedContextFactory : IDesignTimeDbContextFactory<ToodedContext>
{
    public ToodedContext CreateDbContext(string[] argumendid) => new();
}
