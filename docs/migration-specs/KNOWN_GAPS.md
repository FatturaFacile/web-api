# Known gaps of the migrated modules

The root README no longer carries this list. Entries written before the README rewrite are in `git show ab4306893:README.md`.

## T2-247 / T2-248 supplier-master

- Supplier master (T2-247, T2-248; all 28 routes under `/api/v1/procurement/supplier-master`, module `procurement`):
  - The daily certificate expiry alerts (Laravel console command and notifications) are not ported: `alert_days` is stored but nothing sends alerts. The scheduled re-rating runs only through `POST ratings/recalculate`.
  - The ESG questionnaire is a built-in catalogue (`EsgCatalog`), not tenant tables.
  - Zefix needs `SupplierMaster:Registries:ZefixUsername` and `ZefixPassword`, otherwise lookups answer `unavailable`; registry answers are not cached.
  - The block modes default to `warn`, so orders and payments are refused only after the policy is set to `block`.
  - Evidence and certificate attachment identifiers are stored as sent, without checking that the file exists. The XLSX export has no rating history sheet.
  - Schema: migration `CatchUpThroughSupplierMaster` for SQLite and PostgreSQL (8 tables and the certificate columns of `supplier_documents`). The PostgreSQL migration has not been applied to a live server; tests written, not run.

## T2-23 associations

- Associations (T2-23, `associations 17/20`, 15 routes: registry CSV import, reimbursements with their proofs, section accounts, settings, shift substitutions and attention):
  - The section report reads the account mappings of the management report (`assoc_statement_mappings`). Their maintenance routes belong to `associations 19/20` (T2-25): until then every figure is zero.
  - Shift assignment, availability and coverage belong to `associations 18/20` (T2-24): until then no assignment can be created through the API.
  - The reimbursement accounts, reminder days and alert thresholds of the settings are stored; the background jobs that send the reminders and alerts are not ported.
  - A proof is stored before its row is saved: a failed save can leave an orphan file.
  - Schema: migration `CatchUpThroughAssociationsPart17` for SQLite and PostgreSQL (`assoc_import_batches`, `assoc_reimbursement_attachments`, `assoc_shift_assignments`, `assoc_shift_availabilities`, `assoc_statement_mappings`, 4 columns of `assoc_settings`). The PostgreSQL migration has not been applied to a live server; tests written, not run.

## T2-22 associations

- Associations (T2-22, `associations 16/20`, 14 routes: data subject requests, letter of appointment, protocol register, staff receipts):
  - An erasure keeps the identity while a fee receipt, a donation, the members book or a sales document is under retention. Sport compensations are not migrated yet: add their hold with the `sport` part. Consents, data subject requests and protocol entries are kept.
  - Erased documents, certificates and credentials are blanked and soft deleted (Laravel force deleted them); their files are removed after the database is saved.
  - The responses of the request routes, with the data of the requester, stay in the idempotency records for their lifetime.
  - A protocol document is stored before the number is taken: a failed registration can leave an orphan file. The category has no catalog.
  - The member area receipt PDF now shares the translated layout of the staff one (plain text, Latin-1); the discipline line of the full Laravel receipt is not printed.
  - Schema: migration `CatchUpThroughAssociationsPart16` for SQLite and PostgreSQL (`assoc_data_subject_requests`, `assoc_members.processing_restricted_at` and `erased_at`). The PostgreSQL migration has not been applied to a live server; tests written, not run.

## T2-72 / T2-73 dangerous-goods

- Dangerous goods (T2-72, T2-73; all 27 routes):
  - The delivery note PDF has no ADR annex (Laravel appended one): the print engine has no extension point for it. The same data is in `adr-summary` and in the instructions in writing.
  - The instructions in writing and the ledger PDF are plain text layouts (Latin-1: other characters print as `?`).
  - Safety data sheets leave through the company's email channel, PEC addresses included (no certified mail transport is used). With the default simulated `mail` driver a row ends `failed` with `MAIL_CHANNEL_SIMULATED`: configure SMTP to send. A failed row is not retried by itself; the next first supply or a manual resend queues it again. Nothing sets `delivered` or `bounced`.
  - The sending worker runs every 30 seconds (`DangerousGoods:SdsDispatch:Worker:Enabled`); two instances of the API could send the same queued row twice.
  - Contacts carry no anonymisation or processing restriction flag, so the audience of a publication cannot leave such customers out (Laravel did).
  - The first supply on an invoice follows the invoicing module's sales invoices only.
  - The reference catalogue and mixed loading rules are a starting set: the dangerous goods safety adviser must check them against the ADR edition in force. Tests written, not run; the PostgreSQL migration has not been applied to a live server.

## T2-21 associations

