# Supplier qualification and passwordless portal login (issue #453, pillar A)

Extension of `modules/44_SupplierPortal`. Base URL `/api/v1`. Internal endpoints use a Sanctum token plus `X-Tenant-Id`. Portal endpoints use the supplier credentials described in section 3. Errors are RFC 7807 Problem Details; the machine-readable cause is in `invalid_params[0].code` (and its `params`), the text is localized (`it`, `de`, `fr`, `en`) from `lang/*/supplier_qualification.php`. Success bodies use `{ "data": ... }` (lists add `meta` pagination).

## 1. Enums

| Enum | Values |
| --- | --- |
| Criticality | `BLOCKING`, `WARNING` |
| Verification status | `PENDING_REVIEW`, `APPROVED`, `REJECTED`, `EXPIRED`, plus `SUPERSEDED` (history only). Stored statuses: submitted, accepted, rejected, expired, superseded. An accepted document past `expires_at` reads as `EXPIRED`. |
| Dossier row status | the verification status, or `MISSING` when the supplier never sent the document |
| Override scope | `PURCHASE_ORDER`, `PAYMENT`, `BOTH` |
| Portal user role | `OWNER`, `ADMIN`, `ACCOUNTING`, `LOGISTICS`, `QUALITY` (`OWNER` and `ADMIN` manage users; only an `OWNER` creates, changes or suspends owners) |
| Portal user status | `INVITED`, `ACTIVE`, `SUSPENDED` |
| Block reason | `missing` (never sent, or only a first upload still waiting), `rejected`, `expired` |
| Second factor method | `totp`, `email` |

Default alert steps (days before expiry): `30, 15, 7` plus `0`; a requirement can override them with `alert_thresholds`.

## 2. Internal endpoints (back office)

Common middleware: `auth:sanctum`, `tenant`, `locale`, `module.access:supplier_portal` (roles with access now include `quality`). Reads need `supplier_portal.read`, writes `supplier_portal.write`, unless stated.

### 2.1 Requirements and documents (existing, extended)

- `POST/PUT /supplier-portal/document-requirements` body adds: `criticality` (`BLOCKING|WARNING`), `supplier_category_id` (uuid, nullable), `legal_reference`, `issuing_authority`, `alert_thresholds` (array of distinct integers 0-365), `name_key`, `description_key`. `alert_days` is derived from the largest threshold when omitted. Saving announces the change to the suppliers affected (`SupplierComplianceChanged`).
- `POST /supplier-portal/document-requirements/seed-defaults` body `{ "country": "IT"|"CH"|null, "apply_criticality": false }` returns `{ "data": { "created": n, "updated": n } }`. It loads the 20 templates (IT 7, CH 9, generic 4: DURC, VISURA_CAMERALE, ANTIMAFIA, DVR_POS, SOA, F24_RITENUTE_APPALTI, POLIZZA_RCT_RCO, UID_EXTRACT, HANDELSREGISTER_EXTRACT, SOCIAL_INSURANCE_CH, BETREIBUNGSAUSZUG, AVS_AI_IPG, SUVA_LAINF, LPP_PENSION, POSTING_DECLARATION, PROFESSIONAL_LIABILITY_CH, INSURANCE_RC, ISO_9001, ISO_14001, ISO_45001). Idempotent; existing criticality is left alone unless `apply_criticality` is true, so a re-run never blocks orders of an existing tenant by surprise. BLOCKING by default: DURC, VISURA_CAMERALE, INSURANCE_RC, BETREIBUNGSAUSZUG, HANDELSREGISTER_EXTRACT, AVS_AI_IPG.
- `POST /supplier-portal/documents/{id}/accept` and `/reject` accept `reviewer_notes` (internal only; reject still requires `rejection_reason`, which the supplier sees).
- Document resources expose `verification_status`, `reviewer_notes` (internal), `file_sha256`, `expired_at`, `superseded_by_id`.

### 2.2 Compliance dossier

| Method and path | Purpose |
| --- | --- |
| `GET /supplier-portal/suppliers/{supplierId}/compliance` | Matrix of one supplier: `summary` (`completeness_percent`, counts, `is_blocked`), `blocking_issues[{requirement_id, code, reason}]`, `active_override`, `rows[]` (requirement, `status`, `days_to_expiry`, `is_blocking`, `document`). |
| `GET /supplier-portal/suppliers/{supplierId}/compliance/requirements/{requirementId}/history` | Every version of the document, newest first, with `verification_status`. |
| `GET /supplier-portal/compliance/suppliers` | One summary per supplier. Filters: `blocked` (bool), `supplier_id`, `per_page` (max 100), `page`. |
| `GET /supplier-portal/compliance/documents` | Documents list. Filters: `verification_status`, `criticality`, `expiring_within_days`, `supplier_id`, `requirement_id`, `per_page`, `page`. |
| `GET /supplier-portal/compliance/catalogue` | The default templates with translation keys. |
| `GET /supplier-portal/documents/{id}/preview` | Inline file with `X-Content-Type-Options: nosniff`. |

