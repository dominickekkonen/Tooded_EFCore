using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MimeKit;
using PdfSharpCore.Pdf.IO;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Tooded_EFCore.Tests;

public class Nouded : IDisposable
{
    private readonly string kaust = Path.Combine(Path.GetTempPath(), "ToodedTestid_" + Guid.NewGuid().ToString("N"));

    public Nouded()
    {
        Environment.SetEnvironmentVariable("TOODED_ANDMED_KAUST", kaust);
        using var db = UusDb();
        KasutajaTeenus.Algandmed(db);
        AktiivneKasutaja.Alusta(db.Kasutajad.Single(k => k.Roll == "admin"));
    }

    private static ToodedContext UusDb()
    {
        var db = new ToodedContext();
        db.Database.Migrate();
        return db;
    }

    private static Toode Toode(ToodedContext db, string nimi = "Õun", int kogus = 10, decimal hind = 1.25m, string? kood = null) =>
        TooteTeenus.Salvesta(db, null, nimi, kogus, hind, 2, null, kood);

    [Fact]
    public void MigratsioonidKorduvadAndmeidKaotamata()
    {
        using var db = UusDb();
        var t = Toode(db);
        string rasi = db.Kasutajad.OrderBy(k => k.Id).First().ParoolHash;
        using var uuesti = UusDb();
        KasutajaTeenus.Algandmed(uuesti);
        Assert.Equal(3, uuesti.Kategooriad.Count());
        Assert.Equal(2, uuesti.Kasutajad.Count());
        Assert.Equal(t.Id, uuesti.Tooted.Single().Id);
        Assert.Equal(rasi, uuesti.Kasutajad.OrderBy(k => k.Id).First().ParoolHash);
        Assert.Equal(2, uuesti.Database.GetAppliedMigrations().Count());
        Assert.False(uuesti.Database.HasPendingModelChanges());
    }

    [Fact]
    public void TootekoodiMigratsioonSailitabVanaToote()
    {
        string fail = Path.Combine(kaust, "vana.db");
        var seaded = new DbContextOptionsBuilder<ToodedContext>().UseSqlite("Data Source=" + fail).Options;
        using var db = new ToodedContext(seaded);
        var migraator = db.GetService<IMigrator>();
        migraator.Migrate(db.Database.GetMigrations().First());
        // Jäljendab enne uue välja lisamist olemas olnud andmeid.
        db.Database.ExecuteSqlRaw("INSERT INTO Tooted (Toodenimetus,Kogus,Hind,KategooriaId) VALUES ('Vana toode',4,'2.50',2)");
        migraator.Migrate();
        var vana = db.Tooted.Single();
        Assert.Null(vana.Tootekood);
        Assert.Equal(4, vana.Kogus);
        Assert.Equal(2.50m, vana.Hind);
        vana.Tootekood = "VANA-1";
        db.SaveChanges();
    }

    [Fact]
    public void EmailLoginKasutabBCryptiJaOigeidRolle()
    {
        using var db = UusDb();
        var admin = KasutajaTeenus.LogiSisse(db, " ADMIN@ADMIN.EE ", "admin123");
        var kasutaja = KasutajaTeenus.LogiSisse(db, "kasutaja@pood.ee", "kasutaja123");
        Assert.Equal("admin", admin!.Roll);
        Assert.Equal("kasutaja", kasutaja!.Roll);
        Assert.StartsWith("$2", admin.ParoolHash);
        Assert.Null(KasutajaTeenus.LogiSisse(db, "admin@admin.ee", "vale"));
        Assert.Null(KasutajaTeenus.LogiSisse(db, "puudub@pood.ee", "admin123"));
        Assert.NotEqual(PasswordHelper.Hash("sama"), PasswordHelper.Hash("sama"));
    }