- Associations (T2-21, `associations 15/20`, 15 routes: member directory, household, processing activities in versions with their notice, consents, processing register):
  - `GET nonprofit/statements/{year}/fer21` (with `/csv` and `/pdf`) is deferred: it is built on the third-sector statements and their ledger mappings, which are not migrated yet. Do them with or after the `statements` part.
  - The data subject requests and the appointment letter of the `privacy` group are in the next part.
  - The directory filters `voting_rights` and `dues` are applied before paging (Laravel filtered the page already cut), at the cost of reading every matching person.
  - The household can have more than one head (as in Laravel). The data assets of the catalog do not check that `activity_family_ids` name existing activities.
  - The proof of a consent is stored protected, emptied in the idempotency record of the request, and returned only to owners, administrators and holders of `associations.privacy`. Activity texts are stored in clear.
  - Notices and the register are templates in the language of the request; the PDFs are plain text layouts (Latin-1) and the CSV uses `;`. There is no retention or erasure for consents yet.
  - Schema: migration `CatchUpThroughAssociationsPart15` for SQLite and PostgreSQL (`assoc_processing_activities`, `assoc_consents`, `assoc_members.is_household_head`, `assoc_fee_campaign_items` of T2-20). The PostgreSQL migration has not been applied to a live server; tests written, not run.

## T2-20 associations

- Associations (T2-20, `associations 14/20`, 15 routes: yearly fee campaigns with preview, run, retry and payment notices; restricted funds with balances and movements):
  - The table `assoc_fee_campaign_items` (unique on tenant, campaign, member) is migrated by `CatchUpThroughAssociationsPart15` (added with T2-21). No seeder writes to it. `assoc_fund_projects.updated_at` and `assoc_fee_campaign_items.status` are concurrency tokens (no column change).
  - A campaign runs inside the request, one commit per member; the Laravel queue for large registers (`fee_campaign_queue_threshold`, `202`) is not ported. An interrupted run stays `processing` and is finished with `retry`.
  - A run issues no document: the document is created when the fee is paid and is excluded from SDI, also for the `fattura_pa` channel, whose notice therefore promises a receipt, not an electronic invoice.
  - The `stripe` channel opens the local placeholder payment link. Nothing prevents a second campaign for the same year from charging the same members again (as in Laravel).
  - A member with several active memberships in the year is charged once, on the latest one (Laravel created one item per membership).
  - Still no route earmarks a donation to a fund, so balances move only through allocations and releases. Notices are plain layouts; tests written, not run.

## T2-19 associations

- Associations (T2-19, `associations 13/20`, 10 routes: network figures, non-profit dashboard, defaults and donation slip, donor certificates, communication of the donations to the Agenzia delle Entrate):
  - `GET network/statements/{year}` is deferred: it needs the third-sector statements, mission report, processing register and privacy requests, which are not migrated yet.
  - The migration `CatchUpThroughChildcarePart2` (added with T2-36) covers the new tables `assoc_donor_tax_certificates`, `assoc_fund_projects`, `assoc_fund_movements`, `assoc_fee_campaigns` and the new columns `assoc_donations.fund_project_id` / `certificate_id` (indexed), `assoc_members.voting_rights`, `assoc_settings.certificate_prefix` / `tax_exempt_reference` / `ets_status`.
  - No route writes funds, fund movements, fee campaigns, earmarked donations, voting rights or the certificate settings yet (later parts), so the dashboard shows zero dues.
  - Issuing commits one certificate at a time: a conflict stops the run and keeps the certificates already issued (as in Laravel). The certificate PDF is a plain English text layout; tests written, not run.

## T2-18 associations

- Associations (T2-18, `associations 12/20`, 15 routes: membership card, suspension, renewal and end, minutes up to distribution, affiliation code, requests and consents):
  - The remaining 108 routes are scheduled for `T2-19..T2-26`.
  - `assoc_member_social_roles` / `assoc_registry_assignments.notes` are migrated by `CatchUpThroughChildcarePart1`, `assoc_network_links` by `CatchUpThroughChildcarePart2`.
  - Still no route sets `max_proxies_per_holder`, `lex398_enabled` or the other association settings, nor creates ticket-type registrations (later parts).
  - Nothing expires memberships or sends renewal reminders yet. Minutes have no concurrency guard: an edit racing with the approval is not refused (Laravel used a database trigger); the content hash records the approved text.
  - The card and the minutes PDF are plain text layouts (the card prints the QR payload, not the image); tests written, not run.

## T2-38 childcare

- Childcare (T2-38, `childcare 4/4`, 9 family portal routes under `childcare-family`: children, attendance, daily report, invoices, documents, download, signature, messages):
  - The guardian is identified by the personal link token in the `X-Family-Token` header (added to the CORS allowed headers); a missing, unknown, expired or replaced token is 401. A family reaches only the children it is a guardian of; any other child or document is 404. The routes are limited to 60 requests per minute and client address (`RateLimiting:ChildcareFamilyPermitsPerMinute`).
  - `Idempotency-Key` is ignored on these routes, as on every route without a signed-in user: a repeated message is stored twice; a repeated signature is refused (422, or 409 when concurrent).
  - Stricter than Laravel: invoices are listed only when they are addressed to the guardian and bill one of its own children. Unlike the staff routes, a request body is validated before the token is checked.
  - No new tables or columns, so no migration. The status of `cc_child_documents` is now a concurrency token (recorded in both model snapshots; the database schema does not change).
  - As in Laravel, the family portal does not check the module of the company or its maintenance mode, and there is no route to remove a guardian or revoke a link without issuing a new one.
  - Reasons of the children skipped by the billing run are translated in the five locales; a reason without a translation keeps its English text. Tests written, not run.

