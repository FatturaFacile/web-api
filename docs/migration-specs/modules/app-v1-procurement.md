# Modulo: APP V1 PROCUREMENT

Totale endpoint: **33**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/procurement/purchase-requisitions` | `procurement.mod044-requisitions.index` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-requisitions` | `procurement.mod044-requisitions.store` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-requisitions/budget-preview` | `procurement.mod044-requisitions.budget-preview` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@budgetPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement,read` |
| `POST` | `/api/v1/procurement/purchase-requisitions/convert` | `procurement.mod044-requisitions.convert` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@convert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-requisitions/one-click-action` | `procurement.mod044-requisitions.one-click-action` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@oneClickAction` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/procurement/purchase-requisitions/pending-approvals` | `procurement.mod044-requisitions.pending-approvals` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@pendingApprovals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `GET|HEAD` | `/api/v1/procurement/purchase-requisitions/{id}` | `procurement.mod044-requisitions.show` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/purchase-requisitions/{id}` | `procurement.mod044-requisitions.update` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/purchase-requisitions/{id}` | `procurement.mod044-requisitions.destroy` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-requisitions/{id}/approve` | `procurement.mod044-requisitions.approve` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/procurement/purchase-requisitions/{id}/reject` | `procurement.mod044-requisitions.reject` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow` |
| `POST` | `/api/v1/procurement/purchase-requisitions/{id}/submit` | `procurement.mod044-requisitions.submit` | `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/rfqs` | `procurement.rfqs.index` | `App\Http\Controllers\Api\V1\Procurement\RfqController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/rfqs` | `procurement.rfqs.store` | `App\Http\Controllers\Api\V1\Procurement\RfqController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/rfqs/from-requisitions` | `procurement.rfqs.from-requisitions` | `App\Http\Controllers\Api\V1\Procurement\RfqController@fromRequisitions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/rfqs/{rfq}` | `procurement.rfqs.show` | `App\Http\Controllers\Api\V1\Procurement\RfqController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/rfqs/{rfq}` | `procurement.rfqs.update` | `App\Http\Controllers\Api\V1\Procurement\RfqController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/rfqs/{rfq}/attachments` | `procurement.rfqs.attachments.store` | `App\Http\Controllers\Api\V1\Procurement\RfqAttachmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PATCH` | `/api/v1/procurement/rfqs/{rfq}/attachments/{attachment}` | `procurement.rfqs.attachments.update` | `App\Http\Controllers\Api\V1\Procurement\RfqAttachmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/rfqs/{rfq}/attachments/{attachment}` | `procurement.rfqs.attachments.destroy` | `App\Http\Controllers\Api\V1\Procurement\RfqAttachmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/rfqs/{rfq}/attachments/{attachment}/download` | `procurement.rfqs.attachments.download` | `App\Http\Controllers\Api\V1\Procurement\RfqAttachmentController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/rfqs/{rfq}/award` | `procurement.rfqs.award` | `App\Http\Controllers\Api\V1\Procurement\RfqController@award` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/rfqs/{rfq}/cancel` | `procurement.rfqs.cancel` | `App\Http\Controllers\Api\V1\Procurement\RfqController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/rfqs/{rfq}/comparison` | `procurement.rfqs.comparison` | `App\Http\Controllers\Api\V1\Procurement\RfqController@comparison` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/rfqs/{rfq}/comparison-matrix` | `procurement.rfqs.comparison-matrix` | `App\Http\Controllers\Api\V1\Procurement\RfqController@comparisonMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/rfqs/{rfq}/extend-deadline` | `procurement.rfqs.extend-deadline` | `App\Http\Controllers\Api\V1\Procurement\RfqController@extendDeadline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/rfqs/{rfq}/issue` | `procurement.rfqs.issue` | `App\Http\Controllers\Api\V1\Procurement\RfqController@issue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/rfqs/{rfq}/publish` | `procurement.rfqs.publish` | `App\Http\Controllers\Api\V1\Procurement\RfqController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/rfqs/{rfq}/quotes` | `procurement.rfqs.quotes.store` | `App\Http\Controllers\Api\V1\Procurement\RfqController@storeQuote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/public/rfq-portal/{token}` | `public.rfq-portal.show` | `App\Http\Controllers\Api\V1\Procurement\PublicRfqPortalController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, App\Http\Middleware\ValidateRfqInvitationToken` |
| `GET|HEAD` | `/api/v1/public/rfq-portal/{token}/attachments/{attachment}` | `public.rfq-portal.attachments.download` | `App\Http\Controllers\Api\V1\Procurement\PublicRfqPortalController@downloadAttachment` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, App\Http\Middleware\ValidateRfqInvitationToken` |
| `POST` | `/api/v1/public/rfq-portal/{token}/bid` | `public.rfq-portal.bid` | `App\Http\Controllers\Api\V1\Procurement\PublicRfqPortalController@submitBid` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, App\Http\Middleware\ValidateRfqInvitationToken` |
| `POST` | `/api/v1/public/rfq-portal/{token}/decline` | `public.rfq-portal.decline` | `App\Http\Controllers\Api\V1\Procurement\PublicRfqPortalController@decline` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, App\Http\Middleware\ValidateRfqInvitationToken` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/procurement/purchase-requisitions`

