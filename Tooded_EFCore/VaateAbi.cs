namespace Tooded_EFCore;

internal static class VaateAbi
{
    public static void Vorm(Form vorm, string nimi, int laius, int korgus)
    {
        vorm.Text = nimi;
        vorm.ClientSize = new Size(laius, korgus);
        vorm.MinimumSize = new Size(laius, korgus);
        vorm.StartPosition = FormStartPosition.CenterScreen;
        vorm.Font = new Font("Segoe UI", 10);
        vorm.AutoScaleMode = AutoScaleMode.Dpi;
        string ikoon = Path.Combine(AppContext.BaseDirectory, "Tooded.ico");
        if (File.Exists(ikoon)) vorm.Icon = new Icon(ikoon);
    }

    public static Button Nupp(string tekst, EventHandler tegevus, string nimi = "")
    {
        var nupp = new Button { Text = tekst, AutoSize = true, MinimumSize = new Size(115, 34), Name = nimi, Margin = new Padding(5) };
        nupp.Click += tegevus;
        return nupp;
    }

    public static FlowLayoutPanel Riba(int korgus = 55) => new()
    {
        Dock = DockStyle.Top, Height = korgus, Padding = new Padding(8), WrapContents = true, AutoScroll = true
    };

    public static DataGridView Tabel(string nimi) => new()
    {
        Name = nimi, Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
        AutoGenerateColumns = true, BackgroundColor = Color.White
    };

    public static void Proovi(Action tegevus)
    {
        try { tegevus(); }
        catch (Exception viga) { MessageBox.Show(viga.Message, "Teade", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    public static string? Kusi(string pealkiri, string silt)
    {
        using var vorm = new Form();
        Vorm(vorm, pealkiri, 420, 150);
        vorm.MinimizeBox = vorm.MaximizeBox = false;
        var tekst = new TextBox { Left = 15, Top = 45, Width = 385, MaxLength = 100 };
        var ok = Nupp("Salvesta", (_, _) => { vorm.DialogResult = DialogResult.OK; });
        ok.Location = new Point(15, 90);
        var tagasi = Nupp("Loobu", (_, _) => { vorm.DialogResult = DialogResult.Cancel; });
        tagasi.Location = new Point(150, 90);
        vorm.Controls.AddRange(new Control[] { new Label { Text = silt, Left = 15, Top = 15, AutoSize = true }, tekst, ok, tagasi });
        vorm.AcceptButton = ok;
        vorm.CancelButton = tagasi;
        return vorm.ShowDialog() == DialogResult.OK ? tekst.Text.Trim() : null;
    }
}

internal static class PildiAbi
{
    public static Image? Lae(string? nimi)
    {
        string? tee = Kaustad.PildiTee(nimi);
        if (tee == null || !File.Exists(tee)) return null;
        try { return Ava(tee); }
        catch (Exception viga) when (viga is ArgumentException or IOException or OutOfMemoryException) { return null; }
    }

    public static Image Ava(string tee)
    {
        using var originaal = Image.FromFile(tee);
        return new Bitmap(originaal);
    }

    public static void Sea(PictureBox kast, Image? pilt)
    {
        var vana = kast.Image;
        kast.Image = pilt;
        vana?.Dispose();
    }

    public static void Vabasta(Control vanem)
    {
        foreach (Control laps in vanem.Controls)
        {
            Vabasta(laps);
            if (laps is PictureBox kast) Sea(kast, null);
        }
    }
}