## T2-37 childcare

- Childcare (T2-37, `childcare 3/4`, 14 routes: messages, required forms, child documents and download, outstanding forms, monthly billing and bills, subsidy export, subsidy rules and verification):
  - New tables without an EF migration (both providers, final catch-up): `cc_messages`, `cc_document_requirements`, `cc_child_documents`, `cc_subsidy_rules`, `cc_monthly_bills`. No seeder writes to them. A migrated database lacks them until then.
  - Message texts, signer names and file contents are encrypted; document titles, form names and rules are in clear. Files are under `App_Data/childcare` (`ChildcareStorage:Directory`); deleting is not possible and there is no retention or erasure for children yet.
  - Fee invoices are ordinary posted invoices dated as the run states, due after 30 days, carrying the reference code and never the name; as in Laravel they follow the normal e-invoicing rules (they are not excluded from SDI), so an Italian 0 % line needs a VAT nature before transmission. Line descriptions are English, as in Laravel.
  - As in Laravel, the run also considers children on the waiting list (skipped as long as they have no fee plan), the subsidy rule with the latest start applies even if an older one is the verified one, and a bill with nothing to pay has no invoice. Only business rule violations are listed as skipped; another error stops the run and keeps the children already billed.
  - A rule cannot be edited after it is entered; tests written, not run.

## T2-36 childcare

- Childcare (T2-36, `childcare 2/4`, 15 routes: attendance check-in, check-out, absence, register, correction and history, notes, daily report, meals, staff shifts and hours, activities and enrolment):
  - The remaining 23 routes are scheduled for `T2-37..T2-38`; part 3 starts at `GET childcare/children/{id}/messages` (messages, documents, billing, subsidies, family portal).
  - All attendance times are stored and shown in UTC (register and daily report `HH:mm` included); the day of an attendance is the calendar date of the moment as sent, or the UTC date when no moment is sent.
  - Temperature, note texts and corrected values are encrypted; the absence reason (`sick`, `holiday`, `other`) and the status are stored in clear, as in Laravel. There is still no retention or erasure for children.
  - As in Laravel, a child may be enrolled twice in an activity, activities and notes cannot be edited or deleted, and the dietary requirements list only children with a planned meal.
  - Capacity of an activity is guarded by its version, so of two concurrent enrolments in the last place one gets 409; tests written, not run.
  - Schema: migration `CatchUpThroughChildcarePart2` for SQLite and PostgreSQL, which also covers the model changes of T2-19 and the `assoc_network_links` table of T2-18 (missing from `CatchUpThroughChildcarePart1`). PostgreSQL migrations have not been applied to a live server.

## T2-35 childcare

- Childcare (T2-35, `childcare 1/4`, 14 routes: groups, children, waiting list, admission, reference persons, portal access, weekly plans, fee assignment, fee plans):
  - The remaining 38 routes are scheduled for `T2-36..T2-38`; part 2 starts at `POST childcare/attendances/check-in`. No route lists or edits the fee assignments or reference persons (none in Laravel either).
  - The portal link is sent with the generic portal magic-link mail, not a childcare text; the family portal that redeems `childcare_family` tokens arrives with its routes (`Childcare:FamilyPortalUrl`, `Childcare:FamilyTokenDays`).
  - Personal and health data are protected with the Data Protection key ring (`ISecretProtector`); the childcare tables are not in the privacy personal-data register, and there is no retention or erasure for children yet.
  - Capacity is guarded by a version on the group, so of two concurrent admissions to the last place one gets 409; tests written, not run.
  - Only HTTP integration tests were added for this part (no dedicated unit tests).
  - Schema: the migration `CatchUpThroughChildcarePart1` covers every model change up to here (except `assoc_network_links`, added by `CatchUpThroughChildcarePart2`), so the "no EF migration yet" notes of earlier slices below are resolved. PostgreSQL was not applied to a server.

## T2-17 associations

- Associations (T2-17, `associations 11/20`, 15 routes: badges, QR, certificates and documents of a person, fee standing, guardians, registry types, offices and memberships up to activation):
  - The remaining 123 routes are scheduled for `T2-18..T2-26`.
  - Personal and health data of members, the signed name of authorizations and the physician and notes of certificates are now stored protected (column names unchanged, no backfill: recreate existing databases). `Consent.proof`, data subject requests, donor tax certificates and import batches are encrypted by Laravel too: their slices must use `ISecretProtector`.
  - `assoc_registry_assignments.notes` is new and has no EF migration yet (final catch-up).
  - Still no route sets `max_proxies_per_holder`, `lex398_enabled` or the other association settings, nor creates ticket-type registrations (later parts).
  - Opening a membership does not refuse a second one of the same person and year (as in Laravel); files are checked by extension and size only; tests written, not run.

