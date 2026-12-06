# Modulo: DATA MIGRATION

Totale endpoint: **13**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/data-migration/jobs` | `data-migration.jobs.index` | `Modules\DataMigration\Http\Controllers\MigrationJobController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `POST` | `/api/v1/data-migration/jobs` | `data-migration.jobs.store` | `Modules\DataMigration\Http\Controllers\MigrationJobController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `GET|HEAD` | `/api/v1/data-migration/jobs/{id}` | `data-migration.jobs.show` | `Modules\DataMigration\Http\Controllers\MigrationJobController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `POST` | `/api/v1/data-migration/jobs/{id}/auto-map` | `data-migration.jobs.auto-map` | `Modules\DataMigration\Http\Controllers\MigrationJobController@autoMap` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `POST` | `/api/v1/data-migration/jobs/{id}/commit` | `data-migration.jobs.commit` | `Modules\DataMigration\Http\Controllers\MigrationJobController@commit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `POST` | `/api/v1/data-migration/jobs/{id}/dry-run` | `data-migration.jobs.dry-run` | `Modules\DataMigration\Http\Controllers\MigrationJobController@dryRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `GET|HEAD` | `/api/v1/data-migration/jobs/{id}/dry-run-report` | `data-migration.jobs.dry-run-report` | `Modules\DataMigration\Http\Controllers\MigrationJobController@dryRunReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `POST` | `/api/v1/data-migration/jobs/{id}/rollback` | `data-migration.jobs.rollback` | `Modules\DataMigration\Http\Controllers\MigrationJobController@rollback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `PATCH` | `/api/v1/data-migration/jobs/{id}/staging-rows/{rowId}` | `data-migration.jobs.staging-rows.patch` | `Modules\DataMigration\Http\Controllers\MigrationJobController@patchStagingRow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `GET|HEAD` | `/api/v1/data-migration/metadata` | `data-migration.metadata` | `Modules\DataMigration\Http\Controllers\DataMigrationMetadataController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `GET|HEAD` | `/api/v1/data-migration/templates` | `data-migration.templates.index` | `Modules\DataMigration\Http\Controllers\MigrationTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `POST` | `/api/v1/data-migration/templates` | `data-migration.templates.store` | `Modules\DataMigration\Http\Controllers\MigrationTemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |
| `GET|HEAD` | `/api/v1/data-migration/templates/download` | `data-migration.templates.download` | `Modules\DataMigration\Http\Controllers\MigrationTemplateController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/data-migration/jobs`

- **Route Name**: `data-migration.jobs.index`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationJobController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `source_system`
  - `legal_entity_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationJobResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `source_system`: `$this->source_system->value`
  - `target_entities`: `$this->target_entities`
  - `status`: `$this->status->value`
  - `dry_run_passed`: `$this->dry_run_passed`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `source_file_path`: `$this->source_file_path`
  - `source_metadata_json`: `$this->source_metadata_json`
  - `dry_run_summary_json`: `$this->dry_run_summary_json`
  - `rollback_manifest_json`: `$this->rollback_manifest_json`
  - `dry_run_at`: `$this->dry_run_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `rolled_back_at`: `$this->rolled_back_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/data-migration/jobs`

- **Route Name**: `data-migration.jobs.store`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationJobController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataMigration\Http\Requests\UploadMigrationArchiveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_system`: `['required', 'string', Rule::in(MigrationSourceSystem::values())]`
    - `target_entities`: `['required', 'array', 'min:1']`
    - `target_entities.*`: `['required', 'string', Rule::in(MigrationTargetEntity::values())]`
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `template_id`: `['nullable', 'uuid']`
    - `file`: `['required', 'file', 'mimes:csv,txt,xlsx,xml,zip', 'max:51200']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationJobResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `source_system`: `$this->source_system->value`
  - `target_entities`: `$this->target_entities`
  - `status`: `$this->status->value`
  - `dry_run_passed`: `$this->dry_run_passed`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `source_file_path`: `$this->source_file_path`
  - `source_metadata_json`: `$this->source_metadata_json`
  - `dry_run_summary_json`: `$this->dry_run_summary_json`
  - `rollback_manifest_json`: `$this->rollback_manifest_json`
  - `dry_run_at`: `$this->dry_run_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `rolled_back_at`: `$this->rolled_back_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/data-migration/jobs/{id}`

- **Route Name**: `data-migration.jobs.show`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationJobController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationJobResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `source_system`: `$this->source_system->value`
  - `target_entities`: `$this->target_entities`
  - `status`: `$this->status->value`
  - `dry_run_passed`: `$this->dry_run_passed`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `source_file_path`: `$this->source_file_path`
  - `source_metadata_json`: `$this->source_metadata_json`
  - `dry_run_summary_json`: `$this->dry_run_summary_json`
  - `rollback_manifest_json`: `$this->rollback_manifest_json`
  - `dry_run_at`: `$this->dry_run_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `rolled_back_at`: `$this->rolled_back_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/data-migration/jobs/{id}/auto-map`

