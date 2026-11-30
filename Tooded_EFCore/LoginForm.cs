namespace Tooded_EFCore;

public class LoginForm : Form
{
    private readonly TextBox email = new() { Name = "email", PlaceholderText = "E-post", MaxLength = 254 };
    private readonly TextBox parool = new() { Name = "parool", PlaceholderText = "Parool", UseSystemPasswordChar = true, MaxLength = 64 };
    private readonly Label veateade = new() { ForeColor = Color.DarkRed };

    public LoginForm()
    {
        VaateAbi.Vorm(this, "Toodete pood – sisselogimine", 470, 340);
        MaximizeBox = false;
        var pealkiri = new Label { Text = "Logi sisse e-posti ja parooliga", Left = 25, Top = 22, Width = 420 };
        email.SetBounds(25, 65, 420, 30);
        parool.SetBounds(25, 110, 420, 30);
        veateade.SetBounds(25, 210, 420, 50);
        var sisene = VaateAbi.Nupp("Logi sisse", (_, _) => LogiSisse(), "sisene");
        sisene.Location = new Point(25, 160);
        var registreeri = VaateAbi.Nupp("Registreeri", (_, _) => Registreeri());
        registreeri.Location = new Point(180, 160);
        Controls.AddRange(new Control[] { pealkiri, email, parool, sisene, registreeri, veateade,
            new Label { Text = "Uus konto saab alati rolli „kasutaja“.\nAdministraator haldab tooteid; mõlemad rollid saavad osta.", Left = 25, Top = 270, Width = 420, Height = 55 } });
        AcceptButton = sisene;
    }

    private void LogiSisse()
    {
        try
        {
            using var db = new ToodedContext();
            var kasutaja = KasutajaTeenus.LogiSisse(db, email.Text, parool.Text);
            if (kasutaja == null) { veateade.Text = "Vale e-post või parool."; return; }
            AktiivneKasutaja.Alusta(kasutaja);
            DialogResult = DialogResult.OK;
        }
        catch (Exception viga) { veateade.Text = viga.Message; }
    }

    private void Registreeri()
    {
        string? nimi = VaateAbi.Kusi("Registreerimine", "Sinu nimi (e-post ja parool sisselogimisväljadelt)");
        if (nimi == null) return;
        VaateAbi.Proovi(() =>
        {
            using var db = new ToodedContext();
            KasutajaTeenus.Registreeri(db, nimi, email.Text, parool.Text);
            veateade.Text = "Konto loodud. Nüüd saad sisse logida.";
        });
    }
}