## T2-16 associations

- Associations (T2-16, `associations 10/20`, 15 routes: meeting notices, participants, proxies, quorum, member documents, the registry of people and authorizations):
  - The remaining 138 routes are scheduled for `T2-17..T2-26`.
  - `assoc_member_social_roles` has no EF migration yet (final catch-up): the schema of a migrated database lacks it until then. No route gives an office yet (`members/{id}/social-roles`, later part), so the `board` source and the office filter find nobody.
  - Still no route sets `max_proxies_per_holder` (proxies are refused without it), `lex398_enabled` or the other association settings, nor creates ticket-type registrations.
  - Person data (date and place of birth, tax code, identity document, health notes) is stored in clear, unlike the Laravel model which encrypts it; applies to the earlier enrolment slices too.
  - The notice is sent within the request, one recipient after the other; proxies and agenda positions share no lock. Each e-mail carries only the letter of its recipient (Laravel attached all letters).
  - A new contact takes the country of the company; files of deleted documents stay in the store; tests written, not run.

## T2-15 associations

- Associations (T2-15, `associations 9/20`, 15 routes: meetings up to the draft minutes):
  - The remaining 153 routes are scheduled for `T2-16..T2-26`.
  - Still no route sets `lex398_enabled` or the other association settings (`GET/PUT settings` belong to a later part), nor creates ticket-type registrations (later part).
  - Raw XML files uploaded by the user (Aruba upload, OpenAPI invoice without a local reference) are not matched against the internal documents.
  - Meeting letters and minutes texts use the request locale; the letter PDF is a plain text layout.
  - Meetings share no lock on agenda positions; attachments are checked by extension and size, and files of deleted meetings stay in the store.
  - The migration `CatchUpAssociationsAndBondedWarehouses` (both providers) also carries the model changes T2-13, T2-14, T2-31 and T2-32 left without one; tests written, not run.

## T2-14 associations

- Associations (T2-14, `associations 8/20`, 15 routes: 5x1000 use, guardians, instalments and desk payments, Law 398/1991 register, meeting attachments and participants):
  - The remaining 168 routes are scheduled for `T2-15..T2-26`.
  - Fee documents are ordinary posted invoices numbered with the receipt, listed with the sales documents; since T2-15 they are flagged `ExcludedFromSdi` and never transmitted. The Law 398/1991 copy leaves them out.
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

## T2-33 / T2-34 certified-mail-nlp-gateway

- Certified mail (T2-33, T2-34; all 27 routes):
  - No ERP task is created for a deadline (`task_id` stays null): CRM activities are not migrated, so there is nothing to follow the assignee either.
  - There is no legal case register, so `legal_case` links and lookup are empty.
  - Escalations notify the owners and administrators (holders of `certified_mail.manage` are not added) and the recipients are not stored on the message.
  - Polling and escalation run every five minutes (`CertifiedMail:Worker:Enabled`); there is no on-demand command.
  - `preserve` builds a draft preservation batch of class `other` (digital preservation has no `certified_mail` class), sealed and dispatched with its own routes. Mailboxes with `auto_archive` only mark messages `pending`: nothing batches them automatically.
  - Employees are matched by their work or personal email, not by the user email.
  - The IMAP/SMTP connector is a minimal own client and was not run against a real provider; signature verification does not check revocation and uses the system trust store.
  - The certified mail tables are in no EF migration yet; tests written, not run.

## T2-83 / T2-84 / T2-85 dock-scheduling

- Dock scheduling (34 routes under `/api/v1/dock-scheduling` and `/api/v1/public`):
  - Changes made directly on the WMS dock calendar (`/api/v1/wms`) are not synchronised back to the dock scheduling appointment.
  - Opening hours and calendar days are read in the `Europe/Zurich` time zone (Laravel used the application time zone, UTC).
  - Booking links and calls are sent by SMS only through `ISmsSender`; e-mail is not sent, WhatsApp is only queued in the notification log of the appointment, and there is no scheduled no-show marking.
  - The gate code is a random code stored on the appointment (Laravel signed it with the application key); Polish and Romanian driver texts are an embedded resource, not database translations.
  - Slot bookings of a dock are serialised by the version of the dock (409 `concurrent_update`), not by a lock; appointments made directly on the WMS calendar do not raise it.
  - Purchase order appointments take the order number only; no delivery note lines are read for the ADR check of a `ddt` reference.
  - The unit and HTTP tests are written but have not been run (CI only).

## T2-41 / T2-42 consignment-stock