    [Fact]
    public void RegistreerimineNormaliseeribEmailiJaAnnabAinultTavarolli()
    {
        using var db = UusDb();
        KasutajaTeenus.Registreeri(db, "Uus", " UUS@POOD.EE ", "uusparool123");
        var uus = db.Kasutajad.Single(k => k.Email == "uus@pood.ee");
        Assert.Equal("kasutaja", uus.Roll);
        Assert.Throws<InvalidOperationException>(() => KasutajaTeenus.Registreeri(db, "Teine", "UUS@POOD.EE", "uusparool123"));
        Assert.Throws<InvalidOperationException>(() => KasutajaTeenus.KontrolliEmail("pole email"));
        Assert.Throws<InvalidOperationException>(() => KasutajaTeenus.KontrolliEmail("Nimi <keegi@pood.ee>"));
    }

    [Fact]
    public void TavarollEiSaaHaldustTeenuseKauduKasutada()
    {
        using var db = UusDb();
        var t = Toode(db);
        AktiivneKasutaja.Alusta(db.Kasutajad.Single(k => k.Roll == "kasutaja"));
        Assert.Throws<UnauthorizedAccessException>(() => Toode(db));
        Assert.Throws<UnauthorizedAccessException>(() => TooteTeenus.Kustuta(db, t.Id));
        Assert.Throws<UnauthorizedAccessException>(() => TooteTeenus.LisaKategooria(db, "Uus", null));
        Assert.Throws<UnauthorizedAccessException>(() => TooteTeenus.Csv(db.Tooted.ToList()));
    }

    [Fact]
    public void PilditaToodeSaabLisadaMuutaJaKustutada()
    {
        using var db = UusDb();
        var t = Toode(db);
        Assert.Null(t.Pilt);
        TooteTeenus.Salvesta(db, t.Id, "Pirn", 5, 2.50m, 3, null);
        Assert.Equal(3, db.Tooted.Single().KategooriaId);
        Assert.Throws<InvalidOperationException>(() => TooteTeenus.Kustuta(db, null));
        TooteTeenus.Kustuta(db, t.Id);
        Assert.Empty(db.Tooted);
    }

    [Fact]
    public void VigasedArvudNimedJaKategooriadEiSalvestu()
    {
        using var db = UusDb();
        Assert.Throws<InvalidOperationException>(() => Toode(db, kogus: -1));
        Assert.Throws<InvalidOperationException>(() => Toode(db, hind: -0.01m));
        Assert.Throws<InvalidOperationException>(() => Toode(db, hind: 1.005m));
        Assert.Throws<InvalidOperationException>(() => Toode(db, nimi: " "));
        Assert.Throws<InvalidOperationException>(() => TooteTeenus.Salvesta(db, null, "X", 1, 1m, 999, null));
        Assert.Empty(db.Tooted);
    }

    [Fact]
    public void TootekoodOnUnikaalneJaTyhjadLubatud()
    {
        using var db = UusDb();
        var t = Toode(db, kood: " sku-1 ");
        Assert.Equal("SKU-1", t.Tootekood);
        Assert.Throws<InvalidOperationException>(() => Toode(db, kood: "Sku-1"));
        Toode(db);
        Toode(db, kood: " ");
        Assert.Equal(3, db.Tooted.Count());
    }

    [Fact]
    public void KategooriaLisamineOnKordusteVastuKaitstud()
    {
        using var db = UusDb();
        TooteTeenus.LisaKategooria(db, "Uus", null);
        Assert.Throws<InvalidOperationException>(() => TooteTeenus.LisaKategooria(db, " uus ", null));
        Assert.Equal(4, db.Kategooriad.Count());
    }

    [Fact]
    public void KorvLiidabSamaTooteJaEiYletaLadu()
    {
        using var db = UusDb();
        var t = Toode(db, kogus: 3, hind: 0.10m);
        Ostukorv.Lisa(t, 1);
        Ostukorv.Lisa(t, 2);
        Assert.Single(Ostukorv.Read);
        Assert.Equal(0.30m, Ostukorv.Kokku);
        Assert.Throws<InvalidOperationException>(() => Ostukorv.Lisa(t, 1));
        Assert.Throws<InvalidOperationException>(() => Ostukorv.Lisa(t, 0));
        Ostukorv.Eemalda(t.Id);
        Assert.Empty(Ostukorv.Read);
    }

