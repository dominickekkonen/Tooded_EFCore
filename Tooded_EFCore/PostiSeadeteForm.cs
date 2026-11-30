namespace Tooded_EFCore;

public class PostiSeadeteForm : Form
{
    private readonly TextBox server = new();
    private readonly NumericUpDown port = new() { Minimum = 1, Maximum = 65535, Value = 587 };
    private readonly TextBox saatja = new();
    private readonly TextBox kasutajanimi = new();
    private readonly TextBox parool = new() { UseSystemPasswordChar = true };

    public PostiSeadeteForm()
    {
        VaateAbi.Vorm(this, "E-posti seaded", 580, 440);
        MaximizeBox = false;
        var seaded = PostiSeaded.Lae();
        server.Text = seaded.Server;
        port.Value = Math.Clamp(seaded.Port, 1, 65535);
        saatja.Text = seaded.Saatja;
        kasutajanimi.Text = seaded.Kasutajanimi;
        parool.Text = seaded.Parool;
        var valjad = new (string Silt, Control Vali)[] { ("SMTP server", server), ("Port (587 või 465)", port),
            ("Saatja e-post", saatja), ("SMTP kasutajanimi", kasutajanimi), ("Rakenduse parool", parool) };
        for (int i = 0; i < valjad.Length; i++)
        {
            Controls.Add(new Label { Text = valjad[i].Silt, Left = 20, Top = 22 + i * 50, Width = 185 });
            valjad[i].Vali.SetBounds(210, 20 + i * 50, 345, 30);
            Controls.Add(valjad[i].Vali);
        }
        Controls.Add(new Label { Text = "Seaded ja parool salvestatakse selle Windowsi kasutaja AppData\\Local\\ToodedApp\\smtp.json faili. Ära jaga seda faili ega lisa GitHubi. Gmailis kasuta rakenduse parooli.",
            Left = 20, Top = 280, Width = 535, Height = 75 });
        var salvesta = VaateAbi.Nupp("Salvesta", (_, _) => VaateAbi.Proovi(() =>
        {
            new PostiSeaded { Server = server.Text.Trim(), Port = (int)port.Value, Saatja = saatja.Text.Trim(),
                Kasutajanimi = kasutajanimi.Text.Trim(), Parool = parool.Text }.Salvesta();
            DialogResult = DialogResult.OK;
        }));
        salvesta.Location = new Point(20, 370);
        Controls.Add(salvesta);
        AcceptButton = salvesta;
    }
}
