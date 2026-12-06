# Modulo: DOCUMENTS

Totale endpoint: **66**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/dms/ai-settings` | `dms.ai-settings.show` | `Modules\Documents\Http\Controllers\AiSettingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `PUT` | `/api/v1/dms/ai-settings` | `dms.ai-settings.update` | `Modules\Documents\Http\Controllers\AiSettingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/approval-requests` | `dms.approval-requests.index` | `Modules\Documents\Http\Controllers\ApprovalRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/approval-requests/{id}` | `dms.approval-requests.show` | `Modules\Documents\Http\Controllers\ApprovalRequestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/approval-requests/{id}/approve` | `dms.approval-requests.approve` | `Modules\Documents\Http\Controllers\ApprovalRequestController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/approval-requests/{id}/cancel` | `dms.approval-requests.cancel` | `Modules\Documents\Http\Controllers\ApprovalRequestController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/approval-requests/{id}/reject` | `dms.approval-requests.reject` | `Modules\Documents\Http\Controllers\ApprovalRequestController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/approval-templates` | `dms.approval-templates.index` | `Modules\Documents\Http\Controllers\ApprovalTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/approval-templates` | `dms.approval-templates.store` | `Modules\Documents\Http\Controllers\ApprovalTemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `PUT` | `/api/v1/dms/approval-templates/{id}` | `dms.approval-templates.update` | `Modules\Documents\Http\Controllers\ApprovalTemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `DELETE` | `/api/v1/dms/approval-templates/{id}` | `dms.approval-templates.destroy` | `Modules\Documents\Http\Controllers\ApprovalTemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents` | `dms.documents.index` | `Modules\Documents\Http\Controllers\DocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents` | `dms.documents.store` | `Modules\Documents\Http\Controllers\DocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/capture` | `dms.documents.capture` | `Modules\Documents\Http\Controllers\DocumentCaptureController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/duplicates` | `dms.documents.duplicates` | `Modules\Documents\Http\Controllers\DocumentController@duplicates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/import-attachment` | `dms.documents.import-attachment` | `Modules\Documents\Http\Controllers\DocumentController@importAttachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}` | `dms.documents.show` | `Modules\Documents\Http\Controllers\DocumentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `PUT` | `/api/v1/dms/documents/{id}` | `dms.documents.update` | `Modules\Documents\Http\Controllers\DocumentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `DELETE` | `/api/v1/dms/documents/{id}` | `dms.documents.destroy` | `Modules\Documents\Http\Controllers\DocumentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/{id}/approval-requests` | `dms.approval-requests.store` | `Modules\Documents\Http\Controllers\ApprovalRequestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}/audit-trail` | `dms.documents.audit-trail` | `Modules\Documents\Http\Controllers\DocumentLifecycleController@auditTrail` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/{id}/check-in` | `dms.documents.check-in` | `Modules\Documents\Http\Controllers\DocumentLifecycleController@checkIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/{id}/check-out` | `dms.documents.check-out` | `Modules\Documents\Http\Controllers\DocumentLifecycleController@checkOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `DELETE` | `/api/v1/dms/documents/{id}/check-out` | `dms.documents.check-out.cancel` | `Modules\Documents\Http\Controllers\DocumentLifecycleController@cancelCheckOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/{id}/extractions` | `dms.extractions.store` | `Modules\Documents\Http\Controllers\DocumentExtractionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}/extractions` | `dms.extractions.index` | `Modules\Documents\Http\Controllers\DocumentExtractionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/{id}/legal-hold` | `dms.documents.legal-hold.place` | `Modules\Documents\Http\Controllers\DocumentController@placeLegalHold` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `DELETE` | `/api/v1/dms/documents/{id}/legal-hold` | `dms.documents.legal-hold.release` | `Modules\Documents\Http\Controllers\DocumentController@releaseLegalHold` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}/links` | `dms.documents.links.index` | `Modules\Documents\Http\Controllers\DocumentController@linkedRecords` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/{id}/links` | `dms.documents.link` | `Modules\Documents\Http\Controllers\DocumentController@link` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `DELETE` | `/api/v1/dms/documents/{id}/links/{linkId}` | `dms.documents.unlink` | `Modules\Documents\Http\Controllers\DocumentController@unlink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/{id}/ocr` | `dms.ocr.store` | `Modules\Documents\Http\Controllers\DocumentOcrController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}/ocr` | `dms.ocr.index` | `Modules\Documents\Http\Controllers\DocumentOcrController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}/versions` | `dms.versions.index` | `Modules\Documents\Http\Controllers\DocumentVersionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/{id}/versions` | `dms.versions.store` | `Modules\Documents\Http\Controllers\DocumentVersionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}/versions/compare` | `dms.versions.compare` | `Modules\Documents\Http\Controllers\DocumentVersionController@compare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}/versions/{versionId}/download` | `dms.versions.download` | `Modules\Documents\Http\Controllers\DocumentVersionController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}/versions/{versionId}/preview` | `dms.versions.preview` | `Modules\Documents\Http\Controllers\DocumentVersionController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/documents/{id}/versions/{versionId}/restore` | `dms.versions.restore` | `Modules\Documents\Http\Controllers\DocumentVersionController@restore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/documents/{id}/versions/{versionId}/verify` | `dms.versions.verify` | `Modules\Documents\Http\Controllers\DocumentVersionController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/dossiers` | `dms.dossiers.types` | `Modules\Documents\Http\Controllers\EntityDossierController@types` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/dossiers/{type}/{id}/documents` | `dms.dossiers.documents` | `Modules\Documents\Http\Controllers\EntityDossierController@documents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/dossiers/{type}/{id}/documents` | `dms.dossiers.upload` | `Modules\Documents\Http\Controllers\EntityDossierController@upload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/dossiers/{type}/{id}/summary` | `dms.dossiers.summary` | `Modules\Documents\Http\Controllers\EntityDossierController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/extractions/{id}/confirm` | `dms.extractions.confirm` | `Modules\Documents\Http\Controllers\DocumentExtractionController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/extractions/{id}/reject` | `dms.extractions.reject` | `Modules\Documents\Http\Controllers\DocumentExtractionController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/folders` | `dms.folders.index` | `Modules\Documents\Http\Controllers\DocumentFolderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/folders` | `dms.folders.store` | `Modules\Documents\Http\Controllers\DocumentFolderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `PUT` | `/api/v1/dms/folders/{id}` | `dms.folders.update` | `Modules\Documents\Http\Controllers\DocumentFolderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `DELETE` | `/api/v1/dms/folders/{id}` | `dms.folders.destroy` | `Modules\Documents\Http\Controllers\DocumentFolderController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/ocr-jobs/{id}` | `dms.ocr.show` | `Modules\Documents\Http\Controllers\DocumentOcrController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/ocr-jobs/{id}/retry` | `dms.ocr.retry` | `Modules\Documents\Http\Controllers\DocumentOcrController@retry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/preservation-chain` | `dms.preservation-chain.index` | `Modules\Documents\Http\Controllers\PreservationChainController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/preservation-chain/anchor` | `dms.preservation-chain.anchor` | `Modules\Documents\Http\Controllers\PreservationChainController@anchor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/preservation-chain/status` | `dms.preservation-chain.status` | `Modules\Documents\Http\Controllers\PreservationChainController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/preservation-chain/verify` | `dms.preservation-chain.verify` | `Modules\Documents\Http\Controllers\PreservationChainController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/retention-policies` | `dms.retention.index` | `Modules\Documents\Http\Controllers\RetentionPolicyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/retention-policies` | `dms.retention.store` | `Modules\Documents\Http\Controllers\RetentionPolicyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `PUT` | `/api/v1/dms/retention-policies/{id}` | `dms.retention.update` | `Modules\Documents\Http\Controllers\RetentionPolicyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `DELETE` | `/api/v1/dms/retention-policies/{id}` | `dms.retention.destroy` | `Modules\Documents\Http\Controllers\RetentionPolicyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/search` | `dms.search` | `Modules\Documents\Http\Controllers\DocumentSearchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/storage` | `dms.storage.show` | `Modules\Documents\Http\Controllers\StorageQuotaController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `PUT` | `/api/v1/dms/storage` | `dms.storage.update` | `Modules\Documents\Http\Controllers\StorageQuotaController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `GET|HEAD` | `/api/v1/dms/tags` | `dms.tags.index` | `Modules\Documents\Http\Controllers\DocumentTagController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `POST` | `/api/v1/dms/tags` | `dms.tags.store` | `Modules\Documents\Http\Controllers\DocumentTagController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |
| `DELETE` | `/api/v1/dms/tags/{id}` | `dms.tags.destroy` | `Modules\Documents\Http\Controllers\DocumentTagController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/dms/ai-settings`

- **Route Name**: `dms.ai-settings.show`
- **Action**: `Modules\Documents\Http\Controllers\AiSettingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['external_providers_enabled' => (bool) TenantAiSetting::query()->value('external_providers_enabled')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dms/ai-settings`

- **Route Name**: `dms.ai-settings.update`
- **Action**: `Modules\Documents\Http\Controllers\AiSettingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `external_providers_enabled`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\UpdateAiSettingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `external_providers_enabled`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['external_providers_enabled' => $setting->external_providers_enabled], 'AI settings updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`, `$this->tenantContext->getTenantId()`, `$this->auditLedger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/approval-requests`

- **Route Name**: `dms.approval-requests.index`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `awaiting_me`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::enum(ApprovalStatus::class)]`
  - `document_id`: `['nullable', 'uuid']`
  - `awaiting_me`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\ApprovalRequestResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_title`: `$this->whenLoaded('document', fn(): ?string => $this->document?->title)`
  - `document_version_id`: `$this->document_version_id`
  - `template_id`: `$this->template_id`
  - `template_name`: `$this->template_name`
  - `status`: `$this->status->value`
  - `current_step`: `$this->current_step`
  - `total_steps`: `$this->total_steps`
  - `current_step_detail`: `$step === null ? null : ['position' => $step->position, 'name' => $step->name, 'approver_type' => $step->approver_type, 'approver_user_id' => $step->approver_user_id, 'approver_role' => $step->approver_role]`
  - `requested_by`: `$this->requested_by`
  - `note`: `$this->note`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `decisions`: `$this->whenLoaded('decisions', fn(): array => $this->decisions->map(static fn($decision): array => ['step_position' => $decision->step_position, 'step_name' => $decision->step_name, 'decided_by' => $decision->decided_by, 'decision' => $decision->decision, 'comment' => $decision->comment, 'decided_at' => $decision->decided_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['document:id,title', 'template.steps']`
