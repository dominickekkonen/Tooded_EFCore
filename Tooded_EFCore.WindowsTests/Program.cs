using System.Runtime.InteropServices;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Tooded_EFCore;

internal static class Program
{
    private static int kontrollid;
    private static int dialoogid;

    [STAThread]
    private static int Main()
    {
        string kaust = Path.Combine(Path.GetTempPath(), "ToodedWindows_" + Guid.NewGuid().ToString("N"));
        Environment.SetEnvironmentVariable("TOODED_ANDMED_KAUST", kaust);
        ApplicationConfiguration.Initialize();
        try
        {
            Kaustad.Loo();
            using (var db = new ToodedContext()) { db.Database.Migrate(); KasutajaTeenus.Algandmed(db); }
            // Eraldi lõim sulgeb oodatud teated ka natiivse MessageBox-i sisemises tsüklis.
            using var sulgeTeated = new System.Threading.Timer(_ => EnumWindows((aken, _) =>
            {
                GetWindowThreadProcessId(aken, out uint protsess);
                if (protsess != Environment.ProcessId) return true;
                var tekst = new StringBuilder(256);
                GetWindowText(aken, tekst, tekst.Capacity);
                if (tekst.ToString() == "Teade")
                {
                    Interlocked.Increment(ref dialoogid);
                    PostMessage(aken, 0x0010, 0, 0); // Sulge ainult selle testiprotsessi oodatud teade.
                }
                return true;
            }, 0), null, 100, 250);
            using var tahtaeg = new System.Threading.Timer(_ =>
            {
                Console.Error.WriteLine("Windowsi vormitest ei lõpetanud 60 sekundiga.");
                EnumWindows((aken, _) =>
                {
                    GetWindowThreadProcessId(aken, out uint protsess);
                    if (protsess == Environment.ProcessId)
                    {
                        var tekst = new StringBuilder(1024);
                        GetWindowText(aken, tekst, tekst.Capacity);
                        Console.Error.WriteLine("OPEN WINDOW: " + tekst);
                    }
                    return true;
                }, 0);
                Environment.Exit(2);
            }, null, 60000, Timeout.Infinite);
            Console.WriteLine("START: login");
            using (var login = new LoginForm())
            {
                login.Show();
                Application.DoEvents();
                Pilt(login, "login");
                Leia<TextBox>(login, "email").Text = "ADMIN@ADMIN.EE";
                Leia<TextBox>(login, "parool").Text = "admin123";
                Leia<Button>(login, "sisene").PerformClick();
                Kontroll(AktiivneKasutaja.OnAdmin, "E-postiga admini sisselogimine");
                login.Close();
            }
            using (var menu = new FormMain())
                Kontroll(Leia<Button>(menu, "haldus").Enabled, "Admini tootehaldus on lubatud");
            using (var haldur = new Form2())
            {
                Console.WriteLine("START: haldur");
                haldur.Show();
                Application.DoEvents();
                var tabel = Leia<DataGridView>(haldur, "tooted");
                Console.WriteLine("START: kustuta ilma valikuta");
                Leia<Button>(haldur, "kustuta").PerformClick();
                Kontroll(dialoogid > 0, "Kustutamine ilma valikuta annab teate");
                Leia<TextBox>(haldur, "nimi").Text = "Pildita õun";
                Leia<NumericUpDown>(haldur, "kogus").Value = 3;
                Leia<NumericUpDown>(haldur, "hind").Value = 1.25m;
                Leia<ComboBox>(haldur, "kategooria").SelectedValue = 2;
                Leia<Button>(haldur, "lisa").PerformClick();
                using (var db = new ToodedContext()) Kontroll(db.Tooted.Single().Pilt == null, "Pildita toode lisatakse vormist");
                Kontroll(tabel.SelectedRows.Count == 0, "Lisamine tühjendab valiku");
                tabel.Rows[0].Selected = true;
                Application.DoEvents();
                Kontroll(Convert.ToInt32(Leia<ComboBox>(haldur, "kategooria").SelectedValue) == 2, "Reavalik taastab kategooria");
                Leia<ComboBox>(haldur, "kategooria").SelectedValue = 3;
                Leia<TextBox>(haldur, "tootekood").Text = "UI-1";
                Leia<Button>(haldur, "muuda").PerformClick();
                using (var db = new ToodedContext()) Kontroll(db.Tooted.Single().KategooriaId == 3 && db.Tooted.Single().Tootekood == "UI-1", "Vorm salvestab kategooria ja uue välja");
                haldur.Close();
            }
            string pilt = Path.Combine(Kaustad.Pildid, "test.png");
            using (var bmp = new Bitmap(10, 10)) bmp.Save(pilt);
            using (var db = new ToodedContext())
            {
                var t = db.Tooted.Single();
                t.Pilt = "test.png";
                db.Tooted.Add(new Toode { Toodenimetus = "Läbi müüdud", Kogus = 0, Hind = 2m, KategooriaId = 3 });
                db.SaveChanges();
            }
            using (var haldur = new Form2())
            {
                haldur.Show();
                Application.DoEvents();
                var tabel = Leia<DataGridView>(haldur, "tooted");
                var rida = tabel.Rows.Cast<DataGridViewRow>().Single(r => (string)r.Cells["Toodenimetus"].Value == "Pildita õun");
                rida.Selected = true;
                Application.DoEvents();
                Pilt(haldur, "haldur");
                using var voog = File.Open(pilt, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                Kontroll(true, "Halduri eelvaade ei lukusta pildifaili");
                haldur.Close();
            }
            using (var pood = new Form3())
            {
                pood.Show();
                Application.DoEvents();
                var tabs = Leia<TabControl>(pood, "kategooriad");
                Kontroll(tabs.TabCount == 3, "Poes on kolm kategooria vahelehte");
                tabs.SelectedTab = tabs.TabPages.Cast<TabPage>().Single(t => t.Text == "Maiustused");
                Application.DoEvents();
                var nupud = Lapsed(pood).OfType<Button>().Where(b => b.Name == "lisaKorvi").ToList();
                Kontroll(nupud.Count == 2 && nupud.Count(b => b.Enabled) == 1, "Null-laoseisuga toote ostunupp on keelatud");
                nupud.Single(b => b.Enabled).PerformClick();
                Kontroll(Ostukorv.Read.Count == 1, "Poe nupp lisab toote ühisesse ostukorvi");
                Pilt(pood, "pood");
                using (var voog = File.Open(pilt, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) Kontroll(true, "Poe pilt ei lukusta faili");
                pood.Close();
            }
            using (var arve = new ArveForm())
            {
                arve.Show();
                Application.DoEvents();
                Kontroll(Leia<DataGridView>(arve, "ostukorv").Rows.Count == 1, "Ostukorv säilib poe sulgemise ja arve avamise vahel");
                Pilt(arve, "arve");
                arve.Close();
            }
            using (var db = new ToodedContext()) AktiivneKasutaja.Alusta(db.Kasutajad.Single(k => k.Roll == "kasutaja"));
            using (var menu = new FormMain()) Kontroll(!Leia<Button>(menu, "haldus").Enabled, "Tavakasutaja haldusnupp on keelatud");
            bool keelatud = false;
            try { using var vorm = new Form2(); }
            catch (UnauthorizedAccessException) { keelatud = true; }
            Kontroll(keelatud, "Form2 otsene avamine on tavakasutajale keelatud");
            using (var menu = new FormMain()) { menu.Show(); Application.DoEvents(); menu.Close(); Kontroll(!menu.Visible && !menu.LogiValja, "Peamenüü X lõpetab töö"); }
            Console.WriteLine($"PASS: {kontrollid} Windowsi vormikontrolli.");
            return 0;
        }
        catch (Exception viga) { Console.Error.WriteLine(viga); return 1; }
        finally
        {
            AktiivneKasutaja.Lopeta();
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            Directory.Delete(kaust, true);
        }
    }

    private static IEnumerable<Control> Lapsed(Control vanem)
    {
        foreach (Control laps in vanem.Controls)
        {
            yield return laps;
            foreach (var alam in Lapsed(laps)) yield return alam;
        }
    }
    private static T Leia<T>(Control vanem, string nimi) where T : Control => Lapsed(vanem).OfType<T>().Single(c => c.Name == nimi);
    private static void Pilt(Form vorm, string nimi)
    {
        string? kaust = Environment.GetEnvironmentVariable("TOODED_TEST_ARTIFACTS");
        if (kaust == null) return;
        Directory.CreateDirectory(kaust);
        using var pilt = new Bitmap(vorm.Width, vorm.Height);
        vorm.DrawToBitmap(pilt, new Rectangle(Point.Empty, vorm.Size));
        pilt.Save(Path.Combine(kaust, nimi + ".png"));
    }
    private static void Kontroll(bool sobib, string kirjeldus)
    {
        if (!sobib) throw new InvalidOperationException(kirjeldus);
        kontrollid++;
        Console.WriteLine("PASS: " + kirjeldus);
    }
    private delegate bool AknaTegevus(nint aken, nint parameeter);
    [DllImport("user32.dll")] private static extern bool EnumWindows(AknaTegevus tegevus, nint parameeter);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(nint aken, out uint protsess);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(nint aken, StringBuilder nimi, int pikkus);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(nint aken, StringBuilder tekst, int pikkus);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(nint aken);
    [DllImport("user32.dll")] private static extern bool PostMessage(nint aken, uint sonum, nint wParam, nint lParam);
}