The expected requirements of a supplier are the active ones of its country (onboarding, otherwise contact country) and category, plus the generic ones. The completeness is the share of required rows (mandatory or BLOCKING) that are `APPROVED`.

### 2.3 Emergency overrides

Permission `supplier_portal.compliance_override`; roles `owner`, `admin`, `procurement_manager` (policy `grantOverride` / `revokeOverride`). Grant, revoke and every use are written to the audit ledger.

- `GET /supplier-portal/compliance/overrides` list (filters `supplier_id`, `active`).
- `POST /supplier-portal/compliance/overrides` body `{ "supplier_id": uuid, "scope": "PURCHASE_ORDER|PAYMENT|BOTH", "reason": string(5-2000), "expires_at": datetime }`. The expiry must be in the future and at most `override_max_days` (90) away. Response 201 with `id`, `scope`, `reason`, `granted_by`, `granted_at`, `expires_at`, `revoked_at`, `use_count`, `last_used_at`.
- `POST /supplier-portal/compliance/overrides/{id}/revoke` body `{ "reason": string|null }`.

Errors: 422 `override_reason_required`, `override_expiry_in_past`, `override_expiry_too_far` (param `days`); 409 `override_already_revoked`; 403 for users without the permission.

### 2.4 Portal users (back office)

Policy `managePortalUsers`: roles `owner`, `admin`, `procurement_manager`, `purchasing`, or permission `supplier_portal.portal_users` / `supplier_portal.approve` / `supplier_portal.*`. Listing needs only module read.

| Method and path | Body / result |
| --- | --- |
| `GET /supplier-portal/suppliers/{supplierId}/portal-users` | list of users |
| `POST /supplier-portal/suppliers/{supplierId}/portal-users` | `{ name, email, org_role, locale? }` creates an `INVITED` user and mails the one-time login (kind `invitation`); 201 |
| `POST /supplier-portal/portal-users/{id}/suspend` | 200, revokes the sessions |
| `POST /supplier-portal/portal-users/{id}/reactivate` | 200, status back to `INVITED` or `ACTIVE` |
| `POST /supplier-portal/portal-users/{id}/resend-invitation` | `{ "sent": true }` |

Errors: 409 `portal_user_exists`, `portal_user_not_invited`, `portal_user_already_suspended`, `portal_user_not_suspended`; 404 for users or suppliers of another company.

`POST /supplier-portal/onboardings` (invitation) now also creates an `OWNER` portal user for `invitation_email` and mails the invitation; the legacy personal link mail is still sent.

## 3. Portal authentication

The portal accepts, on every `/supplier-self-service/*` route behind the middleware, either the legacy `X-Supplier-Token` header or `Authorization: Bearer <session token>`. Request attributes: `portalSupplier`, `portalUser` (null with the legacy token), `portalSession`. Failures are 401 with `invalid_params` code `portal_credentials_required`, `portal_token_invalid` or `portal_session_invalid`.

Login rules: a 6-digit code (valid 10 minutes, 5 attempts) or a magic link token (64 characters); 5 codes per hour per mailbox; throttle `10/min` on public routes, `60/min` after login; sessions last 12 hours; only hashes are stored.

### 3.1 Public routes (`/supplier-self-service/auth`)

- `POST /login-request` body `{ "email": string }` always returns 200 `{ "data": { "status": "CODE_SENT_IF_ACCOUNT_EXISTS", "expires_in_seconds": 600 } }` (no user enumeration; the email is case-insensitive; a suspended user or supplier receives nothing).
- `POST /verify` body `{ "email", "code" }` or `{ "token" }` (magic link). Response `data` is either
  - `{ "status": "AUTHENTICATED", "token", "token_type": "Bearer", "expires_at", "user": {...} }`, or
  - `{ "status": "SECOND_FACTOR_REQUIRED", "second_factor_token", "method": "totp|email", "expires_in_seconds" }` (for `email` the code is mailed at this point).
- `POST /second-factor` body `{ "second_factor_token", "code" }` returns the `AUTHENTICATED` shape. A TOTP step cannot be replayed.

Errors: 401 `invalid_code`, `invalid_second_factor`, `account_suspended`. The first verification of an `INVITED` user makes it `ACTIVE`.

### 3.2 Authenticated routes (`/supplier-self-service`)

- `GET /auth/session` returns `{ auth_method: "session|token", user, supplier: {id, company_name, tenant_id}, session: {expires_at, two_factor_verified}|null }`.
- `POST /auth/logout` returns `{ "logged_out": true }`.
- `POST /auth/2fa/setup` body `{ "method": "totp|email" }`: for `totp` returns `{ method, secret, otpauth_uri }`; for `email` mails a code and returns `{ method, sent, expires_in_seconds }`.
- `POST /auth/2fa/enable` body `{ method, code }` turns it on and revokes the other sessions.
- `POST /auth/2fa/send-code` mails the code needed to disable an email second factor.
- `POST /auth/2fa/disable` body `{ code }`, revokes the other sessions.
- Errors: 409 `two_factor_already_enabled`, `two_factor_not_enabled`; 422 `invalid_second_factor`, `two_factor_code_not_by_email`; 403 `portal_user_required` for the legacy token.