- **Route Name**: `data-migration.jobs.auto-map`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationJobController@autoMap`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataMigration\Http\Requests\AutoDetectMappingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `template_id`: `['nullable', 'uuid']`
    - `mappings_by_entity`: `['nullable', 'array']`
    - `value_transformations`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationJobResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `source_system`: `$this->source_system->value`
  - `target_entities`: `$this->target_entities`
  - `status`: `$this->status->value`
  - `dry_run_passed`: `$this->dry_run_passed`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `source_file_path`: `$this->source_file_path`
  - `source_metadata_json`: `$this->source_metadata_json`
  - `dry_run_summary_json`: `$this->dry_run_summary_json`
  - `rollback_manifest_json`: `$this->rollback_manifest_json`
  - `dry_run_at`: `$this->dry_run_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `rolled_back_at`: `$this->rolled_back_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/data-migration/jobs/{id}/commit`

- **Route Name**: `data-migration.jobs.commit`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationJobController@commit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationJobResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `source_system`: `$this->source_system->value`
  - `target_entities`: `$this->target_entities`
  - `status`: `$this->status->value`
  - `dry_run_passed`: `$this->dry_run_passed`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `source_file_path`: `$this->source_file_path`
  - `source_metadata_json`: `$this->source_metadata_json`
  - `dry_run_summary_json`: `$this->dry_run_summary_json`
  - `rollback_manifest_json`: `$this->rollback_manifest_json`
  - `dry_run_at`: `$this->dry_run_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `rolled_back_at`: `$this->rolled_back_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/data-migration/jobs/{id}/dry-run`

- **Route Name**: `data-migration.jobs.dry-run`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationJobController@dryRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationJobResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `source_system`: `$this->source_system->value`
  - `target_entities`: `$this->target_entities`
  - `status`: `$this->status->value`
  - `dry_run_passed`: `$this->dry_run_passed`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `source_file_path`: `$this->source_file_path`
  - `source_metadata_json`: `$this->source_metadata_json`
  - `dry_run_summary_json`: `$this->dry_run_summary_json`
  - `rollback_manifest_json`: `$this->rollback_manifest_json`
  - `dry_run_at`: `$this->dry_run_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `rolled_back_at`: `$this->rolled_back_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/data-migration/jobs/{id}/dry-run-report`

