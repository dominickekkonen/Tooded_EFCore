using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public class Form3 : Form
{
    private readonly TabControl vahelehed = new() { Name = "kategooriad", Dock = DockStyle.Fill };
    private readonly ComboBox jarjestus = new() { Name = "jarjestus", DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly TextBox otsing = new() { PlaceholderText = "Otsi nime või tootekoodi", Width = 240 };
    private readonly Label korviSumma = new() { AutoSize = true, Margin = new Padding(12) };

    public Form3()
    {
        if (AktiivneKasutaja.Id <= 0) throw new UnauthorizedAccessException("Logi sisse.");
        VaateAbi.Vorm(this, "Pood", 1050, 720);
        jarjestus.Items.AddRange(new object[] { "Nimetus A–Z", "Hind kasvavalt", "Hind kahanevalt" });
        jarjestus.SelectedIndex = 0;
        var riba = VaateAbi.Riba(100);
        riba.Controls.AddRange(new Control[] { otsing, jarjestus,
            VaateAbi.Nupp("Värskenda", (_, _) => Lae()),
            VaateAbi.Nupp("Ostukorv ja arve", (_, _) => { using var vorm = new ArveForm(); vorm.ShowDialog(this); Lae(); }), korviSumma });
        Controls.Add(vahelehed);
        Controls.Add(riba);
        Shown += (_, _) => Lae();
        jarjestus.SelectedIndexChanged += (_, _) => Lae();
        otsing.TextChanged += (_, _) => Lae();
    }

    private void Lae()
    {
        VaateAbi.Proovi(() =>
        {
            int valitud = vahelehed.SelectedIndex;
            PildiAbi.Vabasta(vahelehed);
            foreach (TabPage vana in vahelehed.TabPages.Cast<TabPage>().ToList()) vana.Dispose();
            vahelehed.TabPages.Clear();
            using var db = new ToodedContext();
            var kategooriad = db.Kategooriad.AsNoTracking().OrderBy(k => k.Kategooria_nimetus).ToList();
            var tooted = db.Tooted.AsNoTracking().ToList();
            foreach (var kategooria in kategooriad)
            {
                var leht = new TabPage(kategooria.Kategooria_nimetus);
                var kaardid = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
                var valik = tooted.Where(t => t.KategooriaId == kategooria.Id)
                    .Where(t => t.Toodenimetus.Contains(otsing.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                        || (t.Tootekood?.Contains(otsing.Text.Trim(), StringComparison.OrdinalIgnoreCase) ?? false));
                valik = jarjestus.SelectedIndex switch
                {
                    1 => valik.OrderBy(t => t.Hind).ThenBy(t => t.Toodenimetus),
                    2 => valik.OrderByDescending(t => t.Hind).ThenBy(t => t.Toodenimetus),
                    _ => valik.OrderBy(t => t.Toodenimetus)
                };
                foreach (var toode in valik) kaardid.Controls.Add(Kaart(toode));
                if (kaardid.Controls.Count == 0) kaardid.Controls.Add(new Label { Text = "Tooteid ei leitud.", AutoSize = true, Margin = new Padding(20) });
                leht.Controls.Add(kaardid);
                vahelehed.TabPages.Add(leht);
            }
            if (valitud >= 0 && valitud < vahelehed.TabCount) vahelehed.SelectedIndex = valitud;
            NaitaSummat();
        });
    }

    private void NaitaSummat() => korviSumma.Text = $"Ostukorv: {Ostukorv.Kokku:F2} €";

    private Control Kaart(Toode toode)
    {
        var paneel = new Panel { Width = 220, Height = 335, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(10), Name = "toode_" + toode.Id };
        var pilt = new PictureBox { Left = 10, Top = 10, Width = 195, Height = 145, SizeMode = PictureBoxSizeMode.Zoom, Image = PildiAbi.Lae(toode.Pilt) };
        pilt.Click += (_, _) => MessageBox.Show(this, $"{toode.Toodenimetus}\nHind: {toode.Hind:F2} €\nLaos: {toode.Kogus} tk\nTootekood: {toode.Tootekood ?? "puudub"}", "Toote andmed");
        var silt = new Label { Left = 10, Top = 165, Width = 195, Height = 44, AutoEllipsis = true,
            Text = toode.Toodenimetus };
        var hind = new Label { Left = 10, Top = 214, Width = 195, Height = 25, Text = $"Hind: {toode.Hind:F2} €" };
        var laoseis = new Label { Left = 10, Top = 241, Width = 195, Height = 25, Text = $"Laos: {toode.Kogus} tk" };
        var kogus = new NumericUpDown { Left = 10, Top = 275, Width = 60, Minimum = 1, Maximum = Math.Max(1, toode.Kogus), Value = 1, Enabled = toode.Kogus > 0 };
        var nupp = VaateAbi.Nupp("Lisa korvi", (_, _) => VaateAbi.Proovi(() =>
        {
            using var db = new ToodedContext();
            var varskendatud = db.Tooted.AsNoTracking().SingleOrDefault(t => t.Id == toode.Id)
                ?? throw new InvalidOperationException("Toode on kustutatud. Värskenda vaadet.");
            if (varskendatud.Hind != toode.Hind) throw new InvalidOperationException("Hind on muutunud. Värskenda vaadet.");
            Ostukorv.Lisa(varskendatud, (int)kogus.Value);
            NaitaSummat();
        }), "lisaKorvi");
        nupp.Location = new Point(80, 270);
        nupp.Enabled = toode.Kogus > 0;
        paneel.Controls.AddRange(new Control[] { pilt, silt, hind, laoseis, kogus, nupp });
        return paneel;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) PildiAbi.Vabasta(this);
        base.Dispose(disposing);
    }
}
