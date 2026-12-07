namespace Tooded_EFCore;

public static class Kaustad
{
    public static string Andmed => Environment.GetEnvironmentVariable("TOODED_ANDMED_KAUST")
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ToodedApp");
    public static string Pildid => Path.Combine(Andmed, "Images");
    public static string Arved => Path.Combine(Andmed, "Arved");
    public static string Andmebaas => Path.Combine(Andmed, "tooded.db");

    public static void Loo()
    {
        Directory.CreateDirectory(Pildid);
        Directory.CreateDirectory(Arved);
    }

    public static string? PildiTee(string? failinimi)
    {
        if (string.IsNullOrWhiteSpace(failinimi) || Path.GetFileName(failinimi) != failinimi)
            return null;
        return Path.Combine(Pildid, failinimi);
    }

    public static string KopeeriPilt(string lahtefail)
    {
        Loo();
        string laiend = Path.GetExtension(lahtefail).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" }.Contains(laiend))
            throw new InvalidOperationException("Vali JPG, PNG, BMP või GIF pilt.");
        string nimi = Guid.NewGuid().ToString("N") + laiend;
        File.Copy(lahtefail, Path.Combine(Pildid, nimi));
        return nimi;
    }
}
