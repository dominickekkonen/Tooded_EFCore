# Rakenduse kontrollimine

Lahenduses on 18 äriloogika ja andmebaasi testi ning 16 Windowsi vormikontrolli. Testid kasutavad eraldi ajutist andmebaasi ega muuda kasutaja päris andmeid.

## Testide käivitamine

Ava Visual Studios `Tooded_EFCore.sln`, seejärel **Test → Test Explorer → Run All Tests**. Nii saab käivitada xUniti testid projektist `Tooded_EFCore.Tests`.

Windowsi vormide kontrollimiseks vali ajutiselt käivitusprojektiks `Tooded_EFCore.WindowsTests` ning käivita see ilma silumiseta. Pärast kontrolli vali käivitusprojektiks tagasi `Tooded_EFCore`.

Terminalis saab teha samu kontrolle:

```text
dotnet build Tooded_EFCore.sln -c Release -warnaserror
dotnet test Tooded_EFCore.Tests -c Release
dotnet run --project Tooded_EFCore.WindowsTests -c Release
```

Viimane käsk vajab Windowsi. Testid katavad migratsioone, paroolikontrolli, rolle, toodete sisendeid, ostukorvi summasid, laoseisu, arvete säilimist, PDF-i ning e-kirja manuse sisu. Päris e-kirja testides ei saadeta.

## Käsitsi kontroll

1. Logi administraatorina sisse. Lisa, muuda ja kustuta toode. Proovi kustutada ka ilma valikuta.
2. Lisa toode ilma pildita. Lisa teisele tootele pilt ning kontrolli kategooria taastumist rea valimisel.
3. Ava pood. Kontrolli pilte, hindu, koguseid ja seda, et null-laoseisuga toodet ei saaks osta.
4. Lisa sama toode mitu korda korvi. Sulge pood ja ava arvevorm; korv peab alles olema.
5. Kinnita ost. Kontrolli kogusummat ja laoseisu vähenemist täpselt üks kord.
6. Ava PDF. Vaata üle täpitähed, pikad nimetused ja lõppsumma. Loo sama arve uuesti ning kontrolli, et uut ostu ei tekiks.
7. Sisesta enda SMTP seaded ja saada arve enda postkasti. Kontrolli saabunud PDF-manust.
8. Logi tavakasutajana sisse. Pood ja arved peavad töötama, tootehaldus peab olema keelatud.
9. Taaskäivita rakendus. Tooted ja salvestatud arved peavad alles olema. Väljalogimine peab korvi tühjendama.
10. Ehita installer [paigaldamise juhendi](PAIGALDAMINE.md) järgi. Proovi seda teises Windowsi arvutis, kus pole Visual Studiot. Kontrolli mõlemat otseteed ja programmi eemaldamist.

## Varasemad tulemused

06.12.2026 läbis eestikeelsete tekstidega versioon lahenduse ehituse ilma hoiatuste ja vigadeta ning kõik 18 äriloogika testi. Valmis ka Windows x64 avaldamiskaust. Paigaldaja uute nimetustega MSI-d ja Windowsi vormikontrolle seekord Linuxi keskkonnas ei käivitatud; need tuleb Windowsis uuesti kontrollida.

30.11.2026 läbis versioon `9064cdb` 18 äriloogika testi, 16 Windowsi vormikontrolli ning installeri ehitamise, paigaldamise, käivitamise otseteedest ja eemaldamise kontrolli. [Varasema Windowsi kontrolli logid](https://github.com/dominickekkonen/Tooded_EFCore/actions/runs/46410374221).

Pika näidisarve kontrollis oli üheksa lehekülge ja kogusumma 295,20 €: 120 × 2 × 1,23 €. E-kirja manuse baidid vastasid PDF-failile. Päris e-posti kohalejõudmine ja paigaldamine eraldi puhtasse arvutisse vajavad endiselt käsitsi kontrolli.

GitHubi automaatse käivitamise seadistus on sellest harust eemaldatud. Teste ja paigaldajat saab kasutada Visual Studios käsitsi.
