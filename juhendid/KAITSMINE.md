# Koodi selgitused kaitsmiseks

Parandused on tehtud tehisaru abiga. Projekti päritolu ja oma panust tuleb selgitada tegeliku töö põhjal. Koodi ümbernimetamine või kommentaaride tõlkimine ei muuda selle autorlust.

## Õpetaja tehnilised küsimused

1. **Kuidas töötab `ArveOst.Salvesta`?**
   Ostukorvis on nüüd `OstukorviRida` objektide loend. Igas reas on toote ID, nimi, ühikuhind ja kogus. Sama toote lisamisel liidetakse kogused. Vana `Dictionary<int, int>` tähendas vastavust „toote ID → kogus“.

   Salvestamisel loetakse andmebaasist tegelikud hinnad ja laoseisud. Kui mõni toode on kustutatud, hind muutunud või kogust napib, ost katkeb. Muidu luuakse tellimus koos ridadega ja vähendatakse laoseisu. Arve korduv avamine enam uut ostu ei salvesta.

2. **Mida teeb `TsekiPost.SaadaAsync` ja miks on see `async`?**
   Meetod koostab PDF-manusega kirja, ühendub turvaliselt SMTP serveriga, logib sisse ning saadab kirja. `await` lubab võrguvastust oodates kasutajaliidesel edasi töötada. Saatmise ajal ei saa teist saatmist alustada. Vea korral jääb salvestatud tellimus alles ja kirja saab uuesti saata. MailKit 5 saatmiskutse kasutab `SendRequest` objekti.

3. **Kuidas parooli kontrollitakse?**
   Vana `Salasona` abiklass kasutas PBKDF2-d ja eraldi soola. See on eemaldatud, sest ülesanne nõuab BCrypti. `PasswordHelper.Hash` teeb BCrypti räsi kuluteguriga 11. Sool ja kulutegur sisalduvad räsi tekstis. `Verify` võrdleb sisestatud parooli salvestatud räsiga. Räsi ei dekrüpteerita.

4. **Miks olid varem rollitekstid vastuolus?**
   Omaniku ja müüja tekst ei vastanud salvestatud rollile. Nüüd kasutatakse ainult rolle `admin` ja `kasutaja`. Registreerimisel saab iga uus konto rolli `kasutaja` ning vorm ütleb sama. Haldusõigust kontrollitakse menüüs, haldusvormi konstruktoris ja teenuse meetodites.

5. **Kuidas on parandatud kustutamine ilma valikuta?**
   `Form2.Kustuta` kontrollib valitud ID olemasolu ja `SelectedRows.Count` väärtust enne kustutamist. Ilma valikuta kuvatakse „Vali tabelist toode.“ Valitud toote kustutamiseks küsitakse kinnitust. Teenus kontrollib omakorda, et ID ja toode oleksid olemas.

6. **Milleks on `IFontResolver`?**
   PDFsharp vajab teksti mõõtmiseks ja PDF-i lisamiseks fondiandmeid. `ArveFondid` annab need rakendusse lisatud DejaVu fondifailidest. Nii kuvatakse ka teises arvutis Õ, Ä, Ö, Ü, š ja ž. Fondi määramine toimub enne esimese `XFont` loomist. Fondi litsents on projektiga kaasas.

7. **Milleks on `IsolationLevel.Serializable`?**
   Laoseisu kontroll ja vähendamine tehakse ühe tehinguna. Kui kaks ostjat tahavad viimast toodet, saab osta ainult üks. SQLite'i kirjutustehing lukustab kirjutamise enne lugemist; järgmine ost loeb juba uuendatud laoseisu. Ühe rea vea korral pööratakse kogu tehing tagasi. PDF-i loomine ja e-posti saatmine toimuvad pärast tehingut, et võrgu ootamine ei hoiaks andmebaasi lukus.

## Muud küsimused

- Vana SQL-faili asemel kasutatakse EF migratsioone. Andmebaasi käsitsi muutmine ei kirjuta lähtekoodifaile automaatselt ümber.
- Uue välja lisamise näide on [andmebaasi juhendis](ANDMED.md). Valmis tootekoodi migratsioon on näide; kaitsmisel tuleb osata ka ise uus väli lisada.
- Installeri ehitamine on kirjeldatud [paigaldamise juhendis](PAIGALDAMINE.md).
- GitHubi kinnitatud allkirja märgis üksi ei tõesta, millisest arvutist commit tehti. Selgita tegelikku commitimise viisi.

Õpetaja nõuab vähemalt viit oma edasiarendust ja sisulisi commite vähemalt kolmel eri päeval. Tehisaru tehtud parandused ei tõenda iseseisvat tööd. Ajalugu ega kuupäevi ei kirjutata selleks ümber.