- **Route Name**: `procurement.mod044-requisitions.index`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `cost_center_id`
  - `project_id`
  - `urgency`
  - `requester_id`
  - `date_from`
  - `date_to`
  - `search`
  - `page` (default: `1`)
  - `per_page` (default: `20`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionResource`
  - `id`: `(string) $pr->id`
  - `tenant_id`: `$pr->tenant_id !== null ? (string) $pr->tenant_id : null`
  - `requisition_number`: `(string) $pr->requisition_number`
  - `title`: `(string) $pr->title`
  - `requester_user_id`: `$pr->effectiveRequesterId()`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $pr->requester !== null ? ['id' => (string) $pr->requester->id, 'name' => (string) $pr->requester->name, 'email' => (string) $pr->requester->email] : null)`
  - `department_id`: `$pr->department_id`
  - `cost_center_id`: `$pr->cost_center_id`
  - `project_id`: `$pr->project_id`
  - `project`: `$this->whenLoaded('project', fn(): ?array => $pr->project !== null ? ['id' => (string) $pr->project->id, 'project_number' => (string) $pr->project->project_number, 'name' => (string) $pr->project->name] : null)`
  - `urgency`: `(string) $pr->urgency`
  - `requested_delivery_date`: `($pr->requested_delivery_date ?? $pr->required_by_date)?->toDateString()`
  - `economic_justification`: `$pr->economic_justification`
  - `currency`: `(string) $pr->currency`
  - `total_estimated_amount`: `(string) $pr->total_estimated_amount`
  - `status`: `(string) $pr->status`
  - `budget_check_snapshot`: `$pr->budget_check_snapshot`
  - `budget_warning_acknowledged`: `(bool) $pr->budget_warning_acknowledged`
  - `current_approval_level`: `$pr->current_approval_level`
  - `is_locked`: `(bool) $pr->is_locked`
  - `notes`: `$pr->notes`
  - `workflow_instance_id`: `$pr->workflow_instance_id`
  - `submitted_at`: `$pr->submitted_at?->toIso8601String()`
  - `approved_at`: `$pr->approved_at?->toIso8601String()`
  - `rejected_at`: `$pr->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$pr->rejection_reason`
  - `cancelled_at`: `$pr->cancelled_at?->toIso8601String()`
  - `converted_at`: `$pr->converted_at?->toIso8601String()`
  - `lines`: `PurchaseRequisitionLineResource::collection($this->whenLoaded('lines'))`
  - `approval_logs`: `PurchaseRequisitionApprovalLogResource::collection($this->whenLoaded('approvalLogs'))`
  - `document_links`: `PurchaseRequisitionDocumentLinkResource::collection($this->whenLoaded('documentLinks'))`
  - `approval_steps`: `$this->when($this->approvalSteps !== null, $this->approvalSteps)`
  - `created_at`: `$pr->created_at?->toIso8601String()`
  - `updated_at`: `$pr->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionLineResource`**:
    - `id`: `(string) $line->id`
    - `purchase_requisition_id`: `(string) $line->purchase_requisition_id`
    - `line_number`: `(int) $line->line_number`
    - `item_type`: `(string) $line->item_type`
    - `catalog_item_id`: `$line->catalog_item_id`
    - `supplier_catalog_id`: `$line->supplier_catalog_id`
    - `suggested_supplier_id`: `$line->suggested_supplier_id`
    - `description`: `(string) $line->description`
    - `quantity`: `$line->effectiveQuantity()`
    - `unit_of_measure`: `$line->effectiveUnitOfMeasure()`
    - `estimated_unit_price`: `(string) $line->estimated_unit_price`
    - `estimated_line_total`: `$line->effectiveLineTotal()`
    - `cost_center_id`: `$line->cost_center_id`
    - `project_id`: `$line->project_id`
    - `project`: `$this->whenLoaded('project', fn(): ?array => $line->project !== null ? ['id' => (string) $line->project->id, 'project_number' => (string) $line->project->project_number, 'name' => (string) $line->project->name] : null)`
    - `converted_quantity`: `(string) ($line->converted_quantity ?? '0.0000')`
    - `remaining_convertible_quantity`: `$line->remainingConvertibleQuantity()`
    - `conversion_status`: `(string) $line->conversion_status`
    - `quantity_quoted`: `(string) ($line->quantity_quoted ?? '0.0000')`
    - `quantity_ordered`: `(string) ($line->quantity_ordered ?? '0.0000')`
    - `sourcing_status`: `(string) $line->sourcing_status`
    - `created_at`: `$line->created_at?->toIso8601String()`
    - `updated_at`: `$line->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionApprovalLogResource`**:
    - `id`: `(string) $log->id`
    - `purchase_requisition_id`: `(string) $log->purchase_requisition_id`
    - `approval_step_level`: `(int) $log->approval_step_level`
    - `approver_user_id`: `$log->approver_user_id`
    - `approver`: `$this->whenLoaded('approver', fn(): ?array => $log->approver !== null ? ['id' => (string) $log->approver->id, 'name' => (string) $log->approver->name, 'email' => (string) $log->approver->email] : null)`
    - `action`: `(string) $log->action`
    - `channel`: `(string) $log->channel`
    - `comment`: `$log->comment`
    - `ip_address`: `$log->ip_address`
    - `user_agent`: `$log->user_agent`
    - `metadata`: `$log->metadata`
    - `acted_at`: `$log->acted_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->listHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-requisitions`

- **Route Name**: `procurement.mod044-requisitions.store`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\PurchaseRequisition\StorePurchaseRequisitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `department_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid', $costCenterRule]`
    - `project_id`: `['nullable', 'uuid', $projectRule]`
    - `urgency`: `['nullable', 'string', 'in:low,normal,high,critical']`
    - `requested_delivery_date`: `['nullable', 'date']`
    - `economic_justification`: `['nullable', 'string', 'max:5000']`
    - `currency`: `['nullable', 'string', 'in:CHF,EUR']`
    - `title`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.item_type`: `['nullable', 'string', 'in:catalog_item,free_text']`
    - `lines.*.catalog_item_id`: `['required_if:lines.*.item_type,catalog_item', 'nullable', 'uuid']`
    - `lines.*.description`: `['required_if:lines.*.item_type,free_text', 'required_without:lines.*.catalog_item_id', 'nullable', 'string', 'max:1000']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_of_measure`: `['nullable', 'string', 'max:32']`
    - `lines.*.estimated_unit_price`: `['nullable', 'numeric', 'gte:0']`
    - `lines.*.cost_center_id`: `['nullable', 'uuid', $costCenterRule]`
    - `lines.*.project_id`: `['nullable', 'uuid', $projectRule]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionResource`
  - `id`: `(string) $pr->id`
  - `tenant_id`: `$pr->tenant_id !== null ? (string) $pr->tenant_id : null`
  - `requisition_number`: `(string) $pr->requisition_number`
  - `title`: `(string) $pr->title`
  - `requester_user_id`: `$pr->effectiveRequesterId()`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $pr->requester !== null ? ['id' => (string) $pr->requester->id, 'name' => (string) $pr->requester->name, 'email' => (string) $pr->requester->email] : null)`
  - `department_id`: `$pr->department_id`
  - `cost_center_id`: `$pr->cost_center_id`
  - `project_id`: `$pr->project_id`
  - `project`: `$this->whenLoaded('project', fn(): ?array => $pr->project !== null ? ['id' => (string) $pr->project->id, 'project_number' => (string) $pr->project->project_number, 'name' => (string) $pr->project->name] : null)`
  - `urgency`: `(string) $pr->urgency`
  - `requested_delivery_date`: `($pr->requested_delivery_date ?? $pr->required_by_date)?->toDateString()`
  - `economic_justification`: `$pr->economic_justification`
  - `currency`: `(string) $pr->currency`
  - `total_estimated_amount`: `(string) $pr->total_estimated_amount`
  - `status`: `(string) $pr->status`
  - `budget_check_snapshot`: `$pr->budget_check_snapshot`
  - `budget_warning_acknowledged`: `(bool) $pr->budget_warning_acknowledged`
  - `current_approval_level`: `$pr->current_approval_level`
  - `is_locked`: `(bool) $pr->is_locked`
  - `notes`: `$pr->notes`
  - `workflow_instance_id`: `$pr->workflow_instance_id`
  - `submitted_at`: `$pr->submitted_at?->toIso8601String()`
  - `approved_at`: `$pr->approved_at?->toIso8601String()`
  - `rejected_at`: `$pr->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$pr->rejection_reason`
  - `cancelled_at`: `$pr->cancelled_at?->toIso8601String()`
  - `converted_at`: `$pr->converted_at?->toIso8601String()`
  - `lines`: `PurchaseRequisitionLineResource::collection($this->whenLoaded('lines'))`
  - `approval_logs`: `PurchaseRequisitionApprovalLogResource::collection($this->whenLoaded('approvalLogs'))`
  - `document_links`: `PurchaseRequisitionDocumentLinkResource::collection($this->whenLoaded('documentLinks'))`
  - `approval_steps`: `$this->when($this->approvalSteps !== null, $this->approvalSteps)`
  - `created_at`: `$pr->created_at?->toIso8601String()`
  - `updated_at`: `$pr->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionLineResource`**:
    - `id`: `(string) $line->id`
    - `purchase_requisition_id`: `(string) $line->purchase_requisition_id`
    - `line_number`: `(int) $line->line_number`
    - `item_type`: `(string) $line->item_type`
    - `catalog_item_id`: `$line->catalog_item_id`
    - `supplier_catalog_id`: `$line->supplier_catalog_id`
    - `suggested_supplier_id`: `$line->suggested_supplier_id`
    - `description`: `(string) $line->description`
    - `quantity`: `$line->effectiveQuantity()`
    - `unit_of_measure`: `$line->effectiveUnitOfMeasure()`
    - `estimated_unit_price`: `(string) $line->estimated_unit_price`
    - `estimated_line_total`: `$line->effectiveLineTotal()`
    - `cost_center_id`: `$line->cost_center_id`
    - `project_id`: `$line->project_id`
    - `project`: `$this->whenLoaded('project', fn(): ?array => $line->project !== null ? ['id' => (string) $line->project->id, 'project_number' => (string) $line->project->project_number, 'name' => (string) $line->project->name] : null)`
    - `converted_quantity`: `(string) ($line->converted_quantity ?? '0.0000')`
    - `remaining_convertible_quantity`: `$line->remainingConvertibleQuantity()`
    - `conversion_status`: `(string) $line->conversion_status`
    - `quantity_quoted`: `(string) ($line->quantity_quoted ?? '0.0000')`
    - `quantity_ordered`: `(string) ($line->quantity_ordered ?? '0.0000')`
    - `sourcing_status`: `(string) $line->sourcing_status`
    - `created_at`: `$line->created_at?->toIso8601String()`
    - `updated_at`: `$line->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionApprovalLogResource`**:
    - `id`: `(string) $log->id`
    - `purchase_requisition_id`: `(string) $log->purchase_requisition_id`
    - `approval_step_level`: `(int) $log->approval_step_level`
    - `approver_user_id`: `$log->approver_user_id`
    - `approver`: `$this->whenLoaded('approver', fn(): ?array => $log->approver !== null ? ['id' => (string) $log->approver->id, 'name' => (string) $log->approver->name, 'email' => (string) $log->approver->email] : null)`
    - `action`: `(string) $log->action`
    - `channel`: `(string) $log->channel`
    - `comment`: `$log->comment`
    - `ip_address`: `$log->ip_address`
    - `user_agent`: `$log->user_agent`
    - `metadata`: `$log->metadata`
    - `acted_at`: `$log->acted_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->createHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-requisitions/budget-preview`

- **Route Name**: `procurement.mod044-requisitions.budget-preview`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@budgetPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\PurchaseRequisition\BudgetPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cost_center_id`: `['nullable', 'uuid', $costCenterRule]`
    - `currency`: `['nullable', 'string', 'in:CHF,EUR']`
    - `fiscal_year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `exclude_requisition_id`: `['nullable', 'uuid']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.estimated_unit_price`: `['required', 'numeric', 'gte:0']`
    - `lines.*.cost_center_id`: `['nullable', 'uuid', $costCenterRule]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\BudgetPreviewResource`
  - `__raw__`: `$result->toSnapshotArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->budgetPreviewHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-requisitions/convert`

- **Route Name**: `procurement.mod044-requisitions.convert`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@convert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\PurchaseRequisition\ConvertPurchaseRequisitionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target_type`: `['required', 'string', 'in:rfq,po']`
    - `supplier_id`: `['required_if:target_type,po', 'nullable', 'uuid', $this->tenantOwns('suppliers')]`
    - `supplier_ids`: `['nullable', 'array']`
    - `supplier_ids.*`: `['uuid', $this->tenantOwns('suppliers')]`
    - `title`: `['nullable', 'string', 'max:255']`
    - `submission_deadline`: `['nullable', 'date']`
    - `expected_delivery_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `consolidate_matching_items`: `['nullable', 'boolean']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.requisition_line_id`: `['required', 'uuid', 'distinct']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0']`
  - **Messaggi Custom**: `target_type.in => __('purchase_requisition.validation.invalid_target_type')`, `supplier_id.required_if => __('purchase_requisition.validation.supplier_required_for_po')`, `items.required => __('purchase_requisition.validation.items_required')`, `items.min => __('purchase_requisition.validation.items_required')`, `items.*.quantity.gt => __('purchase_requisition.validation.quantity_positive')`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\ConversionResultResource`
  - `target_type`: `$result->targetType`
  - `target_document_id`: `$result->targetDocumentId`
  - `target_document_number`: `$result->targetDocumentNumber`
  - `links`: `PurchaseRequisitionDocumentLinkResource::collection($result->links)`
  - `requisitions`: `array_map(static fn(PurchaseRequisition $pr): array => ['id' => (string) $pr->id, 'requisition_number' => (string) $pr->requisition_number, 'status' => (string) $pr->status, 'converted_at' => $pr->converted_at?->toIso8601String()], $result->updatedRequisitions)`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->convertHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-requisitions/one-click-action`

- **Route Name**: `procurement.mod044-requisitions.one-click-action`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@oneClickAction`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\PurchaseRequisition\OneClickApprovalActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `token`: `['required', 'string', 'min:20', 'max:4096']`
    - `action`: `['required', 'string', 'in:approve,reject']`
    - `comment`: `['required_if:action,reject', 'nullable', 'string', 'min:3', 'max:2000']`
  - **Messaggi Custom**: `token.required => __('purchase_requisition.validation.token_required')`, `action.required => __('purchase_requisition.validation.action_invalid')`, `action.in => __('purchase_requisition.validation.action_invalid')`, `comment.required_if => __('purchase_requisition.validation.comment_required_for_rejection')`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionResource`
  - `id`: `(string) $pr->id`
  - `tenant_id`: `$pr->tenant_id !== null ? (string) $pr->tenant_id : null`
  - `requisition_number`: `(string) $pr->requisition_number`
  - `title`: `(string) $pr->title`
  - `requester_user_id`: `$pr->effectiveRequesterId()`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $pr->requester !== null ? ['id' => (string) $pr->requester->id, 'name' => (string) $pr->requester->name, 'email' => (string) $pr->requester->email] : null)`
  - `department_id`: `$pr->department_id`
  - `cost_center_id`: `$pr->cost_center_id`
  - `project_id`: `$pr->project_id`
  - `project`: `$this->whenLoaded('project', fn(): ?array => $pr->project !== null ? ['id' => (string) $pr->project->id, 'project_number' => (string) $pr->project->project_number, 'name' => (string) $pr->project->name] : null)`
  - `urgency`: `(string) $pr->urgency`
  - `requested_delivery_date`: `($pr->requested_delivery_date ?? $pr->required_by_date)?->toDateString()`
  - `economic_justification`: `$pr->economic_justification`
  - `currency`: `(string) $pr->currency`
  - `total_estimated_amount`: `(string) $pr->total_estimated_amount`
  - `status`: `(string) $pr->status`
  - `budget_check_snapshot`: `$pr->budget_check_snapshot`
  - `budget_warning_acknowledged`: `(bool) $pr->budget_warning_acknowledged`
  - `current_approval_level`: `$pr->current_approval_level`
  - `is_locked`: `(bool) $pr->is_locked`
  - `notes`: `$pr->notes`
  - `workflow_instance_id`: `$pr->workflow_instance_id`
  - `submitted_at`: `$pr->submitted_at?->toIso8601String()`
  - `approved_at`: `$pr->approved_at?->toIso8601String()`
  - `rejected_at`: `$pr->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$pr->rejection_reason`
  - `cancelled_at`: `$pr->cancelled_at?->toIso8601String()`
  - `converted_at`: `$pr->converted_at?->toIso8601String()`
  - `lines`: `PurchaseRequisitionLineResource::collection($this->whenLoaded('lines'))`
  - `approval_logs`: `PurchaseRequisitionApprovalLogResource::collection($this->whenLoaded('approvalLogs'))`
  - `document_links`: `PurchaseRequisitionDocumentLinkResource::collection($this->whenLoaded('documentLinks'))`
  - `approval_steps`: `$this->when($this->approvalSteps !== null, $this->approvalSteps)`
  - `created_at`: `$pr->created_at?->toIso8601String()`
  - `updated_at`: `$pr->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionLineResource`**:
    - `id`: `(string) $line->id`
    - `purchase_requisition_id`: `(string) $line->purchase_requisition_id`
    - `line_number`: `(int) $line->line_number`
    - `item_type`: `(string) $line->item_type`
    - `catalog_item_id`: `$line->catalog_item_id`
    - `supplier_catalog_id`: `$line->supplier_catalog_id`
    - `suggested_supplier_id`: `$line->suggested_supplier_id`
    - `description`: `(string) $line->description`
    - `quantity`: `$line->effectiveQuantity()`
    - `unit_of_measure`: `$line->effectiveUnitOfMeasure()`
    - `estimated_unit_price`: `(string) $line->estimated_unit_price`
    - `estimated_line_total`: `$line->effectiveLineTotal()`
    - `cost_center_id`: `$line->cost_center_id`
    - `project_id`: `$line->project_id`
    - `project`: `$this->whenLoaded('project', fn(): ?array => $line->project !== null ? ['id' => (string) $line->project->id, 'project_number' => (string) $line->project->project_number, 'name' => (string) $line->project->name] : null)`
    - `converted_quantity`: `(string) ($line->converted_quantity ?? '0.0000')`
    - `remaining_convertible_quantity`: `$line->remainingConvertibleQuantity()`
    - `conversion_status`: `(string) $line->conversion_status`
    - `quantity_quoted`: `(string) ($line->quantity_quoted ?? '0.0000')`
    - `quantity_ordered`: `(string) ($line->quantity_ordered ?? '0.0000')`
    - `sourcing_status`: `(string) $line->sourcing_status`
    - `created_at`: `$line->created_at?->toIso8601String()`
    - `updated_at`: `$line->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionApprovalLogResource`**:
    - `id`: `(string) $log->id`
    - `purchase_requisition_id`: `(string) $log->purchase_requisition_id`
    - `approval_step_level`: `(int) $log->approval_step_level`
    - `approver_user_id`: `$log->approver_user_id`
    - `approver`: `$this->whenLoaded('approver', fn(): ?array => $log->approver !== null ? ['id' => (string) $log->approver->id, 'name' => (string) $log->approver->name, 'email' => (string) $log->approver->email] : null)`
    - `action`: `(string) $log->action`
    - `channel`: `(string) $log->channel`
    - `comment`: `$log->comment`
    - `ip_address`: `$log->ip_address`
    - `user_agent`: `$log->user_agent`
    - `metadata`: `$log->metadata`
    - `acted_at`: `$log->acted_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvalHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/purchase-requisitions/pending-approvals`

- **Route Name**: `procurement.mod044-requisitions.pending-approvals`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@pendingApprovals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `page` (default: `1`)
  - `per_page` (default: `20`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionResource`
  - `id`: `(string) $pr->id`
  - `tenant_id`: `$pr->tenant_id !== null ? (string) $pr->tenant_id : null`
  - `requisition_number`: `(string) $pr->requisition_number`
  - `title`: `(string) $pr->title`
  - `requester_user_id`: `$pr->effectiveRequesterId()`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $pr->requester !== null ? ['id' => (string) $pr->requester->id, 'name' => (string) $pr->requester->name, 'email' => (string) $pr->requester->email] : null)`
  - `department_id`: `$pr->department_id`
  - `cost_center_id`: `$pr->cost_center_id`
  - `project_id`: `$pr->project_id`
  - `project`: `$this->whenLoaded('project', fn(): ?array => $pr->project !== null ? ['id' => (string) $pr->project->id, 'project_number' => (string) $pr->project->project_number, 'name' => (string) $pr->project->name] : null)`
  - `urgency`: `(string) $pr->urgency`
  - `requested_delivery_date`: `($pr->requested_delivery_date ?? $pr->required_by_date)?->toDateString()`
  - `economic_justification`: `$pr->economic_justification`
  - `currency`: `(string) $pr->currency`
  - `total_estimated_amount`: `(string) $pr->total_estimated_amount`
  - `status`: `(string) $pr->status`
  - `budget_check_snapshot`: `$pr->budget_check_snapshot`
  - `budget_warning_acknowledged`: `(bool) $pr->budget_warning_acknowledged`
  - `current_approval_level`: `$pr->current_approval_level`
  - `is_locked`: `(bool) $pr->is_locked`
  - `notes`: `$pr->notes`
  - `workflow_instance_id`: `$pr->workflow_instance_id`
  - `submitted_at`: `$pr->submitted_at?->toIso8601String()`
  - `approved_at`: `$pr->approved_at?->toIso8601String()`
  - `rejected_at`: `$pr->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$pr->rejection_reason`
  - `cancelled_at`: `$pr->cancelled_at?->toIso8601String()`
  - `converted_at`: `$pr->converted_at?->toIso8601String()`
  - `lines`: `PurchaseRequisitionLineResource::collection($this->whenLoaded('lines'))`
  - `approval_logs`: `PurchaseRequisitionApprovalLogResource::collection($this->whenLoaded('approvalLogs'))`
  - `document_links`: `PurchaseRequisitionDocumentLinkResource::collection($this->whenLoaded('documentLinks'))`
  - `approval_steps`: `$this->when($this->approvalSteps !== null, $this->approvalSteps)`
  - `created_at`: `$pr->created_at?->toIso8601String()`
  - `updated_at`: `$pr->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionLineResource`**:
    - `id`: `(string) $line->id`
    - `purchase_requisition_id`: `(string) $line->purchase_requisition_id`
    - `line_number`: `(int) $line->line_number`
    - `item_type`: `(string) $line->item_type`
    - `catalog_item_id`: `$line->catalog_item_id`
    - `supplier_catalog_id`: `$line->supplier_catalog_id`
    - `suggested_supplier_id`: `$line->suggested_supplier_id`
    - `description`: `(string) $line->description`
    - `quantity`: `$line->effectiveQuantity()`
    - `unit_of_measure`: `$line->effectiveUnitOfMeasure()`
    - `estimated_unit_price`: `(string) $line->estimated_unit_price`
    - `estimated_line_total`: `$line->effectiveLineTotal()`
    - `cost_center_id`: `$line->cost_center_id`
    - `project_id`: `$line->project_id`
    - `project`: `$this->whenLoaded('project', fn(): ?array => $line->project !== null ? ['id' => (string) $line->project->id, 'project_number' => (string) $line->project->project_number, 'name' => (string) $line->project->name] : null)`
    - `converted_quantity`: `(string) ($line->converted_quantity ?? '0.0000')`
    - `remaining_convertible_quantity`: `$line->remainingConvertibleQuantity()`
    - `conversion_status`: `(string) $line->conversion_status`
    - `quantity_quoted`: `(string) ($line->quantity_quoted ?? '0.0000')`
    - `quantity_ordered`: `(string) ($line->quantity_ordered ?? '0.0000')`
    - `sourcing_status`: `(string) $line->sourcing_status`
    - `created_at`: `$line->created_at?->toIso8601String()`
    - `updated_at`: `$line->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionApprovalLogResource`**:
    - `id`: `(string) $log->id`
    - `purchase_requisition_id`: `(string) $log->purchase_requisition_id`
    - `approval_step_level`: `(int) $log->approval_step_level`
    - `approver_user_id`: `$log->approver_user_id`
    - `approver`: `$this->whenLoaded('approver', fn(): ?array => $log->approver !== null ? ['id' => (string) $log->approver->id, 'name' => (string) $log->approver->name, 'email' => (string) $log->approver->email] : null)`
    - `action`: `(string) $log->action`
    - `channel`: `(string) $log->channel`
    - `comment`: `$log->comment`
    - `ip_address`: `$log->ip_address`
    - `user_agent`: `$log->user_agent`
    - `metadata`: `$log->metadata`
    - `acted_at`: `$log->acted_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pendingApprovalsHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/purchase-requisitions/{id}`

- **Route Name**: `procurement.mod044-requisitions.show`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionResource`
  - `id`: `(string) $pr->id`
  - `tenant_id`: `$pr->tenant_id !== null ? (string) $pr->tenant_id : null`
  - `requisition_number`: `(string) $pr->requisition_number`
  - `title`: `(string) $pr->title`
  - `requester_user_id`: `$pr->effectiveRequesterId()`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $pr->requester !== null ? ['id' => (string) $pr->requester->id, 'name' => (string) $pr->requester->name, 'email' => (string) $pr->requester->email] : null)`
  - `department_id`: `$pr->department_id`
  - `cost_center_id`: `$pr->cost_center_id`
  - `project_id`: `$pr->project_id`
  - `project`: `$this->whenLoaded('project', fn(): ?array => $pr->project !== null ? ['id' => (string) $pr->project->id, 'project_number' => (string) $pr->project->project_number, 'name' => (string) $pr->project->name] : null)`
  - `urgency`: `(string) $pr->urgency`
  - `requested_delivery_date`: `($pr->requested_delivery_date ?? $pr->required_by_date)?->toDateString()`
  - `economic_justification`: `$pr->economic_justification`
  - `currency`: `(string) $pr->currency`
  - `total_estimated_amount`: `(string) $pr->total_estimated_amount`
  - `status`: `(string) $pr->status`
  - `budget_check_snapshot`: `$pr->budget_check_snapshot`
  - `budget_warning_acknowledged`: `(bool) $pr->budget_warning_acknowledged`
  - `current_approval_level`: `$pr->current_approval_level`
  - `is_locked`: `(bool) $pr->is_locked`
  - `notes`: `$pr->notes`
  - `workflow_instance_id`: `$pr->workflow_instance_id`
  - `submitted_at`: `$pr->submitted_at?->toIso8601String()`
  - `approved_at`: `$pr->approved_at?->toIso8601String()`
  - `rejected_at`: `$pr->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$pr->rejection_reason`
  - `cancelled_at`: `$pr->cancelled_at?->toIso8601String()`
  - `converted_at`: `$pr->converted_at?->toIso8601String()`
  - `lines`: `PurchaseRequisitionLineResource::collection($this->whenLoaded('lines'))`
  - `approval_logs`: `PurchaseRequisitionApprovalLogResource::collection($this->whenLoaded('approvalLogs'))`
  - `document_links`: `PurchaseRequisitionDocumentLinkResource::collection($this->whenLoaded('documentLinks'))`
  - `approval_steps`: `$this->when($this->approvalSteps !== null, $this->approvalSteps)`
  - `created_at`: `$pr->created_at?->toIso8601String()`
  - `updated_at`: `$pr->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionLineResource`**:
    - `id`: `(string) $line->id`
    - `purchase_requisition_id`: `(string) $line->purchase_requisition_id`
    - `line_number`: `(int) $line->line_number`
    - `item_type`: `(string) $line->item_type`
    - `catalog_item_id`: `$line->catalog_item_id`
    - `supplier_catalog_id`: `$line->supplier_catalog_id`
    - `suggested_supplier_id`: `$line->suggested_supplier_id`
    - `description`: `(string) $line->description`
    - `quantity`: `$line->effectiveQuantity()`
    - `unit_of_measure`: `$line->effectiveUnitOfMeasure()`
    - `estimated_unit_price`: `(string) $line->estimated_unit_price`
    - `estimated_line_total`: `$line->effectiveLineTotal()`
    - `cost_center_id`: `$line->cost_center_id`
    - `project_id`: `$line->project_id`
    - `project`: `$this->whenLoaded('project', fn(): ?array => $line->project !== null ? ['id' => (string) $line->project->id, 'project_number' => (string) $line->project->project_number, 'name' => (string) $line->project->name] : null)`
    - `converted_quantity`: `(string) ($line->converted_quantity ?? '0.0000')`
    - `remaining_convertible_quantity`: `$line->remainingConvertibleQuantity()`
    - `conversion_status`: `(string) $line->conversion_status`
    - `quantity_quoted`: `(string) ($line->quantity_quoted ?? '0.0000')`
    - `quantity_ordered`: `(string) ($line->quantity_ordered ?? '0.0000')`
    - `sourcing_status`: `(string) $line->sourcing_status`
    - `created_at`: `$line->created_at?->toIso8601String()`
    - `updated_at`: `$line->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionApprovalLogResource`**:
    - `id`: `(string) $log->id`
    - `purchase_requisition_id`: `(string) $log->purchase_requisition_id`
    - `approval_step_level`: `(int) $log->approval_step_level`
    - `approver_user_id`: `$log->approver_user_id`
    - `approver`: `$this->whenLoaded('approver', fn(): ?array => $log->approver !== null ? ['id' => (string) $log->approver->id, 'name' => (string) $log->approver->name, 'email' => (string) $log->approver->email] : null)`
    - `action`: `(string) $log->action`
    - `channel`: `(string) $log->channel`
    - `comment`: `$log->comment`
    - `ip_address`: `$log->ip_address`
    - `user_agent`: `$log->user_agent`
    - `metadata`: `$log->metadata`
    - `acted_at`: `$log->acted_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->detailHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/purchase-requisitions/{id}`

- **Route Name**: `procurement.mod044-requisitions.update`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\PurchaseRequisition\UpdatePurchaseRequisitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `department_id`: `['sometimes', 'nullable', 'uuid']`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', $costCenterRule]`
    - `project_id`: `['sometimes', 'nullable', 'uuid', $projectRule]`
    - `urgency`: `['sometimes', 'string', 'in:low,normal,high,critical']`
    - `requested_delivery_date`: `['sometimes', 'nullable', 'date']`
    - `economic_justification`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `currency`: `['sometimes', 'string', 'in:CHF,EUR']`
    - `title`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `lines`: `['sometimes', 'array', 'min:1']`
    - `lines.*.item_type`: `['nullable', 'string', 'in:catalog_item,free_text']`
    - `lines.*.catalog_item_id`: `['required_if:lines.*.item_type,catalog_item', 'nullable', 'uuid']`
    - `lines.*.description`: `['required_if:lines.*.item_type,free_text', 'required_without:lines.*.catalog_item_id', 'nullable', 'string', 'max:1000']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_of_measure`: `['nullable', 'string', 'max:32']`
    - `lines.*.estimated_unit_price`: `['nullable', 'numeric', 'gte:0']`
    - `lines.*.cost_center_id`: `['nullable', 'uuid', $costCenterRule]`
    - `lines.*.project_id`: `['nullable', 'uuid', $projectRule]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionResource`
  - `id`: `(string) $pr->id`
  - `tenant_id`: `$pr->tenant_id !== null ? (string) $pr->tenant_id : null`
  - `requisition_number`: `(string) $pr->requisition_number`
  - `title`: `(string) $pr->title`
  - `requester_user_id`: `$pr->effectiveRequesterId()`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $pr->requester !== null ? ['id' => (string) $pr->requester->id, 'name' => (string) $pr->requester->name, 'email' => (string) $pr->requester->email] : null)`
  - `department_id`: `$pr->department_id`
  - `cost_center_id`: `$pr->cost_center_id`
  - `project_id`: `$pr->project_id`
  - `project`: `$this->whenLoaded('project', fn(): ?array => $pr->project !== null ? ['id' => (string) $pr->project->id, 'project_number' => (string) $pr->project->project_number, 'name' => (string) $pr->project->name] : null)`
  - `urgency`: `(string) $pr->urgency`
  - `requested_delivery_date`: `($pr->requested_delivery_date ?? $pr->required_by_date)?->toDateString()`
  - `economic_justification`: `$pr->economic_justification`
  - `currency`: `(string) $pr->currency`
  - `total_estimated_amount`: `(string) $pr->total_estimated_amount`
  - `status`: `(string) $pr->status`
  - `budget_check_snapshot`: `$pr->budget_check_snapshot`
  - `budget_warning_acknowledged`: `(bool) $pr->budget_warning_acknowledged`
  - `current_approval_level`: `$pr->current_approval_level`
  - `is_locked`: `(bool) $pr->is_locked`
  - `notes`: `$pr->notes`
  - `workflow_instance_id`: `$pr->workflow_instance_id`
  - `submitted_at`: `$pr->submitted_at?->toIso8601String()`
  - `approved_at`: `$pr->approved_at?->toIso8601String()`
  - `rejected_at`: `$pr->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$pr->rejection_reason`
  - `cancelled_at`: `$pr->cancelled_at?->toIso8601String()`
  - `converted_at`: `$pr->converted_at?->toIso8601String()`
  - `lines`: `PurchaseRequisitionLineResource::collection($this->whenLoaded('lines'))`
  - `approval_logs`: `PurchaseRequisitionApprovalLogResource::collection($this->whenLoaded('approvalLogs'))`
  - `document_links`: `PurchaseRequisitionDocumentLinkResource::collection($this->whenLoaded('documentLinks'))`
  - `approval_steps`: `$this->when($this->approvalSteps !== null, $this->approvalSteps)`
  - `created_at`: `$pr->created_at?->toIso8601String()`
  - `updated_at`: `$pr->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionLineResource`**:
    - `id`: `(string) $line->id`
    - `purchase_requisition_id`: `(string) $line->purchase_requisition_id`
    - `line_number`: `(int) $line->line_number`
    - `item_type`: `(string) $line->item_type`
    - `catalog_item_id`: `$line->catalog_item_id`
    - `supplier_catalog_id`: `$line->supplier_catalog_id`
    - `suggested_supplier_id`: `$line->suggested_supplier_id`
    - `description`: `(string) $line->description`
    - `quantity`: `$line->effectiveQuantity()`
    - `unit_of_measure`: `$line->effectiveUnitOfMeasure()`
    - `estimated_unit_price`: `(string) $line->estimated_unit_price`
    - `estimated_line_total`: `$line->effectiveLineTotal()`
    - `cost_center_id`: `$line->cost_center_id`
    - `project_id`: `$line->project_id`
    - `project`: `$this->whenLoaded('project', fn(): ?array => $line->project !== null ? ['id' => (string) $line->project->id, 'project_number' => (string) $line->project->project_number, 'name' => (string) $line->project->name] : null)`
    - `converted_quantity`: `(string) ($line->converted_quantity ?? '0.0000')`
    - `remaining_convertible_quantity`: `$line->remainingConvertibleQuantity()`
    - `conversion_status`: `(string) $line->conversion_status`
    - `quantity_quoted`: `(string) ($line->quantity_quoted ?? '0.0000')`
    - `quantity_ordered`: `(string) ($line->quantity_ordered ?? '0.0000')`
    - `sourcing_status`: `(string) $line->sourcing_status`
    - `created_at`: `$line->created_at?->toIso8601String()`
    - `updated_at`: `$line->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionApprovalLogResource`**:
    - `id`: `(string) $log->id`
    - `purchase_requisition_id`: `(string) $log->purchase_requisition_id`
    - `approval_step_level`: `(int) $log->approval_step_level`
    - `approver_user_id`: `$log->approver_user_id`
    - `approver`: `$this->whenLoaded('approver', fn(): ?array => $log->approver !== null ? ['id' => (string) $log->approver->id, 'name' => (string) $log->approver->name, 'email' => (string) $log->approver->email] : null)`
    - `action`: `(string) $log->action`
    - `channel`: `(string) $log->channel`
    - `comment`: `$log->comment`
    - `ip_address`: `$log->ip_address`
    - `user_agent`: `$log->user_agent`
    - `metadata`: `$log->metadata`
    - `acted_at`: `$log->acted_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->updateHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/purchase-requisitions/{id}`

- **Route Name**: `procurement.mod044-requisitions.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => __('purchase_requisition.messages.deleted')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->deleteHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-requisitions/{id}/approve`

- **Route Name**: `procurement.mod044-requisitions.approve`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\PurchaseRequisition\ApprovePurchaseRequisitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:2000']`
    - `channel`: `['nullable', 'string', 'in:web,mobile']`
  - **Messaggi Custom**: `channel.in => __('purchase_requisition.validation.invalid_channel')`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionResource`
  - `id`: `(string) $pr->id`
  - `tenant_id`: `$pr->tenant_id !== null ? (string) $pr->tenant_id : null`
  - `requisition_number`: `(string) $pr->requisition_number`
  - `title`: `(string) $pr->title`
  - `requester_user_id`: `$pr->effectiveRequesterId()`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $pr->requester !== null ? ['id' => (string) $pr->requester->id, 'name' => (string) $pr->requester->name, 'email' => (string) $pr->requester->email] : null)`
  - `department_id`: `$pr->department_id`
  - `cost_center_id`: `$pr->cost_center_id`
  - `project_id`: `$pr->project_id`
  - `project`: `$this->whenLoaded('project', fn(): ?array => $pr->project !== null ? ['id' => (string) $pr->project->id, 'project_number' => (string) $pr->project->project_number, 'name' => (string) $pr->project->name] : null)`
  - `urgency`: `(string) $pr->urgency`
  - `requested_delivery_date`: `($pr->requested_delivery_date ?? $pr->required_by_date)?->toDateString()`
  - `economic_justification`: `$pr->economic_justification`
  - `currency`: `(string) $pr->currency`
  - `total_estimated_amount`: `(string) $pr->total_estimated_amount`
  - `status`: `(string) $pr->status`
  - `budget_check_snapshot`: `$pr->budget_check_snapshot`
  - `budget_warning_acknowledged`: `(bool) $pr->budget_warning_acknowledged`
  - `current_approval_level`: `$pr->current_approval_level`
  - `is_locked`: `(bool) $pr->is_locked`
  - `notes`: `$pr->notes`
  - `workflow_instance_id`: `$pr->workflow_instance_id`
  - `submitted_at`: `$pr->submitted_at?->toIso8601String()`
  - `approved_at`: `$pr->approved_at?->toIso8601String()`
  - `rejected_at`: `$pr->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$pr->rejection_reason`
  - `cancelled_at`: `$pr->cancelled_at?->toIso8601String()`
  - `converted_at`: `$pr->converted_at?->toIso8601String()`
  - `lines`: `PurchaseRequisitionLineResource::collection($this->whenLoaded('lines'))`
  - `approval_logs`: `PurchaseRequisitionApprovalLogResource::collection($this->whenLoaded('approvalLogs'))`
  - `document_links`: `PurchaseRequisitionDocumentLinkResource::collection($this->whenLoaded('documentLinks'))`
  - `approval_steps`: `$this->when($this->approvalSteps !== null, $this->approvalSteps)`
  - `created_at`: `$pr->created_at?->toIso8601String()`
  - `updated_at`: `$pr->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionLineResource`**:
    - `id`: `(string) $line->id`
    - `purchase_requisition_id`: `(string) $line->purchase_requisition_id`
    - `line_number`: `(int) $line->line_number`
    - `item_type`: `(string) $line->item_type`
    - `catalog_item_id`: `$line->catalog_item_id`
    - `supplier_catalog_id`: `$line->supplier_catalog_id`
    - `suggested_supplier_id`: `$line->suggested_supplier_id`
    - `description`: `(string) $line->description`
    - `quantity`: `$line->effectiveQuantity()`
    - `unit_of_measure`: `$line->effectiveUnitOfMeasure()`
    - `estimated_unit_price`: `(string) $line->estimated_unit_price`
    - `estimated_line_total`: `$line->effectiveLineTotal()`
    - `cost_center_id`: `$line->cost_center_id`
    - `project_id`: `$line->project_id`
    - `project`: `$this->whenLoaded('project', fn(): ?array => $line->project !== null ? ['id' => (string) $line->project->id, 'project_number' => (string) $line->project->project_number, 'name' => (string) $line->project->name] : null)`
    - `converted_quantity`: `(string) ($line->converted_quantity ?? '0.0000')`
    - `remaining_convertible_quantity`: `$line->remainingConvertibleQuantity()`
    - `conversion_status`: `(string) $line->conversion_status`
    - `quantity_quoted`: `(string) ($line->quantity_quoted ?? '0.0000')`
    - `quantity_ordered`: `(string) ($line->quantity_ordered ?? '0.0000')`
    - `sourcing_status`: `(string) $line->sourcing_status`
    - `created_at`: `$line->created_at?->toIso8601String()`
    - `updated_at`: `$line->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionApprovalLogResource`**:
    - `id`: `(string) $log->id`
    - `purchase_requisition_id`: `(string) $log->purchase_requisition_id`
    - `approval_step_level`: `(int) $log->approval_step_level`
    - `approver_user_id`: `$log->approver_user_id`
    - `approver`: `$this->whenLoaded('approver', fn(): ?array => $log->approver !== null ? ['id' => (string) $log->approver->id, 'name' => (string) $log->approver->name, 'email' => (string) $log->approver->email] : null)`
    - `action`: `(string) $log->action`
    - `channel`: `(string) $log->channel`
    - `comment`: `$log->comment`
    - `ip_address`: `$log->ip_address`
    - `user_agent`: `$log->user_agent`
    - `metadata`: `$log->metadata`
    - `acted_at`: `$log->acted_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvalHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-requisitions/{id}/reject`

