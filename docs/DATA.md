# Data, migrations and the old database

This revision deliberately chooses **SQLite, part 7.1 option B**, so the installed app works without SQL Server. It opens `%LOCALAPPDATA%\ToodedApp\tooded.db`. Your earlier SQL Server/LocalDB `Tooded_DB` is not opened, dropped or imported. No direct conversion/import is implemented; keep your old DB backup and transfer any required products deliberately, or add them through management. Old PBKDF2 hashes cannot be converted to BCrypt without the original passwords. Do not copy them into the new users table.

Startup calls `Database.Migrate()`, then seeds demonstration accounts only when the users table is empty. Initial categories are deterministic `HasData` records. There is no `EnsureCreated()`, SQL startup file, or delete/recreate routine. Do not edit `__EFMigrationsHistory` by hand.

The new SQLite migration chain is:

1. `InitialCreate`: category/product/user/order/line tables and the three required categories.
2. `LisaTootekood`: nullable `Tootekood` (max 40) and a unique index. Existing products retain their data and receive null codes. Multiple nulls are allowed; entered codes are trimmed and normalized uppercase by the product service.

SQLite does not enforce decimal precision from `HasPrecision` or all maximum-length metadata as SQL Server would. The product service enforces 0–99999999.99, two decimal places, nonnegative quantities and text limits. Quantity check constraints and foreign keys also protect the DB. Decimal price sorting happens in memory because SQLite's EF provider cannot order a decimal expression directly. Money arithmetic never uses `double`.

## Make a further migration during practice

Do this in a separate practice branch/database first; no SQL writing is necessary.

1. Add your own meaningful property to `Tooded_EFCore.Tuum/Mudelid.cs`, e.g. optional `Tootja` with a 100-character limit in `ToodedContext.OnModelCreating`.
2. Add its input/display in the product management and shop forms and pass it through the product service.
3. In a terminal at the repository root:

   ```text
   dotnet tool restore
   dotnet ef migrations add LisaTootja --project Tooded_EFCore.Tuum
   dotnet ef migrations list --project Tooded_EFCore.Tuum
   ```

4. Read the generated `Up`, `Down` and snapshot changes. Start the app to apply the migration; verify an old product survives and a new value persists after restart.
5. Commit the model, service/UI and generated migration together with a descriptive message. The CLI uses the checked-in EF 8.0.6 local tool; it does not require a PowerShell script. The core project includes a design-time DbContext factory.

Back up **after closing the application**, copying the whole `%LOCALAPPDATA%\ToodedApp` folder to a safe location. It contains database, images and invoices; protect `smtp.json` because it contains the SMTP secret. Do not publish this folder. Uninstall keeps it so reinstalling preserves purchases. For a fresh classroom demonstration, use a separate Windows user or rename the closed app’s data folder after backing it up. Never delete the only copy of real data.

`TOODED_ANDMED_KAUST` is an optional environment variable used by automated tests to isolate their data. Ordinary users do not need to set it.
