# Käivitamine ja installeri ehitamine

## Rakenduse käivitamine

1. Ava Visual Studio 2022-s `Tooded_EFCore.sln`. Vajalikud on .NET 8 SDK ja .NET töölauarakenduste arenduse tööriistad.
2. Vali käivitusprojektiks `Tooded_EFCore`, ehita lahendus ja vajuta F5.
3. Esimesel käivitamisel luuakse SQLite'i andmebaas, kolm kategooriat ja kaks õppekontot. Eraldi SQL Serverit ega SQL-faili käivitamist pole vaja.
4. Logi sisse kontoga `admin@admin.ee` / `admin123` või `kasutaja@pood.ee` / `kasutaja123`.

Kui silumisel kuvatakse vana töökausta puudumise viga, ava `Tooded_EFCore/Properties/launchSettings.json`. Profiilis piisab kirjest `"commandName": "Project"`; vana arvuti `workingDirectory` rada ei tohi sinna jääda.

E-posti seadistamiseks ava arvevormis „E-posti seaded“. Vaja on SMTP serverit, saatja aadressi, kasutajanime ja rakenduse parooli. Toetatud on pordid 587 ja 465. Gmaili puhul kasuta rakenduse parooli. Seaded salvestatakse arvuti kasutajakausta, mitte lähtekoodi.

## MSI loomine Visual Studios

1. Paigalda laiendus **Microsoft Visual Studio Installer Projects 2022** menüüst **Extensions → Manage Extensions**.
2. Ava `ToodedInstaller.sln`.
3. Vali konfiguratsioon **Release** ja ehita C# projektid.
4. Ehita projekt **ToodedInstaller**. Selle väljundirühm **Publish Items** kasutab profiili `Properties\PublishProfiles\FolderProfile.pubxml`.
5. Valmis fail on `installer\Release\ToodedInstaller.msi`.
6. Käivita MSI teises Windowsi arvutis ning kontrolli töölaua ja Start-menüü otseteid. Rakenduse andmed asuvad `%LOCALAPPDATA%\ToodedApp` kaustas ja jäävad programmi eemaldamisel alles.

Avaldamisprofiil lisab .NET-i Windows x64 käitusaja rakendusega kaasa. PowerShelli skripti ega GitHubi automaatset töövoogu paigaldaja loomiseks vaja ei ole. Microsofti paigaldusviisardi standardsed tekstid sõltuvad paigaldusprojekti kaasasolevatest keeleressurssidest; rakenduse enda tekstid on eestikeelsed.

Paigaldusprojekti lähtekujuks on [Microsofti näidis](https://github.com/dotnet/samples/blob/3810558800760fc39282cc939bac645735514209/core/workers/windows-service-installer/App.WindowsService.Installer/App.WindowsService.Installer.vdproj). Selle MIT litsents on failis `installer/LICENSE-template.txt`. DejaVu fondi litsents asub failis `Tooded_EFCore.Tuum/Fonts/LICENSE.txt`. Litsentside originaaltekste ei ole tõlgitud.
