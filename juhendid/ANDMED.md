# Andmebaas ja migratsioonid

Rakendus kasutab SQLite'i, mis on algülesande punktis 7.1 lubatud variant. Eraldi SQL Serverit ei ole vaja. Andmed asuvad kaustas `%LOCALAPPDATA%\ToodedApp`:

| Asukoht | Sisu |
| --- | --- |
| `tooded.db` | Andmebaas |
| `Images` | Tootepildid |
| `Arved` | PDF-arved |
| `smtp.json` | E-posti seaded ja rakenduse parool |

Vana LocalDB andmebaasi `Tooded_DB` ei muudeta ega impordita automaatselt. Sealt vajalikud tooted tuleb uude rakendusse üle kanda. Vana parooliräsi ei saa ilma paroolita BCrypti räsiks teisendada.

## Käivitamine

`Program.cs` kutsub välja `Database.Migrate()`. See rakendab seni rakendamata migratsioonid. Olemasolevaid tooteid, tellimusi ega kasutajate paroole käivitamisel ei lähtestata.

- `InitialCreate` loob tabelid ja kolm algkategooriat.
- `LisaTootekood` lisab valikulise unikaalse tootekoodi. Varasematel toodetel jääb see alguses tühjaks.

Kui kasutajate tabel on tühi, luuakse kaks õppekontot:

| Roll | E-post | Parool |
| --- | --- | --- |
| admin | `admin@admin.ee` | `admin123` |
| kasutaja | `kasutaja@pood.ee` | `kasutaja123` |

Uus registreeritud konto saab rolli `kasutaja`.

## Uue välja lisamine

Kõik järgnevad muudatused tehakse samas põhiprojektis. Migratsioonide käsud käivita Windowsi arendusarvutis.

1. Lisa omadus faili `Tooded_EFCore/Mudelid.cs`, näiteks valikuline `Tootja`.
2. Lisa vajalik pikkusepiirang faili `ToodedContext.cs` ning sisestus ja kuvamine vormidesse. Täienda ka `TooteTeenus.Salvesta` meetodit.
3. Ava terminal projekti juurkaustas ja käivita:

   ```text
   dotnet tool restore
   dotnet ef migrations add LisaTootja --project Tooded_EFCore
   dotnet ef migrations list --project Tooded_EFCore
   ```

4. Loe genereeritud `Up`, `Down` ja mudeli hetktõmmise muudatused läbi. Käivita rakendus ning kontrolli, et vana toode on alles ja uus väärtus säilib pärast taaskäivitamist.
5. Lisa mudel, vormide muudatused ja migratsioon samasse sisulise sõnumiga commiti.

SQLite ei jõusta kõiki `HasPrecision` ja `HasMaxLength` piiranguid nagu SQL Server. Seetõttu kontrollib teenus ka hinna vahemikku, kahte komakohta, kogust ja tekstide pikkust. Rahaarvutustes kasutatakse `decimal`-tüüpi.

Varukoopia tegemiseks sulge rakendus ja kopeeri kogu `ToodedApp` kaust turvalisse kohta. Ära lisa andmebaasi ega `smtp.json` faili GitHubi. Programmi eemaldamine jätab kasutaja andmed alles.

Testid saavad kasutada eraldi andmekausta keskkonnamuutujaga `TOODED_ANDMED_KAUST`. Tavakasutaja ei pea seda määrama.
