# Assignment and teacher feedback mapping

This maps technical implementation, not a promise of a grade or independent authorship. All additions in this rework are AI-assisted.

| Original part / reported problem | Implementation | How to demonstrate |
| --- | --- | --- |
| 1: Models, decimal price, category relationship, migrations | `Tooded_EFCore.Tuum/Mudelid.cs`, `ToodedContext.cs`, `Migrations/`; EF SQLite 8.0.6, precision 10,2 and input limits | Fresh launch creates SQLite DB; migrations are listed in `__EFMigrationsHistory` |
| Wrong project/student name | Active project/assembly/root namespace `Tooded_EFCore`; no old student name in working source | Search solution; project origin still needs an honest explanation |
| SQL file recreates existing database / old provider | Removed `Database.sql`, `DatabaseSetup.cs`, SQL Server migration and connection string; `Database.Migrate()` at startup | Restart twice; products/users/orders remain; no database-exists error |
| 2: Product create/read/update/delete | `Form2.cs`, `TooteTeenus.cs` | Add/update/delete products in administrator menu |
| Delete with no selection crashes | UI checks selection and nullable selected ID before indexing; service also rejects missing ID | Click Kustuta before selecting a row: “Vali tabelist toode.” |
| Picture incorrectly mandatory | Nullable `Pilt`; add/update accepts null; separate remove-picture action | Add and update with no image |
| Category not restored on row selection | `kategooria.SelectedValue = toode.KategooriaId` | Select a row in a nondefault category, edit price only, category stays correct |
| Locked images / relative image folder | `PildiAbi` clones/disposes original; `Kaustad` uses LocalAppData | While preview/shop open, the file can be exclusively opened/replaced |
| Validation and disposed DbContext | Numeric controls + service checks for range/precision/name/category; operation-scoped `using` contexts | Invalid service inputs rejected; UI does not crash |
| 3: Real shop, category tabs, prices, stock, cart | Rebuilt active `Form3.cs`, shared `Ostukorv` list | Main menu → Pood; picture, name, price, stock, quantity and add button; zero-stock button disabled |
| Required shared cart | Static `Ostukorv`, `List<OstukorviRida>` | Add in shop, close it, open ArveForm from menu; logout clears cart |
| 4: PDF invoice and email attachment | `ArveForm.cs`, `ArvePdf.cs`, `TsekiPost.cs` | Confirm purchase, inspect PDF, send to a real mailbox with your own SMTP configuration |
| Double checkout / historical accuracy | Atomic order/stock save; snapshot item names/prices; saved history used for PDF/resends | Regenerate twice and check stock changed once; deleted product does not delete its invoice |
| 5: Main menu | `FormMain.cs` is the Application.Run form; modal management/shop/invoice windows | Closing child returns to menu; closing menu exits; logout returns to login |
| 6: Email login instead of username | Normalized lowercase email and unique DB index; `KasutajaTeenus` | Login using assignment’s demo email addresses, including uppercase input |
| Custom password hash instead of BCrypt | `PasswordHelper` uses BCrypt.Net-Next; salt is included in stored BCrypt hash | Show BCrypt `$2...` hash and Verify; no separate custom salt column |
| Owner/Seller label mismatch | UI explicitly says new registrations receive `kasutaja`; only `admin`/`kasutaja` used | Register; check stored role and management button |
| Role protection | Disabled admin menu, Form2 constructor guard, management-service guards | Basic user can shop/invoice but cannot open/mutate management |
| 7: Installer missing | `ToodedInstaller.sln`, `.vdproj`, self-contained `FolderProfile.pubxml`, icon/shortcuts; Windows CI | Download/build MSI, install, launch shortcuts, uninstall; no SQL Server/.NET prerequisite |
| README missing | `README.md`, guides here | Follow setup from a fresh checkout |
| New field + migration exercise | Optional unique `Tootekood` + separate scaffolded `LisaTootekood` migration | Explain migration Up/Down, populate product code, demonstrate your own further field in a practice checkout |
| ≥ 5 extensions | Product codes, price sort, low-stock filter, CSV, invoice history | Demonstrate each and explain implementation; do not claim AI-written changes as solely yours |
| ≥ 3 commits on separate days | Cannot be satisfied retroactively | Make genuine, meaningful changes on actual separate days with specific messages |
| Project origin / independent work | Not technically repairable by renaming | Explain whose project it was and which work is yours; agree acceptable resubmission with teacher |
