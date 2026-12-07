using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public static class AktiivneKasutaja
{
    public static int Id { get; private set; }
    public static string Nimi { get; private set; } = "";
    public static string Email { get; private set; } = "";
    public static string Roll { get; private set; } = "";
    public static bool OnAdmin => Id > 0 && Roll == "admin";

    public static void Alusta(Kasutaja kasutaja)
    {
        Ostukorv.Tuhjenda();
        Id = kasutaja.Id;
        Nimi = kasutaja.Nimi;
        Email = kasutaja.Email;
        Roll = kasutaja.Roll;
    }

    public static void Lopeta()
    {
        Id = 0;
        Nimi = Email = Roll = "";
        Ostukorv.Tuhjenda();
    }

    public static void NouaAdmin()
    {
        if (!OnAdmin) throw new UnauthorizedAccessException("Tootehaldus on lubatud ainult administraatorile.");
    }
}

public static class PasswordHelper
{
    public static string Hash(string parool) => BCrypt.Net.BCrypt.HashPassword(parool, workFactor: 11);
    public static bool Verify(string parool, string rasi) => BCrypt.Net.BCrypt.Verify(parool, rasi);
}

public static class KasutajaTeenus
{
    public static string KontrolliEmail(string email)
    {
        string puhas = email.Trim().ToLowerInvariant();
        if (puhas.Length > 254 || !MailAddress.TryCreate(puhas, out var aadress) || aadress.Address != puhas)
            throw new InvalidOperationException("Sisesta korrektne e-posti aadress.");
        return puhas;
    }

    public static Kasutaja? LogiSisse(ToodedContext db, string email, string parool)
    {
        string puhas = KontrolliEmail(email);
        var kasutaja = db.Kasutajad.AsNoTracking().SingleOrDefault(k => k.Email == puhas);
        return kasutaja != null && PasswordHelper.Verify(parool, kasutaja.ParoolHash) ? kasutaja : null;
    }

    public static void Registreeri(ToodedContext db, string nimi, string email, string parool)
    {
        string puhas = KontrolliEmail(email);
        if (string.IsNullOrWhiteSpace(nimi) || nimi.Trim().Length > 100)
            throw new InvalidOperationException("Sisesta nimi (kuni 100 märki).");
        if (parool.Length < 8 || parool.Length > 64)
            throw new InvalidOperationException("Parool peab olema 8–64 märki.");
        if (db.Kasutajad.Any(k => k.Email == puhas))
            throw new InvalidOperationException("See e-post on juba registreeritud.");
        db.Kasutajad.Add(new Kasutaja { Nimi = nimi.Trim(), Email = puhas, ParoolHash = PasswordHelper.Hash(parool), Roll = "kasutaja" });
        db.SaveChanges();
    }

    public static void Algandmed(ToodedContext db)
    {
        if (db.Kasutajad.Any()) return;
        db.Kasutajad.AddRange(
            new Kasutaja { Nimi = "Admin", Email = "admin@admin.ee", ParoolHash = PasswordHelper.Hash("admin123"), Roll = "admin" },
            new Kasutaja { Nimi = "Kasutaja", Email = "kasutaja@pood.ee", ParoolHash = PasswordHelper.Hash("kasutaja123"), Roll = "kasutaja" });
        db.SaveChanges();
    }
}
