# Tooded App

.NET 8 WinForms product shop, rebuilt against the original “Toodete pood” assignment and the teacher’s technical feedback. The application, assembly and active namespaces are `Tooded_EFCore`.

**This rework was implemented with Codex/AI assistance.** It is not evidence of independent authorship. Existing repository history is preserved. Explain the original project’s source honestly; study, test and make your own changes before defending this work. See [the defense guide](docs/DEFENSE.md) and [requirement mapping](docs/REQUIREMENTS.md).

## Open and run

1. Check out the rework branch / merge the PR, then open **`Tooded_EFCore.sln`** in Visual Studio 2022 with the **.NET desktop development** workload and .NET 8 SDK. The `.slnx` is also available for newer Visual Studio versions.
2. Set **Tooded_EFCore** as the startup project. Build → Rebuild Solution, then F5.
3. The first launch applies the checked-in EF Core migrations to **`%LOCALAPPDATA%\ToodedApp\tooded.db`**. SQLite is the assignment’s recommended option in part 7.1: no SQL Server installation, SQL file, or manual query is required.
4. Sign in with email and password:

   | Role | Email | Initial password |
   | --- | --- | --- |
   | admin | `admin@admin.ee` | `admin123` |
   | kasutaja | `kasutaja@pood.ee` | `kasutaja123` |

   These are classroom demonstration accounts from the assignment. They are created **only if the users table is empty**. Restarting does not reset passwords or roles. Registration always creates a `kasutaja`; its UI says this explicitly.
5. As admin, open **Tootehaldus**. Add a product, select a category, set its stock and price; a picture and product code are optional. Add categories with **Lisa kategooria**.
6. Open **Pood**, select quantities and click **Lisa korvi**. Close the shop and open **Ostukorv ja arve** from the main menu: the cart remains available. Confirming the purchase saves the order, reduces stock, clears the cart and generates its PDF.
7. Open **Minu arved** to regenerate, open or email an existing invoice. This does not make another purchase. This is a teaching shop: confirming an order does not charge a bank card or contact a payment gateway.

The previous SQL Server/LocalDB database `Tooded_DB` is **not modified or imported**. This version uses a new SQLite file with new migrations. Keep a backup of the old database if its records matter; do not replace the new SQLite migrations with the old SQL Server migration. [Data and upgrade notes](docs/DATA.md).

## PDF and email

PDFs are saved in `%LOCALAPPDATA%\ToodedApp\Arved`. Embedded, licensed DejaVu fonts support Estonian characters; long names wrap and long invoices continue onto new pages. Prices and totals use `decimal`.

In **Ostukorv ja arve → E-posti seaded**, enter your SMTP host, sender, login and app password. Ports 587 (mandatory STARTTLS) and 465 (TLS) are supported. Gmail requires an app password. Settings are stored only on your PC in `%LOCALAPPDATA%\ToodedApp\smtp.json`; that file contains the SMTP password and must not be shared. It is ignored by Git. No working account secrets are included in this repository. Email sending keeps the UI responsive and prevents a second send while the first is running.

Pictures are copied with unique names to `%LOCALAPPDATA%\ToodedApp\Images`. Picture previews clone the source image and dispose the source immediately. Example images are copied from the installed application only when missing. A fresh database has three categories and two users, but no sample products.

## Five extensions

These extensions were added with AI assistance and need your review and understanding:

1. Optional unique product code (`Tootekood`), including the separate **LisaTootekood** migration.
2. Price sorting in the shop.
3. Stock ≤ 5 filter and highlighting in management.
4. CSV product export, including Estonian text, quoting and formula protection.
5. Persistent per-user invoice history with PDF regeneration/resending after restart.

The category-add button and name/code search are also available. Required assignment features such as the cart, roles and PDF are not counted as extensions.

## Installer

**`ToodedInstaller.sln`** contains a real Visual Studio Setup Project, **`installer/ToodedInstaller.vdproj`**, using the assignment’s **Publish Items + PublishProfilePath** approach. Install the **Microsoft Visual Studio Installer Projects 2022** extension, open that solution, select Release and build **ToodedInstaller**. The included `FolderProfile.pubxml` publishes Windows x64 with .NET included. Output: `installer\Release\ToodedInstaller.msi`. No PowerShell script is required to run or build in Visual Studio.

The installer adds Desktop and Start menu shortcuts with an icon and supports removal through Windows Settings → Apps. Application data remains in the user’s AppData folder when uninstalling. The [Windows workflow](.github/workflows/windows.yml) builds, tests, publishes and packages it; its downloadable artifact includes the MSI, portable publish folder and verification logs. On GitHub: Actions → Windows build, tests and installer → select a successful run → Artifacts → Tooded-App-Windows-x64.

The separate **Tooded-App-Windows-UI** artifact contains the form-check log and screenshots. The x64 artifact also includes a sample multi-page PDF and locally constructed email file; these contain test data and were not sent to a mailbox.

The [verified Windows build](https://github.com/dominickekkonen/Tooded_EFCore/actions/runs/46410374221) passed all automated checks. [Download its x64 artifact](https://github.com/dominickekkonen/Tooded_EFCore/actions/runs/46410374221/artifacts/15375400037), extract it, and open `installer\Release\ToodedInstaller.msi` to install. The portable app is under `artifacts\publish`. GitHub may ask you to sign in to download artifacts.

## Project layout and verification

- `Tooded_EFCore`: code-built Windows forms, main menu, login and image handling.
- `Tooded_EFCore.Tuum`: EF models/migrations, validation, BCrypt, shared cart, transactional checkout, PDF and email.
- `Tooded_EFCore.Tests`: database/invoice/authorization integration tests, runnable on Linux or Windows.
- `Tooded_EFCore.WindowsTests`: real Windows form smoke tests.
- `installer`: Visual Studio `.vdproj`, based on Microsoft’s sample format; attribution and license included.

The original `.Designer.cs`/`.resx` scaffolding is preserved unchanged and excluded from compilation. All active forms are constructed in their `.cs` files; the old `PoodForm`/SQL bootstrap/custom password helper paths are removed.

From a terminal with .NET 8:

```text
dotnet build Tooded_EFCore.sln -c Release -warnaserror
dotnet test Tooded_EFCore.Tests -c Release
dotnet run --project Tooded_EFCore.WindowsTests -c Release
```

The last command requires Windows. See [verification and manual acceptance checks](docs/VERIFICATION.md). Real email delivery and installing on a clean Windows PC still need to be demonstrated by you. Three meaningful commits on different days and independent authorship cannot be generated by this rework.
