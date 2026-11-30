# Verification

Verified so far on 30 November 2026: Release solution build with warnings treated as errors, 18 integration tests on Linux and Windows, and 16 real Windows form checks. The successful form job and its logs/screenshots are in [run 46408835290](https://github.com/dominickekkonen/Tooded_EFCore/actions/runs/46408835290); that run's packaging job still failed while configuring the VS setup tooling, so it is not MSI verification evidence. See the latest complete run for packaging results.

## Automated coverage

The core tests use isolated temporary SQLite database files and real migrations, not an in-memory mock. They cover:

- fresh/repeated migrations and non-destructive upgrade from pre-SKU data;
- seed-once BCrypt accounts, email normalization, registration roles and forbidden management;
- optional pictures, product/category validation, safe no-selection delete and unique SKU;
- cart merging/stock limits, exact decimal totals and logout clearing;
- atomic multi-line failure, changed price/deleted product rejection and competing last-item purchases;
- historical invoice ownership and preservation after product deletion;
- multi-page Unicode-font PDF creation and a MIME attachment byte-for-byte equal to the PDF;
- CSV quoting, formula protection and Estonian text.

Windows smoke tests additionally open the actual forms, log in through their controls, add/edit a product without a picture, verify the missing-selection warning, restore category selection, exclusively open images while displayed, add a shop item to the shared cart, open the invoice form, verify zero-stock disabling and enforce role/menu boundaries. The workflow builds the assignment's Visual Studio `.vdproj`, installs the MSI, checks shortcut targets, launches the installed executable, checks first-run DB creation, then uninstalls while retaining user data. Read the logs attached to the exact workflow run; a configured workflow is not itself evidence of success.

## Manual acceptance on a clean Windows PC

Record your actual machine/date/results below. Automated runner checks do not replace the assignment's clean-PC demonstration or real SMTP receipt.

| Check | Expected | Your actual result |
| --- | --- | --- |
| Install MSI without Visual Studio/SQL Server | Installs; Desktop and Start shortcuts have icon | Pending |
| Launch from both shortcuts | Email login opens; AppData database/images/invoices folders created | Pending |
| Admin login and product CRUD | Add/update/delete; category retained; no-selection delete warns | Pending |
| Picture optional / locked-file regression | Product without image works; displayed image can be replaced | Pending |
| New category | Appears in management combo and a shop tab | Pending |
| Shop | Name, price, stock, qty and add button; details on image click | Pending |
| Shared cart | Survives closing shop/opening invoice; duplicate product merges | Pending |
| Purchase | Correct decimal total; stock reduced once; overselling rejected | Pending |
| PDF | Saved under AppData/Arved; ÕÄÖÜšž and long names readable; multi-page invoices complete | Pending |
| Email | Correct PDF received as attachment in real recipient inbox | Pending |
| Restart / invoice history | Existing data remains; re-PDF/resend does not reduce stock again | Pending |
| Basic user | Can buy/invoice; cannot manage; registration text and role agree | Pending |
| Logout / close main menu | Cart/session cleared; closing main menu ends the process | Pending |
| Extensions | Demonstrate SKU, sorting, low-stock filter, CSV and invoice history | Pending |
| Uninstall/reinstall | Shortcuts/app removed; user data survives; reinstall reads it | Pending |

No email has been sent automatically to another person as part of this rework. Unit/integration tests construct and inspect MIME attachments locally.
