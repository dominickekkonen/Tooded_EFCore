using System.Data;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public static class ArveOst
{
    public static Tellimus Salvesta(ToodedContext db, IReadOnlyList<OstukorviRida> korv)
    {
        if (AktiivneKasutaja.Id <= 0) throw new UnauthorizedAccessException("Logi kõigepealt sisse.");
        if (korv.Count == 0) throw new InvalidOperationException("Ostukorv on tühi.");
        if (korv.Select(r => r.ToodeId).Distinct().Count() != korv.Count)
            throw new InvalidOperationException("Ostukorvis on korduvad read.");

        // SQLite lukustab kirjutamise enne laoseisu lugemist. Kõik read salvestuvad koos.
        using var tehing = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var ostja = db.Kasutajad.AsNoTracking().SingleOrDefault(k => k.Id == AktiivneKasutaja.Id)
            ?? throw new InvalidOperationException("Kasutajat ei leitud.");
        var tellimus = new Tellimus
        {
            KasutajaId = ostja.Id, OstjaNimi = ostja.Nimi, OstjaEmail = ostja.Email, Aeg = DateTime.Now
        };
        var muudatused = new List<(Toode Toode, int Kogus)>();
        foreach (var rida in korv)
        {
            var toode = db.Tooted.SingleOrDefault(t => t.Id == rida.ToodeId)
                ?? throw new InvalidOperationException($"{rida.Nimi}: toode on kustutatud. Eemalda see korvist.");
            if (rida.Kogus <= 0 || rida.Kogus > toode.Kogus)
                throw new InvalidOperationException($"{toode.Toodenimetus}: laos on {toode.Kogus} tk. Muuda ostukorvi.");
            if (rida.Hind != toode.Hind)
                throw new InvalidOperationException($"{toode.Toodenimetus}: hind on muutunud. Eemalda toode ja lisa uuesti.");
            if (toode.Hind < 0) throw new InvalidOperationException("Toote hind ei sobi.");
            muudatused.Add((toode, rida.Kogus));
            tellimus.Read.Add(new TellimuseRida
            {
                ToodeId = toode.Id, ToodeNimi = toode.Toodenimetus, Kogus = rida.Kogus, Hind = toode.Hind
            });
        }
        tellimus.Summa = tellimus.Read.Sum(r => r.Summa);
        if (tellimus.Summa > 99999999.99m) throw new InvalidOperationException("Tellimuse summa on liiga suur.");
        foreach (var muudatus in muudatused) muudatus.Toode.Kogus -= muudatus.Kogus;
        db.Tellimused.Add(tellimus);
        db.SaveChanges();
        tehing.Commit();
        return tellimus;
    }

    public static List<Tellimus> Ajalugu(ToodedContext db) => db.Tellimused.AsNoTracking()
        .Where(t => t.KasutajaId == AktiivneKasutaja.Id).OrderByDescending(t => t.Id).ToList();

    public static Tellimus Lae(ToodedContext db, int id) => db.Tellimused.AsNoTracking()
        .Include(t => t.Read).SingleOrDefault(t => t.Id == id && t.KasutajaId == AktiivneKasutaja.Id)
        ?? throw new InvalidOperationException("Arvet ei leitud.");
}
