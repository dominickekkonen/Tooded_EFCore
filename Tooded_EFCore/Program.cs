using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var kultuur = CultureInfo.GetCultureInfo("et-EE");
        CultureInfo.DefaultThreadCurrentCulture = kultuur;
        CultureInfo.DefaultThreadCurrentUICulture = kultuur;
        try
        {
            Kaustad.Loo();
            using var db = new ToodedContext();
            db.Database.Migrate();
            KasutajaTeenus.Algandmed(db);
            // Näidispildid kopeeritakse ainult puudumise korral; kasutaja faile ei asendata.
            string naidised = Path.Combine(AppContext.BaseDirectory, "Images");
            if (Directory.Exists(naidised))
                foreach (string fail in Directory.GetFiles(naidised))
                {
                    string siht = Path.Combine(Kaustad.Pildid, Path.GetFileName(fail));
                    if (!File.Exists(siht)) File.Copy(fail, siht);
                }
        }
        catch (Exception viga)
        {
            MessageBox.Show("Andmebaasi seadistamine ebaõnnestus.\n" + viga.Message,
                "Andmebaasi viga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        while (true)
        {
            using var sisselogimine = new LoginForm();
            if (sisselogimine.ShowDialog() != DialogResult.OK) break;
            using var menyy = new FormMain();
            Application.Run(menyy);
            AktiivneKasutaja.Lopeta();
            if (!menyy.LogiValja) break;
        }
    }
}
