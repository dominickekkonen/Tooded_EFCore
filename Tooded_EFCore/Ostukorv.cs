namespace Tooded_EFCore;

public class OstukorviRida
{
    public int ToodeId { get; set; }
    public string Nimi { get; set; } = "";
    public decimal Hind { get; set; }
    public int Kogus { get; set; }
    public decimal Summa => Hind * Kogus;
    public override string ToString() => $"{Nimi} – {Kogus} × {Hind:F2} € = {Summa:F2} €";
}

public static class Ostukorv
{
    private static readonly List<OstukorviRida> read = new();
    public static IReadOnlyList<OstukorviRida> Read => read.AsReadOnly();
    public static decimal Kokku => read.Sum(r => r.Summa);

    public static void Lisa(Toode toode, int kogus)
    {
        var rida = read.SingleOrDefault(r => r.ToodeId == toode.Id);
        if (kogus <= 0 || kogus > toode.Kogus - (rida?.Kogus ?? 0))
            throw new InvalidOperationException("Soovitud kogust pole laos (arvestatud on ka ostukorvi).");
        if (rida != null && rida.Hind != toode.Hind)
            throw new InvalidOperationException("Hind on muutunud. Eemalda toode korvist ja lisa uuesti.");
        if (rida == null)
            read.Add(new OstukorviRida { ToodeId = toode.Id, Nimi = toode.Toodenimetus, Hind = toode.Hind, Kogus = kogus });
        else rida.Kogus += kogus;
    }

    public static void Eemalda(int toodeId) => read.RemoveAll(r => r.ToodeId == toodeId);
    public static void Tuhjenda() => read.Clear();
}
