# Completeness gaps of modules already marked done

Endpoints listed in `modules/*.md` for which no .NET route with the same verb and path was found by a static
comparison (1 Jan 2027). Some may exist under another path: check before porting. Each slice includes the screen.

## GAP-01: `crm` 1/6

- `GET /api/v1/crm/accounts` (crm)
- `GET /api/v1/crm/accounts/{id}/health` (crm)
- `POST /api/v1/crm/accounts/{id}/territory` (crm)
- `GET /api/v1/crm/activities` (crm)
- `POST /api/v1/crm/activities/{id}/complete` (crm)
- `POST /api/v1/crm/automation-enrollments/{id}/exit` (crm)
- `GET /api/v1/crm/automation-enrollments/{id}/logs` (crm)
- `GET /api/v1/crm/automation-sequences` (crm)
- `POST /api/v1/crm/automation-sequences/{id}/enroll` (crm)
- `GET /api/v1/crm/automation-sequences/{id}/enrollments` (crm)
- `GET /api/v1/crm/campaigns` (crm)
- `GET /api/v1/crm/campaigns/{id}/members` (crm)
- `POST /api/v1/crm/campaigns/{id}/members` (crm)
- `DELETE /api/v1/crm/campaigns/{id}/members/{memberId}` (crm)
- `GET /api/v1/crm/campaigns/{id}/roi` (crm)

## GAP-02: `crm` 2/6

- `POST /api/v1/crm/campaigns/{id}/send` (crm)
- `GET /api/v1/crm/consents` (crm)
- `GET /api/v1/crm/contact-merges` (crm)
- `GET /api/v1/crm/contacts/{id}/interactions` (crm)
- `POST /api/v1/crm/contacts/{id}/interactions` (crm)
- `GET /api/v1/crm/customers/{id}/360` (crm)
- `GET /api/v1/crm/customers/{id}/timeline` (crm)
- `GET /api/v1/crm/deal-registrations` (crm)
- `POST /api/v1/crm/deal-registrations/{id}/approve` (crm)
- `POST /api/v1/crm/deal-registrations/{id}/reject` (crm)
- `POST /api/v1/crm/deal-registrations/{id}/won` (crm)
- `GET /api/v1/crm/discount-thresholds` (crm)
- `GET /api/v1/crm/duplicates` (crm)
- `POST /api/v1/crm/duplicates/{id}/dismiss` (crm)
- `POST /api/v1/crm/duplicates/{id}/merge` (crm)

## GAP-03: `crm` 3/6

- `GET /api/v1/crm/forecasts` (crm)
- `POST /api/v1/crm/forecasts/{id}/lock` (crm)
- `GET /api/v1/crm/lead-routing-rules` (crm)
- `GET /api/v1/crm/lead-scoring-rules` (crm)
- `GET /api/v1/crm/lead-settings` (crm)
- `GET /api/v1/crm/lead-sources` (crm)
- `POST /api/v1/crm/lead-sources/{id}/rotate-secret` (crm)
- `GET /api/v1/crm/lead-webhooks` (crm)
- `POST /api/v1/crm/lead-webhooks/{id}/rotate-secret` (crm)
- `GET /api/v1/crm/leads` (crm)
- `POST /api/v1/crm/leads/{id}/behavior` (crm)
- `POST /api/v1/crm/leads/{id}/convert` (crm)
- `POST /api/v1/crm/leads/{id}/disqualify` (crm)
- `GET /api/v1/crm/leads/{id}/events` (crm)
- `POST /api/v1/crm/leads/{id}/events` (crm)

## GAP-04: `crm` 4/6

- `POST /api/v1/crm/leads/{id}/merge` (crm)
- `POST /api/v1/crm/leads/{id}/qualify` (crm)
- `POST /api/v1/crm/leads/{id}/rescore` (crm)
- `POST /api/v1/crm/leads/{id}/route` (crm)
- `GET /api/v1/crm/leads/{id}/score` (crm)
- `GET /api/v1/crm/loss-reasons` (crm)
- `GET /api/v1/crm/mdf-claims` (crm)
- `POST /api/v1/crm/mdf-claims/{id}/approve` (crm)
- `POST /api/v1/crm/mdf-claims/{id}/pay` (crm)
- `POST /api/v1/crm/mdf-claims/{id}/reject` (crm)
- `GET /api/v1/crm/mdf-funds` (crm)
- `GET /api/v1/crm/mdf-funds/{id}/claims` (crm)
- `POST /api/v1/crm/mdf-funds/{id}/claims` (crm)
- `GET /api/v1/crm/opportunities` (crm)
- `GET /api/v1/crm/opportunities/{id}/history` (crm)

