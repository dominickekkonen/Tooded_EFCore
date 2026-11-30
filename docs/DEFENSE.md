# Explain and defend the work honestly

This rework is AI-assisted. Renaming a copied project, changing comments or receiving a generated commit does not establish independent authorship. Do not say that these changes were written entirely by you. Explain the starting project's source, what you asked AI to do, what you reviewed, what you tested, and which changes you then implemented and can explain yourself. The teacher decides whether that meets the resubmission requirements.

The previous project name and old commits remain in Git history. This PR does not rewrite authors, dates or history. Make real improvements on actual different days; do not backdate commits or generate meaningless commits just to reach a count.

## Answers to the seven technical questions

1. **`ArveOst.Salvesta` and the cart.** The old implementation used `Dictionary<int,int>` to map product ID to quantity. This revision follows the assignment with a shared list of `OstukorviRida`: each item holds ID, displayed name, unit price and quantity. `Lisa` merges the same ID and prevents exceeding stock. Checkout reloads the real product, checks existence, price and stock, creates a saved order and its snapshot lines, decreases stock, then commits. A saved order is later read for PDFs; opening/emailing it does not call checkout again. Find each of these steps in `ArveOst.cs` and trace a two-product example.

2. **`TsekiPost.SaadaAsync` and `async`.** It validates settings/recipient, makes a MIME email containing PDF bytes, connects to SMTP using TLS, authenticates, sends and disconnects. Network operations wait on another machine, so `await` returns control to the Windows message loop while waiting. The UI remains responsive; sending controls are disabled until `finally` restores them. Exceptions show a failure and leave the already saved order intact. A failed send can be retried without buying again. `async` does not mean an email was sent successfully before the awaited send completes. MailKit 5 uses `SendRequest`.

3. **Old `Salasona.Loo` versus BCrypt.** The old helper used random salt plus PBKDF2. It was a password hash, not reversible encryption, but it did not match this assignment. It has been removed. `PasswordHelper.Hash` now calls BCrypt with work factor 11; BCrypt encodes the version, cost, random salt and hash together in one stored string. `Verify` checks a password against that string. Same password normally gives different hashes because of a new random salt. Do not try to decrypt a hash; reset a forgotten password. See the actual two helper methods and the stored hash.

4. **Owner/Seller versus `kasutaja`.** The old text was inconsistent. This revision uses only `admin` and `kasutaja`, exactly as specified in part 6. Registration always creates `kasutaja` and the label says so. The two demonstration accounts are created once when empty. They are not silently recreated/reset at every launch. Management checks `OnAdmin` in the menu, constructor and service; basic users can shop and get invoices.

5. **Delete without selecting a row.** `Form2.Kustuta` checks `valitudId.HasValue` and `SelectedRows.Count` before reading a row or deleting. It shows “Vali tabelist toode.” and returns through the message helper when there is no selection. A selected product also requires Yes confirmation. `TooteTeenus.Kustuta` independently checks for a missing/nonexistent ID. Show both checks, not only the button visibility.

6. **`IFontResolver` in `ArvePdf`.** PDFsharp needs the font's bytes to measure and embed characters into a PDF. This interface maps the requested family/style to an embedded DejaVu regular/bold font resource. It makes Estonian letters work consistently on other PCs instead of relying on a developer's installed font. A font license is included. It is assigned before making any `XFont`. Explain where the `.ttf` bytes come from and demonstrate Õ/Ä/Ö/Ü/š/ž in the resulting PDF.

7. **`IsolationLevel.Serializable` in checkout.** Stock verification and deduction must be one atomic operation. If two buyers both see the last item, only one should be able to buy it. A serializable SQLite write transaction takes a write lock before the read; another checkout waits, then reads the committed lower stock and is rejected. If any line fails, disposing the uncommitted transaction rolls everything back. PDF creation and SMTP run after commit, outside the transaction: a slow network must not lock stock. This is a simple single-machine classroom app, not a complete online payment system.

## Other questions from the first report

- **Where did the project come from? What did you do?** Answer from your actual history; this guide cannot invent it. Review the PR diff and original commits with the teacher.
- **How was the Verified commit made?** A verification badge alone does not prove a specific computer or AI authorship. Explain how you actually created that commit, including GitHub/AI tools if used.
- **Why was there a SQL file?** It was an earlier database bootstrap/export approach and caused non-idempotent recreation errors. This rework removes that path and uses EF migrations. Changing a live DB does not automatically update a source SQL file; schema changes belong in model + migration commits.
- **Add a field now.** Practice the model → service → UI → scaffold migration → inspect → run → verify process in `DATA.md`. The already generated SKU migration is an example, not a replacement for your live exercise.
- **Where is the installer?** `installer/Release/ToodedInstaller.msi` after building the Setup Project, or the successful Windows Actions artifact. Demonstrate installation and uninstallation on another Windows computer without Visual Studio.

## Your remaining independent work

Run the manual acceptance tests, record your real results, configure your own SMTP account, and explain each code path without reading a prepared answer verbatim. The teacher asked for five of your own enhancements: the five AI-assisted extensions here cannot by themselves establish independent authorship. Agree what further independently implemented work is required, implement it yourself, and preserve specific, genuine GitHub commits on at least three separate days. The teacher may still require a fresh project; technical fixes cannot waive the academic-integrity requirements.