- **Route Name**: `data-migration.jobs.dry-run-report`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationJobController@dryRunReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `entity_type`
  - `unresolved_only`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationValidationErrorResource`
  - `id`: `$this->id`
  - `migration_job_id`: `$this->migration_job_id`
  - `row_index`: `$this->row_index`
  - `source_record_identifier`: `$this->source_record_identifier`
  - `entity_type`: `$this->entity_type`
  - `field_name`: `$this->field_name`
  - `raw_value`: `$this->raw_value`
  - `error_code`: `$this->error_code`
  - `message_key`: `$this->message_key`
  - `suggested_fix`: `$this->suggested_fix`
  - `is_resolved`: `$this->is_resolved`
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationStagingRowResource`
  - `id`: `$this->id`
  - `migration_job_id`: `$this->migration_job_id`
  - `row_index`: `$this->row_index`
  - `entity_type`: `$this->entity_type`
  - `source_record_identifier`: `$this->source_record_identifier`
  - `raw_payload_json`: `$this->raw_payload_json`
  - `mapped_payload_json`: `$this->mapped_payload_json`
  - `is_valid`: `$this->is_valid`
  - `is_imported`: `$this->is_imported`
  - `imported_record_id`: `$this->imported_record_id`
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationJobResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `source_system`: `$this->source_system->value`
  - `target_entities`: `$this->target_entities`
  - `status`: `$this->status->value`
  - `dry_run_passed`: `$this->dry_run_passed`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `source_file_path`: `$this->source_file_path`
  - `source_metadata_json`: `$this->source_metadata_json`
  - `dry_run_summary_json`: `$this->dry_run_summary_json`
  - `rollback_manifest_json`: `$this->rollback_manifest_json`
  - `dry_run_at`: `$this->dry_run_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `rolled_back_at`: `$this->rolled_back_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/data-migration/jobs/{id}/rollback`

- **Route Name**: `data-migration.jobs.rollback`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationJobController@rollback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationJobResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `source_system`: `$this->source_system->value`
  - `target_entities`: `$this->target_entities`
  - `status`: `$this->status->value`
  - `dry_run_passed`: `$this->dry_run_passed`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `source_file_path`: `$this->source_file_path`
  - `source_metadata_json`: `$this->source_metadata_json`
  - `dry_run_summary_json`: `$this->dry_run_summary_json`
  - `rollback_manifest_json`: `$this->rollback_manifest_json`
  - `dry_run_at`: `$this->dry_run_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `rolled_back_at`: `$this->rolled_back_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/data-migration/jobs/{id}/staging-rows/{rowId}`

- **Route Name**: `data-migration.jobs.staging-rows.patch`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationJobController@patchStagingRow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: `id`, `rowId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataMigration\Http\Requests\PatchStagingRowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `values`: `['required', 'array', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationStagingRowResource`
  - `id`: `$this->id`
  - `migration_job_id`: `$this->migration_job_id`
  - `row_index`: `$this->row_index`
  - `entity_type`: `$this->entity_type`
  - `source_record_identifier`: `$this->source_record_identifier`
  - `raw_payload_json`: `$this->raw_payload_json`
  - `mapped_payload_json`: `$this->mapped_payload_json`
  - `is_valid`: `$this->is_valid`
  - `is_imported`: `$this->is_imported`
  - `imported_record_id`: `$this->imported_record_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/data-migration/metadata`

- **Route Name**: `data-migration.metadata`
- **Action**: `Modules\DataMigration\Http\Controllers\DataMigrationMetadataController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source_system`
  - `entity_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationTemplateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `name`: `$this->name`
  - `source_system`: `$this->source_system->value`
  - `entity_type`: `$this->entity_type->value`
  - `column_mappings_json`: `$this->column_mappings_json`
  - `value_transformations_json`: `$this->value_transformations_json`
  - `is_system_preset`: `$this->is_system_preset`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/data-migration/templates`

- **Route Name**: `data-migration.templates.index`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source_system`
  - `entity_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationTemplateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `name`: `$this->name`
  - `source_system`: `$this->source_system->value`
  - `entity_type`: `$this->entity_type->value`
  - `column_mappings_json`: `$this->column_mappings_json`
  - `value_transformations_json`: `$this->value_transformations_json`
  - `is_system_preset`: `$this->is_system_preset`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/data-migration/templates`

- **Route Name**: `data-migration.templates.store`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationTemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataMigration\Http\Requests\StoreMigrationTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `source_system`: `['required', 'string', Rule::in(MigrationSourceSystem::values())]`
    - `entity_type`: `['required', 'string', Rule::in(MigrationTargetEntity::values())]`
    - `column_mappings`: `['required', 'array', 'min:1']`
    - `value_transformations`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\DataMigration\Http\Resources\MigrationTemplateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `name`: `$this->name`
  - `source_system`: `$this->source_system->value`
  - `entity_type`: `$this->entity_type->value`
  - `column_mappings_json`: `$this->column_mappings_json`
  - `value_transformations_json`: `$this->value_transformations_json`
  - `is_system_preset`: `$this->is_system_preset`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/data-migration/templates/download`

- **Route Name**: `data-migration.templates.download`
- **Action**: `Modules\DataMigration\Http\Controllers\MigrationTemplateController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:data_migration`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataMigration\Http\Requests\DownloadTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity_type`: `['required', 'string', Rule::in(MigrationTargetEntity::values())]`
    - `format`: `['nullable', 'string', Rule::in(['xlsx', 'csv'])]`
    - `locale`: `['nullable', 'string', 'max:10']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

