# Verification

Verified on 30 November 2026: Release solution build with warnings treated as errors, 18 integration tests on Linux and Windows, and 16 real Windows form checks. The complete [Windows run 46410374221](https://github.com/dominickekkonen/Tooded_EFCore/actions/runs/46410374221) passed for application/setup code commit `9064cdb116b351283587b532e0d948230c6dc6a4`. Later documentation-only updates do not change that tested code.

That run built the assignment's Visual Studio `.vdproj` MSI, installed it, launched the installed app, checked first-run database creation, launched login through both Desktop and Start menu shortcuts, checked process exit on closing login, then uninstalled and verified that the executable was removed and user data retained. No duplicate-target installer warnings remain. These are checks on a Windows runner with Visual Studio available, so the separate clean-PC acceptance check below remains necessary.

- [MSI, portable app, test results, sample PDF/email and packaging logs](https://github.com/dominickekkonen/Tooded_EFCore/actions/runs/46410374221/artifacts/15375400037)
- [Windows form log and screenshots](https://github.com/dominickekkonen/Tooded_EFCore/actions/runs/46410374221/artifacts/15373299708)

Independent PDF inspection on Linux also extracted the Estonian characters correctly, found nine pages in the long-invoice example, and verified the displayed total of 295,20 € for 120 × 2 × 1,23 €. Email tests verified the locally constructed MIME attachment against the PDF bytes; they did not deliver a real email.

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