    [Fact]
    public void OstSalvestabOigeSummaJaAjaluguEiOstaUuesti()
    {
        using var db = UusDb();
        var t = Toode(db, hind: 2.65m);
        Ostukorv.Lisa(t, 2);
        using var ostuDb = new ToodedContext();
        var tellimus = ArveOst.Salvesta(ostuDb, Ostukorv.Read);
        Ostukorv.Tuhjenda();
        Assert.Equal(5.30m, tellimus.Summa);
        using var kontroll = new ToodedContext();
        Assert.Equal(8, kontroll.Tooted.Single().Kogus);
        Assert.Single(ArveOst.Ajalugu(kontroll));
        var arve = ArveOst.Lae(kontroll, tellimus.Id);
        ArvePdf.Loo(arve);
        ArvePdf.Loo(arve);
        Assert.Single(kontroll.Tellimused);
        Assert.Equal(8, kontroll.Tooted.Single().Kogus);
    }

    [Fact]
    public void ViganeTeineRidaEiMuudaYhtegiLaoseisu()
    {
        using var db = UusDb();
        var esimene = Toode(db, "Esimene", 10);
        var teine = Toode(db, "Teine", 0);
        var read = new List<OstukorviRida> {
            new() { ToodeId = esimene.Id, Hind = esimene.Hind, Kogus = 2 },
            new() { ToodeId = teine.Id, Hind = teine.Hind, Kogus = 1 } };
        using var ostuDb = new ToodedContext();
        Assert.Throws<InvalidOperationException>(() => ArveOst.Salvesta(ostuDb, read));
        using var kontroll = new ToodedContext();
        Assert.Equal(10, kontroll.Tooted.Find(esimene.Id)!.Kogus);
        Assert.Empty(kontroll.Tellimused);
    }

    [Fact]
    public void MuutunudHindJaKustutatudToodeBlokeerivadOstu()
    {
        using var db = UusDb();
        var t = Toode(db);
        Ostukorv.Lisa(t, 1);
        t.Hind += 1;
        db.SaveChanges();
        using (var ostuDb = new ToodedContext())
            Assert.Throws<InvalidOperationException>(() => ArveOst.Salvesta(ostuDb, Ostukorv.Read));
        TooteTeenus.Kustuta(db, t.Id);
        using var veel = new ToodedContext();
        Assert.Throws<InvalidOperationException>(() => ArveOst.Salvesta(veel, Ostukorv.Read));
        Assert.Empty(veel.Tellimused);
    }

    [Fact]
    public async Task KaksYheaegsetOstuEiMyyViimastToodetKaksKorda()
    {
        int id;
        using (var db = UusDb()) id = Toode(db, kogus: 1, hind: 1m).Id;
        async Task<bool> Osta() => await Task.Run(() =>
        {
            using var db = new ToodedContext();
            try
            {
                ArveOst.Salvesta(db, new List<OstukorviRida> { new() { ToodeId = id, Hind = 1m, Kogus = 1 } });
                return true;
            }
            catch (InvalidOperationException) { return false; }
        });
        var vastused = await Task.WhenAll(Osta(), Osta());
        Assert.Single(vastused, v => v);
        using var kontroll = new ToodedContext();
        Assert.Equal(0, kontroll.Tooted.Single().Kogus);
        Assert.Single(kontroll.Tellimused);
    }

