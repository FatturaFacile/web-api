# SIEM, active sessions and technical logs (Mod 113, issue #359)

Module `modules/96_SiemAccessLogs` (`Modules\SiemAccessLogs`), configuration `config/siem.php`, permission key `siem`.

## Data

| Table | Purpose | Immutability |
| --- | --- | --- |
| `user_access_logs` | Authentication and session events with address, GeoIP, platform, device fingerprint, anomaly | Append-only, SHA-256 hash chain per tenant (`chain_key`, `chain_sequence`, `previous_hash`, `immutable_hash`) |
| `personal_data_access_audit_logs` | Read / Update / Delete / Export of personal data (CH nLPD / OFDo art. 4) | Same chain |
| `active_user_sessions` | Registry of the open accesses (`jwt_id_jti` = `t:<Sanctum token id>` or `s:<sha256 of the session id>`), refresh-token family, revocation | Mutable (revocation) |
| `system_technical_error_logs` | W3C trace-correlated errors of every component | Mutable, redacted before storage |

`immutable_hash = SHA256(previous_hash + canonical_json(payload))`; the first record of a chain points at 64 zeros. The models refuse `update`
and `delete`; a write straight to the database is detected by `ChainVerifier` (hash mismatch, previous hash mismatch, gap in the sequence).
No engine specific SQL is used (the repository rule: SQLite and PostgreSQL), so there is no database trigger.

## Flow

* `Login`, `Failed` (password or second factor), `Logout` and `App\Events\Auth\AccessTokenRefreshed` feed `RecordAccessAttemptHandler`.
* Brute force: failures inside `siem.brute_force.window_minutes` per account or per address; the burst is flagged and the administrators are alerted once.
* Impossible travel: the distance between the geolocation of two successful sign-ins of a user divided by the elapsed time above `siem.impossible_travel.max_speed_kmh`
  writes an `ImpossibleTravelAlert`, blocks the address for the user, revokes the sessions opened from it and notifies the owners and administrators (Mod 008 `TenantNotifier`).
* `EnforceActiveSession` (in the `tenant` middleware group) registers the access of the first request, refuses a revoked one with `401 session_revoked` and writes the last activity at most once per minute.
* `JournalPersonalDataAccess` journals the routes listed in `siem.personal_data_routes` after the response is sent.
* Errors: `TechnicalErrorRecorder` (exception handler, failed jobs) and `POST /api/v1/telemetry/errors` (signed-in clients and services) /
  `POST /api/v1/telemetry/errors/public` (throttled, client components only) store errors through `PiiRedactor`.

## API (all under `/api/v1`)

| Route | Access |
| --- | --- |
| `GET security/me/sessions`, `DELETE security/me/sessions/{id}`, `POST security/me/sessions/revoke-all` | any member (own devices) |
| `GET security/dashboard`, `GET security/sessions`, `DELETE security/sessions/{id}`, `POST security/sessions/revoke-all` | module `siem` |
| `GET security/access-logs`, `GET security/access-logs/verify-chain`, `GET security/personal-data-journal` | module `siem` |
| `GET security/technical-errors`, `GET security/technical-errors/trace/{traceId}` | module `siem` |
| `POST security/compliance-exports` (`jurisdiction`: `IT` or `CH`) | module `siem` (write) |
| `POST telemetry/errors`, `POST telemetry/errors/public` | signed-in member / anonymous (throttled) |

`siem` is read and written by tenant owners and administrators; a CISO or DPO is granted `siem.read` (read only) or `siem.write` in the permissions of the tenant member.

## Inspection package

`POST security/compliance-exports` returns `{filename, jurisdiction, regulation, manifest, files}`: the administrator access log (JSON, CSV with formula neutralization),
the personal data journal (CH), the chain verification, a printable report and a manifest with the SHA-256 and size of every file, the head hash of the chain,
the retention statement (IT: 6 months, CH: 12 months) and an HMAC-SHA256 signature (`App\Services\Audit\AuditChainCryptoService`). An inspector recomputes the file hashes,
the signature of the canonical manifest and the chain from the exported records.

## Scope notes

* The Garante package covers the administrator access log; the signature is an HMAC with the audit key (verifiable by the operator), not a public-key signature.
* The export is generated as a JSON bundle (no PDF renderer is involved); the `report.html` file is printable.
* WPF, Flutter and .NET clients report through the same endpoints (`X-Client-Platform`, `traceparent`); their implementation is outside this issue.