- **Route Name**: `procurement.mod044-requisitions.reject`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workflow`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\PurchaseRequisition\RejectPurchaseRequisitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `comment`: `['required', 'string', 'min:3', 'max:2000']`
    - `channel`: `['nullable', 'string', 'in:web,mobile']`
  - **Messaggi Custom**: `comment.required => __('purchase_requisition.validation.comment_required_for_rejection')`, `comment.min => __('purchase_requisition.validation.comment_required_for_rejection')`, `channel.in => __('purchase_requisition.validation.invalid_channel')`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionResource`
  - `id`: `(string) $pr->id`
  - `tenant_id`: `$pr->tenant_id !== null ? (string) $pr->tenant_id : null`
  - `requisition_number`: `(string) $pr->requisition_number`
  - `title`: `(string) $pr->title`
  - `requester_user_id`: `$pr->effectiveRequesterId()`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $pr->requester !== null ? ['id' => (string) $pr->requester->id, 'name' => (string) $pr->requester->name, 'email' => (string) $pr->requester->email] : null)`
  - `department_id`: `$pr->department_id`
  - `cost_center_id`: `$pr->cost_center_id`
  - `project_id`: `$pr->project_id`
  - `project`: `$this->whenLoaded('project', fn(): ?array => $pr->project !== null ? ['id' => (string) $pr->project->id, 'project_number' => (string) $pr->project->project_number, 'name' => (string) $pr->project->name] : null)`
  - `urgency`: `(string) $pr->urgency`
  - `requested_delivery_date`: `($pr->requested_delivery_date ?? $pr->required_by_date)?->toDateString()`
  - `economic_justification`: `$pr->economic_justification`
  - `currency`: `(string) $pr->currency`
  - `total_estimated_amount`: `(string) $pr->total_estimated_amount`
  - `status`: `(string) $pr->status`
  - `budget_check_snapshot`: `$pr->budget_check_snapshot`
  - `budget_warning_acknowledged`: `(bool) $pr->budget_warning_acknowledged`
  - `current_approval_level`: `$pr->current_approval_level`
  - `is_locked`: `(bool) $pr->is_locked`
  - `notes`: `$pr->notes`
  - `workflow_instance_id`: `$pr->workflow_instance_id`
  - `submitted_at`: `$pr->submitted_at?->toIso8601String()`
  - `approved_at`: `$pr->approved_at?->toIso8601String()`
  - `rejected_at`: `$pr->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$pr->rejection_reason`
  - `cancelled_at`: `$pr->cancelled_at?->toIso8601String()`
  - `converted_at`: `$pr->converted_at?->toIso8601String()`
  - `lines`: `PurchaseRequisitionLineResource::collection($this->whenLoaded('lines'))`
  - `approval_logs`: `PurchaseRequisitionApprovalLogResource::collection($this->whenLoaded('approvalLogs'))`
  - `document_links`: `PurchaseRequisitionDocumentLinkResource::collection($this->whenLoaded('documentLinks'))`
  - `approval_steps`: `$this->when($this->approvalSteps !== null, $this->approvalSteps)`
  - `created_at`: `$pr->created_at?->toIso8601String()`
  - `updated_at`: `$pr->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionLineResource`**:
    - `id`: `(string) $line->id`
    - `purchase_requisition_id`: `(string) $line->purchase_requisition_id`
    - `line_number`: `(int) $line->line_number`
    - `item_type`: `(string) $line->item_type`
    - `catalog_item_id`: `$line->catalog_item_id`
    - `supplier_catalog_id`: `$line->supplier_catalog_id`
    - `suggested_supplier_id`: `$line->suggested_supplier_id`
    - `description`: `(string) $line->description`
    - `quantity`: `$line->effectiveQuantity()`
    - `unit_of_measure`: `$line->effectiveUnitOfMeasure()`
    - `estimated_unit_price`: `(string) $line->estimated_unit_price`
    - `estimated_line_total`: `$line->effectiveLineTotal()`
    - `cost_center_id`: `$line->cost_center_id`
    - `project_id`: `$line->project_id`
    - `project`: `$this->whenLoaded('project', fn(): ?array => $line->project !== null ? ['id' => (string) $line->project->id, 'project_number' => (string) $line->project->project_number, 'name' => (string) $line->project->name] : null)`
    - `converted_quantity`: `(string) ($line->converted_quantity ?? '0.0000')`
    - `remaining_convertible_quantity`: `$line->remainingConvertibleQuantity()`
    - `conversion_status`: `(string) $line->conversion_status`
    - `quantity_quoted`: `(string) ($line->quantity_quoted ?? '0.0000')`
    - `quantity_ordered`: `(string) ($line->quantity_ordered ?? '0.0000')`
    - `sourcing_status`: `(string) $line->sourcing_status`
    - `created_at`: `$line->created_at?->toIso8601String()`
    - `updated_at`: `$line->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionApprovalLogResource`**:
    - `id`: `(string) $log->id`
    - `purchase_requisition_id`: `(string) $log->purchase_requisition_id`
    - `approval_step_level`: `(int) $log->approval_step_level`
    - `approver_user_id`: `$log->approver_user_id`
    - `approver`: `$this->whenLoaded('approver', fn(): ?array => $log->approver !== null ? ['id' => (string) $log->approver->id, 'name' => (string) $log->approver->name, 'email' => (string) $log->approver->email] : null)`
    - `action`: `(string) $log->action`
    - `channel`: `(string) $log->channel`
    - `comment`: `$log->comment`
    - `ip_address`: `$log->ip_address`
    - `user_agent`: `$log->user_agent`
    - `metadata`: `$log->metadata`
    - `acted_at`: `$log->acted_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvalHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-requisitions/{id}/submit`

- **Route Name**: `procurement.mod044-requisitions.submit`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PurchaseRequisitionController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\PurchaseRequisition\SubmitPurchaseRequisitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['nullable', 'string', 'in:web,mobile']`
    - `acknowledge_budget_warning`: `['nullable', 'boolean']`
  - **Messaggi Custom**: `channel.in => __('purchase_requisition.validation.invalid_channel')`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionResource`
  - `id`: `(string) $pr->id`
  - `tenant_id`: `$pr->tenant_id !== null ? (string) $pr->tenant_id : null`
  - `requisition_number`: `(string) $pr->requisition_number`
  - `title`: `(string) $pr->title`
  - `requester_user_id`: `$pr->effectiveRequesterId()`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $pr->requester !== null ? ['id' => (string) $pr->requester->id, 'name' => (string) $pr->requester->name, 'email' => (string) $pr->requester->email] : null)`
  - `department_id`: `$pr->department_id`
  - `cost_center_id`: `$pr->cost_center_id`
  - `project_id`: `$pr->project_id`
  - `project`: `$this->whenLoaded('project', fn(): ?array => $pr->project !== null ? ['id' => (string) $pr->project->id, 'project_number' => (string) $pr->project->project_number, 'name' => (string) $pr->project->name] : null)`
  - `urgency`: `(string) $pr->urgency`
  - `requested_delivery_date`: `($pr->requested_delivery_date ?? $pr->required_by_date)?->toDateString()`
  - `economic_justification`: `$pr->economic_justification`
  - `currency`: `(string) $pr->currency`
  - `total_estimated_amount`: `(string) $pr->total_estimated_amount`
  - `status`: `(string) $pr->status`
  - `budget_check_snapshot`: `$pr->budget_check_snapshot`
  - `budget_warning_acknowledged`: `(bool) $pr->budget_warning_acknowledged`
  - `current_approval_level`: `$pr->current_approval_level`
  - `is_locked`: `(bool) $pr->is_locked`
  - `notes`: `$pr->notes`
  - `workflow_instance_id`: `$pr->workflow_instance_id`
  - `submitted_at`: `$pr->submitted_at?->toIso8601String()`
  - `approved_at`: `$pr->approved_at?->toIso8601String()`
  - `rejected_at`: `$pr->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$pr->rejection_reason`
  - `cancelled_at`: `$pr->cancelled_at?->toIso8601String()`
  - `converted_at`: `$pr->converted_at?->toIso8601String()`
  - `lines`: `PurchaseRequisitionLineResource::collection($this->whenLoaded('lines'))`
  - `approval_logs`: `PurchaseRequisitionApprovalLogResource::collection($this->whenLoaded('approvalLogs'))`
  - `document_links`: `PurchaseRequisitionDocumentLinkResource::collection($this->whenLoaded('documentLinks'))`
  - `approval_steps`: `$this->when($this->approvalSteps !== null, $this->approvalSteps)`
  - `created_at`: `$pr->created_at?->toIso8601String()`
  - `updated_at`: `$pr->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionLineResource`**:
    - `id`: `(string) $line->id`
    - `purchase_requisition_id`: `(string) $line->purchase_requisition_id`
    - `line_number`: `(int) $line->line_number`
    - `item_type`: `(string) $line->item_type`
    - `catalog_item_id`: `$line->catalog_item_id`
    - `supplier_catalog_id`: `$line->supplier_catalog_id`
    - `suggested_supplier_id`: `$line->suggested_supplier_id`
    - `description`: `(string) $line->description`
    - `quantity`: `$line->effectiveQuantity()`
    - `unit_of_measure`: `$line->effectiveUnitOfMeasure()`
    - `estimated_unit_price`: `(string) $line->estimated_unit_price`
    - `estimated_line_total`: `$line->effectiveLineTotal()`
    - `cost_center_id`: `$line->cost_center_id`
    - `project_id`: `$line->project_id`
    - `project`: `$this->whenLoaded('project', fn(): ?array => $line->project !== null ? ['id' => (string) $line->project->id, 'project_number' => (string) $line->project->project_number, 'name' => (string) $line->project->name] : null)`
    - `converted_quantity`: `(string) ($line->converted_quantity ?? '0.0000')`
    - `remaining_convertible_quantity`: `$line->remainingConvertibleQuantity()`
    - `conversion_status`: `(string) $line->conversion_status`
    - `quantity_quoted`: `(string) ($line->quantity_quoted ?? '0.0000')`
    - `quantity_ordered`: `(string) ($line->quantity_ordered ?? '0.0000')`
    - `sourcing_status`: `(string) $line->sourcing_status`
    - `created_at`: `$line->created_at?->toIso8601String()`
    - `updated_at`: `$line->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionApprovalLogResource`**:
    - `id`: `(string) $log->id`
    - `purchase_requisition_id`: `(string) $log->purchase_requisition_id`
    - `approval_step_level`: `(int) $log->approval_step_level`
    - `approver_user_id`: `$log->approver_user_id`
    - `approver`: `$this->whenLoaded('approver', fn(): ?array => $log->approver !== null ? ['id' => (string) $log->approver->id, 'name' => (string) $log->approver->name, 'email' => (string) $log->approver->email] : null)`
    - `action`: `(string) $log->action`
    - `channel`: `(string) $log->channel`
    - `comment`: `$log->comment`
    - `ip_address`: `$log->ip_address`
    - `user_agent`: `$log->user_agent`
    - `metadata`: `$log->metadata`
    - `acted_at`: `$log->acted_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\Procurement\PurchaseRequisition\PurchaseRequisitionDocumentLinkResource`**:
    - `id`: `(string) $link->id`
    - `purchase_requisition_id`: `(string) $link->purchase_requisition_id`
    - `purchase_requisition_line_id`: `(string) $link->purchase_requisition_line_id`
    - `target_document_type`: `(string) $link->target_document_type`
    - `target_document_id`: `(string) $link->target_document_id`
    - `target_document_number`: `(string) $link->target_document_number`
    - `target_document_line_id`: `$link->target_document_line_id`
    - `converted_quantity`: `(string) $link->converted_quantity`
    - `created_by_user_id`: `$link->created_by_user_id`
    - `created_at`: `$link->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->submitHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/rfqs`

