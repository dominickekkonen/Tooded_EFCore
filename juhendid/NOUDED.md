# Vastavus ülesandele ja õpetaja tagasisidele

| Osa või puudus | Praegune lahendus |
| --- | --- |
| Projekti nimi | Põhiprojekt, käivitatav fail ja nimeruum kasutavad nime `Tooded_EFCore`. |
| Andmebaas ja tabelid | SQLite ning EF Core 8.0.6 migratsioonid. Käivitamisel rakendatakse puuduvad migratsioonid. |
| SQL-faili käivitusvead | `Database.sql` ja selle käivitaja on eemaldatud. Vana LocalDB jääb eraldi alles. |
| Toodete haldus | Lisamine, muutmine, kustutamine, sisendite kontroll ja väljade tühjendamine. |
| Kustutamine ilma valikuta | Kuvatakse „Vali tabelist toode.“ Programm ei kuku. |
| Pildita toode | Pilt on valikuline nii lisamisel kui muutmisel. |
| Kategooria valimine | Tabelirea valimisel taastatakse toote kategooria. |
| Pildifaili lukustamine | Pilt loetakse koopiana ja algne fail vabastatakse kohe. |
| Piltide asukoht | `%LOCALAPPDATA%\ToodedApp\Images`. |
| Pood | Kategooriate vahelehed, pilt, nimi, hind, laoseis, koguse valik ja „Lisa korvi“. |
| Ühine ostukorv | Säilib poe sulgemisel ja arvevormi avamisel. Sama toote kogused liidetakse. |
| Ostu kinnitamine | Tellimus ja laoseisu muutused salvestatakse ühe tehinguna. Tegemist on õppepoega, päris pangamakset ei tehta. |
| PDF-arve | Salvestatakse kasutaja andmekausta; toetab täpitähti, pikki nimetusi ja mitut lehekülge. |
| E-post | PDF-manuse saatmine kasutaja enda SMTP seadistusega. |
| Peamenüü | Tootehaldus, pood, arved ja väljalogimine. |
| Sisselogimine | E-post ja BCrypti räsi. E-posti aadress peab olema unikaalne. |
| Rollid | `admin` haldab tooteid; `kasutaja` saab osta ja arveid kasutada. |
| Eksitav registreerimistekst | Vorm ja kood ütlevad mõlemad, et uus konto saab rolli `kasutaja`. |
| Installer | Visual Studio paigaldusprojekt, Windows x64 avaldamisprofiil, ikoon ning töölaua ja menüü otseteed. |
| README | Eemaldatud kasutaja soovil. Õpetaja varasemas tagasisides oli selle puudumine välja toodud. |

Lisatud edasiarendused on unikaalne tootekood, hinna järgi järjestamine, väikese laoseisu filter, CSV eksport ja kasutaja arvete ajalugu. Kategooria lisamise nupp ning nime ja tootekoodi otsing on samuti olemas.

Parandused on valminud tehisaru abiga. Projekti päritolu, enda panust ja õpetaja nõutud eri päevade commite tuleb selgitada tegeliku töö järgi.
