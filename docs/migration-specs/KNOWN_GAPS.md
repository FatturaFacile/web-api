# Known gaps of the migrated modules

The root README no longer carries this list. Entries written before the README rewrite are in `git show ab4306893:README.md`.

## T2-13 associations

- Associations (T2-13, `associations 7/20`, 15 routes: enrolment forms and their documents, upload download, event registration cancellation, fee assignments, payment reversal, 5x1000):
  - The remaining 183 routes are scheduled for `T2-14..T2-26`.
  - Payment reversal cancels the receipt and reopens the instalment only: fee payments still post nothing to the ledger, so no collection is reversed and no credit note is issued (`reversed_on` is validated but unused). Both come with the ledger bridge of the staff fee payments part.
  - No route sets the 5x1000 revenue account (nor the jurisdiction, donation revenue account or receipt prefix): without it an allocation is recorded and not posted. Expenses, report and CSV of an allocation are in the next part.
  - Uploaded form documents are checked by extension and size, not by content; files of removed documents and deleted forms stay in the store.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.

