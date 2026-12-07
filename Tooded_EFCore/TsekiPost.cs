using System.Text.Json;
using MailKit.Security;
using MimeKit;

namespace Tooded_EFCore;

public class PostiSeaded
{
    public string Server { get; set; } = "";
    public int Port { get; set; } = 587;
    public string Saatja { get; set; } = "";
    public string Kasutajanimi { get; set; } = "";
    public string Parool { get; set; } = "";
    public static string Fail => Path.Combine(Kaustad.Andmed, "smtp.json");

    public static PostiSeaded Lae() => File.Exists(Fail)
        ? JsonSerializer.Deserialize<PostiSeaded>(File.ReadAllText(Fail)) ?? new() : new();

    public void Kontrolli()
    {
        if (string.IsNullOrWhiteSpace(Server) || (Port != 587 && Port != 465))
            throw new InvalidOperationException("Sisesta SMTP server ja turvaline port 587 või 465.");
        KasutajaTeenus.KontrolliEmail(Saatja);
        if (string.IsNullOrWhiteSpace(Kasutajanimi) || string.IsNullOrWhiteSpace(Parool))
            throw new InvalidOperationException("Sisesta SMTP kasutajanimi ja rakenduse parool.");
    }

    public void Salvesta()
    {
        Kontrolli();
        Kaustad.Loo();
        File.WriteAllText(Fail, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}

public static class TsekiPost
{
    public static MimeMessage LooKiri(PostiSeaded seaded, string saaja, string pdf)
    {
        seaded.Kontrolli();
        string aadress = KasutajaTeenus.KontrolliEmail(saaja);
        if (!File.Exists(pdf)) throw new InvalidOperationException("Genereeri kõigepealt PDF-arve.");
        var kiri = new MimeMessage();
        kiri.From.Add(MailboxAddress.Parse(seaded.Saatja));
        kiri.To.Add(MailboxAddress.Parse(aadress));
        kiri.Subject = "Teie arve – Toodete pood";
        var sisu = new BodyBuilder { TextBody = "Tere!\n\nTeie ostu PDF-arve on manuses.\nAitäh ostu eest!" };
        sisu.Attachments.Add(Path.GetFileName(pdf), File.ReadAllBytes(pdf), ContentType.Parse("application/pdf"));
        kiri.Body = sisu.ToMessageBody();
        return kiri;
    }

    public static async Task SaadaAsync(PostiSeaded seaded, string saaja, string pdf)
    {
        using var kiri = LooKiri(seaded, saaja, pdf);
        using var klient = new MailKit.Net.Smtp.SmtpClient { Timeout = 30000 };
        using var katkestus = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        var turve = seaded.Port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;
        await klient.ConnectAsync(seaded.Server.Trim(), seaded.Port, turve, katkestus.Token);
        await klient.AuthenticateAsync(seaded.Kasutajanimi, seaded.Parool, katkestus.Token);
        await klient.SendAsync(new MailKit.SendRequest(kiri), katkestus.Token);
        await klient.DisconnectAsync(true, katkestus.Token);
    }
}