- Consignment stock (all 18 legacy routes):
  - A product without a stock item moves no stock: the lot positions and the register are still written.
  - The consignment transport reasons (`ddt_reason` lookup items of the legacy reference seeder) are not seeded.
  - The consignment delivery notes have type `consignment` and are never billed or counted as credit exposure: the consumption declaration is the only billing path.
  - The deadline alerts go to the in-app notification centre only (no e-mail). The run is every six hours (`ConsignmentStock:Deadlines:Worker:Enabled`); there is no on-demand command.
  - The register entry number is the highest plus one, protected by a unique index: two movements posted at the same instant make one of them fail and be retried by the caller.
  - The purchase order of an inbound consumption passes the supplier compliance gate: with the create stage set to `block`, a non-compliant supplier refuses the declaration (the daily run logs it and retries).
  - No XLSX export of the register (CSV and PDF, as the legacy one).
  - Unit and HTTP tests are written and build with no warnings, but have not been run.

## Epic #146 procurement approvals

Purchase orders, supplier invoices and three-way match discrepancies are decided through the workflow engine. Open:

- `send` is still allowed on a draft purchase order (state machine parity, noted since B2f), so an order can be sent without ever being submitted to its approval matrix.
- Orders left in `pending_approval` before this change have no workflow instance and are still decided by hand (four-eyes only, no matrix levels).
- Invoices imported by data migration are not flagged `pending`, even when an invoice approval matrix exists (Laravel flagged every new record).
- `approve-variance` remains a manual override of an escalated discrepancy (Laravel parity); it cancels the running workflow.
- An escalated discrepancy is decided from the approval inbox only; without anybody else to decide, or with its definition deactivated, it stays for the manual review.
- Approvers are checked when the approval starts: if members or roles change afterwards, a later level can block; cancel or reject and submit again.
- Purchase requisitions keep their own approval and are not covered here.
- The Angular SPA has no approve/reject action for a supplier invoice (`POST /api/v1/procurement/supplier-invoices/{id}/approve|reject`); until then approvers use the approval inbox.
- The unit and HTTP tests of this change are written but have not been run.

## T2-164 / T2-165 / T2-166 multi-echelon-inventory

- Multi-echelon inventory optimization (the 35 legacy `inventory-optimization` routes):
  - There is no scheduled recalculation: `POST /recalculate` is the only trigger.
  - A calculation already turned into a purchase requisition draft can reappear after a recalculation, because an open requisition does not count as incoming stock.
  - Demand is the outbound stock movements of the bins; the calculation loads the movements, quants and purchase orders of the window in memory, without batching.
  - The default policy is not written until someone saves it.
  - Consortium demand is matched across companies by item SKU.
  - The requisition draft has no cost center, project or catalogue item, and its lines use the unit "PCS".
  - The frontend pages were not checked against the new routes.
  - Unit and HTTP tests are written and compiled, but have not been run.

## T2-205 to T2-208 returnable-transport-items

Container types, serialized units, demurrage rules, custody movements, balances, statements, the Art. 15 deposit ledger, billing, sanitation, pickup requests, the account-less portal and the dashboard are under `/api/v1/rti` and `/api/v1/public/rti-portal`. Open:

- Without a mail server (`Mail:Host`), `POST /api/v1/rti/statements/{type}/{id}/send` creates the portal link and answers `sent: false` with the link, to be forwarded by hand; `last_statement_sent_at` stays empty.
- The scheduled jobs of the Laravel module (monthly demurrage run, automatic buyout past the threshold, periodic statements, compliance status refresh) are not migrated: billing runs and losses are started by hand, and accrued or overdue figures of the balances change only when a movement or billing of that balance is posted.
- CONAI and TAR-vRG contributions belong to the Laravel packaging compliance module, which is not migrated here; only the Art. 15 regime of the deposits is covered (nature N1 for Italian companies, ordinary VAT on a forfeited deposit).
- Delivery notes and consignment stock do not post custody movements automatically; a movement can reference a document through `linked_document_type` and `linked_document_id`.
- The public portal shares the rate limit policy of the supplier quotation portal.
- The unit and HTTP tests of this change are written and compiled, but have not been run.
- The migration has not been applied to a database, and the frontend pages were not checked against the routes; the 54 routes were compared with the module specification by method and path only.

## T2-244 to T2-246 supplier-catalog

Price list imports, discount matrices, the article search and promotion, ETIM mappings, price change reports, the multi-supplier comparison and the preferential origin data are under `/api/v1/supplier-catalog` (37 routes). Open:

