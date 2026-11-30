using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("et-EE");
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
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK) break;
            using var menu = new FormMain();
            Application.Run(menu);
            AktiivneKasutaja.Lopeta();
            if (!menu.LogiValja) break;
        }
    }
}