## GAP-05: `crm` 5/6

- `POST /api/v1/crm/opportunities/{id}/move` (crm)
- `PATCH /api/v1/crm/opportunities/{id}/notes` (crm)
- `POST /api/v1/crm/opportunities/{id}/project` (crm)
- `POST /api/v1/crm/opportunities/{id}/quote` (crm)
- `POST /api/v1/crm/opportunities/{id}/stage` (crm)
- `GET /api/v1/crm/partner-tiers` (crm)
- `GET /api/v1/crm/partners` (crm)
- `POST /api/v1/crm/partners/{id}/evaluate-tier` (crm)
- `GET /api/v1/crm/pipeline-stages` (crm)
- `GET /api/v1/crm/pipelines` (crm)
- `POST /api/v1/crm/pipelines/catalog/install` (crm)
- `GET /api/v1/crm/pipelines/{id}/board` (crm)
- `GET /api/v1/crm/pricing-rules` (crm)
- `GET /api/v1/crm/quote-configurations` (crm)
- `POST /api/v1/crm/quote-configurations/{id}/approve` (crm)

## GAP-06: `crm` 6/6

- `POST /api/v1/crm/quote-configurations/{id}/reject` (crm)
- `POST /api/v1/crm/quote-configurations/{id}/submit` (crm)
- `GET /api/v1/crm/routing-rules` (crm)
- `GET /api/v1/crm/sales-quotas` (crm)
- `GET /api/v1/crm/scoring-rules` (crm)
- `GET /api/v1/crm/segments` (crm)
- `GET /api/v1/crm/segments/{id}/members` (crm)
- `GET /api/v1/crm/territories` (crm)
- `GET /api/v1/crm/territories/{id}/accounts` (crm)
- `GET /api/v1/webhooks/crm/leads/{sourceId}` (crm)
- `POST /api/v1/webhooks/crm/leads/{sourceId}` (crm)
- `POST /api/v1/webhooks/crm/leads/{sourceId}/events` (crm)

## GAP-07: `app-v1-core` 1/4

- `GET /api/v1/accounting/chart-of-accounts` (app-v1-core)
- `GET /api/v1/accounting/ledger-entries` (app-v1-core)
- `GET /api/v1/accounting/vat-settlements` (app-v1-core)
- `PUT /api/v1/admin/tenants/{id}/document-quota` (app-v1-core) - done (screen/API route fixes)
- `POST /api/v1/appointments` (app-v1-core)
- `GET /api/v1/appointments/calendar` (app-v1-core)
- `POST /api/v1/attachments` (app-v1-core)
- `GET /api/v1/audit-logs/entity/{type}/{id}` (app-v1-core)
- `GET /api/v1/audit-logs/export` (app-v1-core)
- `GET /api/v1/audit-logs/worm-batches` (app-v1-core)
- `POST /api/v1/automotive/inspections/{id}/complete` (app-v1-core)
- `POST /api/v1/automotive/tire-hotel/{id}/check-out` (app-v1-core)
- `GET /api/v1/automotive/vehicles` (app-v1-core)
- `GET /api/v1/construction/conformity-certificates` (app-v1-core)
- `GET /api/v1/construction/sal` (app-v1-core)

## GAP-08: `app-v1-core` 2/4

- `GET /api/v1/construction/sites` (app-v1-core)
- `GET /api/v1/dashboard/cash-flow-forecast` (app-v1-core)
- `GET /api/v1/dashboard/kpi-summary` (app-v1-core) - done (screen/API route fixes)
- `GET /api/v1/dashboard/tax-deadlines` (app-v1-core)
- `POST /api/v1/expenses` (app-v1-core)
- `GET /api/v1/expenses/export` (app-v1-core)
- `GET /api/v1/expenses/{id}/attachments/{attachmentId}/download` (app-v1-core)
- `GET /api/v1/field-service/tickets` (app-v1-core)
- `GET /api/v1/field-service/work-orders` (app-v1-core)
- `POST /api/v1/field-service/work-orders/{id}/complete` (app-v1-core)
- `POST /api/v1/field-service/work-orders/{id}/invoice` (app-v1-core)
- `POST /api/v1/field-service/work-orders/{id}/sign` (app-v1-core)
- `POST /api/v1/field-service/work-orders/{id}/signature` (app-v1-core)
- `GET /api/v1/health/ready` (app-v1-core)
- `GET /api/v1/hr/frontalieri` (app-v1-core) - done (screen/API route fixes)