- Imports run inside the request; the queued jobs of the Laravel module are not migrated, so large price lists are limited by the request timeout and the 100 MB upload limit.
- Formats: XLSX is not read, the only legacy code page is Latin-1 (no CP850), and DATANORM reads the article (`A`) records only, without text and price records.
- ETIM features, article images, datasheets and supplier stock are neither imported nor returned, promoted products receive no attributes, and no event is raised on promotion.
- Margin recalculation cannot update draft quotes: `update_draft_quotes=true` is refused.
- The expiry alerts of the proofs of origin are not scheduled, and replacing or deleting a proof leaves the old file in storage.
- The comparison returns no supplier list and no totals by supplier; a missing exchange rate adds the warning `rate_missing:<currency>` and drops the offer.
- The response of `GET items/{id}` nests the article under `item`; the Laravel resource was flat.
- The catalog data is scoped to the tenant, not to the company.
- The unit and HTTP tests of this change are written and compiled, but have not been run.
- The migrations have not been applied to a database, and no frontend pages were checked against the routes; the 37 routes were compared with the module specification by method and path only.

## Epic #146 purchase requisitions (budget check, auto-order, one-click approval)

The Mod044 budget check reads the budgeting versions, controlling plans and general ledger budgets; an approval on the `procurement/requisitions` routes creates one draft order per suggested supplier; the `procurement/purchase-requisitions` routes issue signed one-click links. Open:

- The fourth Laravel budget source, the annual budget of an HR cost center, does not exist in the .NET model.
- Without a mail server (`Mail:Host`), `LoggingRequisitionApprovalMailer` discards the approval mails, so approvers get the links only through push notifications.
- The notifications to the requester (budget blocked or warning, approved, rejected) are not ported.
- Laravel replaces a `department_manager` default level with the manager of the requester; .NET keeps the role.
- On the `procurement/requisitions` routes Laravel approves at once when no matrix or workflow definition matches; .NET applies the default levels (unchanged here). The Laravel workflow definition `PURCHASE_REQUISITION_APPROVAL` is not used.
- One-click tokens are stateless HMAC tokens bound to the approval level and submission (Laravel stores a hash and marks it used). `Reports:SigningKey` must be configured, otherwise links stop working at a restart and do not work across instances.
- Four-eyes does not exclude a submitter who is neither the requester nor the creator (unchanged).
- The requisition list and detail of the SPA show no requester, cost center or project names: `RequisitionDto` does not return them.
- Two simultaneous posts of one token are not serialized (a requisition has no concurrency token; Laravel locks the rows), as for the signed-in approval.
- The unit and HTTP tests of this change are written but have not been run.

## Company members and invitations

`settings/users` (add, change, remove, suspend, reactivate, unlock), `settings/invitations`, `settings/access-options` and `settings/access/limits` follow the Laravel access screens. Open:

- No mail transport exists (`LoggingAuthMailer` discards the mails), so an invitation link does not reach the invited address.
- Invitations do not carry custom roles or teams (a request naming them is rejected); custom roles are assigned under `settings/roles`.
- Not ported: `settings/users/import`, `settings/access/teams`, `settings/access/audit`, `settings/access/matrix` and the Laravel access-role routes under `settings/access/roles`.
- The tests of this change are written but have not been run.

## T2-249 to T2-251 supplier-portal (slices 1-3 of 12)

The module (177 routes) is cut by topic, not in specification order. Done (45 routes): access links, portal users, activity log and supplier sign-in (T2-249); portal onboarding, registration and document requirements (T2-250); supplier documents, profile changes and the matching self-service routes (T2-251). Paths and field names follow the web-frontend clients. Open:

- `profile` also carries the requirements and documents; activity rows carry no `diff`.
- Registration has no screen in the supplier area: only the older `SupplierSelfServiceApiService` of the frontend calls it and `submit-for-review`, and it sends `X-Supplier-Token`, while this API takes the bearer session.
- The sign-in mail of `auth/login-request` carries the code only, no link. The request is answered after at least 1.2 seconds, so a slower mail server can still tell known addresses apart.
- Each new code gives five more attempts; only the sign-in rate limit bounds how many codes are requested.
- No expiry alerts of documents, no notifications to buyers or suppliers, and no domain events.
- A signed-in GET updates the last access time of the session token; no other GET writes.
- The supplier certificate vault of the supplier master is separate from the portal documents.
- The unit and HTTP tests of this change are written and compiled, but have not been run. The migrations have not been applied to a database.

## T2-252 to T2-254 supplier-portal (slices 4-6 of 12)

Done (35 routes): qualification criteria, assessments, checks and risk profiles (T2-252); bank detail changes of staff and supplier with the portal summary (T2-253); compliance dossiers, standard document catalogue, emergency overrides and the supplier's dossier and compliance matrix (T2-254). Open:

