# Known gaps of the migrated modules

The root README no longer carries this list. Entries written before the README rewrite are in `git show ab4306893:README.md`.

## T2-13 associations

- Associations (T2-13, `associations 7/20`, 15 routes: enrolment forms and their documents, upload download, event registration cancellation, fee assignments, payment reversal, 5x1000):
  - The remaining 183 routes are scheduled for `T2-14..T2-26`.
  - Payment reversal cancels the receipt and reopens the instalment only: fee payments still post nothing to the ledger, so no collection is reversed and no credit note is issued (`reversed_on` is validated but unused). Both come with the ledger bridge of the staff fee payments part.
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