- **Service / Action Calls**: `$this->access->roleOf()`, `$this->access->restrict()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/approval-requests/{id}`

- **Route Name**: `dms.approval-requests.show`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalRequestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\ApprovalRequestResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_title`: `$this->whenLoaded('document', fn(): ?string => $this->document?->title)`
  - `document_version_id`: `$this->document_version_id`
  - `template_id`: `$this->template_id`
  - `template_name`: `$this->template_name`
  - `status`: `$this->status->value`
  - `current_step`: `$this->current_step`
  - `total_steps`: `$this->total_steps`
  - `current_step_detail`: `$step === null ? null : ['position' => $step->position, 'name' => $step->name, 'approver_type' => $step->approver_type, 'approver_user_id' => $step->approver_user_id, 'approver_role' => $step->approver_role]`
  - `requested_by`: `$this->requested_by`
  - `note`: `$this->note`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `decisions`: `$this->whenLoaded('decisions', fn(): array => $this->decisions->map(static fn($decision): array => ['step_position' => $decision->step_position, 'step_name' => $decision->step_name, 'decided_by' => $decision->decided_by, 'decision' => $decision->decision, 'comment' => $decision->comment, 'decided_at' => $decision->decided_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/approval-requests/{id}/approve`

- **Route Name**: `dms.approval-requests.approve`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalRequestController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\DecideApprovalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `comment`: `[$this->routeIs('dms.approval-requests.reject') ? 'required' : 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\ApprovalRequestResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_title`: `$this->whenLoaded('document', fn(): ?string => $this->document?->title)`
  - `document_version_id`: `$this->document_version_id`
  - `template_id`: `$this->template_id`
  - `template_name`: `$this->template_name`
  - `status`: `$this->status->value`
  - `current_step`: `$this->current_step`
  - `total_steps`: `$this->total_steps`
  - `current_step_detail`: `$step === null ? null : ['position' => $step->position, 'name' => $step->name, 'approver_type' => $step->approver_type, 'approver_user_id' => $step->approver_user_id, 'approver_role' => $step->approver_role]`
  - `requested_by`: `$this->requested_by`
  - `note`: `$this->note`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `decisions`: `$this->whenLoaded('decisions', fn(): array => $this->decisions->map(static fn($decision): array => ['step_position' => $decision->step_position, 'step_name' => $decision->step_name, 'decided_by' => $decision->decided_by, 'decision' => $decision->decision, 'comment' => $decision->comment, 'decided_at' => $decision->decided_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['document:id,title', 'template.steps', 'decisions']`
- **Service / Action Calls**: `$this->approvals->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/approval-requests/{id}/cancel`

- **Route Name**: `dms.approval-requests.cancel`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalRequestController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\ApprovalRequestResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_title`: `$this->whenLoaded('document', fn(): ?string => $this->document?->title)`
  - `document_version_id`: `$this->document_version_id`
  - `template_id`: `$this->template_id`
  - `template_name`: `$this->template_name`
  - `status`: `$this->status->value`
  - `current_step`: `$this->current_step`
  - `total_steps`: `$this->total_steps`
  - `current_step_detail`: `$step === null ? null : ['position' => $step->position, 'name' => $step->name, 'approver_type' => $step->approver_type, 'approver_user_id' => $step->approver_user_id, 'approver_role' => $step->approver_role]`
  - `requested_by`: `$this->requested_by`
  - `note`: `$this->note`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `decisions`: `$this->whenLoaded('decisions', fn(): array => $this->decisions->map(static fn($decision): array => ['step_position' => $decision->step_position, 'step_name' => $decision->step_name, 'decided_by' => $decision->decided_by, 'decision' => $decision->decision, 'comment' => $decision->comment, 'decided_at' => $decision->decided_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['document:id,title', 'template.steps', 'decisions']`
- **Service / Action Calls**: `$this->approvals->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/approval-requests/{id}/reject`

- **Route Name**: `dms.approval-requests.reject`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalRequestController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\DecideApprovalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `comment`: `[$this->routeIs('dms.approval-requests.reject') ? 'required' : 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\ApprovalRequestResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_title`: `$this->whenLoaded('document', fn(): ?string => $this->document?->title)`
  - `document_version_id`: `$this->document_version_id`
  - `template_id`: `$this->template_id`
  - `template_name`: `$this->template_name`
  - `status`: `$this->status->value`
  - `current_step`: `$this->current_step`
  - `total_steps`: `$this->total_steps`
  - `current_step_detail`: `$step === null ? null : ['position' => $step->position, 'name' => $step->name, 'approver_type' => $step->approver_type, 'approver_user_id' => $step->approver_user_id, 'approver_role' => $step->approver_role]`
  - `requested_by`: `$this->requested_by`
  - `note`: `$this->note`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `decisions`: `$this->whenLoaded('decisions', fn(): array => $this->decisions->map(static fn($decision): array => ['step_position' => $decision->step_position, 'step_name' => $decision->step_name, 'decided_by' => $decision->decided_by, 'decision' => $decision->decision, 'comment' => $decision->comment, 'decided_at' => $decision->decided_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['document:id,title', 'template.steps', 'decisions']`
- **Service / Action Calls**: `$this->approvals->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/approval-templates`

- **Route Name**: `dms.approval-templates.index`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Documents\Http\Resources\ApprovalTemplateResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `is_active`: `$this->is_active`
  - `steps`: `$this->whenLoaded('steps', fn(): array => $this->steps->map(static fn($step): array => ['position' => $step->position, 'name' => $step->name, 'approver_type' => $step->approver_type, 'approver_user_id' => $step->approver_user_id, 'approver_role' => $step->approver_role])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/approval-templates`

- **Route Name**: `dms.approval-templates.store`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalTemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\SaveApprovalTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:160']`
    - `document_type`: `['nullable', 'string', 'max:60']`
    - `is_active`: `['sometimes', 'boolean']`
    - `steps`: `[$required, 'array', 'min:1', 'max:10']`
    - `steps.*.name`: `['required', 'string', 'max:160']`
    - `steps.*.approver_type`: `['required', Rule::in(DmsApprovalTemplateStep::ApproverTypes)]`
    - `steps.*.approver_user_id`: `['nullable', 'required_if:steps.*.approver_type,user', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)->whereNull('suspended_at')]`
    - `steps.*.approver_role`: `['nullable', 'required_if:steps.*.approver_type,role', 'string', 'max:60', Rule::in(self::deciderRoles())]`
  - **Messaggi Custom**: `steps.*.approver_role.in => __('documents_errors.approval.role_cannot_decide')`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\ApprovalTemplateResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `is_active`: `$this->is_active`
  - `steps`: `$this->whenLoaded('steps', fn(): array => $this->steps->map(static fn($step): array => ['position' => $step->position, 'name' => $step->name, 'approver_type' => $step->approver_type, 'approver_user_id' => $step->approver_user_id, 'approver_role' => $step->approver_role])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`, `$this->approvals->createTemplate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dms/approval-templates/{id}`

- **Route Name**: `dms.approval-templates.update`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalTemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\SaveApprovalTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:160']`
    - `document_type`: `['nullable', 'string', 'max:60']`
    - `is_active`: `['sometimes', 'boolean']`
    - `steps`: `[$required, 'array', 'min:1', 'max:10']`
    - `steps.*.name`: `['required', 'string', 'max:160']`
    - `steps.*.approver_type`: `['required', Rule::in(DmsApprovalTemplateStep::ApproverTypes)]`
    - `steps.*.approver_user_id`: `['nullable', 'required_if:steps.*.approver_type,user', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)->whereNull('suspended_at')]`
    - `steps.*.approver_role`: `['nullable', 'required_if:steps.*.approver_type,role', 'string', 'max:60', Rule::in(self::deciderRoles())]`
  - **Messaggi Custom**: `steps.*.approver_role.in => __('documents_errors.approval.role_cannot_decide')`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\ApprovalTemplateResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `is_active`: `$this->is_active`
  - `steps`: `$this->whenLoaded('steps', fn(): array => $this->steps->map(static fn($step): array => ['position' => $step->position, 'name' => $step->name, 'approver_type' => $step->approver_type, 'approver_user_id' => $step->approver_user_id, 'approver_role' => $step->approver_role])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`, `$this->approvals->updateTemplate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dms/approval-templates/{id}`

- **Route Name**: `dms.approval-templates.destroy`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalTemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`, `$this->approvals->deleteTemplate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents`

- **Route Name**: `dms.documents.index`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `q`
  - `folder_id`
  - `document_type`
  - `status`
  - `tag`
  - `metadata_key`
  - `metadata_value`
  - `checked_out`
  - `linkable_id`
  - `linkable_type`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tags', 'folder', 'latestVersion']`
- **Service / Action Calls**: `$this->access->restrict()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents`

- **Route Name**: `dms.documents.store`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `allow_duplicate`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\StoreDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `file`: `['required', 'file', 'max:25600', 'mimes:pdf,jpg,jpeg,png,gif,tif,tiff,doc,docx,xls,xlsx,csv,txt,xml,zip,eml,msg']`
    - `comment`: `['nullable', 'string', 'max:500']`
    - `allow_duplicate`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tags', 'versions']`
- **Service / Action Calls**: `$this->access->assertCanClassify()`, `$this->library->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('is_confidential'))`
  - Branch: `catch (DuplicateDocumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/capture`

- **Route Name**: `dms.documents.capture`
- **Action**: `Modules\Documents\Http\Controllers\DocumentCaptureController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `is_confidential`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\CaptureDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('dms.capture.max_kilobytes', 20480), 'mimes:jpg,jpeg,png,webp,tif,tiff']`
    - `title`: `['nullable', 'string', 'max:255']`
    - `document_type`: `['nullable', 'string', 'max:100']`
    - `folder_id`: `['nullable', 'uuid', $this->existsInTenant('dms_folders')]`
    - `is_confidential`: `['sometimes', 'boolean']`
    - `tag_ids`: `['nullable', 'array']`
    - `tag_ids.*`: `['uuid', $this->existsInTenant('dms_tags')]`
    - `linkable_type`: `['nullable', 'required_with:linkable_id', 'string', Rule::in(array_keys(app(DocumentLinkRegistry::class)->targets()))]`
    - `linkable_id`: `['nullable', 'required_with:linkable_type', 'uuid']`
    - `allow_duplicate`: `['nullable', 'boolean']`
    - `capture`: `['nullable', 'array']`
    - `capture.rotation`: `['nullable', 'integer', Rule::in([0, 90, 180, 270])]`
    - `capture.deskew_angle`: `['nullable', 'numeric', 'between:-45,45']`
    - `capture.auto_enhance`: `['nullable', 'boolean']`
    - `capture.client_corrected`: `['nullable', 'boolean']`
    - `capture.corners`: `['nullable', 'array', 'size:4']`
    - `capture.corners.*.x`: `['required_with:capture.corners', 'numeric', 'min:0']`
    - `capture.corners.*.y`: `['required_with:capture.corners', 'numeric', 'min:0']`
    - `capture.device`: `['nullable', 'string', 'max:120']`
    - `capture.app_version`: `['nullable', 'string', 'max:40']`
    - `capture.captured_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tags', 'versions']`
- **Service / Action Calls**: `$this->access->assertCanClassify()`, `$this->capture->capture()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('is_confidential'))`
  - Branch: `catch (DuplicateDocumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/duplicates`

- **Route Name**: `dms.documents.duplicates`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@duplicates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->library->duplicateGroups($visible))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->restrict()`, `$this->library->duplicateGroups()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/import-attachment`

- **Route Name**: `dms.documents.import-attachment`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@importAttachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\ImportAttachmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `attachment_id`: `['required', 'uuid']`
    - `folder_id`: `['nullable', 'uuid', $this->existsInTenant('dms_folders')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['links', 'versions']`
- **Service / Action Calls**: `$this->library->importAttachment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}`

- **Route Name**: `dms.documents.show`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tags', 'links', 'versions']`
- **Service / Action Calls**: `$this->access->findVisible()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dms/documents/{id}`

- **Route Name**: `dms.documents.update`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\UpdateDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['sometimes', 'string', 'max:255']`
    - `status`: `['sometimes', 'string', 'in:active,archived']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'tags'`
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->access->assertCanClassify()`, `$this->library->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('is_confidential'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dms/documents/{id}`

- **Route Name**: `dms.documents.destroy`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Document deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->library->delete()`, `$this->access->findVisible()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/{id}/approval-requests`

- **Route Name**: `dms.approval-requests.store`
- **Action**: `Modules\Documents\Http\Controllers\ApprovalRequestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\RequestApprovalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `template_id`: `['required', 'uuid', Rule::exists('dms_approval_templates', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `note`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\ApprovalRequestResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_title`: `$this->whenLoaded('document', fn(): ?string => $this->document?->title)`
  - `document_version_id`: `$this->document_version_id`
  - `template_id`: `$this->template_id`
  - `template_name`: `$this->template_name`
  - `status`: `$this->status->value`
  - `current_step`: `$this->current_step`
  - `total_steps`: `$this->total_steps`
  - `current_step_detail`: `$step === null ? null : ['position' => $step->position, 'name' => $step->name, 'approver_type' => $step->approver_type, 'approver_user_id' => $step->approver_user_id, 'approver_role' => $step->approver_role]`
  - `requested_by`: `$this->requested_by`
  - `note`: `$this->note`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `decisions`: `$this->whenLoaded('decisions', fn(): array => $this->decisions->map(static fn($decision): array => ['step_position' => $decision->step_position, 'step_name' => $decision->step_name, 'decided_by' => $decision->decided_by, 'decision' => $decision->decision, 'comment' => $decision->comment, 'decided_at' => $decision->decided_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['document:id,title', 'template.steps', 'decisions']`
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->approvals->request()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}/audit-trail`

- **Route Name**: `dms.documents.audit-trail`
- **Action**: `Modules\Documents\Http\Controllers\DocumentLifecycleController@auditTrail`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($entries, 'Audit trail')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->access->isManager()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->access->isManager($request->user()) && (string) $document->created_by !== (string) $request->user()->id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/{id}/check-in`

- **Route Name**: `dms.documents.check-in`
- **Action**: `Modules\Documents\Http\Controllers\DocumentLifecycleController@checkIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\CheckInDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['nullable', 'file', 'max:25600', 'mimes:pdf,jpg,jpeg,png,gif,tif,tiff,doc,docx,xls,xlsx,csv,txt,xml,zip,eml,msg']`
    - `comment`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 409, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'versions'`
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->library->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DuplicateDocumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/{id}/check-out`

- **Route Name**: `dms.documents.check-out`
- **Action**: `Modules\Documents\Http\Controllers\DocumentLifecycleController@checkOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\CheckOutDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `['nullable', 'string', 'max:500']`
    - `expires_in_minutes`: `['nullable', 'integer', 'min:5', 'max:10080']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->library->checkOut()`, `$this->access->findVisible()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dms/documents/{id}/check-out`

- **Route Name**: `dms.documents.check-out.cancel`
- **Action**: `Modules\Documents\Http\Controllers\DocumentLifecycleController@cancelCheckOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->library->cancelCheckOut()`, `$this->access->findVisible()`, `$this->access->isManager()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/{id}/extractions`

- **Route Name**: `dms.extractions.store`
- **Action**: `Modules\Documents\Http\Controllers\DocumentExtractionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\ExtractionResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_version_id`: `(string) $this->document_version_id`
  - `status`: `$this->status->value`
  - `driver`: `$this->driver`
  - `proposed_fields`: `$this->proposed_fields ?? []`
  - `confirmed_fields`: `$this->confirmed_fields`
  - `failure_reason`: `$this->failure_reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->extraction->propose()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (ExternalAiNotAllowedException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}/extractions`

- **Route Name**: `dms.extractions.index`
- **Action**: `Modules\Documents\Http\Controllers\DocumentExtractionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\ExtractionResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_version_id`: `(string) $this->document_version_id`
  - `status`: `$this->status->value`
  - `driver`: `$this->driver`
  - `proposed_fields`: `$this->proposed_fields ?? []`
  - `confirmed_fields`: `$this->confirmed_fields`
  - `failure_reason`: `$this->failure_reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/{id}/legal-hold`

- **Route Name**: `dms.documents.legal-hold.place`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@placeLegalHold`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\PlaceLegalHoldRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`, `$this->library->placeLegalHold()`, `$this->access->findVisible()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dms/documents/{id}/legal-hold`

- **Route Name**: `dms.documents.legal-hold.release`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@releaseLegalHold`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`, `$this->library->releaseLegalHold()`, `$this->access->findVisible()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}/links`

- **Route Name**: `dms.documents.links.index`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@linkedRecords`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($document->links()->get()->map(fn($link): array => $this->links->describe($link))->all(), 'Links')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->links->describe()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/{id}/links`

- **Route Name**: `dms.documents.link`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@link`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\LinkDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `linkable_type`: `['required', 'string', Rule::in(array_keys(app(DocumentLinkRegistry::class)->targets()))]`
    - `linkable_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'links'`
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->library->link()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dms/documents/{id}/links/{linkId}`

- **Route Name**: `dms.documents.unlink`
- **Action**: `Modules\Documents\Http\Controllers\DocumentController@unlink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`, `linkId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Link removed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->library->unlink()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/{id}/ocr`

- **Route Name**: `dms.ocr.store`
- **Action**: `Modules\Documents\Http\Controllers\DocumentOcrController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\OcrJobResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_version_id`: `(string) $this->document_version_id`
  - `status`: `$this->status->value`
  - `engine`: `$this->engine`
  - `page_count`: `$this->page_count`
  - `confidence`: `$this->confidence`
  - `failure_reason`: `$this->failure_reason`
  - `attempts`: `$this->attempts`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `text_content`: `$this->when($request->boolean('include_text'), fn(): ?string => $this->text_content)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->pipeline->queue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}/ocr`

- **Route Name**: `dms.ocr.index`
- **Action**: `Modules\Documents\Http\Controllers\DocumentOcrController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\OcrJobResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_version_id`: `(string) $this->document_version_id`
  - `status`: `$this->status->value`
  - `engine`: `$this->engine`
  - `page_count`: `$this->page_count`
  - `confidence`: `$this->confidence`
  - `failure_reason`: `$this->failure_reason`
  - `attempts`: `$this->attempts`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `text_content`: `$this->when($request->boolean('include_text'), fn(): ?string => $this->text_content)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}/versions`

- **Route Name**: `dms.versions.index`
- **Action**: `Modules\Documents\Http\Controllers\DocumentVersionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentVersionResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `version_number`: `(int) $this->version_number`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `size`: `(int) $this->size`
  - `sha256`: `$this->sha256`
  - `is_attachment_reference`: `$this->attachment_id !== null`
  - `comment`: `$this->comment`
  - `uploaded_by`: `$this->uploaded_by`
  - `source`: `$this->source ?? 'web'`
  - `is_locked`: `(bool) $this->is_locked`
  - `signature_envelope_id`: `$this->signature_envelope_id`
  - `restored_from_version`: `$this->restored_from_version`
  - `in_vault`: `$this->blob_id !== null`
  - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
  - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'ocrJob'`
- **Service / Action Calls**: `$this->access->findVisible()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/{id}/versions`

- **Route Name**: `dms.versions.store`
- **Action**: `Modules\Documents\Http\Controllers\DocumentVersionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\StoreDocumentVersionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:25600', 'mimes:pdf,jpg,jpeg,png,gif,tif,tiff,doc,docx,xls,xlsx,csv,txt,xml,zip,eml,msg']`
    - `comment`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentVersionResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `version_number`: `(int) $this->version_number`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `size`: `(int) $this->size`
  - `sha256`: `$this->sha256`
  - `is_attachment_reference`: `$this->attachment_id !== null`
  - `comment`: `$this->comment`
  - `uploaded_by`: `$this->uploaded_by`
  - `source`: `$this->source ?? 'web'`
  - `is_locked`: `(bool) $this->is_locked`
  - `signature_envelope_id`: `$this->signature_envelope_id`
  - `restored_from_version`: `$this->restored_from_version`
  - `in_vault`: `$this->blob_id !== null`
  - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
  - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->library->addVersion()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DuplicateDocumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}/versions/compare`

- **Route Name**: `dms.versions.compare`
- **Action**: `Modules\Documents\Http\Controllers\DocumentVersionController@compare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\CompareDocumentVersionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'integer', 'min:1']`
    - `to`: `['required', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->library->compareVersions($from, $to))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->library->compareVersions()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}/versions/{versionId}/download`

- **Route Name**: `dms.versions.download`
- **Action**: `Modules\Documents\Http\Controllers\DocumentVersionController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`, `versionId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->library->recordDownload()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}/versions/{versionId}/preview`

- **Route Name**: `dms.versions.preview`
- **Action**: `Modules\Documents\Http\Controllers\DocumentVersionController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`, `versionId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->library->recordDownload()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/documents/{id}/versions/{versionId}/restore`

- **Route Name**: `dms.versions.restore`
- **Action**: `Modules\Documents\Http\Controllers\DocumentVersionController@restore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`, `versionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\RestoreDocumentVersionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentVersionResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `version_number`: `(int) $this->version_number`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `size`: `(int) $this->size`
  - `sha256`: `$this->sha256`
  - `is_attachment_reference`: `$this->attachment_id !== null`
  - `comment`: `$this->comment`
  - `uploaded_by`: `$this->uploaded_by`
  - `source`: `$this->source ?? 'web'`
  - `is_locked`: `(bool) $this->is_locked`
  - `signature_envelope_id`: `$this->signature_envelope_id`
  - `restored_from_version`: `$this->restored_from_version`
  - `in_vault`: `$this->blob_id !== null`
  - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
  - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->findVisible()`, `$this->library->restoreVersion()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/documents/{id}/versions/{versionId}/verify`

- **Route Name**: `dms.versions.verify`
- **Action**: `Modules\Documents\Http\Controllers\DocumentVersionController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`, `versionId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['recorded_sha256' => $version->sha256, 'current_sha256' => $current, 'is_intact' => $current === $version->sha256])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/dossiers`

- **Route Name**: `dms.dossiers.types`
- **Action**: `Modules\Documents\Http\Controllers\EntityDossierController@types`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->dossier->entityTypes())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossier->entityTypes()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/dossiers/{type}/{id}/documents`

