namespace Tooded_EFCore;

public class Kategooria
{
    public int Id { get; set; }
    public string Kategooria_nimetus { get; set; } = "";
    public string? Kirjeldus { get; set; }
    public List<Toode> Tooted { get; set; } = new();
}

public class Toode
{
    public int Id { get; set; }
    public string? Tootekood { get; set; }
    public string Toodenimetus { get; set; } = "";
    public int Kogus { get; set; }
    public decimal Hind { get; set; }
    public string? Pilt { get; set; }
    public int KategooriaId { get; set; }
    public Kategooria? Kategooria { get; set; }
}

public class Kasutaja
{
    public int Id { get; set; }
    public string Nimi { get; set; } = "";
    public string Email { get; set; } = "";
    public string ParoolHash { get; set; } = "";
    public string Roll { get; set; } = "kasutaja";
}

public class Tellimus
{
    public int Id { get; set; }
    public int KasutajaId { get; set; }
    public Kasutaja? Kasutaja { get; set; }
    public string OstjaNimi { get; set; } = "";
    public string OstjaEmail { get; set; } = "";
    public DateTime Aeg { get; set; }
    public decimal Summa { get; set; }
    public List<TellimuseRida> Read { get; set; } = new();
}

public class TellimuseRida
{
    public int Id { get; set; }
    public int TellimusId { get; set; }
    public Tellimus? Tellimus { get; set; }
    public int? ToodeId { get; set; }
    public Toode? Toode { get; set; }
    public string ToodeNimi { get; set; } = "";
    public int Kogus { get; set; }
    public decimal Hind { get; set; }
    public decimal Summa => Hind * Kogus;
}
