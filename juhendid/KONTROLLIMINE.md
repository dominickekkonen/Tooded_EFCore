# Rakenduse kontrollimine

Põhilahenduses `Tooded_EFCore.sln` on ainult üks projekt: `Tooded_EFCore`. Eraldi äriloogikateek ja kaks varasemat testiprojekti on eemaldatud. Äriloogika klassid on nüüd põhiprojektis koos vormidega.

## Ehitamine

Ava Visual Studios `Tooded_EFCore.sln` ning vali **Build → Rebuild Solution**. Käivitusprojekt on `Tooded_EFCore`.

Terminalis saab ehitada käsuga:

```text
dotnet build Tooded_EFCore.sln -c Release -warnaserror
```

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

## Eraldi ühiktestide ülesanne

Kui teed hiljem xUniti ja Moq harjutust, tuleb selle jaoks lisada üks testiprojekt `Tooded_EFCore.Tests`. See peab viitama põhiprojektile ning kasutama ülesande järgi sihtraamistikku `net8.0-windows` ja seadet `UseWindowsForms`. Eraldi äriloogikaprojekti ega Windowsi vormide automaatkontrolli projekti selleks vaja ei ole.

Äriloogika jääb ka ühe projekti korral teenusklassidesse, mitte nuppude sündmusekäsitlejatesse. Nii saab seda hiljem testida ilma vorme avamata.

## Varasemad tulemused

30.11.2026 läbis varasem nelja projektiga lahendus 18 äriloogika testi, 16 Windowsi vormikontrolli ning installeri kontrolli. 06.12.2026 läbis eestikeelsete tekstidega versioon samuti ehituse ja 18 äriloogika testi.

07.12.2026 ehitati ühe projektiga lahendus ilma hoiatuste ja vigadeta ning loodi Windows x64 avaldamiskaust. Ümbertõstetud lähtekoodiga käivitati väljaspool hoidlat ajutises kontrollilahenduses varasemad 18 testi; kõik läbisid. Eraldi kontroll kinnitas, et vana teegiversiooniga loodud andmebaasis säilisid tooted, kasutajate räsid, tellimused ja migratsioonide ajalugu ning et PDF-i fondid on põhiprojektis olemas. Windowsi kasutajaliidest ega MSI-d seekord ei käivitatud.

Eemaldatud testiprojektid jäävad Gitiajalukku. Praeguses lahenduses ei ole testiprojekti ega GitHubi automaatset töövoogu.

Päris e-posti kohalejõudmine ja paigaldamine eraldi puhtasse arvutisse vajavad endiselt käsitsi kontrolli.
