using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public static class TooteTeenus
{
    public static Toode Salvesta(ToodedContext db, int? id, string nimi, int kogus, decimal hind,
        int kategooriaId, string? pilt, string? tootekood = null)
    {
        AktiivneKasutaja.NouaAdmin();
        nimi = nimi.Trim();
        if (nimi.Length == 0 || nimi.Length > 100)
            throw new InvalidOperationException("Sisesta toote nimi (kuni 100 märki).");
        if (kogus < 0) throw new InvalidOperationException("Kogus ei tohi olla negatiivne.");
        if (hind < 0 || hind > 99999999.99m || decimal.Round(hind, 2) != hind)
            throw new InvalidOperationException("Hind peab olema 0–99999999,99 ja kuni kahe komakohaga.");
        if (!db.Kategooriad.Any(k => k.Id == kategooriaId))
            throw new InvalidOperationException("Vali kategooria.");
        if (pilt != null && (pilt.Length > 200 || Path.GetFileName(pilt) != pilt))
            throw new InvalidOperationException("Pildi nimi ei sobi.");
        string? kood = string.IsNullOrWhiteSpace(tootekood) ? null : tootekood.Trim().ToUpperInvariant();
        if (kood?.Length > 40) throw new InvalidOperationException("Tootekood võib olla kuni 40 märki.");
        if (kood != null && db.Tooted.Any(t => t.Tootekood == kood && t.Id != id))
            throw new InvalidOperationException("See tootekood on juba kasutusel.");

        var toode = id.HasValue ? db.Tooted.Find(id.Value)
            ?? throw new InvalidOperationException("Toodet ei ole enam olemas.") : new Toode();
        toode.Toodenimetus = nimi;
        toode.Kogus = kogus;
        toode.Hind = hind;
        toode.KategooriaId = kategooriaId;
        toode.Pilt = pilt;
        toode.Tootekood = kood;
        if (!id.HasValue) db.Tooted.Add(toode);
        db.SaveChanges();
        return toode;
    }

    public static void Kustuta(ToodedContext db, int? id)
    {
        AktiivneKasutaja.NouaAdmin();
        if (!id.HasValue) throw new InvalidOperationException("Vali tabelist toode.");
        var toode = db.Tooted.Find(id.Value) ?? throw new InvalidOperationException("Toodet ei ole enam olemas.");
        db.Tooted.Remove(toode);
        db.SaveChanges();
    }

    public static void LisaKategooria(ToodedContext db, string nimi, string? kirjeldus)
    {
        AktiivneKasutaja.NouaAdmin();
        nimi = nimi.Trim();
        if (nimi.Length == 0 || nimi.Length > 100 || kirjeldus?.Length > 200)
            throw new InvalidOperationException("Kategooria nimi peab olema 1–100 märki, kirjeldus kuni 200 märki.");
        if (db.Kategooriad.AsEnumerable().Any(k => string.Equals(k.Kategooria_nimetus, nimi, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("See kategooria on juba olemas.");
        db.Kategooriad.Add(new Kategooria { Kategooria_nimetus = nimi, Kirjeldus = kirjeldus?.Trim() });
        db.SaveChanges();
    }

    public static string Csv(IEnumerable<Toode> tooted)
    {
        AktiivneKasutaja.NouaAdmin();
        var tekst = new StringBuilder("Id;Tootekood;Nimetus;Kategooria;Kogus;Hind\r\n");
        foreach (var t in tooted)
            tekst.AppendLine($"{t.Id};{Lahter(t.Tootekood ?? "")};{Lahter(t.Toodenimetus)};{Lahter(t.Kategooria?.Kategooria_nimetus ?? "")};{t.Kogus};{t.Hind.ToString("F2", CultureInfo.InvariantCulture)}");
        return tekst.ToString();
    }

    private static string Lahter(string tekst)
    {
        // Arvutustabel ei tohi tootenime valemina käivitada.
        if (tekst.TrimStart().StartsWith('=') || tekst.TrimStart().StartsWith('+') ||
            tekst.TrimStart().StartsWith('-') || tekst.TrimStart().StartsWith('@')) tekst = "'" + tekst;
        return "\"" + tekst.Replace("\"", "\"\"") + "\"";
    }
}