- A bank detail change needs no re-authentication of the supplier (Laravel did not either). The protection is the callback, two approvers other than the requester, and a mail with the masked IBAN to the portal users that are not suspended and to the supplier's address when it is requested, approved or refused (an addition; Laravel sent none). A cancellation is not mailed, and without `Mail:Host` the notice is only logged.
- No check of a tax identifier or register runs by itself: supplier checks are recorded by hand.
- A requirement of criticality `high` or `critical` is shown as `BLOCKING` and stops purchase orders and payments; `low` and `medium` only warn. The migration moves the `high` rows of the former default list (`IT_*`, `CH_*` codes) to `medium`. Those codes differ from the catalogue ones, so `seed-defaults` adds the catalogue documents beside them and a document filed under an old code does not satisfy the new one.
- `seed-defaults` does not fill the metadata of existing requirements and has no `apply_criticality`; it returns the added requirements, while the older frontend service types the answer as `{ created }`.
- The longest override is fixed at 90 days; no reminder is sent before a document or an override expires.
- The unit and HTTP tests of this change are written and compiled, but have not been run. The migrations have not been applied to a database.

## T2-255 and T2-256 supplier-portal (slices 7-8 of 12)

Done (17 routes): vendor rating dashboard, scorecard, history, recalculation, weighting profile and the supplier's own rating (T2-255); requests for quotation of the buyer and of the signed-in supplier (T2-256). Open:

- A rating is recalculated daily and on request only. Laravel also recalculated after a goods receipt, a cleared or blocked invoice match and a compliance change.
- "Recalculate all" runs inside the request and answers with the number of suppliers; Laravel queued it.
- A downgrade is written to the audit ledger and mailed to the purchasing and quality roles; there is no domain event and no in-app notification.
- A sealed request shows no bid in the comparison until its deadline has passed.
- The staff and supplier screens already existed in web-frontend; no screen was added.
- The unit and HTTP tests of this change are written and compiled, but have not been run. The migrations have not been applied to a database.

## T2-257 supplier-portal (slice 9 of 12)

Done (17 routes): the supplier's purchase orders, workspace, confirmation, change proposals and shared files; the buyer's proposal queue, approval, rejection and shared files. Open:

- The shipping notices came with slice 10 and self-billing with slice 11.
- `attachments/share` of Laravel shared a file already attached to the order; the .NET platform keeps no generic purchase order attachments, so the buyer uploads the file.
- A proposal raises no domain event; the purchasing user and the supplier are mailed, and without `Mail:Host` the notice is only logged.
- The unit and HTTP tests of this change are written and compiled, but have not been run. The migrations have not been applied to a database.

## T2-258 supplier-portal (slice 10 of 12)

Done (16 routes): the supplier's shipping notices (list, draft, edit, submit, cancel, packing list, SSCC labels), the staff and warehouse side (list, detail, lookup, receiving data, start receiving, link receipt, packing list, SSCC labels), the automatic follow-up of goods receipts, the quantities on the order workspace and the notices in the WMS inbound queue. Open:

- A notice names no warehouse, so the WMS inbound queue lists every notice on its way whatever warehouse is chosen.
- Only the last goods receipt booked on a notice is remembered, so linking an earlier one a second time by hand is not refused while quantities are still missing.
- The submission raises no domain event; the buyer and the warehouse are mailed (no in-app notification), and without `Mail:Host` it is only logged.
- SSCC labels carry the SSCC barcode with the shipment data as text; the PDF layout is not the Laravel template.
- The unit and HTTP tests of this change are written and compiled, but have not been run. The migrations have not been applied to a database.

## T2-259 supplier-portal (slice 11 of 12)

Done (32 routes): self-billing agreements (draft, submit, maker-checker approval, acceptance on paper or on the portal, suspend, resume, terminate, history), billable sources, billing runs (preview, create, generate, regenerate, issue to SDI or to the supplier, cancel, SDI outcome, downloads, history), the supplier's agreements and issued documents, and the daily scheduled billing. Open:

- A SAL agreement has nothing to bill: Laravel reads the certified work statements of the construction trades module, which is not ported (T2-43..46). `ISelfBillingSalSource` is the port to implement with it.
- The SDI outcome of a self-billed invoice is recorded by hand (`runs/{id}/sdi-outcome`): the platform does not process SDI notifications yet.
- The PDF is a table layout rendered by `ITabularPdfRenderer`, not the Laravel template.
- The structured files and the signed acceptances are kept by `IPortalAttachmentStore`.
- Laravel emits a `SelfBillingRunIssued` event with no listener; no domain event is raised here.
- The unit and HTTP tests of this change are written and compiled, but have not been run. The migrations have not been applied to a database.

## T2-260 supplier-portal (slice 12 of 12)

Done (15 routes, the module is complete): the second factor of portal users (authenticator app or mailed code) and the second step of the sign-in, the colleagues a supplier manages itself, the dashboard of the supplier home, the upload of invoices with their way to payment and three-way match view, and sharing a file already attached to an order. Open:

- There are no recovery codes and no buyer action that resets a lost second factor (Laravel had neither): the portal user is suspended and invited again under another address.
- `attachments/share` takes a file already shared on the order: the platform keeps no generic purchase order attachments.
- An uploaded invoice is recorded and flagged for approval but is not booked in the general ledger, its XML is kept as received (amounts are the ones the supplier typed) and no lines are read from it.
- The uploaded file is kept by `IPortalAttachmentStore`; staff see the invoice, but no staff route downloads the uploaded PDF.
- The dashboard counts as orders to confirm the sent orders without an open proposal; approved orders that were not sent are not visible to the supplier.
- The unit and HTTP tests of this change are written and compiled, but have not been run. The migrations have not been applied to a database.

