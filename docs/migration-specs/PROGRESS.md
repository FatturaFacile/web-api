# Migration progress tracker

Source of truth for the Laravel -> .NET 11 migration. Specs live in `docs/migration-specs/modules/`. The orchestrator
spawns one sub-agent per unchecked item, verifies `dotnet build FatturaFacile.Api.slnx --no-incremental` (0 errors,
0 warnings), then ticks the item and updates README "Known gaps".

## Workspace paths
- **Active .NET 11 API repository**: `C:\dev\fattura-facile\web-api` (solution `FatturaFacile.Api.slnx`, projects in `src/` and `tests/`)
- **Legacy PHP/Laravel reference (read-only)**: `C:\dev\fattura-facile\_web-api_laravel`
- **Angular 22 frontend**: `C:\dev\fattura-facile\web-frontend`

## Already completed
- [x] Foundation, Dual Auth (Cookie + Bearer), Tenancy/RBAC Gate, GridQuery, ProblemDetails, Versioning, HealthChecks
- [x] `app-v1-core`: alerts (6 endpoints)
- [x] `app-v1-core`: settings (document-templates, tenant, preferences, users, document-quota, exchange-rates/sync)
- [x] `app-v1-core`: catalog (37 endpoints)

## Phase A - Remaining core ERP foundations
- [x] A1 `app-v1-core`: crm (25 endpoints) + real payment_terms validation in TenantPreferences, real contact checks in AlertTargetLookup / PriceLists
- [x] A2a `app-v1-core`: sales - quotes (+ add missing null-country unit test for FiscalLookupQueryValidator)
- [x] A2b `app-v1-core`: sales - sales orders
- [x] A2c `app-v1-core`: sales - delivery notes
- [x] A2d `app-v1-core`: sales - invoices and remaining sales endpoints (67 total) + real AlertTargetLookup for sales documents
- [x] A2e `app-v1-core`: sales leftovers - Application unit tests for invoices (validators, handlers, InvoiceBilling, InvoiceIssuer, invoicers) to reach 90%; discount-policies (5), backorders, kpis, pricing/price, payment-imports (4), returns (9), orders availability/reserve (if warehouses absent, stub + document). Invoice SDI/QR-bill/customs/reminders endpoints go to B6.
- [x] A3 `app-v1-core`: purchases (24 endpoints) + replace NoDocumentUsageCounter with real counting
- [x] A4 `app-v1-core`: remaining settings (branches/warehouses, privacy GDPR suite) + any remaining endpoints in app-v1-core.md (also `app-v1-privacy`, `app-v1-settings`)
- [x] A4b Privacy compliance suite: verify/complete Application unit tests (Requests, Retention, Activities, Subprocessors, AccessLogs, DataMap handlers; erasure, dossier, retention services) to reach 90%
- Note: 142 `app-v1-core` endpoints belong to unmigrated modules (inventory, pos, service-reports, subscriptions, appointments, field-service, expenses, etc.); they are covered by their own Phase C module specs.
- [x] A5 `app-v1-auth-and-security` (delegations, session policies, 2FA/Passkeys, remaining security endpoints)
- [x] A5b Unit + HTTP tests for password, 2FA, session, email-verification, audit-writer, posture, MFA-report handlers and HTTP flows (reset, 2FA enrolment, session revocation) to reach 90%
- [x] A5c (leftovers: push 2FA, WebAuthn 2FA, SAML validator, SSO exchange/redirect, SCIM bulk/sort/filters, invitation create/resend/revoke -> settings users) Remaining auth: challenge_token 2FA handshake, email/SMS/push factors, passkeys (WebAuthn), SSO OIDC + SAML, SCIM (`app-v1-scim`), tenant invitations, tenant register, pii/unmask, server-side session revoke on logout