- **Route Name**: `procurement.rfqs.index`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `buyer_user_id`
  - `date_from`
  - `date_to`
  - `search`
  - `per_page` (default: `'25'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RequestForQuotation::class`
- **Service / Action Calls**: `$this->listHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/rfqs`

- **Route Name**: `procurement.rfqs.store`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\StoreRfqRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `currency_code`: `['nullable', 'string', 'size:3']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `incoterms`: `['nullable', 'string', 'max:16']`
    - `submission_deadline`: `['required_without:response_deadline', 'nullable', 'date']`
    - `response_deadline`: `['required_without:submission_deadline', 'nullable', 'date_format:Y-m-d', 'after_or_equal:today']`
    - `expected_delivery_date`: `['nullable', 'date_format:Y-m-d']`
    - `sealed_bidding`: `['nullable', 'boolean']`
    - `evaluation_weights`: `['nullable', 'array']`
    - `evaluation_weights.price_weight`: `['required_with:evaluation_weights', 'integer', 'min:0', 'max:100']`
    - `evaluation_weights.lead_time_weight`: `['required_with:evaluation_weights', 'integer', 'min:0', 'max:100']`
    - `evaluation_weights.supplier_rating_weight`: `['required_with:evaluation_weights', 'integer', 'min:0', 'max:100']`
    - `evaluation_weights.payment_terms_weight`: `['nullable', 'integer', 'min:0', 'max:100']`
    - `purchase_requisition_id`: `['nullable', 'uuid', $this->tenantOwns('purchase_requisitions')]`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `supplier_ids`: `['required', 'array', 'min:1']`
    - `supplier_ids.*`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `lines`: `['required_without:purchase_requisition_id', 'array', 'min:1']`
    - `lines.*.source_requisition_line_id`: `['nullable', 'uuid', $this->tenantOwns('purchase_requisition_lines')]`
    - `lines.*.item_id`: `['nullable', 'uuid']`
    - `lines.*.custom_item_code`: `['nullable', 'string', 'max:100']`
    - `lines.*.internal_sku`: `['nullable', 'string', 'max:100']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.technical_specifications`: `['nullable', 'string', 'max:5000']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_of_measure`: `['nullable', 'string', 'max:20']`
    - `lines.*.uom`: `['nullable', 'string', 'max:20']`
    - `lines.*.target_unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.requested_delivery_date`: `['nullable', 'date_format:Y-m-d']`
    - `lines.*.required_by_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RequestForQuotation::class`
- **Service / Action Calls**: `$this->createHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/rfqs/from-requisitions`

- **Route Name**: `procurement.rfqs.from-requisitions`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@fromRequisitions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\CreateRfqFromRequisitionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purchase_requisition_ids`: `['required', 'array', 'min:1']`
    - `purchase_requisition_ids.*`: `['required', 'uuid', $this->tenantOwns('purchase_requisitions')]`
    - `line_ids`: `['nullable', 'array', 'min:1']`
    - `line_ids.*`: `['required', 'uuid', $this->tenantOwns('purchase_requisition_lines')]`
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `currency_code`: `['nullable', 'string', 'size:3']`
    - `incoterms`: `['nullable', 'string', 'max:16']`
    - `submission_deadline`: `['required', 'date']`
    - `expected_delivery_date`: `['nullable', 'date_format:Y-m-d']`
    - `sealed_bidding`: `['nullable', 'boolean']`
    - `consolidate_matching_items`: `['nullable', 'boolean']`
    - `evaluation_weights`: `['nullable', 'array']`
    - `evaluation_weights.price_weight`: `['required_with:evaluation_weights', 'integer', 'min:0', 'max:100']`
    - `evaluation_weights.lead_time_weight`: `['required_with:evaluation_weights', 'integer', 'min:0', 'max:100']`
    - `evaluation_weights.supplier_rating_weight`: `['required_with:evaluation_weights', 'integer', 'min:0', 'max:100']`
    - `supplier_ids`: `['required', 'array', 'min:1']`
    - `supplier_ids.*`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RequestForQuotation::class`
- **Service / Action Calls**: `$this->fromRequisitionsHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/rfqs/{rfq}`

- **Route Name**: `procurement.rfqs.show`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $model`
- **Service / Action Calls**: `$this->detailHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/rfqs/{rfq}`

- **Route Name**: `procurement.rfqs.update`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\UpdateRfqRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['sometimes', 'required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `currency_code`: `['sometimes', 'required', 'string', 'size:3']`
    - `currency`: `['sometimes', 'required', 'string', 'size:3']`
    - `incoterms`: `['nullable', 'string', 'max:16']`
    - `submission_deadline`: `['sometimes', 'required', 'date']`
    - `expected_delivery_date`: `['nullable', 'date_format:Y-m-d']`
    - `sealed_bidding`: `['sometimes', 'boolean']`
    - `evaluation_weights`: `['sometimes', 'array']`
    - `evaluation_weights.price_weight`: `['required_with:evaluation_weights', 'integer', 'min:0', 'max:100']`
    - `evaluation_weights.lead_time_weight`: `['required_with:evaluation_weights', 'integer', 'min:0', 'max:100']`
    - `evaluation_weights.supplier_rating_weight`: `['required_with:evaluation_weights', 'integer', 'min:0', 'max:100']`
    - `evaluation_weights.payment_terms_weight`: `['nullable', 'integer', 'min:0', 'max:100']`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `supplier_ids`: `['sometimes', 'array', 'min:1']`
    - `supplier_ids.*`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `lines`: `['sometimes', 'array', 'min:1']`
    - `lines.*.source_requisition_line_id`: `['nullable', 'uuid', $this->tenantOwns('purchase_requisition_lines')]`
    - `lines.*.item_id`: `['nullable', 'uuid']`
    - `lines.*.custom_item_code`: `['nullable', 'string', 'max:100']`
    - `lines.*.internal_sku`: `['nullable', 'string', 'max:100']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.technical_specifications`: `['nullable', 'string', 'max:5000']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_of_measure`: `['nullable', 'string', 'max:20']`
    - `lines.*.uom`: `['nullable', 'string', 'max:20']`
    - `lines.*.target_unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.requested_delivery_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->updateHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists('lines', $data))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/rfqs/{rfq}/attachments`

- **Route Name**: `procurement.rfqs.attachments.store`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqAttachmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`
- **Query/Input Estratti**:
  - `is_visible_to_suppliers` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\StoreRfqAttachmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'mimes:pdf,doc,docx,xls,xlsx,csv,txt,png,jpg,jpeg,dwg,dxf,step,stp,zip']`
    - `is_visible_to_suppliers`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqAttachmentResource`
  - `id`: `(string) $this->id`
  - `rfq_id`: `(string) $this->rfq_id`
  - `file_name`: `(string) $this->file_name`
  - `mime_type`: `(string) $this->mime_type`
  - `file_size_bytes`: `(int) $this->file_size_bytes`
  - `sha256_hash`: `(string) $this->sha256_hash`
  - `is_visible_to_suppliers`: `(bool) $this->is_visible_to_suppliers`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->storage->storeRfqAttachment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/procurement/rfqs/{rfq}/attachments/{attachment}`

- **Route Name**: `procurement.rfqs.attachments.update`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqAttachmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`, `attachment`
- **Query/Input Estratti**:
  - `is_visible_to_suppliers`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\UpdateRfqAttachmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `is_visible_to_suppliers`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqAttachmentResource`
  - `id`: `(string) $this->id`
  - `rfq_id`: `(string) $this->rfq_id`
  - `file_name`: `(string) $this->file_name`
  - `mime_type`: `(string) $this->mime_type`
  - `file_size_bytes`: `(int) $this->file_size_bytes`
  - `sha256_hash`: `(string) $this->sha256_hash`
  - `is_visible_to_suppliers`: `(bool) $this->is_visible_to_suppliers`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/rfqs/{rfq}/attachments/{attachment}`

- **Route Name**: `procurement.rfqs.attachments.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqAttachmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`, `attachment`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->storage->deleteAttachment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/rfqs/{rfq}/attachments/{attachment}/download`

- **Route Name**: `procurement.rfqs.attachments.download`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqAttachmentController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`, `attachment`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $model`
- **Service / Action Calls**: `$this->storage->streamRfqAttachment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/rfqs/{rfq}/award`

- **Route Name**: `procurement.rfqs.award`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@award`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\AwardRfqRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `award_mode`: `['nullable', 'string', 'in:full,split']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `bid_id`: `['nullable', 'uuid']`
    - `supplier_quote_id`: `['nullable', 'uuid']`
    - `line_awards`: `['required_if:award_mode,split', 'array', 'min:1']`
    - `line_awards.*.rfq_line_id`: `['required', 'uuid']`
    - `line_awards.*.supplier_bid_line_id`: `['required', 'uuid']`
    - `expected_delivery_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:today']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'award', $model`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->awardHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($isLegacyShape)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/rfqs/{rfq}/cancel`

- **Route Name**: `procurement.rfqs.cancel`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\CancelRfqRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'cancel', $model`
- **Service / Action Calls**: `$this->cancelHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/rfqs/{rfq}/comparison`

- **Route Name**: `procurement.rfqs.comparison`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@comparison`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->legacyRfqService->compare($legacyModel)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $legacyModel`
- **Service / Action Calls**: `$this->legacyRfqService->compare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/rfqs/{rfq}/comparison-matrix`

- **Route Name**: `procurement.rfqs.comparison-matrix`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@comparisonMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\BidComparisonMatrixResource`
  - `__raw__`: `$matrix`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $model`
- **Service / Action Calls**: `$this->matrixHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/rfqs/{rfq}/extend-deadline`

- **Route Name**: `procurement.rfqs.extend-deadline`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@extendDeadline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\ExtendRfqDeadlineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `submission_deadline`: `['required', 'date', 'after:now']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'extendDeadline', $model`
- **Service / Action Calls**: `$this->extendDeadlineHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/rfqs/{rfq}/issue`

- **Route Name**: `procurement.rfqs.issue`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@issue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'publish', $legacyModel`
- **Service / Action Calls**: `$this->legacyRfqService->issue()`, `$this->detailHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/rfqs/{rfq}/publish`

- **Route Name**: `procurement.rfqs.publish`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqResource`
  - `__raw__`: `$this->bids->map(static fn(SupplierBid $bid): array => (new SupplierBidResource($bid))->toArray($request))->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'publish', $model`
- **Service / Action Calls**: `$this->publishHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/rfqs/{rfq}/quotes`

- **Route Name**: `procurement.rfqs.quotes.store`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\RfqController@storeQuote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `rfq`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreSupplierQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `quote_reference`: `['nullable', 'string', 'max:100']`
    - `quote_date`: `['required', 'date_format:Y-m-d']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:quote_date']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.rfq_line_id`: `['required', 'uuid', 'distinct']`
    - `lines.*.unit_price`: `['required', 'decimal:0,4', 'min:0']`
    - `lines.*.quantity`: `['nullable', 'decimal:0,4', 'gt:0']`
    - `lines.*.tax_rate`: `['nullable', 'decimal:0,2', 'min:0', 'max:100']`
    - `lines.*.lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierQuoteResource`
  - `id`: `(string) $this->id`
  - `rfq_id`: `(string) $this->rfq_id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `quote_reference`: `$this->quote_reference`
  - `quote_date`: `$this->quote_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency`
  - `lead_time_days`: `$this->lead_time_days`
  - `status`: `$this->status`
  - `total_amount`: `(string) $this->total_amount`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SupplierQuoteLine $line): array => ['id' => (string) $line->id, 'rfq_line_id' => (string) $line->rfq_line_id, 'quantity' => (string) $line->quantity, 'unit_price' => (string) $line->unit_price, 'tax_rate' => (string) $line->tax_rate, 'line_total' => (string) $line->line_total, 'lead_time_days' => $line->lead_time_days])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $legacyModel`
- **Service / Action Calls**: `$this->legacyRfqService->recordQuote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/rfq-portal/{token}`

- **Route Name**: `public.rfq-portal.show`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PublicRfqPortalController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `App\Http\Middleware\ValidateRfqInvitationToken`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **Query/Input Estratti**:
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\ExternalRfqPortalResource`
  - `rfq`: `['id' => (string) $rfq->id, 'rfq_number' => (string) $rfq->rfq_number, 'title' => (string) $rfq->title, 'description' => $rfq->description, 'status' => (string) $rfq->status, 'currency_code' => $rfq->effectiveCurrencyCode(), 'incoterms' => $rfq->incoterms, 'submission_deadline' => $rfq->effectiveDeadline()->toIso8601String(), 'expected_delivery_date' => $rfq->expected_delivery_date?->toDateString(), 'sealed_bidding' => (bool) $rfq->sealed_bidding, 'lines' => $rfq->lines->map(static fn(RfqLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'item_code' => $line->custom_item_code ?? $line->internal_sku, 'description' => (string) $line->description, 'technical_specifications' => $line->technical_specifications, 'quantity' => (string) $line->quantity, 'unit_of_measure' => (string) $line->uom, 'requested_delivery_date' => $line->required_by_date?->toDateString()])->values()->all(), 'attachments' => $rfq->attachments->map(static fn(RfqAttachment $attachment): array => ['id' => (string) $attachment->id, 'file_name' => (string) $attachment->file_name, 'mime_type' => (string) $attachment->mime_type, 'file_size_bytes' => (int) $attachment->file_size_bytes])->values()->all()]`
  - `buyer_company`: `$payload['buyer_company']`
  - `invitation`: `['id' => (string) $invitation->id, 'supplier_id' => (string) $invitation->supplier_id, 'supplier_name' => $invitation->supplier?->company_name, 'status' => (string) $invitation->status, 'token_expires_at' => $invitation->token_expires_at?->toIso8601String(), 'first_viewed_at' => $invitation->first_viewed_at?->toIso8601String(), 'submitted_at' => $invitation->submitted_at?->toIso8601String(), 'declined_reason' => $invitation->declined_reason]`
  - `bid`: `$bid !== null ? (new SupplierBidResource($bid))->toArray($request) : null`
  - `preferred_locale`: `$payload['preferred_locale']`
  - `is_open`: `$payload['is_open']`
  - `can_submit`: `$payload['can_submit']`
  - **Nested Resource `App\Http\Resources\Procurement\Rfq\SupplierBidResource`**:
    - `id`: `(string) $this->id`
    - `rfq_id`: `(string) $this->rfq_id`
    - `invitation_id`: `$this->invitation_id`
    - `supplier_id`: `(string) $this->supplier_id`
    - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
    - `status`: `(string) $this->status`
    - `submitted_at`: `$this->submitted_at?->toIso8601String()`
    - `is_redacted`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->portalQueryHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/rfq-portal/{token}/attachments/{attachment}`

- **Route Name**: `public.rfq-portal.attachments.download`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PublicRfqPortalController@downloadAttachment`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `App\Http\Middleware\ValidateRfqInvitationToken`

#### Parametri di Route e Query String
- **Route Params**: `token`, `attachment`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attachmentStorage->streamRfqAttachment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/rfq-portal/{token}/bid`

- **Route Name**: `public.rfq-portal.bid`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PublicRfqPortalController@submitBid`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `App\Http\Middleware\ValidateRfqInvitationToken`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\SubmitExternalBidRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$lines = $this->input('lines');
if (is_string($lines) && $lines !== '') {
    $decoded = json_decode($lines, true);
    if (is_array($decoded)) {
        $this->merge(['lines' => $decoded]);
    }
}`
  - **Regole**:
    - `action`: `['nullable', 'string', 'in:draft,submit']`
    - `supplier_quote_reference`: `['nullable', 'string', 'max:100']`
    - `currency_code`: `['nullable', 'string', 'size:3']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `exchange_rate_to_rfq`: `['nullable', 'numeric', 'gt:0']`
    - `payment_terms_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `incoterms`: `['nullable', 'string', 'max:16']`
    - `shipping_cost`: `['nullable', 'numeric', 'min:0']`
    - `customs_duty_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `insurance_cost`: `['nullable', 'numeric', 'min:0']`
    - `other_landed_charges`: `['nullable', 'numeric', 'min:0']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d']`
    - `general_notes`: `['nullable', 'string', 'max:4000']`
    - `quote_attachment`: `['nullable', 'file', 'max:10240', 'mimes:pdf,doc,docx,xls,xlsx,png,jpg,jpeg']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.rfq_line_id`: `['required', 'uuid']`
    - `lines.*.is_no_bid`: `['nullable', 'boolean']`
    - `lines.*.quoted_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `lines.*.promised_delivery_date`: `['nullable', 'date_format:Y-m-d']`
    - `lines.*.supplier_notes`: `['nullable', 'string', 'max:1000']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\SupplierBidResource`
  - `id`: `(string) $this->id`
  - `rfq_id`: `(string) $this->rfq_id`
  - `invitation_id`: `$this->invitation_id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `(string) $this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `is_redacted`: `true`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->submitBidHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/rfq-portal/{token}/decline`

- **Route Name**: `public.rfq-portal.decline`
- **Action**: `App\Http\Controllers\Api\V1\Procurement\PublicRfqPortalController@decline`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `App\Http\Middleware\ValidateRfqInvitationToken`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Procurement\Rfq\DeclineRfqInvitationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `App\Http\Resources\Procurement\Rfq\RfqInvitationResource`
  - `id`: `(string) $this->id`
  - `rfq_id`: `(string) $this->rfq_id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_code`: `$this->whenLoaded('supplier', fn() => $this->supplier?->supplier_code)`
  - `supplier_rating`: `$this->whenLoaded('supplier', fn() => $this->supplier?->rating)`
  - `status`: `(string) $this->status`
  - `token_expires_at`: `$this->token_expires_at?->toIso8601String()`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `first_viewed_at`: `$this->first_viewed_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `declined_reason`: `$this->declined_reason`
  - `notified_outcome_at`: `$this->notified_outcome_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->declineHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

