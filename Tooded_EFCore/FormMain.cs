namespace Tooded_EFCore;

public class FormMain : Form
{
    public bool LogiValja { get; private set; }

    public FormMain()
    {
        if (AktiivneKasutaja.Id <= 0) throw new UnauthorizedAccessException("Logi sisse.");
        VaateAbi.Vorm(this, $"Peamenüü – {AktiivneKasutaja.Nimi} ({AktiivneKasutaja.Roll})", 490, 330);
        var nupud = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(30), WrapContents = false };
        var haldus = VaateAbi.Nupp("Tootehaldus", (_, _) => { using var vorm = new Form2(); vorm.ShowDialog(this); }, "haldus");
        haldus.Enabled = AktiivneKasutaja.OnAdmin;
        var pood = VaateAbi.Nupp("Pood", (_, _) => { using var vorm = new Form3(); vorm.ShowDialog(this); }, "pood");
        var arve = VaateAbi.Nupp("Ostukorv ja arve", (_, _) => { using var vorm = new ArveForm(); vorm.ShowDialog(this); }, "arve");
        var valju = VaateAbi.Nupp("Logi välja", (_, _) => { LogiValja = true; Close(); });
        foreach (var nupp in new[] { haldus, pood, arve, valju }) nupp.Width = 400;
        nupud.Controls.AddRange(new Control[] { haldus, pood, arve, valju });
        Controls.Add(nupud);
    }
}
