using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public class Form2 : Form
{
    private readonly DataGridView tabel = VaateAbi.Tabel("tooted");
    private readonly TextBox nimi = new() { Name = "nimi", MaxLength = 100 };
    private readonly TextBox kood = new() { Name = "tootekood", MaxLength = 40 };
    private readonly NumericUpDown kogus = new() { Name = "kogus", Maximum = int.MaxValue };
    private readonly NumericUpDown hind = new() { Name = "hind", DecimalPlaces = 2, Maximum = 99999999.99m };
    private readonly ComboBox kategooria = new() { Name = "kategooria", DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly PictureBox eelvaade = new() { SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
    private readonly TextBox otsing = new() { PlaceholderText = "Otsi nime või tootekoodi", Width = 240 };
    private readonly CheckBox vaheLaos = new() { Text = "Ainult laoseis ≤ 5", AutoSize = true, Margin = new Padding(12) };
    private int? valitudId;
    private string? olemasolevPilt;
    private string? uusPilt;
    private bool laadimine;

    public Form2()
    {
        AktiivneKasutaja.NouaAdmin();
        VaateAbi.Vorm(this, "Tootehaldur", 1050, 720);
        var sisestus = new Panel { Dock = DockStyle.Top, Height = 245 };
        LisaVali(sisestus, "Tootenimetus", nimi, 15, 15, 270);
        LisaVali(sisestus, "Tootekood (valikuline)", kood, 310, 15, 220);
        LisaVali(sisestus, "Kogus", kogus, 15, 80, 120);
        LisaVali(sisestus, "Hind (€)", hind, 160, 80, 125);
        LisaVali(sisestus, "Kategooria", kategooria, 310, 80, 220);
        eelvaade.SetBounds(560, 15, 180, 150);
        sisestus.Controls.Add(eelvaade);
        var valiPilt = VaateAbi.Nupp("Vali pilt…", (_, _) => ValiPilt());
        valiPilt.Location = new Point(760, 25);
        var eemaldaPilt = VaateAbi.Nupp("Eemalda pilt", (_, _) => { uusPilt = olemasolevPilt = null; PildiAbi.Sea(eelvaade, null); });
        eemaldaPilt.Location = new Point(760, 70);
        var lisaKategooria = VaateAbi.Nupp("Lisa kategooria", (_, _) => LisaKategooria(), "lisaKategooria");
        lisaKategooria.Location = new Point(760, 115);
        sisestus.Controls.AddRange(new Control[] { valiPilt, eemaldaPilt, lisaKategooria });
        var nupud = VaateAbi.Riba();
        nupud.Dock = DockStyle.Bottom;
        nupud.Controls.AddRange(new Control[] {
            VaateAbi.Nupp("Lisa uus toode", (_, _) => Salvesta(false), "lisa"),
            VaateAbi.Nupp("Muuda valitud", (_, _) => Salvesta(true), "muuda"),
            VaateAbi.Nupp("Kustuta", (_, _) => Kustuta(), "kustuta"),
            VaateAbi.Nupp("Tühjenda väljad", (_, _) => Tuhjenda(), "tuhjenda"),
            VaateAbi.Nupp("Ekspordi CSV…", (_, _) => Ekspordi()) });
        sisestus.Controls.Add(nupud);
        var filter = VaateAbi.Riba();
        filter.Controls.AddRange(new Control[] { otsing, vaheLaos, VaateAbi.Nupp("Värskenda", (_, _) => LaeTooted()) });
        Controls.Add(tabel);
        Controls.Add(filter);
        Controls.Add(sisestus);
        tabel.SelectionChanged += (_, _) => ValiRida();
        otsing.TextChanged += (_, _) => LaeTooted();
        vaheLaos.CheckedChanged += (_, _) => LaeTooted();
        Shown += (_, _) => VaateAbi.Proovi(() => { LaeKategooriad(); LaeTooted(); });
    }

    private static void LisaVali(Control vanem, string tekst, Control vali, int x, int y, int laius)
    {
        vanem.Controls.Add(new Label { Text = tekst, Left = x, Top = y, Width = laius, Height = 24 });
        vali.SetBounds(x, y + 27, laius, 29);
        vanem.Controls.Add(vali);
    }

    private void LaeKategooriad(int? id = null)
    {
        using var db = new ToodedContext();
        kategooria.DisplayMember = nameof(Kategooria.Kategooria_nimetus);
        kategooria.ValueMember = nameof(Kategooria.Id);
        kategooria.DataSource = db.Kategooriad.AsNoTracking().OrderBy(k => k.Kategooria_nimetus).ToList();
        if (id.HasValue) kategooria.SelectedValue = id.Value;
        else kategooria.SelectedIndex = -1;
    }

    private void LaeTooted()
    {
        VaateAbi.Proovi(() =>
        {
            using var db = new ToodedContext();
            string otsitav = otsing.Text.Trim();
            var tooted = db.Tooted.AsNoTracking().Include(t => t.Kategooria).ToList()
                .Where(t => t.Toodenimetus.Contains(otsitav, StringComparison.OrdinalIgnoreCase)
                    || (t.Tootekood?.Contains(otsitav, StringComparison.OrdinalIgnoreCase) ?? false))
                .Where(t => !vaheLaos.Checked || t.Kogus <= 5).OrderBy(t => t.Toodenimetus).ToList();
            laadimine = true;
            try
            {
                tabel.DataSource = tooted.Select(t => new { t.Id, t.Tootekood, t.Toodenimetus, t.Kogus, t.Hind,
                    Kategooria = t.Kategooria!.Kategooria_nimetus }).ToList();
                tabel.Columns[nameof(Toode.Hind)]!.DefaultCellStyle.Format = "F2";
                foreach (DataGridViewRow rida in tabel.Rows)
                    if (Convert.ToInt32(rida.Cells[nameof(Toode.Kogus)].Value) <= 5) rida.DefaultCellStyle.BackColor = Color.LemonChiffon;
                Tuhjenda();
            }
            finally { laadimine = false; }
        });
    }

    private void ValiRida()
    {
        if (laadimine || tabel.SelectedRows.Count == 0) return;
        VaateAbi.Proovi(() =>
        {
            int id = Convert.ToInt32(tabel.SelectedRows[0].Cells[nameof(Toode.Id)].Value);
            using var db = new ToodedContext();
            var toode = db.Tooted.AsNoTracking().SingleOrDefault(t => t.Id == id);
            if (toode == null) { Tuhjenda(); return; }
            valitudId = toode.Id;
            nimi.Text = toode.Toodenimetus;
            kood.Text = toode.Tootekood ?? "";
            kogus.Value = Math.Clamp(toode.Kogus, 0, int.MaxValue);
            hind.Value = Math.Clamp(toode.Hind, 0m, hind.Maximum);
            kategooria.SelectedValue = toode.KategooriaId;
            olemasolevPilt = toode.Pilt;
            uusPilt = null;
            PildiAbi.Sea(eelvaade, PildiAbi.Lae(toode.Pilt));
        });
    }

    private void Tuhjenda()
    {
        bool varem = laadimine;
        laadimine = true;
        tabel.ClearSelection();
        tabel.CurrentCell = null;
        valitudId = null;
        nimi.Clear();
        kood.Clear();
        kogus.Value = hind.Value = 0;
        kategooria.SelectedIndex = -1;
        olemasolevPilt = uusPilt = null;
        PildiAbi.Sea(eelvaade, null);
        laadimine = varem;
    }

    private void ValiPilt()
    {
        using var dialoog = new OpenFileDialog { Filter = "Pildid|*.jpg;*.jpeg;*.png;*.bmp;*.gif" };
        if (dialoog.ShowDialog(this) != DialogResult.OK) return;
        VaateAbi.Proovi(() =>
        {
            var pilt = PildiAbi.Ava(dialoog.FileName);
            PildiAbi.Sea(eelvaade, pilt);
            uusPilt = dialoog.FileName;
        });
    }

    private void Salvesta(bool muuda)
    {
        VaateAbi.Proovi(() =>
        {
            if (muuda && (!valitudId.HasValue || tabel.SelectedRows.Count == 0))
                throw new InvalidOperationException("Vali tabelist toode.");
            if (kategooria.SelectedValue is not int kategooriaId)
                throw new InvalidOperationException("Vali kategooria.");
            string? kopeeritud = uusPilt == null ? null : Kaustad.KopeeriPilt(uusPilt);
            try
            {
                using var db = new ToodedContext();
                TooteTeenus.Salvesta(db, muuda ? valitudId : null, nimi.Text, (int)kogus.Value, hind.Value,
                    kategooriaId, kopeeritud ?? olemasolevPilt, kood.Text);
            }
            catch
            {
                if (kopeeritud != null) File.Delete(Path.Combine(Kaustad.Pildid, kopeeritud));
                throw;
            }
            LaeTooted();
        });
    }

    private void Kustuta()
    {
        VaateAbi.Proovi(() =>
        {
            if (!valitudId.HasValue || tabel.SelectedRows.Count == 0)
                throw new InvalidOperationException("Vali tabelist toode.");
            if (MessageBox.Show(this, "Kas kustutada valitud toode?", "Kustutamine", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
            using var db = new ToodedContext();
            TooteTeenus.Kustuta(db, valitudId);
            LaeTooted();
        });
    }

    private void LisaKategooria()
    {
        string? uusNimi = VaateAbi.Kusi("Lisa kategooria", "Kategooria nimetus");
        if (uusNimi == null) return;
        VaateAbi.Proovi(() =>
        {
            using var db = new ToodedContext();
            TooteTeenus.LisaKategooria(db, uusNimi, null);
            int id = db.Kategooriad.Single(k => k.Kategooria_nimetus == uusNimi.Trim()).Id;
            LaeKategooriad(id);
        });
    }

    private void Ekspordi()
    {
        using var dialoog = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "Tooted.csv" };
        if (dialoog.ShowDialog(this) != DialogResult.OK) return;
        VaateAbi.Proovi(() =>
        {
            using var db = new ToodedContext();
            File.WriteAllText(dialoog.FileName, TooteTeenus.Csv(db.Tooted.Include(t => t.Kategooria).AsNoTracking().ToList()), new UTF8Encoding(true));
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) PildiAbi.Vabasta(this);
        base.Dispose(disposing);
    }
}