## GAP-09: `app-v1-core` 3/4

- `GET /api/v1/hr/withholding-taxes` (app-v1-core) - done (screen/API route fixes)
- `GET /api/v1/inventory/delivery-notes` (app-v1-core)
- `GET /api/v1/inventory/products` (app-v1-core)
- `GET /api/v1/inventory/stock-levels` (app-v1-core)
- `POST /api/v1/loyalty-cards` (app-v1-core)
- `GET /api/v1/professionals/cases` (app-v1-core)
- `GET /api/v1/professionals/fee-notes` (app-v1-core)
- `GET /api/v1/professionals/time-logs` (app-v1-core)
- `GET /api/v1/rent/bookings` (app-v1-core)
- `GET /api/v1/rent/vehicles` (app-v1-core)
- `GET /api/v1/retail/pos/sales/{id}` (app-v1-core)
- `POST /api/v1/retail/pos/sales/{id}/refund` (app-v1-core)
- `POST /api/v1/retail/pos/sales/{id}/rt-transmit` (app-v1-core)
- `POST /api/v1/retail/pos/sessions/{id}/close` (app-v1-core)
- `GET /api/v1/retail/pos/sessions/{id}/report` (app-v1-core)

## GAP-10: `app-v1-core` 4/4

- `GET /api/v1/sdi/invoices/{id}/notifications` (app-v1-core) - done (served as `GET /api/v1/sales/invoices/{id}/sdi-logs`)
- `POST /api/v1/sdi/invoices/{id}/send` (app-v1-core)
- `POST /api/v1/service-reports` (app-v1-core)
- `POST /api/v1/subscriptions` (app-v1-core)
- `GET /api/v1/tenant/branding` (app-v1-core)
- `GET /api/v1/time-attendance/compliance-check` (app-v1-core)
- `GET /api/v1/time-attendance/entries` (app-v1-core)
- `GET /api/v1/time-attendance/monthly-report` (app-v1-core)
- `POST /api/v1/translations` (app-v1-core)
- `GET /api/v1/treasury/transactions` (app-v1-core) - done (served as `GET /api/v1/banking/reconciliation/transactions`)
- `GET /api/v1/user/preferences` (app-v1-core)

## GAP-11: `customs` 1/1

- `GET /api/v1/customs/assessment-decisions` (customs)
- `GET /api/v1/customs/assessment-decisions/{id}/integrity` (customs)
- `GET /api/v1/customs/assessment-decisions/{id}/pdf` (customs)
- `POST /api/v1/customs/assessment-decisions/{id}/post` (customs)
- `GET /api/v1/customs/assessment-decisions/{id}/xml` (customs)
- `GET /api/v1/customs/declarations/{id}/export-proof` (customs)
- `POST /api/v1/customs/declarations/{id}/invoices` (customs)
- `POST /api/v1/customs/declarations/{id}/invoices/auto-link` (customs)
- `POST /api/v1/customs/declarations/{id}/mrn` (customs)
- `GET /api/v1/customs/declarations/{id}/packing-list` (customs)
- `GET /api/v1/customs/declarations/{id}/pro-forma` (customs)
- `POST /api/v1/customs/declarations/{id}/transit-discharge` (customs)
- `GET /api/v1/customs/declarations/{id}/transit-sheet` (customs)

## GAP-12: `app-v1-settings` 1/1

- `GET /api/v1/settings/access-options` (app-v1-settings) - done (company members and invitations)
- `DELETE /api/v1/settings/access/roles/{id}` (app-v1-settings)
- `PUT /api/v1/settings/access/roles/{id}` (app-v1-settings)
- `DELETE /api/v1/settings/access/teams/{id}` (app-v1-settings)
- `PUT /api/v1/settings/access/teams/{id}` (app-v1-settings)
- `PUT /api/v1/settings/access/teams/{id}/members` (app-v1-settings)
- `GET /api/v1/settings/invitations` (app-v1-settings) - done (company members and invitations)
- `POST /api/v1/settings/invitations/{id}/resend` (app-v1-settings) - done (company members and invitations)
- `POST /api/v1/settings/users/{userId}/reactivate` (app-v1-settings) - done (company members and invitations)
- `POST /api/v1/settings/users/{userId}/suspend` (app-v1-settings) - done (company members and invitations)
- `POST /api/v1/settings/users/{userId}/unlock` (app-v1-settings) - done (company members and invitations)