- **Route Name**: `dms.dossiers.documents`
- **Action**: `Modules\Documents\Http\Controllers\EntityDossierController@documents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\SearchDocumentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:200']`
    - `linkable_type`: `['nullable', 'string', Rule::in(array_keys(app(DocumentLinkRegistry::class)->targets()))]`
    - `linkable_id`: `['nullable', 'uuid']`
    - `document_type`: `['nullable', 'string', 'max:100']`
    - `folder_id`: `['nullable', 'uuid']`
    - `tags`: `['nullable', 'array']`
    - `tags.*`: `['string', 'max:100']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `signature_status`: `['nullable', Rule::in(DocumentSignatureStatus::States)]`
    - `source`: `['nullable', Rule::in(['web', 'mobile_camera', 'signature', 'restore', 'api'])]`
    - `confidential`: `['nullable', 'boolean']`
    - `per_page`: `['nullable', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossier->documents()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/dossiers/{type}/{id}/documents`

- **Route Name**: `dms.dossiers.upload`
- **Action**: `Modules\Documents\Http\Controllers\EntityDossierController@upload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`
- **Query/Input Estratti**:
  - `is_confidential`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\UploadDossierDocumentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `files`: `['required', 'array', 'min:1', 'max:20']`
    - `files.*`: `['file', 'max:25600', 'mimes:pdf,jpg,jpeg,png,gif,webp,tif,tiff,doc,docx,xls,xlsx,csv,txt,xml,zip,eml,msg']`
    - `document_type`: `['nullable', 'string', 'max:100']`
    - `folder_id`: `['nullable', 'uuid', $this->existsInTenant('dms_folders')]`
    - `is_confidential`: `['sometimes', 'boolean']`
    - `tag_ids`: `['nullable', 'array']`
    - `tag_ids.*`: `['uuid', $this->existsInTenant('dms_tags')]`
    - `comment`: `['nullable', 'string', 'max:500']`
    - `allow_duplicate`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($results, 'Files processed', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertCanClassify()`, `$this->dossier->upload()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('is_confidential'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/dossiers/{type}/{id}/summary`

- **Route Name**: `dms.dossiers.summary`
- **Action**: `Modules\Documents\Http\Controllers\EntityDossierController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->dossier->summary($type, $id, $request->user()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossier->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/extractions/{id}/confirm`

- **Route Name**: `dms.extractions.confirm`
- **Action**: `Modules\Documents\Http\Controllers\DocumentExtractionController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\ConfirmExtractionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fields`: `['required', 'array']`
    - `fields.*`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\ExtractionResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_version_id`: `(string) $this->document_version_id`
  - `status`: `$this->status->value`
  - `driver`: `$this->driver`
  - `proposed_fields`: `$this->proposed_fields ?? []`
  - `confirmed_fields`: `$this->confirmed_fields`
  - `failure_reason`: `$this->failure_reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->extraction->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/extractions/{id}/reject`

- **Route Name**: `dms.extractions.reject`
- **Action**: `Modules\Documents\Http\Controllers\DocumentExtractionController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\ExtractionResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_version_id`: `(string) $this->document_version_id`
  - `status`: `$this->status->value`
  - `driver`: `$this->driver`
  - `proposed_fields`: `$this->proposed_fields ?? []`
  - `confirmed_fields`: `$this->confirmed_fields`
  - `failure_reason`: `$this->failure_reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->extraction->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/folders`

- **Route Name**: `dms.folders.index`
- **Action**: `Modules\Documents\Http\Controllers\DocumentFolderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Documents\Http\Resources\FolderResource`
  - `id`: `(string) $this->id`
  - `parent_id`: `$this->parent_id`
  - `name`: `$this->name`
  - `access_roles`: `$this->access_roles ?? []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->isManager()`, `$this->access->deniedFolderIds()`, `$this->access->roleOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/folders`

- **Route Name**: `dms.folders.store`
- **Action**: `Modules\Documents\Http\Controllers\DocumentFolderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\StoreFolderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:190']`
    - `parent_id`: `['nullable', 'uuid', $this->existsInTenant('dms_folders')]`
    - `access_roles`: `['nullable', 'array']`
    - `access_roles.*`: `['string', 'max:60']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\FolderResource`
  - `id`: `(string) $this->id`
  - `parent_id`: `$this->parent_id`
  - `name`: `$this->name`
  - `access_roles`: `$this->access_roles ?? []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (UniqueConstraintViolationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dms/folders/{id}`

- **Route Name**: `dms.folders.update`
- **Action**: `Modules\Documents\Http\Controllers\DocumentFolderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\StoreFolderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:190']`
    - `parent_id`: `['nullable', 'uuid', $this->existsInTenant('dms_folders')]`
    - `access_roles`: `['nullable', 'array']`
    - `access_roles.*`: `['string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\FolderResource`
  - `id`: `(string) $this->id`
  - `parent_id`: `$this->parent_id`
  - `name`: `$this->name`
  - `access_roles`: `$this->access_roles ?? []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (UniqueConstraintViolationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dms/folders/{id}`

- **Route Name**: `dms.folders.destroy`
- **Action**: `Modules\Documents\Http\Controllers\DocumentFolderController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Folder deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($folder->children()->exists() || $folder->documents()->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/ocr-jobs/{id}`

- **Route Name**: `dms.ocr.show`
- **Action**: `Modules\Documents\Http\Controllers\DocumentOcrController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\OcrJobResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_version_id`: `(string) $this->document_version_id`
  - `status`: `$this->status->value`
  - `engine`: `$this->engine`
  - `page_count`: `$this->page_count`
  - `confidence`: `$this->confidence`
  - `failure_reason`: `$this->failure_reason`
  - `attempts`: `$this->attempts`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `text_content`: `$this->when($request->boolean('include_text'), fn(): ?string => $this->text_content)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/ocr-jobs/{id}/retry`

- **Route Name**: `dms.ocr.retry`
- **Action**: `Modules\Documents\Http\Controllers\DocumentOcrController@retry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\OcrJobResource`
  - `id`: `(string) $this->id`
  - `document_id`: `(string) $this->document_id`
  - `document_version_id`: `(string) $this->document_version_id`
  - `status`: `$this->status->value`
  - `engine`: `$this->engine`
  - `page_count`: `$this->page_count`
  - `confidence`: `$this->confidence`
  - `failure_reason`: `$this->failure_reason`
  - `attempts`: `$this->attempts`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `text_content`: `$this->when($request->boolean('include_text'), fn(): ?string => $this->text_content)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pipeline->retry()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/preservation-chain`

- **Route Name**: `dms.preservation-chain.index`
- **Action**: `Modules\Documents\Http\Controllers\PreservationChainController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Documents\Http\Resources\PreservationChainLinkResource`
  - `id`: `(string) $this->id`
  - `sequence`: `$this->sequence`
  - `package_id`: `(string) $this->package_id`
  - `package_hash`: `$this->package_hash`
  - `previous_link_hash`: `$this->previous_link_hash`
  - `link_hash`: `$this->link_hash`
  - `anchored_by`: `$this->anchored_by`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/preservation-chain/anchor`

- **Route Name**: `dms.preservation-chain.anchor`
- **Action**: `Modules\Documents\Http\Controllers\PreservationChainController@anchor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Documents\Http\Resources\PreservationChainLinkResource`
  - `id`: `(string) $this->id`
  - `sequence`: `$this->sequence`
  - `package_id`: `(string) $this->package_id`
  - `package_hash`: `$this->package_hash`
  - `previous_link_hash`: `$this->previous_link_hash`
  - `link_hash`: `$this->link_hash`
  - `anchored_by`: `$this->anchored_by`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`, `$this->chain->anchorClosedPackages()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/preservation-chain/status`

- **Route Name**: `dms.preservation-chain.status`
- **Action**: `Modules\Documents\Http\Controllers\PreservationChainController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->chain->status())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->chain->status()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/preservation-chain/verify`

- **Route Name**: `dms.preservation-chain.verify`
- **Action**: `Modules\Documents\Http\Controllers\PreservationChainController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->chain->verify())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->chain->verify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/retention-policies`

- **Route Name**: `dms.retention.index`
- **Action**: `Modules\Documents\Http\Controllers\RetentionPolicyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Documents\Http\Resources\RetentionPolicyResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `retention_months`: `(int) $this->retention_months`
  - `action`: `$this->action`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/retention-policies`

- **Route Name**: `dms.retention.store`
- **Action**: `Modules\Documents\Http\Controllers\RetentionPolicyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\StoreRetentionPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:190']`
    - `document_type`: `['nullable', 'string', 'max:100']`
    - `retention_months`: `['required', 'integer', 'min:1', 'max:1200']`
    - `action`: `['required', Rule::enum(RetentionAction::class)]`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\RetentionPolicyResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `retention_months`: `(int) $this->retention_months`
  - `action`: `$this->action`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dms/retention-policies/{id}`

- **Route Name**: `dms.retention.update`
- **Action**: `Modules\Documents\Http\Controllers\RetentionPolicyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\StoreRetentionPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:190']`
    - `document_type`: `['nullable', 'string', 'max:100']`
    - `retention_months`: `['required', 'integer', 'min:1', 'max:1200']`
    - `action`: `['required', Rule::enum(RetentionAction::class)]`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\RetentionPolicyResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_type`: `$this->document_type`
  - `retention_months`: `(int) $this->retention_months`
  - `action`: `$this->action`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dms/retention-policies/{id}`

- **Route Name**: `dms.retention.destroy`
- **Action**: `Modules\Documents\Http\Controllers\RetentionPolicyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Retention policy deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/search`

- **Route Name**: `dms.search`
- **Action**: `Modules\Documents\Http\Controllers\DocumentSearchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\SearchDocumentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:200']`
    - `linkable_type`: `['nullable', 'string', Rule::in(array_keys(app(DocumentLinkRegistry::class)->targets()))]`
    - `linkable_id`: `['nullable', 'uuid']`
    - `document_type`: `['nullable', 'string', 'max:100']`
    - `folder_id`: `['nullable', 'uuid']`
    - `tags`: `['nullable', 'array']`
    - `tags.*`: `['string', 'max:100']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `signature_status`: `['nullable', Rule::in(DocumentSignatureStatus::States)]`
    - `source`: `['nullable', Rule::in(['web', 'mobile_camera', 'signature', 'restore', 'api'])]`
    - `confidential`: `['nullable', 'boolean']`
    - `per_page`: `['nullable', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->search->search()`, `$this->search->terms()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/storage`

- **Route Name**: `dms.storage.show`
- **Action**: `Modules\Documents\Http\Controllers\StorageQuotaController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->quota->usage())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quota->usage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/dms/storage`

- **Route Name**: `dms.storage.update`
- **Action**: `Modules\Documents\Http\Controllers\StorageQuotaController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\UpdateStorageQuotaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quota_bytes`: `['present', 'nullable', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->quota->usage(), 'Quota updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->assertManager()`, `$this->quota->setQuota()`, `$this->quota->usage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dms/tags`

- **Route Name**: `dms.tags.index`
- **Action**: `Modules\Documents\Http\Controllers\DocumentTagController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Documents\Http\Resources\TagResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `color`: `$this->color`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/dms/tags`

- **Route Name**: `dms.tags.store`
- **Action**: `Modules\Documents\Http\Controllers\DocumentTagController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Documents\Http\Requests\StoreTagRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:80', Rule::unique('dms_tags', 'name')->whereNull('deleted_at')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId))]`
    - `color`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\TagResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `color`: `$this->color`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/dms/tags/{id}`

- **Route Name**: `dms.tags.destroy`
- **Action**: `Modules\Documents\Http\Controllers\DocumentTagController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:documents`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Tag deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