## Installation mail server (SMTP)

Every mailer of the platform sends through the server of the `Mail` configuration section when `Mail:Host` is set. Open:

- `POST /api/v1/sales/.../statements` (customer statement dispatch) and payment reminders of invoices still only store a `queued` record: no delivery step exists for them.
- No retry and no queue: a mail is tried once, after the operation is saved; its links and codes are deliberately not written to the outbox.
- Password reset sends within the request, so its response time differs for a known and an unknown address (Laravel queued the mail).
- An invitation mail that fails is only logged (the invitation stays and can be resent); it is written in Italian, the language the invitation flow passes.
- Dunning over SMS, WhatsApp and PEC and report delivery over Telegram, webhook and SFTP still have no transport.
- Bounces and delivery receipts are not read back.

## CRM (GAP-01..GAP-06)

Pipelines and stages, accounts, leads, opportunities, activities and loss reasons, then lead sources, capture webhooks, scoring, routing, duplicates, settings, the pipeline, conversion and activity reports, forecasts, sales quotas, territories, customer 360 and timeline, the activity reminder job, campaigns, segments, the consent register, contact merges, partner tiers, partners, deal registrations and market development funds are ported. Still open:

- A quote configuration cannot take its price from a saved product configuration: the product configurator (T2-39/T2-40) is not migrated. `ICrmProductConfigurationLookup` answers that no configuration can be quoted until that module implements it.
- A task step of an automation sequence is written to the step log only; Laravel creates no activity for it either.
- The automation runs hourly in the API process (`Crm:Automation:Enabled`) with no lock across instances: run one instance, or disable it on the others, so a step is not sent twice.
- Campaign types have no route, and a campaign cannot be changed or deleted: Laravel has neither and no screen asks for them.
- CRM consents are entries of the privacy consent ledger, so every module that sends messages honours them. The communication module still evaluates a `leads` segment over contacts of type lead, not over CRM leads.
- A campaign is sent inside the request, one member at a time; without a mail server the answer is 503.
- A contact merge moves master data and open records and retains evidence (issued invoices and delivery notes, posted accounting and VAT, e-invoicing, payment files and mandates, signed, sent, audit and privacy records) on the merged identifier, as listed in `CrmContactReferenceCatalog`; rows of companies outside the user's scope are retained too. Child contacts keep their parent link. The Laravel `ContactsMerged` domain event is not published (the ledger entry is written).
- The Laravel audit ledger entries of accounts and opportunities are not written; the lead actions are recorded.
- The account health does not count the SLA breaches of the customer's tickets in the risk score; open and overdue receivables stay 0, the Laravel default of the request.
- Customer 360: field work orders carry no customer in the migrated field service model, so interventions stay 0; tickets have no SLA or resolution time, so `sla_breach_rate` is 0 and `mttr` is null; recurring contracts have no included hours, so they read `"0.00"` and never `exhausted`.
- A Meta `leadgen` notification without `field_data` is not resolved: reading the answers needs Graph API credentials of the customer's Meta app.
- The web-to-lead address answers with `id`, `status`, `score` and `rating` only, not the whole lead, because the caller is outside the company.
- The approval of a large deal starts only when a published workflow definition has the Laravel code (for example `HIGH_VALUE_OPPORTUNITY_APPROVAL`) and the subject `opportunity`; none is seeded.
- Disqualifying a lead no longer requires a reason, because the screen contract makes it optional.
- The lead model of the frontend `core/models/crm.model.ts` still types `company_size` as a string; the API sends a number.

## Customer satisfaction (T2-62, T2-63)

- The `ticket_closed` and `field_intervention_signed` events have no automatic hook: the migrated API closes no helpdesk ticket and completes no field work order on the server yet. Integrations report them with `POST customer-satisfaction/triggers`.
- WhatsApp has no provider: WhatsApp and SMS invitations go through the `ISmsSender` port, whose default implementation only logs them.
- `CustomerSatisfaction:ApiUrl` defaults to `https://localhost:5001`: a deployment must set it, or the one-click and opt-out links of the e-mails point nowhere.
- The invitations are sent by an in-process worker with no lock across instances (`CustomerSatisfaction:Worker:Enabled`), and "process now" running at the same time can send a message twice.
- Voice notes are files on the local disk of the instance (`CustomerSatisfaction:VoiceDirectory`).
- Erasing a contact wipes the comments, transcripts, voice notes and caller addresses of its answers, but the survey tables are not listed in the privacy data map, export or retention policies.
- The dashboard screen also calls `analytics/*` and `reports*`, which arrive with T2-64.