## GAP-13: `contracts` 1/1

- `GET /api/v1/contract-authoring/contracts/{kind}/{id}/signature-requests` (contracts)
- `POST /api/v1/contract-authoring/contracts/{kind}/{id}/signature-requests` (contracts)
- `GET /api/v1/contract-register/{kind}/{id}/history` (contracts)
- `POST /api/v1/contract-register/{kind}/{id}/notice` (contracts)
- `GET /api/v1/contract-register/{kind}/{id}/obligations` (contracts)
- `POST /api/v1/contract-register/{kind}/{id}/obligations` (contracts)
- `POST /api/v1/contract-register/{kind}/{id}/renew` (contracts)
- `PUT /api/v1/contract-register/{kind}/{id}/terms` (contracts)
- `POST /api/v1/contract-register/{kind}/{id}/transition` (contracts)

## GAP-14: `app-v1-audit` 1/1

- `GET /api/v1/audit/history/{resourceType}/{resourceId}` (app-v1-audit)
- `PUT /api/v1/audit/history/{resourceType}/{resourceId}` (app-v1-audit)
- `GET /api/v1/settings/audit-logs` (app-v1-audit)
- `GET /api/v1/settings/audit-logs/exports/{id}` (app-v1-audit)
- `GET /api/v1/settings/audit-logs/exports/{id}/download` (app-v1-audit)
- `POST /api/v1/settings/audit-logs/integrity/verify` (app-v1-audit)

## GAP-15: `app-v1-auth-and-security` 1/1

- `GET /api/v1/auth/sso/{provider}/redirect` (app-v1-auth-and-security)
- `POST /api/v1/auth/two-factor/challenge/push` (app-v1-auth-and-security)
- `POST /api/v1/auth/two-factor/challenge/push/status` (app-v1-auth-and-security)
- `POST /api/v1/auth/two-factor/challenge/webauthn/options` (app-v1-auth-and-security)
- `GET /api/v1/auth/two-factor/push/pending` (app-v1-auth-and-security)
- `POST /api/v1/auth/two-factor/push/{id}/decision` (app-v1-auth-and-security)

## GAP-16: `open-api-invoice` 1/1

- `POST /api/v1/openapi-invoice/receipts/{kind}/sync` (open-api-invoice)
- `DELETE /api/v1/openapi-invoice/receipts/{kind}/{id}` (open-api-invoice)
- `GET /api/v1/openapi-invoice/receipts/{kind}/{id}` (open-api-invoice)
- `POST /api/v1/openapi-invoice/receipts/{kind}/{id}/refresh` (open-api-invoice)
- `PATCH /api/v1/openapi-invoice/receipts/{kind}/{id}/return` (open-api-invoice)
- `GET /api/v1/openapi-invoice/receipts/{kind}/{id}/returnable-items` (open-api-invoice)

## GAP-17: `core-system` 1/1

- `GET /docs/api` (core-system)
- `GET /docs/api-docs.json` (core-system)
- `GET /docs/api-docs.yaml` (core-system)
- `GET /docs/api.json` (core-system)
- `GET /sanctum/csrf-cookie` (core-system)

## GAP-18: `platform` 1/1

- `GET /api/v1/documents/{type}/{id}/locale` (platform)
- `PUT /api/v1/documents/{type}/{id}/locale` (platform)
- `POST /api/v1/i18n/admin/presets/{presetCode}/apply` (platform)
- `GET /api/v1/i18n/admin/presets/{presetCode}/preview` (platform)
- `POST /api/v1/i18n/admin/presets/{presetCode}/rollback` (platform)

## GAP-19: small modules 1/1

- `GET /api/v1/invoicing/product-charges` (inventory)
- `POST /api/v1/invoicing/product-charges/{id}/products` (inventory)
- `POST /api/v1/invoicing/product-charges/{id}/rates` (inventory)
- `GET /api/v1/rti/statements/{counterpartyType}/{counterpartyId}` (returnable-transport-items)
- `POST /api/v1/rti/statements/{counterpartyType}/{counterpartyId}/send` (returnable-transport-items)
- `GET /api/v1/communication/assignees` (communication)
- `GET /api/v1/public/templates` (integrations)
- `POST /api/v1/sales-orders` (invoicing)
- `GET /api/v1/manufacturing/mes-sync/{resource}/manifest` (manufacturing)
- `GET /api/v1/omnichannel/assignees` (omnichannel-messaging)