## Phase B - Accounting, invoicing and fiscal
Reconciled on 2026-12-08: every route of B3f-B3o and B4 is declared by a controller (route inventory only; behaviour and test coverage of those slices were not re-reviewed).
- [x] B1a `invoicing`: numbering-series, declarations-of-intent, credit/debit notes
- [x] B1b `invoicing`: blanket-agreements (9), billing-plans (6), deferred/recurring invoicing (deferred, deferred-run, from-delivery, from-order, down-payment-invoices), invoice approve/post/installments, exchange-rate freezing
- [x] B1c `invoicing`: credit management + receivables (customer-credit, customer-ledger, receivables ~28 endpoints), reports receivables-aging + sales-register
- [x] B1d `invoicing`: commissions group (needs sales_representatives), invoicing-module document routes (quote approval/convert, order approve/cancel/reserve, delivery-note confirm/dispatch, /sales-orders atp-check etc.)
- [x] B1e `sales-bounded-context` (47 endpoints; note: handler/builder unit tests are thin, coverage relies on HTTP integration tests)
- [x] B2a `accounts-payable`: `/api/v1/accounting/payables/*` (aging + export, batches lifecycle, items + block/release; 16 endpoints)
- [x] B2b `accounts-payable`: `/api/v1/accounts-payable/aging*` and `open-items*` (11 endpoints)
- [x] B2c `accounts-payable`: remaining `/api/v1/accounts-payable/*` (payment-runs etc., ~16 endpoints)
- [x] B2d `procurement`: suppliers (13) + settings (2)
- [x] B2d2 (done in B2i2) `procurement`: standalone unit tests for SupplierSuspensionEnforcer, SupplierPerformanceCalculator, SupplierRatingCalculator, SupplierScorecardBuilder, presenters/payload readers (coverage gap left by B2d)
- [x] B2e `procurement`: catalogs, contracts, approval-matrices, invoice-approvals matrices (~14)
- [x] B2f `procurement`: purchase-orders part 1 (12 endpoints; review notes to fix in B2g: send allowed on draft skips approval; stale ProducesResponseType(503) on StoreCallOff; DeleteProcurementOrder does not soft-delete lines; update does not re-check supplier eligibility; possible double-count of agreement consumption on update)
- [x] B2g `procurement`: purchase-orders part 2 (13 endpoints implemented; domain tests only)
- [x] B2g2 `procurement`: tests for B2g (13 handler tests, 6 validator tests, support-class tests PurchaseReceiptProcessor/PurchaseReturnProcessor, HTTP integration tests for all 13 fulfilment endpoints)
- [x] B2h `procurement`: requisitions + purchase-requisitions (~14)
- [x] B2i `procurement`: rfqs + public rfq-portal (21 endpoints)
- [x] B2i2 `procurement`: standalone unit tests for RFQ services (matrix/legacy comparison builders, bid writer, scoring, rating resolver, requisition sourcing, line writer, invitation sync, PO creator, notice factory/sender, recipient resolver, portal viewer, award outcome, snapshot loader), handlers (update, award, quote, submit-bid, portal-view), FileSystemRfqFileStore, LoggingRfqNotifier; plus B2d2 items (SupplierSuspensionEnforcer, SupplierPerformanceCalculator, SupplierRatingCalculator, SupplierScorecardBuilder, presenters/payload readers)
- [x] B2j `procurement`: dropshipments (7), landed-costs (5), grir-closings (5)
- [x] B2j2 `procurement`: goods-receipts (list, show, inspection) + returns (list, show, credit-note) = 6 endpoints, reuse PurchaseReceiptProcessor/PurchaseReturnProcessor; also fix B2g oddities (PurchaseReceiptPayload ignores OverToleranceApproved; ReturnLineInput.UnitPrice unused) if PHP disagrees; add unit tests for LandedCostRegistration and check dropshipment unit tests class by class
- [x] B2k `procurement`: invoice-matching, three-way-match, supplier-invoices approvals (20 endpoints)
- [x] B2k2 `procurement`: leftover 15 endpoints: analytics/open-orders|price-variance|spend, document-flow/{type}/{id}, evaluations, offers, price-checks, purchase-suggestions (list, convert, generate, {id}/dismiss), srm/dashboard, srm/scorecards, supplier-documents/expiring, DELETE supplier-documents/{id}, supplier-qualifications/expire
- [x] B2k3 `procurement`: standalone unit tests for invoice-matching reader/loader/runner/writer/presenter/aligner/summarizer classes (covered only via handlers)
- [x] B2l `app-v1-procurement` part 1 (first ~16 of 33) (already covered by B2i/B2h/A3; no new code)
- [x] B2m `app-v1-procurement` part 2 (remaining ~17) (already covered; no new code)
- [x] B3a `general-ledger`: accounts (7), accounts-tree (1), account-templates (2), account-mappings (6)
- [x] B3b `general-ledger`: accounting-templates (7), settings (2), tax-settings (2), subledgers (2)
- [x] B3c `general-ledger`: statement-schemes (3), cost-centers (3), profit-centers (3), payroll-settings (2)
- [x] B3d `general-ledger`: fiscal-years (9), fiscal-periods (8)
- [x] B3e `general-ledger`: journals (9), recurring-journals (5), scheduled-journals (1), journal-book (1) + real IPostedAccountingChecker (replace NoPostedAccountingChecker)
- [x] B3p1 journal posting of commissions, bad debt provisions, customer receipts, supplier payments, payables batches and payment runs (PHP parity: accounts, FX difference, idempotency, reversal, closed periods); unused stand-in posters removed
- [x] B3p2 supplier side and tax postings checked against PHP: goods receipt accrual, supplier return, return credit note (books nothing), landed costs, GR/IR closings and the GR/IR view of invoice matching, passive invoice posting (GR/IR clearing, withholding, contributions, split payment, stamp duty, FX) and cost reclassification, VAT settlement entries (flat rate, interest, standard accounts) and the withholding F24 payment
- [x] B3p3 sales invoice, credit note and self-invoice posting as Laravel (stamp duty, ENASARCO, split payment, customer advances, rounding), `sales-register` VAT lines from the journal, real `IChartAccountLookup`, purchase order encumbrance (management ledger), VAT accounts from the VAT codes or standard codes and the refusal to pay a settlement with nothing to pay
- [x] B3p4 legacy desktop `Accounting/JournalWriter` users now on the module ledger: the purchase invoice, depreciation, VAT return and `BankReconciler` book through `LedgerEntryWriter` into the module journal (sources `vendor_invoice`, `fixed_asset_depreciation`, `vat_return`, `customer_payment`, `supplier_payment`); the prima nota commands, trial balance, account ledger, chart query and `ErarioLedgerReader` read/write the module chart and journal (`Accounting/DesktopJournal`, `DesktopLedgerRegistration.AddDesktopLedger`); `Infrastructure.Desktop` maps the module ledger (reusing the `Infrastructure` configurations, `legacy_chart_of_accounts` for the legacy chart, migration `AddModuleLedger`), has the module repositories, unit of work and tenant/user adapters, opens the fiscal year of a posting date (`DesktopFiscalCalendar`) and migrates the legacy `chart_of_accounts` / `general_ledger_*` rows idempotently (`LegacyLedgerMigrator`, run for every tenant at host start by `LegacyLedgerUpgradeHostedService`); unit tests written (Application side), not run; the mapping, the migration over legacy rows and the upgrade were checked with a throwaway program. Residual: the WPF repo (`C:\dev\fattura-facile\desktop`) still has to point its prima nota, trial balance and account ledger screens at the new commands/queries and call `AddInfrastructureServices`/`AddApplicationServices` (see README Known gaps, `general-ledger`); not merged into dev yet (branch `feat/b3p4`)
- [x] B3f `general-ledger`: accruals (8), fx-revaluations (2), letterings (3), reconciliations (3), payroll-postings (2)
- [x] B3g `general-ledger`: budgets (8), reports (5), audit-trail (1)
- [x] B3h `general-ledger`: financial-statements (10) incl. swiss-anhang, fec (1)
- [x] B3i `general-ledger`: consolidation groups (~20 of the 37 consolidation endpoints)
- [x] B3j `general-ledger`: consolidation runs, relations and remaining consolidation endpoints (~17)
- [x] B3k `general-ledger`: tax-settlements (9), vat-annual-reconciliation (1), vat-code-packs (2), vat-registers (1)
- [x] B3l `general-ledger`: withholding-settlements (6), vat/settlements (6), enasarco (5)
- [x] B3m `general-ledger`: us-tax (18)
- [x] B3n `general-ledger`: us-1099 (10)
- [x] B3o `general-ledger`: de/ustva, es/modelo-303, fr/ca3, sii (9) + `app-v1-accounting` (3)
- [x] B4 `banking`, `app-v1-banking`
- [x] B5a `swiss-vat`: all 26 routes declared; Config, TaxCodes and Adjustments tested
- [x] B5b `swiss-vat`: verify Returns, Bezugsteuer and Exports against PHP, write their unit and HTTP tests
- [x] B5c `italian-vat`: sections (3), register-entries (3), registers (2), register-prints (3), register-bridge (1)
- [x] FIX1 EF Core model and DI graph repaired (model, SQLite schema, PostgreSQL script and seeders checked; regression tests added)
- [x] B5d `italian-vat`: lipe (9), annual-vat (4), pro-rata (2)
- [x] FIX2 general ledger: journal numbering, quarterly VAT interest timing and other lost updates fixed (proven with an in-memory SQLite harness; tests run in CI)
- [x] B5e `italian-vat`: plafond (5), receipts (3), goods-movements (2), goods-balances (1)
- [x] B5f `italian-vat` cu (6), f24 (4) + `app-v1-tax` (4)
- [x] B6a `sdi`: fpa-documents (6), sdi/* (7), italy/sdi-pec test-connection (1)
- [x] B6b `sdi` settings, sdi-channel and gateway webhook (8) + `swiss-fiscal` (4)
- [x] B6c `swiss-ebill`: settings (4), issuers (8), participants lookup (1)
- [x] B6d `swiss-ebill`: customers (3), dashboard (1), invoices (2), transmissions (6), webhook (1)
- [x] FIX3 tenant isolation: flows that relied on `BeginGlobalScope()` to read across tenants (SCIM sign-in, invitations, supplier RFQ portal, tenant security policy, audit chain) now use an explicit `ICrossTenantReader<T>`; tenantless audit events and the SCIM user queries fixed (proven with an HTTP harness on SQLite; tests run in CI)
- [x] B6e `fiscal-engine` (11) + compute Italian stamp duty and ENASARCO on sales invoice creation
- [x] B6f sales invoice leftovers: send-sdi-bulk, generate-sdi-xml, send-sdi, sdi-logs, QR-bill (3), customs origin, cross-border readiness, reminders (2)

## Phase C - All remaining modules (batches of 3-5 related specs)
- [x] C1a `academy` (11 endpoints; no module publishes ERP events to the mission evaluation yet, see README Known gaps)
- [x] C1b `adventure-parks` 1/3 (15 endpoints under `/api/v1/adventure-parks`): `ppe` (9), `courses/daily-opening-check` (2), `workshops` (4); see README Known gaps
- [x] C1c `adventure-parks` 2/3 (15 endpoints under `/api/v1/adventure-parks`): `tickets` (9: list, create, by-code, show, assign-ppe, return-ppe, briefing, start-course, no-show), `slots` (5, including `slots/availability`), `lookups` (1); `PpeAssignmentUsageChecker` replaces `NoPpeAssignmentUsageChecker`; see README Known gaps
- [x] C1d `adventure-parks` 3/3 (13 endpoints under `/api/v1/adventure-parks`): `school-bookings` (9: list, create, quote, show, update, delete, confirm, complete, generate-fattura-pa), `public/*` anonymous (3: size-recommendation, waiver/{token}, waiver/{token}/sign), `dashboard` (1); `SchoolBookingUsageChecker` replaces `NoSchoolBookingUsageChecker`, the waiver texts are seeded, the C1c desk tests register visitors through the public sign route; all 43 routes of the module are ported; see README Known gaps
- [x] C1e `agent-commissions` 1/3 (15 endpoints under `/api/v1/agent-commissions`): `agents` (5), `representatives/available` (1), `zones` (4), `rules` (5, including `rules/resolve`); shares only the `sales_representatives` table with the B1d `/api/v1/invoicing` commission routes (see README Known gaps); `RuleResolver`, `ZoneResolver` and `TieredRateCalculator` are ready for C1f
- [x] C1f `agent-commissions` 2/3 (10 endpoints under `/api/v1/agent-commissions`): `ledger` (2: list, show) + `sync` (1), `fiscal-parameters` (3), `lookups` (1), `enasarco/overview` (1), `exports/{cu,enasarco}` (2, CSV); accrual, tiers, parent split, credit notes and collected-basis release match the PHP; the invoice/payment observers are not ported (use `POST /sync`) and product category rules are a stub (see README Known gaps); pseudo modules `agent_commissions_{view,manage,settle}` tighten the settle-only grant of C1e
- [x] C1g `agent-commissions` 3/3 (10 endpoints under `/api/v1/agent-commissions/statements`): list, create, preview, show, approve, pay, pdf, self-billing, send, void; the statement engine (period sweep of the ledger, Enasarco with ceiling and floor, FIRR by bracket, withholding, VAT, yearly balance, numbering `EC-`/`AF-`, status guards, payout block, void with balance restore) matches the PHP `StatementService` and `FiscalEngine`; the PDF is a plain text PDF (`SimplePdfWriter`), `send` fails with 503 until a mail transport replaces the default `ICommissionStatementMailer`, the domain events and row locks are not ported, and new table `agc_statement_lines` (see README Known gaps)
- [x] C1h `ai-cognitive` 1/2 (9 endpoints under `/api/v1/ai`): `settings` (3: show, providers/{provider}, rules/{workflow}), `suggestions` (5: list, extract, show, approve, reject), `usage-audit` (1). The model gateway is behind `IAiProviderGateway` with a refusing default (no adapter shipped), credentials are encrypted and never returned, the audit hash chain and the per-kind executors are ported; see README Known gaps
- [x] C1i `ai-cognitive` 2/2 (7): `accounting/{coding,reconciliation}` (2), `copilot/{query,drafts,index/rebuild}` (3), `insights` (2: dashboard, generate). Done (see README known gaps)
- [ ] C2: `ai-governance` `ai-orchestrator` `analytical-accounting` `analytics` (in progress, see the sub-items)
  - [x] C2a `ai-orchestrator` 9/9 under `/api/v1/ai-orchestrator`: `routing-policies` (index, update, test-connectivity), `residency`, `budget-cap`, `telemetry/consumption`, `dispatch`, `rag/embeddings/upsert`, `rag/search`. Done (see README known gaps: no vendor driver installed, no semantic cache)
  - [ ] C2b `ai-governance` (27 endpoints, split into two slices if needed)
  - [ ] C2c `analytical-accounting`
  - [ ] C2d `analytics`
- [ ] C3: `analytics-dss` `app-portal` `app-v1-admin` `app-v1-audit`
- [ ] C4: `app-v1-cpq` `app-v1-dashboard` `app-v1-ecommerce` `app-v1-inventory`
- [ ] C5: `app-v1-mobile` `app-v1-recurring-contracts` `app-v1-reports` `app-v1-scim`
- [ ] C6: `app-v1-system` `artisanal-gelato` `aruba-einvoicing` `asset-management`
- [ ] C7: `assistant` `associations` `attendance-tracking` `beekeeping`
- [ ] C8: `bills-portfolio` `bonded-warehouses` `budgeting` `bulk-operations`
- [ ] C9: `business-intelligence` `certified-mail-nlp-gateway` `childcare` `cmms`
- [ ] C10: `collaboration` `collaboration-workspace` `collection-remittances` `communication`
- [ ] C11: `configurator` `consignment-stock` `construction-trades` `contracts`
- [ ] C12: `controlling` `conversational-portal-ai-bot` `copilot` `core-system`
- [ ] C13: `corporate-conventions` `corporate-group` `corporate-insurance` `cpq-configurator`
- [ ] C14: `credit-management` `crisis-monitoring` `customer-satisfaction` `custom-fields`
- [ ] C15: `customs` `cutting-optimizer` `dairy-cheese-manufacturing` `dangerous-goods`
- [ ] C16: `data-export` `data-migration` `data-residency` `debt-and-leasing`
- [ ] C17: `debt-collection` `digital-preservation` `distribution` `dock-scheduling`
- [ ] C18: `documents` `document-trust` `down-payments` `dynamic-multi-currency-pricing`
- [ ] C19: `edocument-networks` `electronic-signature` `electronics-repair` `equine-vertical`
- [x] FU1 publish ERP events from business flows so Academy missions can complete (see README): `IAcademyErpEventPublisher` (Application/Academy/Missions, scoped; tenant and user aware, swallows and logs failures, no-op without a tenant; the mission completion ignores non-sandbox tenants) offers `AcademyErpEventNotification` after the save of 11 handlers: `invoicing.invoice.drafted|posted` (sales CreateInvoice, which also posts a non-proforma, sales PostInvoice, desktop CreateInvoice/IssueInvoice), `sales.order.created|approved`, `procurement.purchase_order.approved`, `procurement.goods_received`, `general_ledger.journal.posted`, `general_ledger.period.closed`, `treasury.bank_reconciliation.completed`, `hr.employee.hired`, `accounting.payroll.run_finalized`. Not published (module not ported): `hr.leave.approved`, `inventory.movement_created`, `mfg.mrp.completed`; the four `academy.*` domain events have no hook and stay unraised. Unit tests (publisher + handler paths) and `AcademyErpEventsTests` (HTTP end to end) written, not run locally
- [ ] C20: `esterometro` `events` `expense-management` `eyewear-manufacturing`
- [ ] C21: `facility` `fiduciary-portal` `fiscal-printers` `fiscal-retail`
- [ ] C22: `fleet` `forecasting` `foreign-vat-refund` `franchise-network`
- [ ] C23: `fx-hedging-treasury` `gdo-trade-terms` `goods-receiving` `governance`
- [ ] C24: `grants-innovation` `green-care` `group-consolidation` `health-expenses`
- [ ] C25: `hospitality` `hse` `human-resources` `industrial-cost-accounting`
- [ ] C26: `industrial-eam` `industrial-iot` `industrial-laundry` `integrations`
- [ ] C27: `intellectual-property` `intercompany` `international-tax-engine` `intrastat`
- [ ] C28: `inventory` `italian-payroll` `job-cost-allocation` `kpi-dashboards`
- [ ] C29: `lease-accounting` `leave-management` `liquidity-planning` `logistics`
- [ ] C30: `manufacturing` `manufacturing-costing` `marketing-automation` `marketplace`
- [ ] C31: `master-data-management` `master-production-schedule` `mcp-server` `mrp-planning`
- [ ] C32: `multi-branch` `multi-country-tax-engine` `multi-echelon-inventory` `notary-vertical`
- [ ] C33: `nutrition-practice` `observability` `ocr-extraction` `olive-mill-and-grain-mill`
- [ ] C34: `omnichannel-messaging` `open-api-invoice` `outpatient-surgery-clinic` `packaging-compliance`
- [ ] C35: `pago-pa-ebill-hub` `passenger-transport` `payroll` `planning`
- [ ] C36: `platform` `platform-scalability` `plm` `plugin-marketplace`
- [ ] C37: `pool-wellness` `pos-terminal` `practice-management` `pricing`
- [ ] C38: `print-designer` `private-school-management` `private-security-vigilance` `product-catalog`
- [ ] C39: `project-portfolio` `projects` `public-administration` `quality`
- [ ] C40: `quality-inspection` `quality-maintenance` `quoting` `rebates`
- [ ] C41: `resource-planning` `returnable-transport-items` `returns` `rma-engine`
- [ ] C42: `sandbox-provisioning` `scrap-metal-trading` `service-management` `shift-planning`
- [ ] C43: `siem-access-logs` `ski-outdoor-school` `software-msp-operations` `solar-om`
- [ ] C44: `statistical-surveys` `statutory-financials` `strategic-financial-planning` `subcontracting`
- [ ] C45: `subscription-billing` `supplier-catalog` `supplier-master` `supplier-portal`
- [ ] C46: `sustainability` `talent-learning` `tax-payment-compliance` `tender-management`
- [ ] C47: `time-travel` `transfer-pricing` `transportation` `travel-expense`
- [ ] C48: `treasury` `universal-bank-statement-importer` `university-sis` `van-sales-and-field-force`
- [ ] C49: `visitors` `voice-assistants` `withholding-recipients` `wms`
- [ ] C50: `workflow` `workshop` `workspace-sync`

## Phase D - Angular 22 frontend alignment (`C:\dev\fattura-facile\web-frontend`)
- [x] D1 Cookie auth (`POST /login?useCookies=true`, `withCredentials`, `X-XSRF-TOKEN`, drop localStorage/sessionStorage tokens); align services, DTOs, pagination, ProblemDetails with `/api/v1/...`