### 3.3 Organisation users (`/supplier-self-service/org/users`)

Needs a personal login with role `OWNER` or `ADMIN` (403 `portal_user_admin_required` otherwise). Only the users of the same supplier are visible; others are 404.

- `GET /org/users`, `POST /org/users` (`{ name, email, org_role, locale? }`, 201, mails the invitation).
- `PUT /org/users/{id}` (`name`, `org_role`, `locale`, all optional).
- `POST /org/users/{id}/suspend`, `POST /org/users/{id}/reactivate`.
- Errors: 403 `only_owner_manages_owners`; 409 `cannot_suspend_yourself`, `last_owner`, `portal_user_exists`.

User resource: `id, name, email, org_role, status, locale, two_factor_enabled, two_factor_method, last_login_at, invited_at`. Secrets are never returned.

## 4. Portal dossier

- `GET /supplier-self-service/dossier` returns `{ summary, blocked_orders_warning: { is_blocked, has_active_override, message_key, documents[{code, name_key, reason}] }, rows[] }`. Rows carry the requirement (`code`, `name_key`, `description_key`, `criticality`, `legal_reference`, `issuing_authority`), `status`, `days_to_expiry`, `is_blocking`, and the latest `document` (with `rejection_reason`). Reviewer notes, file hashes and override reasons are never included. When blocked, `message_key` is `SUPPLIER_QUALIFICATION.PORTAL.BLOCKED_WARNING`.
- `GET /supplier-self-service/dossier/requirements/{requirementId}/history` the supplier's versions, newest first.
- `GET /supplier-self-service/dossier/documents/{id}/file` the file (`nosniff`).
- Upload reuses the existing `POST /supplier-self-service/documents` (multipart: `requirement_id`, `file`, `issued_at`, `expires_at?`, `reference?`); a new upload supersedes the previous one still waiting.

## 5. Blocking engine and hook points

`Modules\Procurement\Contracts\SupplierComplianceGateInterface` (Null implementation by default, real one in SupplierPortal) is called from:

- `ProcurementApprovalService::markApproved`, `PurchaseOrderLifecycleService::markSent`, `App\Actions\Purchases\SavePurchaseOrder::confirm` (scope `PURCHASE_ORDER`);
- `Treasury\ExportSupplierPaymentsAction::export`, `Treasury\PaymentProposalService::approve`, `AccountsPayable\PaymentRunService::assertPayable` (scope `PAYMENT`).

A block answers 422 with the Problem Details code `supplier_compliance_blocked` (message from `errors.purchase_order_blocked` or `errors.payment_blocked`). An active override of the right scope lets the call through and records a use. `SupplierComplianceStatusInterface` exposes the same status to other modules; `SupplierComplianceChanged` is dispatched after every change of a document, requirement or override.

## 6. Daily expiry scan

`AlertExpiringSupplierDocumentsCommand` runs `DocumentExpiryAlertService::run()`. For every accepted document the step is the smallest configured step not below the days left (overdue means step 0). One alert per document and step is guaranteed by the unique key of `sp_document_alerts`, so reruns never duplicate. Internal staff (roles `config('supplier_qualification.internal_recipient_roles')`) and the supplier (portal users, otherwise the contact) are notified in the recipient locale. Step 0 covers both "expires today" and "found already overdue": at most one alert at step 0 per document. Documents past their date are flipped to `EXPIRED` by the scan (the day after, without a further notice). Result: `{ alerts, qualifications_expired, suppliers_evaluated, documents_expired }`.

## 7. Translation keys

- Backend dictionaries `lang/{it,de,fr,en}/supplier_qualification.php`: `errors.*`, `reasons.*`, `documents.<CODE>`, `mail.*`, `notification.*`, `portal_notification.*`.
- API-served frontend dictionaries (`SupplierQualificationFrontendTranslations`, registered in `FrontendTranslationSeeder`): prefix `SUPPLIER_QUALIFICATION.` with `DOC.<CODE>.NAME` / `.DESCRIPTION`, `STATUS`, `REASON`, `CRITICALITY`, `DOSSIER`, `TEMPLATES`, `REQUIREMENT`, `OVERRIDE`, `NOTIFICATION`, `PORTAL_NOTIFICATION`, `PORTAL.{LOGIN,TWO_FACTOR,USERS,ROLE,USER_STATUS,BLOCKED_WARNING}`, `ERROR.<code>`. Placeholders use `{{name}}`.

## 8. Data model

Altered: `sp_document_requirements` (criticality, supplier_category_id, legal_reference, issuing_authority, alert_thresholds, name_key, description_key), `sp_supplier_document_submissions` (expired_at, reviewer_notes, file_sha256, superseded_by_id). New: `sp_compliance_overrides`, `supplier_portal_users`, `supplier_portal_login_challenges`, `supplier_portal_sessions` (migrations `2028_02_01_000101` to `000103`). Configuration: `config/supplier_qualification.php`.
