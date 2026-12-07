using System.Diagnostics;

namespace Tooded_EFCore;

public class ArveForm : Form
{
    private readonly DataGridView korviTabel = VaateAbi.Tabel("ostukorv");
    private readonly DataGridView ajalooTabel = VaateAbi.Tabel("ajalugu");
    private readonly DataGridView arveRead = VaateAbi.Tabel("arveRead");
    private readonly Label kokku = new() { AutoSize = true, Margin = new Padding(12) };
    private readonly Label arveSilt = new() { AutoSize = true, Margin = new Padding(10) };
    private readonly TextBox saaja = new() { Name = "saaja", Width = 280, MaxLength = 254, PlaceholderText = "Saaja e-post" };
    private readonly TabControl vahelehed = new() { Dock = DockStyle.Fill };
    private Tellimus? valitudArve;
    private bool laadimine;
    private bool saatmine;

    public ArveForm()
    {
        if (AktiivneKasutaja.Id <= 0) throw new UnauthorizedAccessException("Logi sisse.");
        VaateAbi.Vorm(this, "Ostukorv ja arve", 1050, 740);
        saaja.Text = AktiivneKasutaja.Email;
        var korv = new TabPage("Ostukorv");
        var korviNupud = VaateAbi.Riba(100);
        korviNupud.Dock = DockStyle.Bottom;
        korviNupud.Controls.AddRange(new Control[] {
            VaateAbi.Nupp("Eemalda valitud rida", (_, _) => Eemalda()),
            VaateAbi.Nupp("Kinnita ost ja loo PDF", (_, _) => Kinnita(), "kinnita"), kokku,
            new Label { Text = "Õppepood: kinnitamine salvestab tellimuse ja vähendab laoseisu. Päris makset ei tehta.", AutoSize = true, Margin = new Padding(10) } });
        korv.Controls.Add(korviTabel);
        korv.Controls.Add(korviNupud);
        var ajalugu = new TabPage("Minu arved");
        var jaotus = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, Height = 450, SplitterDistance = 190 };
        jaotus.Panel1.Controls.Add(ajalooTabel);
        jaotus.Panel2.Controls.Add(arveRead);
        ajalugu.Controls.Add(jaotus);
        vahelehed.TabPages.AddRange(new[] { korv, ajalugu });
        var arveNupud = VaateAbi.Riba(150);
        arveNupud.Dock = DockStyle.Bottom;
        arveNupud.Controls.AddRange(new Control[] {
            new Label { Text = "Valitud salvestatud arve:", AutoSize = true, Margin = new Padding(10) }, arveSilt,
            VaateAbi.Nupp("Loo / ava PDF", (_, _) => VaateAbi.Proovi(AvaPdf)),
            VaateAbi.Nupp("Ava arvete kaust", (_, _) => VaateAbi.Proovi(() => Ava(Kaustad.Arved))) });
        arveNupud.SetFlowBreak(arveNupud.Controls[^1], true);
        arveNupud.Controls.AddRange(new Control[] { saaja,
            VaateAbi.Nupp("Saada PDF e-postiga", async (_, _) => await SaadaAsync()),
            VaateAbi.Nupp("E-posti seaded…", (_, _) => VaateAbi.Proovi(() => { using var vorm = new PostiSeadeteForm(); vorm.ShowDialog(this); })) });
        Controls.Add(vahelehed);
        Controls.Add(arveNupud);
        ajalooTabel.SelectionChanged += (_, _) => ValiAjaloost();
        Shown += (_, _) => VaateAbi.Proovi(() => { NaitaKorvi(); LaeAjalugu(); });
        FormClosing += (_, e) => { if (saatmine) e.Cancel = true; };
    }

    private void NaitaKorvi()
    {
        korviTabel.DataSource = Ostukorv.Read.Select(r => new { r.ToodeId, r.Nimi, r.Kogus, r.Hind, r.Summa }).ToList();
        korviTabel.Columns[nameof(OstukorviRida.ToodeId)]!.Visible = false;
        foreach (string nimi in new[] { "Hind", "Summa" }) korviTabel.Columns[nimi]!.DefaultCellStyle.Format = "F2";
        kokku.Text = $"Kokku: {Ostukorv.Kokku:F2} €";
    }

    private void Eemalda()
    {
        if (korviTabel.SelectedRows.Count == 0) { MessageBox.Show("Vali ostukorvist rida."); return; }
        int id = Convert.ToInt32(korviTabel.SelectedRows[0].Cells[nameof(OstukorviRida.ToodeId)].Value);
        Ostukorv.Eemalda(id);
        NaitaKorvi();
    }

    private void Kinnita()
    {
        VaateAbi.Proovi(() =>
        {
            if (Ostukorv.Read.Count == 0) throw new InvalidOperationException("Ostukorv on tühi.");
            if (MessageBox.Show(this, $"Kas kinnitada ost summas {Ostukorv.Kokku:F2} €?", "Kinnita ost",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            using (var db = new ToodedContext()) valitudArve = ArveOst.Salvesta(db, Ostukorv.Read);
            Ostukorv.Tuhjenda();
            NaitaKorvi();
            LaeAjalugu(valitudArve.Id);
            vahelehed.SelectedIndex = 1;
            // Kui PDF loomine ebaõnnestub, jääb tellimus alles. Ajaloost saab uuesti proovida.
            AvaPdf();
        });
    }

    private void LaeAjalugu(int? id = null)
    {
        laadimine = true;
        try
        {
            using var db = new ToodedContext();
            ajalooTabel.DataSource = ArveOst.Ajalugu(db).Select(t => new { t.Id, t.Aeg, t.Summa }).ToList();
            ajalooTabel.Columns["Summa"]!.DefaultCellStyle.Format = "F2";
            ajalooTabel.ClearSelection();
            ajalooTabel.CurrentCell = null;
            if (id.HasValue)
                foreach (DataGridViewRow rida in ajalooTabel.Rows)
                    if (Convert.ToInt32(rida.Cells["Id"].Value) == id.Value) rida.Selected = true;
        }
        finally { laadimine = false; }
        if (id.HasValue) ValiAjaloost();
        else arveSilt.Text = "Vali arve vahelehelt „Minu arved“.";
    }

    private void ValiAjaloost()
    {
        if (laadimine || ajalooTabel.SelectedRows.Count == 0) return;
        VaateAbi.Proovi(() =>
        {
            int id = Convert.ToInt32(ajalooTabel.SelectedRows[0].Cells["Id"].Value);
            using var db = new ToodedContext();
            valitudArve = ArveOst.Lae(db, id);
            arveRead.DataSource = valitudArve.Read.Select(r => new { r.ToodeNimi, r.Kogus, r.Hind, r.Summa }).ToList();
            foreach (string nimi in new[] { "Hind", "Summa" }) arveRead.Columns[nimi]!.DefaultCellStyle.Format = "F2";
            arveSilt.Text = $"Nr {id}, {valitudArve.Summa:F2} €";
        });
    }

    private string LooPdf()
    {
        if (valitudArve == null) throw new InvalidOperationException("Kinnita ost või vali salvestatud arve ajaloost.");
        return ArvePdf.Loo(valitudArve);
    }

    private static void Ava(string tee) => Process.Start(new ProcessStartInfo(tee) { UseShellExecute = true });
    private void AvaPdf() => Ava(LooPdf());

    private async Task SaadaAsync()
    {
        if (saatmine) return;
        try
        {
            string aadress = KasutajaTeenus.KontrolliEmail(saaja.Text);
            var seaded = PostiSeaded.Lae();
            seaded.Kontrolli();
            string pdf = LooPdf();
            saatmine = true;
            Enabled = false;
            UseWaitCursor = true;
            await TsekiPost.SaadaAsync(seaded, aadress, pdf);
            MessageBox.Show(this, "Arve on saadetud.", "E-post");
        }
        catch (Exception viga) { MessageBox.Show(this, "Saatmine ebaõnnestus. Tellimus on alles; saad uuesti proovida.\n" + viga.Message, "E-post"); }
        finally { saatmine = false; Enabled = true; UseWaitCursor = false; }
    }
}