    [Fact]
    public void ArveSailibPealeTooteKustutamistJaTeineKasutajaEiNaeSeda()
    {
        using var db = UusDb();
        var t = Toode(db);
        Ostukorv.Lisa(t, 1);
        Tellimus tellimus;
        using (var ostuDb = new ToodedContext()) tellimus = ArveOst.Salvesta(ostuDb, Ostukorv.Read);
        TooteTeenus.Kustuta(db, t.Id);
        using var kontroll = new ToodedContext();
        var rida = ArveOst.Lae(kontroll, tellimus.Id).Read.Single();
        Assert.Null(rida.ToodeId);
        Assert.Equal("Õun", rida.ToodeNimi);
        AktiivneKasutaja.Alusta(db.Kasutajad.Single(k => k.Roll == "kasutaja"));
        Assert.Empty(ArveOst.Ajalugu(kontroll));
        Assert.Throws<InvalidOperationException>(() => ArveOst.Lae(kontroll, tellimus.Id));
    }

    [Fact]
    public void ValjalogimineTyhjendabKorviJaOigused()
    {
        using var db = UusDb();
        Ostukorv.Lisa(Toode(db), 1);
        AktiivneKasutaja.Lopeta();
        Assert.False(AktiivneKasutaja.OnAdmin);
        Assert.Equal(0, AktiivneKasutaja.Id);
        Assert.Empty(Ostukorv.Read);
    }

    [Fact]
    public void MitmelehekuljelineUnicodePdfJaManusOnLoetavadJaFailPoleLukus()
    {
        var tellimus = new Tellimus { Id = 123, OstjaNimi = "Õie Äär", OstjaEmail = "oie@pood.ee", Aeg = new DateTime(2026, 11, 30, 12, 0, 0) };
        for (int i = 0; i < 120; i++)
            tellimus.Read.Add(new TellimuseRida { Id = i, ToodeNimi = "Õun, šokolaad, želee, köögiviljad ja Ülle " + new string('ö', 100), Hind = 1.23m, Kogus = 2 });
        tellimus.Summa = tellimus.Read.Sum(r => r.Summa);
        string fail = ArvePdf.Loo(tellimus);
        using (var pdf = PdfReader.Open(fail, PdfDocumentOpenMode.Import)) Assert.True(pdf.PageCount > 2);
        var seaded = new PostiSeaded { Server = "smtp.example.com", Saatja = "pood@example.com", Kasutajanimi = "demo", Parool = "demo" };
        using var kiri = TsekiPost.LooKiri(seaded, "saaja@example.com", fail);
        using var eml = new MemoryStream();
        kiri.WriteTo(eml);
        eml.Position = 0;
        using var loetud = MimeMessage.Load(eml);
        var manus = Assert.IsType<MimePart>(Assert.Single(loetud.Attachments));
        using var sisu = new MemoryStream();
        manus.Content!.DecodeTo(sisu);
        Assert.Equal(File.ReadAllBytes(fail), sisu.ToArray());
        Assert.Equal("application/pdf", manus.ContentType.MimeType);
        string? naidised = Environment.GetEnvironmentVariable("TOODED_TEST_ARTIFACTS");
        if (naidised != null)
        {
            Directory.CreateDirectory(naidised);
            File.Copy(fail, Path.Combine(naidised, "naidisarve.pdf"), true);
            File.WriteAllBytes(Path.Combine(naidised, "naidiskiri.eml"), eml.ToArray());
        }
        File.Move(fail, fail + ".teisaldatud");
        Assert.Throws<InvalidOperationException>(() => TsekiPost.LooKiri(seaded, "vale", fail + ".teisaldatud"));
    }

    [Fact]
    public void CsvKaitsebValemeidJaSailitabEestiTahed()
    {
        string csv = TooteTeenus.Csv(new[] { new Toode { Id = 1, Toodenimetus = "=ÕUN(1)", Hind = 1.23m, Tootekood = "A;B" } });
        Assert.Contains("\"'=ÕUN(1)\"", csv);
        Assert.Contains("\"A;B\"", csv);
        Assert.Contains("1.23", csv);
    }

    public void Dispose()
    {
        AktiivneKasutaja.Lopeta();
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        Directory.Delete(kaust, true);
        Environment.SetEnvironmentVariable("TOODED_ANDMED_KAUST", null);
    }
}
