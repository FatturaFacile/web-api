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

- Bonded warehouses (T2-31, `bonded-warehouses 1/2`, 15 of 25 routes; T2-32 adds `cgu/*`, `vat-register*`, `aeo/*` and `exports/*`):
  - MRN lot proposals are raised when a declaration is accepted on submission; the Laravel assessment-decision retrieval trigger has no .NET counterpart yet.
  - Declarations sent through the `local` channel get a `LOCAL...` reference that is not a customs MRN, so their proposals cannot be confirmed.
  - The Laravel `BondedMrnLotRegistered` and `BondedStockDischarged` events are not published.
  - Automatic registration is off unless `BondedWarehouses:AutoRegisterFromCustoms` and `BondedWarehouses:AutoRegisterVatRatePercent` are set.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.
