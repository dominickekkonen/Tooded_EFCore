using System.Globalization;
using PdfSharpCore.Drawing;
using PdfSharpCore.Fonts;
using PdfSharpCore.Pdf;

namespace Tooded_EFCore;

public sealed class ArveFondid : IFontResolver
{
    public string DefaultFontName => "DejaVu Sans";
    public FontResolverInfo ResolveTypeface(string perekonnaNimi, bool rasvane, bool kaldkiri) =>
        new(rasvane ? "DejaVuSans-Bold" : "DejaVuSans");

    public byte[] GetFont(string fondiNimi)
    {
        string nimi = fondiNimi == "DejaVuSans-Bold" ? "DejaVuSans-Bold" : "DejaVuSans";
        using var voog = typeof(ArveFondid).Assembly.GetManifestResourceStream($"Tooded_EFCore.Fonts.{nimi}.ttf")
            ?? throw new InvalidOperationException("Arve font puudub.");
        using var koopia = new MemoryStream();
        voog.CopyTo(koopia);
        return koopia.ToArray();
    }
}

public static class ArvePdf
{
    private static readonly CultureInfo kultuur = CultureInfo.GetCultureInfo("et-EE");

    public static string Loo(Tellimus tellimus, string? sihtkaust = null)
    {
        // Määratakse üks kord enne esimese XFont-i loomist.
        if (GlobalFontSettings.FontResolver is not ArveFondid)
            GlobalFontSettings.FontResolver = new ArveFondid();
        string kaust = sihtkaust ?? Kaustad.Arved;
        Directory.CreateDirectory(kaust);
        string fail = Path.Combine(kaust, $"Arve_{tellimus.Id:D6}.pdf");
        string ajutine = Path.Combine(kaust, Guid.NewGuid().ToString("N") + ".tmp");
        using var dokument = new PdfDocument();
        dokument.Info.Title = $"Arve {tellimus.Id}";
        dokument.Info.Author = "Toodete pood";
        var font = new XFont("DejaVu Sans", 10, XFontStyle.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode));
        var paks = new XFont("DejaVu Sans", 12, XFontStyle.Bold, new XPdfFontOptions(PdfFontEncoding.Unicode));
        XGraphics? joonis = null;
        double y = 0;
        void UusLeht()
        {
            joonis?.Dispose();
            var leht = dokument.AddPage();
            leht.Size = PdfSharpCore.PageSize.A4;
            joonis = XGraphics.FromPdfPage(leht);
            joonis.DrawString($"Arve nr {tellimus.Id} – Toodete pood", paks, XBrushes.Black, 40, 45);
            joonis.DrawString($"Kuupäev: {tellimus.Aeg:dd.MM.yyyy HH:mm}    Leht {dokument.PageCount}", font, XBrushes.Black, 40, 67);
            y = 92;
        }
        void Rida(string tekst, XFont? kirjastiil = null)
        {
            if (y > 790) UusLeht();
            joonis!.DrawString(tekst, kirjastiil ?? font, XBrushes.Black, 40, y);
            y += 17;
        }
        IEnumerable<string> Murra(string tekst)
        {
            string rida = "";
            foreach (char taht in tekst.Replace('\r', ' ').Replace('\n', ' '))
            {
                if (joonis!.MeasureString(rida + taht, font).Width > 500)
                {
                    yield return rida;
                    rida = "";
                }
                rida += taht;
            }
            if (rida.Length > 0) yield return rida;
        }
        try
        {
            UusLeht();
            foreach (string rida in Murra("Ostja: " + tellimus.OstjaNimi + " (" + tellimus.OstjaEmail + ")")) Rida(rida);
            Rida("");
            foreach (var rida in tellimus.Read.OrderBy(r => r.Id))
            {
                foreach (string osa in Murra(rida.ToodeNimi)) Rida(osa);
                Rida($"    {rida.Kogus} × {rida.Hind.ToString("F2", kultuur)} € = {rida.Summa.ToString("F2", kultuur)} €");
            }
            Rida("");
            Rida($"Kokku: {tellimus.Summa.ToString("F2", kultuur)} €", paks);
            joonis?.Dispose();
            joonis = null;
            dokument.Save(ajutine);
            File.Move(ajutine, fail, true);
            return fail;
        }
        finally
        {
            joonis?.Dispose();
            if (File.Exists(ajutine)) File.Delete(ajutine);
        }
    }
}
