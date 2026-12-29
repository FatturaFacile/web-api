# Known gaps of the migrated modules

The root README no longer carries this list. Entries written before the README rewrite are in `git show ab4306893:README.md`.

## T2-14 associations

- Associations (T2-14, `associations 8/20`, 15 routes: 5x1000 use, guardians, instalments and desk payments, Law 398/1991 register, meeting attachments and participants):
  - The remaining 168 routes are scheduled for `T2-15..T2-26`.
  - Fee documents are ordinary posted invoices numbered with the receipt: there is no "excluded from SDI" flag, so they are listed with the sales documents and must not be transmitted. The Law 398/1991 copy leaves them out.
  - Sales posting has no per-line revenue account: the revenue account of the plan or of the settings (and the cost centre of the course) is reached with a second reclassification entry, which the VAT registers do not see.
  - No route sets `lex398_enabled` (new setting, off by default), like the other settings below; legal parameters of the ceiling come from the catalogs.
  - Online payment links keep the local address of the member area; no external payment driver.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.

## T2-13 associations

- Associations (T2-13, `associations 7/20`, 15 routes: enrolment forms and their documents, upload download, event registration cancellation, fee assignments, payment reversal, 5x1000):
  - The remaining 183 routes are scheduled for `T2-14..T2-26`.
  - No route sets the 5x1000 revenue account (nor the jurisdiction, donation revenue account or receipt prefix): without it an allocation is recorded and not posted. Expenses, report and CSV of an allocation are in the next part.
  - Uploaded form documents are checked by extension and size, not by content; files of removed documents and deleted forms stay in the store.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.


## T2-31 bonded-warehouses

- Bonded warehouses (T2-31 and T2-32, 25 of 25 routes):
  - Declarations sent through the `local` channel get a `LOCAL...` reference that is not a customs MRN, so their proposals cannot be confirmed (same as Laravel: the local gateway is a simulation).
  - Unlike Laravel, `Internal_Transfer_NoVAT` rows count as loads in the IVA register balance.
  - The bonded events are published, but nothing subscribes to them (as in Laravel).
  - The PDF exports are plain tables titled with the dataset name; column titles are the column keys.
  - Automatic registration is off unless `BondedWarehouses:AutoRegisterFromCustoms` and `BondedWarehouses:AutoRegisterVatRatePercent` are set.
  - The bonded tables are in no EF migration yet (`./tools/add-migration.ps1` after the parallel slices are merged); tests written, not run.

## T2-33 certified-mail-nlp-gateway

- Certified mail (T2-33, 15 of 27 routes; the other 12 are in T2-34):
  - No ERP task is created for a deadline (`task_id` stays null): CRM activities are not migrated.
  - There is no legal case register, so `legal_case` links and lookup are empty.
  - The Laravel scheduled polling and escalation commands, events and notifications are not ported: mailboxes are read with the `sync` route and `escalation_level` stays 0.
  - Employees are matched by their work or personal email, not by the user email.
  - The IMAP/SMTP connector is a minimal own client and was not run against a real provider; signature verification does not check revocation and uses the system trust store.
  - The certified mail tables are in no EF migration yet; tests written, not run.
