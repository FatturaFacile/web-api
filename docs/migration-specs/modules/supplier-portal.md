# Modulo: SUPPLIER PORTAL

Totale endpoint: **177**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/supplier-portal/activity-logs` | `api.v1.supplier-portal.activity-logs.index` | `Modules\SupplierPortal\Http\Controllers\ActivityLogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/asns` | `api.v1.supplier-portal.asns.index` | `Modules\SupplierPortal\Http\Controllers\AsnController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/asns/lookup` | `api.v1.supplier-portal.asns.lookup` | `Modules\SupplierPortal\Http\Controllers\AsnController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/supplier-portal/asns/{id}` | `api.v1.supplier-portal.asns.show` | `Modules\SupplierPortal\Http\Controllers\AsnController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/asns/{id}/packing-list` | `api.v1.supplier-portal.asns.packing-list` | `Modules\SupplierPortal\Http\Controllers\AsnController@packingList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/asns/{id}/receipts` | `api.v1.supplier-portal.asns.receipts` | `Modules\SupplierPortal\Http\Controllers\AsnController@receipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/supplier-portal/asns/{id}/receiving` | `api.v1.supplier-portal.asns.receiving` | `Modules\SupplierPortal\Http\Controllers\AsnController@receiving` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/supplier-portal/asns/{id}/sscc-labels` | `api.v1.supplier-portal.asns.sscc-labels` | `Modules\SupplierPortal\Http\Controllers\AsnController@ssccLabels` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/asns/{id}/start-receiving` | `api.v1.supplier-portal.asns.start-receiving` | `Modules\SupplierPortal\Http\Controllers\AsnController@startReceiving` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/supplier-portal/bank-changes` | `api.v1.supplier-portal.bank-changes.index` | `Modules\SupplierPortal\Http\Controllers\BankChangeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/bank-changes` | `api.v1.supplier-portal.bank-changes.store` | `Modules\SupplierPortal\Http\Controllers\BankChangeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/bank-changes/{id}` | `api.v1.supplier-portal.bank-changes.show` | `Modules\SupplierPortal\Http\Controllers\BankChangeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/bank-changes/{id}/approve` | `api.v1.supplier-portal.bank-changes.approve` | `Modules\SupplierPortal\Http\Controllers\BankChangeController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/bank-changes/{id}/cancel` | `api.v1.supplier-portal.bank-changes.cancel` | `Modules\SupplierPortal\Http\Controllers\BankChangeController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/bank-changes/{id}/reject` | `api.v1.supplier-portal.bank-changes.reject` | `Modules\SupplierPortal\Http\Controllers\BankChangeController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/bank-changes/{id}/verify-callback` | `api.v1.supplier-portal.bank-changes.verify-callback` | `Modules\SupplierPortal\Http\Controllers\BankChangeController@verifyCallback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/change-proposals` | `api.v1.supplier-portal.change-proposals.index` | `Modules\SupplierPortal\Http\Controllers\OrderChangeProposalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/change-proposals/{id}` | `api.v1.supplier-portal.change-proposals.show` | `Modules\SupplierPortal\Http\Controllers\OrderChangeProposalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/change-proposals/{id}/approve` | `api.v1.supplier-portal.change-proposals.approve` | `Modules\SupplierPortal\Http\Controllers\OrderChangeProposalController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/change-proposals/{id}/reject` | `api.v1.supplier-portal.change-proposals.reject` | `Modules\SupplierPortal\Http\Controllers\OrderChangeProposalController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/checks` | `api.v1.supplier-portal.checks.index` | `Modules\SupplierPortal\Http\Controllers\RiskController@checks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/checks` | `api.v1.supplier-portal.checks.store` | `Modules\SupplierPortal\Http\Controllers\RiskController@storeCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/compliance/catalogue` | `api.v1.supplier-portal.compliance.catalogue` | `Modules\SupplierPortal\Http\Controllers\ComplianceController@catalogue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/compliance/documents` | `api.v1.supplier-portal.compliance.documents` | `Modules\SupplierPortal\Http\Controllers\ComplianceController@documents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/compliance/overrides` | `api.v1.supplier-portal.compliance.overrides.index` | `Modules\SupplierPortal\Http\Controllers\ComplianceController@overrides` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/compliance/overrides` | `api.v1.supplier-portal.compliance.overrides.store` | `Modules\SupplierPortal\Http\Controllers\ComplianceController@grantOverride` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/compliance/overrides/{id}/revoke` | `api.v1.supplier-portal.compliance.overrides.revoke` | `Modules\SupplierPortal\Http\Controllers\ComplianceController@revokeOverride` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/compliance/suppliers` | `api.v1.supplier-portal.compliance.suppliers` | `Modules\SupplierPortal\Http\Controllers\ComplianceController@suppliers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/document-requirements` | `api.v1.supplier-portal.document-requirements.index` | `Modules\SupplierPortal\Http\Controllers\DocumentController@requirements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/document-requirements` | `api.v1.supplier-portal.document-requirements.store` | `Modules\SupplierPortal\Http\Controllers\DocumentController@storeRequirement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/document-requirements/seed-defaults` | `api.v1.supplier-portal.document-requirements.seed-defaults` | `Modules\SupplierPortal\Http\Controllers\DocumentController@seedDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `PUT` | `/api/v1/supplier-portal/document-requirements/{id}` | `api.v1.supplier-portal.document-requirements.update` | `Modules\SupplierPortal\Http\Controllers\DocumentController@updateRequirement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/documents` | `api.v1.supplier-portal.documents.index` | `Modules\SupplierPortal\Http\Controllers\DocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/documents` | `api.v1.supplier-portal.documents.store` | `Modules\SupplierPortal\Http\Controllers\DocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/documents/{id}/accept` | `api.v1.supplier-portal.documents.accept` | `Modules\SupplierPortal\Http\Controllers\DocumentController@accept` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/documents/{id}/download` | `api.v1.supplier-portal.documents.download` | `Modules\SupplierPortal\Http\Controllers\DocumentController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/documents/{id}/preview` | `api.v1.supplier-portal.documents.preview` | `Modules\SupplierPortal\Http\Controllers\ComplianceController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/documents/{id}/reject` | `api.v1.supplier-portal.documents.reject` | `Modules\SupplierPortal\Http\Controllers\DocumentController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/magic-links` | `api.v1.supplier-portal.magic-links.index` | `Modules\SupplierPortal\Http\Controllers\MagicLinkController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/magic-links` | `api.v1.supplier-portal.magic-links.store` | `Modules\SupplierPortal\Http\Controllers\MagicLinkController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/magic-links/{id}/revoke` | `api.v1.supplier-portal.magic-links.revoke` | `Modules\SupplierPortal\Http\Controllers\MagicLinkController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/onboardings` | `api.v1.supplier-portal.onboardings.index` | `Modules\SupplierPortal\Http\Controllers\OnboardingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/onboardings` | `api.v1.supplier-portal.onboardings.store` | `Modules\SupplierPortal\Http\Controllers\OnboardingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/onboardings/{id}` | `api.v1.supplier-portal.onboardings.show` | `Modules\SupplierPortal\Http\Controllers\OnboardingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/onboardings/{id}/approve` | `api.v1.supplier-portal.onboardings.approve` | `Modules\SupplierPortal\Http\Controllers\OnboardingController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/onboardings/{id}/block` | `api.v1.supplier-portal.onboardings.block` | `Modules\SupplierPortal\Http\Controllers\OnboardingController@block` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/onboardings/{id}/portal-access` | `api.v1.supplier-portal.onboardings.portal-access` | `Modules\SupplierPortal\Http\Controllers\OnboardingController@portalAccess` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/onboardings/{id}/reject` | `api.v1.supplier-portal.onboardings.reject` | `Modules\SupplierPortal\Http\Controllers\OnboardingController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/onboardings/{id}/request-documents` | `api.v1.supplier-portal.onboardings.request-documents` | `Modules\SupplierPortal\Http\Controllers\OnboardingController@requestDocuments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/onboardings/{id}/start-review` | `api.v1.supplier-portal.onboardings.start-review` | `Modules\SupplierPortal\Http\Controllers\OnboardingController@startReview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `DELETE` | `/api/v1/supplier-portal/order-attachment-shares/{id}` | `api.v1.supplier-portal.order-attachments.destroy` | `Modules\SupplierPortal\Http\Controllers\OrderAttachmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/portal-users/{id}/reactivate` | `api.v1.supplier-portal.portal-users.reactivate` | `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@reactivate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/portal-users/{id}/resend-invitation` | `api.v1.supplier-portal.portal-users.resend-invitation` | `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@resendInvitation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/portal-users/{id}/suspend` | `api.v1.supplier-portal.portal-users.suspend` | `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/profile-changes` | `api.v1.supplier-portal.profile-changes.index` | `Modules\SupplierPortal\Http\Controllers\ProfileChangeReviewController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/profile-changes/{id}/approve` | `api.v1.supplier-portal.profile-changes.approve` | `Modules\SupplierPortal\Http\Controllers\ProfileChangeReviewController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/profile-changes/{id}/reject` | `api.v1.supplier-portal.profile-changes.reject` | `Modules\SupplierPortal\Http\Controllers\ProfileChangeReviewController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/purchase-orders/{id}/attachments` | `api.v1.supplier-portal.order-attachments.index` | `Modules\SupplierPortal\Http\Controllers\OrderAttachmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/purchase-orders/{id}/attachments` | `api.v1.supplier-portal.order-attachments.store` | `Modules\SupplierPortal\Http\Controllers\OrderAttachmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/purchase-orders/{id}/attachments/share` | `api.v1.supplier-portal.order-attachments.share` | `Modules\SupplierPortal\Http\Controllers\OrderAttachmentController@share` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/qualification-assessments` | `api.v1.supplier-portal.qualification-assessments.index` | `Modules\SupplierPortal\Http\Controllers\QualificationController@assessments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/qualification-assessments` | `api.v1.supplier-portal.qualification-assessments.store` | `Modules\SupplierPortal\Http\Controllers\QualificationController@storeAssessment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/qualification-assessments/{id}` | `api.v1.supplier-portal.qualification-assessments.show` | `Modules\SupplierPortal\Http\Controllers\QualificationController@showAssessment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/qualification-assessments/{id}/complete` | `api.v1.supplier-portal.qualification-assessments.complete` | `Modules\SupplierPortal\Http\Controllers\QualificationController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `PUT` | `/api/v1/supplier-portal/qualification-assessments/{id}/scores` | `api.v1.supplier-portal.qualification-assessments.scores` | `Modules\SupplierPortal\Http\Controllers\QualificationController@recordScores` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/qualification-criteria` | `api.v1.supplier-portal.qualification-criteria.index` | `Modules\SupplierPortal\Http\Controllers\QualificationController@criteria` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/qualification-criteria` | `api.v1.supplier-portal.qualification-criteria.store` | `Modules\SupplierPortal\Http\Controllers\QualificationController@storeCriterion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `PUT` | `/api/v1/supplier-portal/qualification-criteria/{id}` | `api.v1.supplier-portal.qualification-criteria.update` | `Modules\SupplierPortal\Http\Controllers\QualificationController@updateCriterion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/rfq-responses` | `api.v1.supplier-portal.rfq-responses.index` | `Modules\SupplierPortal\Http\Controllers\RfqResponseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/rfq-responses/{rfqId}/comparison` | `api.v1.supplier-portal.rfq-responses.comparison` | `Modules\SupplierPortal\Http\Controllers\RfqResponseController@comparison` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/risk` | `api.v1.supplier-portal.risk.index` | `Modules\SupplierPortal\Http\Controllers\RiskController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/risk/recalculate` | `api.v1.supplier-portal.risk.recalculate` | `Modules\SupplierPortal\Http\Controllers\RiskController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/self-billing/agreements` | `api.v1.supplier-portal.self-billing.agreements.index` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/agreements` | `api.v1.supplier-portal.self-billing.agreements.store` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/self-billing/agreements/{id}` | `api.v1.supplier-portal.self-billing.agreements.show` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `PUT` | `/api/v1/supplier-portal/self-billing/agreements/{id}` | `api.v1.supplier-portal.self-billing.agreements.update` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `DELETE` | `/api/v1/supplier-portal/self-billing/agreements/{id}` | `api.v1.supplier-portal.self-billing.agreements.destroy` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/agreements/{id}/acceptance` | `api.v1.supplier-portal.self-billing.agreements.acceptance` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@acceptance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/self-billing/agreements/{id}/acceptance-document` | `api.v1.supplier-portal.self-billing.agreements.acceptance-document` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@acceptanceDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/agreements/{id}/approve` | `api.v1.supplier-portal.self-billing.agreements.approve` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/self-billing/agreements/{id}/history` | `api.v1.supplier-portal.self-billing.agreements.history` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/agreements/{id}/reject` | `api.v1.supplier-portal.self-billing.agreements.reject` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/agreements/{id}/resume` | `api.v1.supplier-portal.self-billing.agreements.resume` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@resume` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/agreements/{id}/submit` | `api.v1.supplier-portal.self-billing.agreements.submit` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/agreements/{id}/suspend` | `api.v1.supplier-portal.self-billing.agreements.suspend` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/agreements/{id}/terminate` | `api.v1.supplier-portal.self-billing.agreements.terminate` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@terminate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/self-billing/runs` | `api.v1.supplier-portal.self-billing.runs.index` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/runs` | `api.v1.supplier-portal.self-billing.runs.store` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/runs/preview` | `api.v1.supplier-portal.self-billing.runs.preview` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/self-billing/runs/{id}` | `api.v1.supplier-portal.self-billing.runs.show` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/runs/{id}/cancel` | `api.v1.supplier-portal.self-billing.runs.cancel` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/self-billing/runs/{id}/download/{format}` | `api.v1.supplier-portal.self-billing.runs.download` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/runs/{id}/generate` | `api.v1.supplier-portal.self-billing.runs.generate` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/self-billing/runs/{id}/history` | `api.v1.supplier-portal.self-billing.runs.history` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/runs/{id}/issue` | `api.v1.supplier-portal.self-billing.runs.issue` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@issue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/runs/{id}/regenerate` | `api.v1.supplier-portal.self-billing.runs.regenerate` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@regenerate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/self-billing/runs/{id}/sdi-outcome` | `api.v1.supplier-portal.self-billing.runs.sdi-outcome` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@sdiOutcome` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/self-billing/sources` | `api.v1.supplier-portal.self-billing.sources.index` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingSourceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/summary` | `api.v1.supplier-portal.summary` | `Modules\SupplierPortal\Http\Controllers\SummaryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/suppliers/{supplierId}/compliance` | `api.v1.supplier-portal.compliance.dossier` | `Modules\SupplierPortal\Http\Controllers\ComplianceController@dossier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/suppliers/{supplierId}/compliance/requirements/{requirementId}/history` | `api.v1.supplier-portal.compliance.history` | `Modules\SupplierPortal\Http\Controllers\ComplianceController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/suppliers/{supplierId}/portal-users` | `api.v1.supplier-portal.portal-users.index` | `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/suppliers/{supplierId}/portal-users` | `api.v1.supplier-portal.portal-users.invite` | `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@invite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/suppliers/{supplierId}/risk` | `api.v1.supplier-portal.risk.show` | `Modules\SupplierPortal\Http\Controllers\RiskController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/vendor-rating/dashboard` | `api.v1.supplier-portal.vendor-rating.dashboard` | `Modules\SupplierPortal\Http\Controllers\VendorRatingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/vendor-rating/profile` | `api.v1.supplier-portal.vendor-rating.profile.show` | `Modules\SupplierPortal\Http\Controllers\VendorRatingProfileController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `PUT` | `/api/v1/supplier-portal/vendor-rating/profile` | `api.v1.supplier-portal.vendor-rating.profile.update` | `Modules\SupplierPortal\Http\Controllers\VendorRatingProfileController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/vendor-rating/recalculate` | `api.v1.supplier-portal.vendor-rating.recalculate-all` | `Modules\SupplierPortal\Http\Controllers\VendorRatingController@recalculateAll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/vendor-rating/suppliers/{supplierId}` | `api.v1.supplier-portal.vendor-rating.suppliers.show` | `Modules\SupplierPortal\Http\Controllers\VendorRatingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `POST` | `/api/v1/supplier-portal/vendor-rating/suppliers/{supplierId}/recalculate` | `api.v1.supplier-portal.vendor-rating.suppliers.recalculate` | `Modules\SupplierPortal\Http\Controllers\VendorRatingController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-portal/vendor-rating/suppliers/{supplierId}/snapshots` | `api.v1.supplier-portal.vendor-rating.suppliers.snapshots` | `Modules\SupplierPortal\Http\Controllers\VendorRatingController@snapshots` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/activity` | `api.v1.supplier-self-service.activity` | `Modules\SupplierPortal\Http\Controllers\PortalSessionController@activity` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/asns` | `api.v1.supplier-self-service.asns.index` | `Modules\SupplierPortal\Http\Controllers\PortalAsnController@index` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/asns` | `api.v1.supplier-self-service.asns.store` | `Modules\SupplierPortal\Http\Controllers\PortalAsnController@store` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/asns/{id}` | `api.v1.supplier-self-service.asns.show` | `Modules\SupplierPortal\Http\Controllers\PortalAsnController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `PUT` | `/api/v1/supplier-self-service/asns/{id}` | `api.v1.supplier-self-service.asns.update` | `Modules\SupplierPortal\Http\Controllers\PortalAsnController@update` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/asns/{id}/cancel` | `api.v1.supplier-self-service.asns.cancel` | `Modules\SupplierPortal\Http\Controllers\PortalAsnController@cancel` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/asns/{id}/packing-list` | `api.v1.supplier-self-service.asns.packing-list` | `Modules\SupplierPortal\Http\Controllers\PortalAsnController@packingList` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/asns/{id}/sscc-labels` | `api.v1.supplier-self-service.asns.sscc-labels` | `Modules\SupplierPortal\Http\Controllers\PortalAsnController@ssccLabels` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/asns/{id}/submit` | `api.v1.supplier-self-service.asns.submit` | `Modules\SupplierPortal\Http\Controllers\PortalAsnController@submit` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/auth/2fa/disable` | `api.v1.supplier-self-service.auth.2fa.disable` | `Modules\SupplierPortal\Http\Controllers\PortalAuthController@twoFactorDisable` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/auth/2fa/enable` | `api.v1.supplier-self-service.auth.2fa.enable` | `Modules\SupplierPortal\Http\Controllers\PortalAuthController@twoFactorEnable` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/auth/2fa/send-code` | `api.v1.supplier-self-service.auth.2fa.send-code` | `Modules\SupplierPortal\Http\Controllers\PortalAuthController@twoFactorSendCode` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/auth/2fa/setup` | `api.v1.supplier-self-service.auth.2fa.setup` | `Modules\SupplierPortal\Http\Controllers\PortalAuthController@twoFactorSetup` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/auth/exchange` | `api.v1.supplier-self-service.auth.exchange` | `Modules\SupplierPortal\Http\Controllers\PortalSessionController@exchange` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:10,1` |
| `POST` | `/api/v1/supplier-self-service/auth/login-request` | `api.v1.supplier-self-service.auth.login-request` | `Modules\SupplierPortal\Http\Controllers\PortalAuthController@loginRequest` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:10,1` |
| `POST` | `/api/v1/supplier-self-service/auth/logout` | `api.v1.supplier-self-service.auth.logout` | `Modules\SupplierPortal\Http\Controllers\PortalAuthController@logout` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/auth/second-factor` | `api.v1.supplier-self-service.auth.second-factor` | `Modules\SupplierPortal\Http\Controllers\PortalAuthController@secondFactor` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:10,1` |
| `GET|HEAD` | `/api/v1/supplier-self-service/auth/session` | `api.v1.supplier-self-service.auth.session` | `Modules\SupplierPortal\Http\Controllers\PortalAuthController@session` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/auth/verify` | `api.v1.supplier-self-service.auth.verify` | `Modules\SupplierPortal\Http\Controllers\PortalAuthController@verify` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:10,1` |
| `GET|HEAD` | `/api/v1/supplier-self-service/bank-changes` | `api.v1.supplier-self-service.bank-changes.index` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@bankChanges` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/bank-changes` | `api.v1.supplier-self-service.bank-changes.store` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@requestBankChange` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/change-proposals` | `api.v1.supplier-self-service.change-proposals.index` | `Modules\SupplierPortal\Http\Controllers\PortalChangeProposalController@index` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/change-proposals/{id}` | `api.v1.supplier-self-service.change-proposals.show` | `Modules\SupplierPortal\Http\Controllers\PortalChangeProposalController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/change-proposals/{id}/withdraw` | `api.v1.supplier-self-service.change-proposals.withdraw` | `Modules\SupplierPortal\Http\Controllers\PortalChangeProposalController@withdraw` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/compliance` | `api.v1.supplier-self-service.compliance` | `Modules\SupplierPortal\Http\Controllers\PortalSessionController@compliance` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/dashboard` | `api.v1.supplier-self-service.dashboard` | `Modules\SupplierPortal\Http\Controllers\PortalSessionController@dashboard` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/documents` | `api.v1.supplier-self-service.documents.store` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@uploadDocument` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/dossier` | `api.v1.supplier-self-service.dossier.show` | `Modules\SupplierPortal\Http\Controllers\PortalDossierController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/dossier/documents/{id}/file` | `api.v1.supplier-self-service.dossier.file` | `Modules\SupplierPortal\Http\Controllers\PortalDossierController@file` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/dossier/requirements/{requirementId}/history` | `api.v1.supplier-self-service.dossier.history` | `Modules\SupplierPortal\Http\Controllers\PortalDossierController@history` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/invoices` | `api.v1.supplier-self-service.invoices.index` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@invoices` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/invoices` | `api.v1.supplier-self-service.invoices.store` | `Modules\SupplierPortal\Http\Controllers\PortalInvoiceController@store` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/invoices/{id}` | `api.v1.supplier-self-service.invoices.show` | `Modules\SupplierPortal\Http\Controllers\PortalInvoiceController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/logout` | `api.v1.supplier-self-service.logout` | `Modules\SupplierPortal\Http\Controllers\PortalSessionController@logout` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/me` | `api.v1.supplier-self-service.me` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@me` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/org/users` | `api.v1.supplier-self-service.org.users.index` | `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@index` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/org/users` | `api.v1.supplier-self-service.org.users.store` | `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@store` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `PUT` | `/api/v1/supplier-self-service/org/users/{id}` | `api.v1.supplier-self-service.org.users.update` | `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@update` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/org/users/{id}/reactivate` | `api.v1.supplier-self-service.org.users.reactivate` | `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@reactivate` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/org/users/{id}/suspend` | `api.v1.supplier-self-service.org.users.suspend` | `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@suspend` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/profile` | `api.v1.supplier-self-service.profile` | `Modules\SupplierPortal\Http\Controllers\PortalSessionController@profile` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/profile-changes` | `api.v1.supplier-self-service.profile-changes.index` | `Modules\SupplierPortal\Http\Controllers\PortalSessionController@profileChanges` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/profile-changes` | `api.v1.supplier-self-service.profile-changes.store` | `Modules\SupplierPortal\Http\Controllers\PortalSessionController@requestProfileChange` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/purchase-orders` | `api.v1.supplier-self-service.purchase-orders.index` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@purchaseOrders` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/purchase-orders/{id}` | `api.v1.supplier-self-service.purchase-orders.show` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@purchaseOrder` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/purchase-orders/{id}/attachments` | `api.v1.supplier-self-service.purchase-orders.attachments.index` | `Modules\SupplierPortal\Http\Controllers\PortalOrderWorkspaceController@attachments` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/purchase-orders/{id}/attachments/{shareId}/download` | `api.v1.supplier-self-service.purchase-orders.attachments.download` | `Modules\SupplierPortal\Http\Controllers\PortalOrderWorkspaceController@download` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/purchase-orders/{id}/change-proposals` | `api.v1.supplier-self-service.purchase-orders.change-proposals.store` | `Modules\SupplierPortal\Http\Controllers\PortalChangeProposalController@store` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/purchase-orders/{id}/confirm` | `api.v1.supplier-self-service.purchase-orders.confirm` | `Modules\SupplierPortal\Http\Controllers\PortalOrderWorkspaceController@confirm` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/purchase-orders/{id}/workspace` | `api.v1.supplier-self-service.purchase-orders.workspace` | `Modules\SupplierPortal\Http\Controllers\PortalOrderWorkspaceController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/registration` | `api.v1.supplier-self-service.registration` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@register` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/rfqs` | `api.v1.supplier-self-service.rfqs.index` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@rfqs` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/rfqs/{id}` | `api.v1.supplier-self-service.rfqs.show` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@rfq` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/rfqs/{id}/attachments` | `api.v1.supplier-self-service.rfqs.attachments` | `Modules\SupplierPortal\Http\Controllers\PortalRfqController@attachments` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/rfqs/{id}/attachments/{attachmentId}/download` | `api.v1.supplier-self-service.rfqs.attachments.download` | `Modules\SupplierPortal\Http\Controllers\PortalRfqController@download` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/rfqs/{id}/bid` | `api.v1.supplier-self-service.rfqs.bid` | `Modules\SupplierPortal\Http\Controllers\PortalRfqController@bid` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/rfqs/{id}/decline` | `api.v1.supplier-self-service.rfqs.decline` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@decline` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/rfqs/{id}/quote` | `api.v1.supplier-self-service.rfqs.quote` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@submitQuote` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/self-billing/agreements` | `api.v1.supplier-self-service.self-billing.agreements.index` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@agreements` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/self-billing/agreements/{id}` | `api.v1.supplier-self-service.self-billing.agreements.show` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@agreement` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/self-billing/agreements/{id}/accept` | `api.v1.supplier-self-service.self-billing.agreements.accept` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@accept` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/self-billing/documents` | `api.v1.supplier-self-service.self-billing.documents.index` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@documents` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/self-billing/documents/{id}` | `api.v1.supplier-self-service.self-billing.documents.show` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@document` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/self-billing/documents/{id}/download/{format}` | `api.v1.supplier-self-service.self-billing.documents.download` | `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@download` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/submit-for-review` | `api.v1.supplier-self-service.submit-for-review` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@submitForReview` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/vendor-rating` | `api.v1.supplier-self-service.vendor-rating` | `Modules\SupplierPortal\Http\Controllers\SupplierPortalVendorRatingController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/supplier-portal/activity-logs`

- **Route Name**: `api.v1.supplier-portal.activity-logs.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ActivityLogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `supplier_id`
  - `action`
  - `actor_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ActivityLogResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `$this->supplier_id`
  - `actor_type`: `(string) $this->actor_type`
  - `actor_id`: `$this->actor_id`
  - `action`: `(string) $this->action`
  - `subject_type`: `$this->subject_type`
  - `subject_id`: `$this->subject_id`
  - `ip_address`: `$this->ip_address`
  - `user_agent`: `$this->user_agent`
  - `diff`: `$this->diff`
  - `created_at`: `$this->created_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierActivityLog::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/asns`

- **Route Name**: `api.v1.supplier-portal.asns.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\AsnController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `supplier_id`
  - `purchase_order_id`
  - `ddt`
  - `sscc`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(array_values(array_diff(AsnStatus::values(), [AsnStatus::Draft->value])))]`
  - `supplier_id`: `['nullable', 'uuid']`
  - `purchase_order_id`: `['nullable', 'uuid']`
  - `ddt`: `['nullable', 'string', 'max:60']`
  - `sscc`: `['nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Asn::class`
- **Service / Action Calls**: `$this->asns->paginateForTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/asns/lookup`

- **Route Name**: `api.v1.supplier-portal.asns.lookup`
- **Action**: `Modules\SupplierPortal\Http\Controllers\AsnController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnReceivingPrefillResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Asn::class`
- **Service / Action Calls**: `$this->bridge->lookup()`, `$this->bridge->prefill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/asns/{id}`

- **Route Name**: `api.v1.supplier-portal.asns.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\AsnController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $asn`
- **Service / Action Calls**: `$this->asns->forTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/asns/{id}/packing-list`

- **Route Name**: `api.v1.supplier-portal.asns.packing-list`
- **Action**: `Modules\SupplierPortal\Http\Controllers\AsnController@packingList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $asn`
- **Service / Action Calls**: `$this->asns->forTenant()`, `$this->documents->packingList()`, `$this->documents->packingListFileName()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/asns/{id}/receipts`

- **Route Name**: `api.v1.supplier-portal.asns.receipts`
- **Action**: `Modules\SupplierPortal\Http\Controllers\AsnController@receipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\AsnReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purchase_receipt_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $asn`
- **Service / Action Calls**: `$this->asns->forTenant()`, `$this->bridge->applyPostedReceipt()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/asns/{id}/receiving`

- **Route Name**: `api.v1.supplier-portal.asns.receiving`
- **Action**: `Modules\SupplierPortal\Http\Controllers\AsnController@receiving`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `sscc`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `sscc`: `['nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnReceivingPrefillResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $asn`
- **Service / Action Calls**: `$this->asns->forTenant()`, `$this->bridge->prefill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/asns/{id}/sscc-labels`

- **Route Name**: `api.v1.supplier-portal.asns.sscc-labels`
- **Action**: `Modules\SupplierPortal\Http\Controllers\AsnController@ssccLabels`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `sscc`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $asn`
- **Service / Action Calls**: `$this->asns->forTenant()`, `$this->documents->ssccLabels()`, `$this->documents->labelsFileName()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/asns/{id}/start-receiving`

- **Route Name**: `api.v1.supplier-portal.asns.start-receiving`
- **Action**: `Modules\SupplierPortal\Http\Controllers\AsnController@startReceiving`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\NoPayloadRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $asn`
- **Service / Action Calls**: `$this->asns->forTenant()`, `$this->bridge->startReceiving()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/bank-changes`

- **Route Name**: `api.v1.supplier-portal.bank-changes.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\BankChangeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `supplier_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(BankChangeRequest::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\BankChangeResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `source`: `$this->source`
  - `requested_by`: `$this->requested_by`
  - `account_holder`: `$this->account_holder`
  - `iban`: `$this->iban`
  - `bic`: `$this->bic`
  - `bank_name`: `$this->bank_name`
  - `previous_iban`: `$this->previous_iban`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `callback_verified_at`: `$this->callback_verified_at?->toIso8601String()`
  - `callback_verified_by`: `$this->callback_verified_by`
  - `callback_note`: `$this->callback_note`
  - `approvals_required`: `max(2, (int) config('supplier_portal.bank_change_approvals'))`
  - `approvals`: `$this->whenLoaded('approvals', fn() => $this->approvals->map(static fn(BankChangeApproval $approval): array => ['user_id' => $approval->user_id, 'decision' => $approval->decision, 'comment' => $approval->comment, 'decided_at' => $approval->decided_at->toIso8601String()])->values()->all())`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BankChangeRequest::class`
- **Eager Loading (`with`/`load`)**: `['supplier', 'approvals']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/bank-changes`

- **Route Name**: `api.v1.supplier-portal.bank-changes.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\BankChangeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\BankChangeSubmitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$this->attributes->has('portalSupplier') ? 'prohibited' : 'required', 'uuid', $this->tenantOwns('suppliers')]`
    - `account_holder`: `['required', 'string', 'max:150']`
    - `iban`: `['required', 'string', 'max:42', new ValidIban()]`
    - `bic`: `['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/']`
    - `bank_name`: `['nullable', 'string', 'max:150']`
    - `reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\BankChangeResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `source`: `$this->source`
  - `requested_by`: `$this->requested_by`
  - `account_holder`: `$this->account_holder`
  - `iban`: `$this->iban`
  - `bic`: `$this->bic`
  - `bank_name`: `$this->bank_name`
  - `previous_iban`: `$this->previous_iban`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `callback_verified_at`: `$this->callback_verified_at?->toIso8601String()`
  - `callback_verified_by`: `$this->callback_verified_by`
  - `callback_note`: `$this->callback_note`
  - `approvals_required`: `max(2, (int) config('supplier_portal.bank_change_approvals'))`
  - `approvals`: `$this->whenLoaded('approvals', fn() => $this->approvals->map(static fn(BankChangeApproval $approval): array => ['user_id' => $approval->user_id, 'decision' => $approval->decision, 'comment' => $approval->comment, 'decided_at' => $approval->decided_at->toIso8601String()])->values()->all())`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BankChangeRequest::class`
- **Eager Loading (`with`/`load`)**: `['supplier', 'approvals']`
- **Service / Action Calls**: `$this->changes->request()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/bank-changes/{id}`

- **Route Name**: `api.v1.supplier-portal.bank-changes.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\BankChangeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\BankChangeResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `source`: `$this->source`
  - `requested_by`: `$this->requested_by`
  - `account_holder`: `$this->account_holder`
  - `iban`: `$this->iban`
  - `bic`: `$this->bic`
  - `bank_name`: `$this->bank_name`
  - `previous_iban`: `$this->previous_iban`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `callback_verified_at`: `$this->callback_verified_at?->toIso8601String()`
  - `callback_verified_by`: `$this->callback_verified_by`
  - `callback_note`: `$this->callback_note`
  - `approvals_required`: `max(2, (int) config('supplier_portal.bank_change_approvals'))`
  - `approvals`: `$this->whenLoaded('approvals', fn() => $this->approvals->map(static fn(BankChangeApproval $approval): array => ['user_id' => $approval->user_id, 'decision' => $approval->decision, 'comment' => $approval->comment, 'decided_at' => $approval->decided_at->toIso8601String()])->values()->all())`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $change`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/bank-changes/{id}/approve`

- **Route Name**: `api.v1.supplier-portal.bank-changes.approve`
- **Action**: `Modules\SupplierPortal\Http\Controllers\BankChangeController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\BankChangeDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `[$this->routeIs('*.verify-callback') ? 'required' : 'nullable', 'string', 'max:2000']`
    - `comment`: `['nullable', 'string', 'max:2000']`
    - `reason`: `[$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\BankChangeResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `source`: `$this->source`
  - `requested_by`: `$this->requested_by`
  - `account_holder`: `$this->account_holder`
  - `iban`: `$this->iban`
  - `bic`: `$this->bic`
  - `bank_name`: `$this->bank_name`
  - `previous_iban`: `$this->previous_iban`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `callback_verified_at`: `$this->callback_verified_at?->toIso8601String()`
  - `callback_verified_by`: `$this->callback_verified_by`
  - `callback_note`: `$this->callback_note`
  - `approvals_required`: `max(2, (int) config('supplier_portal.bank_change_approvals'))`
  - `approvals`: `$this->whenLoaded('approvals', fn() => $this->approvals->map(static fn(BankChangeApproval $approval): array => ['user_id' => $approval->user_id, 'decision' => $approval->decision, 'comment' => $approval->comment, 'decided_at' => $approval->decided_at->toIso8601String()])->values()->all())`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decideBankChange', $change`
- **Eager Loading (`with`/`load`)**: `['supplier', 'approvals']`
- **Service / Action Calls**: `$this->changes->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/bank-changes/{id}/cancel`

- **Route Name**: `api.v1.supplier-portal.bank-changes.cancel`
- **Action**: `Modules\SupplierPortal\Http\Controllers\BankChangeController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\BankChangeResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `source`: `$this->source`
  - `requested_by`: `$this->requested_by`
  - `account_holder`: `$this->account_holder`
  - `iban`: `$this->iban`
  - `bic`: `$this->bic`
  - `bank_name`: `$this->bank_name`
  - `previous_iban`: `$this->previous_iban`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `callback_verified_at`: `$this->callback_verified_at?->toIso8601String()`
  - `callback_verified_by`: `$this->callback_verified_by`
  - `callback_note`: `$this->callback_note`
  - `approvals_required`: `max(2, (int) config('supplier_portal.bank_change_approvals'))`
  - `approvals`: `$this->whenLoaded('approvals', fn() => $this->approvals->map(static fn(BankChangeApproval $approval): array => ['user_id' => $approval->user_id, 'decision' => $approval->decision, 'comment' => $approval->comment, 'decided_at' => $approval->decided_at->toIso8601String()])->values()->all())`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $change`
- **Eager Loading (`with`/`load`)**: `['supplier', 'approvals']`
- **Service / Action Calls**: `$this->changes->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/bank-changes/{id}/reject`

- **Route Name**: `api.v1.supplier-portal.bank-changes.reject`
- **Action**: `Modules\SupplierPortal\Http\Controllers\BankChangeController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\BankChangeDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `[$this->routeIs('*.verify-callback') ? 'required' : 'nullable', 'string', 'max:2000']`
    - `comment`: `['nullable', 'string', 'max:2000']`
    - `reason`: `[$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\BankChangeResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `source`: `$this->source`
  - `requested_by`: `$this->requested_by`
  - `account_holder`: `$this->account_holder`
  - `iban`: `$this->iban`
  - `bic`: `$this->bic`
  - `bank_name`: `$this->bank_name`
  - `previous_iban`: `$this->previous_iban`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `callback_verified_at`: `$this->callback_verified_at?->toIso8601String()`
  - `callback_verified_by`: `$this->callback_verified_by`
  - `callback_note`: `$this->callback_note`
  - `approvals_required`: `max(2, (int) config('supplier_portal.bank_change_approvals'))`
  - `approvals`: `$this->whenLoaded('approvals', fn() => $this->approvals->map(static fn(BankChangeApproval $approval): array => ['user_id' => $approval->user_id, 'decision' => $approval->decision, 'comment' => $approval->comment, 'decided_at' => $approval->decided_at->toIso8601String()])->values()->all())`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decideBankChange', $change`
- **Eager Loading (`with`/`load`)**: `['supplier', 'approvals']`
- **Service / Action Calls**: `$this->changes->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/bank-changes/{id}/verify-callback`

- **Route Name**: `api.v1.supplier-portal.bank-changes.verify-callback`
- **Action**: `Modules\SupplierPortal\Http\Controllers\BankChangeController@verifyCallback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\BankChangeDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `[$this->routeIs('*.verify-callback') ? 'required' : 'nullable', 'string', 'max:2000']`
    - `comment`: `['nullable', 'string', 'max:2000']`
    - `reason`: `[$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\BankChangeResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `source`: `$this->source`
  - `requested_by`: `$this->requested_by`
  - `account_holder`: `$this->account_holder`
  - `iban`: `$this->iban`
  - `bic`: `$this->bic`
  - `bank_name`: `$this->bank_name`
  - `previous_iban`: `$this->previous_iban`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `callback_verified_at`: `$this->callback_verified_at?->toIso8601String()`
  - `callback_verified_by`: `$this->callback_verified_by`
  - `callback_note`: `$this->callback_note`
  - `approvals_required`: `max(2, (int) config('supplier_portal.bank_change_approvals'))`
  - `approvals`: `$this->whenLoaded('approvals', fn() => $this->approvals->map(static fn(BankChangeApproval $approval): array => ['user_id' => $approval->user_id, 'decision' => $approval->decision, 'comment' => $approval->comment, 'decided_at' => $approval->decided_at->toIso8601String()])->values()->all())`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decideBankChange', $change`
- **Eager Loading (`with`/`load`)**: `['supplier', 'approvals']`
- **Service / Action Calls**: `$this->changes->verifyCallback()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/change-proposals`

- **Route Name**: `api.v1.supplier-portal.change-proposals.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OrderChangeProposalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `supplier_id`
  - `purchase_order_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(ProposalStatus::values())]`
  - `supplier_id`: `['nullable', 'uuid']`
  - `purchase_order_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource`
  - `id`: `$this->id`
  - `status`: `$this->status->value`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number, 'status' => (string) $this->purchaseOrder?->status, 'currency' => (string) $this->purchaseOrder?->currency])`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `header_note`: `$this->header_note`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `original_total_net`: `(string) $this->original_total_net`
  - `proposed_total_net`: `(string) $this->proposed_total_net`
  - `total_variance_percent`: `ProposalVariance::percent((string) $this->original_total_net, (string) $this->proposed_total_net)`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_reason`: `$this->decision_reason`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`
  - `confirmation_id`: `$this->confirmation_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OrderChangeProposalLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'line_number' => (int) $line->line_number, 'description' => $line->description, 'uom' => $line->uom, 'original' => ['quantity' => (string) $line->original_quantity, 'unit_price' => (string) $line->original_unit_price, 'delivery_date' => $line->original_delivery_date?->toDateString()], 'proposed' => ['quantity' => $line->proposed_quantity !== null ? (string) $line->proposed_quantity : null, 'unit_price' => $line->proposed_unit_price !== null ? (string) $line->proposed_unit_price : null, 'delivery_date' => $line->proposed_delivery_date?->toDateString()], 'variance' => ['quantity_percent' => $line->quantity_variance_percent !== null ? (string) $line->quantity_variance_percent : null, 'price_percent' => $line->price_variance_percent !== null ? (string) $line->price_variance_percent : null, 'delivery_days' => $line->delivery_variance_days], 'note' => $line->note])->values()->all())`
  - `can_withdraw`: `$this->status->isOpen()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', OrderChangeProposal::class`
- **Service / Action Calls**: `$this->proposals->paginateForTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/change-proposals/{id}`

- **Route Name**: `api.v1.supplier-portal.change-proposals.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OrderChangeProposalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource`
  - `id`: `$this->id`
  - `status`: `$this->status->value`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number, 'status' => (string) $this->purchaseOrder?->status, 'currency' => (string) $this->purchaseOrder?->currency])`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `header_note`: `$this->header_note`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `original_total_net`: `(string) $this->original_total_net`
  - `proposed_total_net`: `(string) $this->proposed_total_net`
  - `total_variance_percent`: `ProposalVariance::percent((string) $this->original_total_net, (string) $this->proposed_total_net)`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_reason`: `$this->decision_reason`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`
  - `confirmation_id`: `$this->confirmation_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OrderChangeProposalLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'line_number' => (int) $line->line_number, 'description' => $line->description, 'uom' => $line->uom, 'original' => ['quantity' => (string) $line->original_quantity, 'unit_price' => (string) $line->original_unit_price, 'delivery_date' => $line->original_delivery_date?->toDateString()], 'proposed' => ['quantity' => $line->proposed_quantity !== null ? (string) $line->proposed_quantity : null, 'unit_price' => $line->proposed_unit_price !== null ? (string) $line->proposed_unit_price : null, 'delivery_date' => $line->proposed_delivery_date?->toDateString()], 'variance' => ['quantity_percent' => $line->quantity_variance_percent !== null ? (string) $line->quantity_variance_percent : null, 'price_percent' => $line->price_variance_percent !== null ? (string) $line->price_variance_percent : null, 'delivery_days' => $line->delivery_variance_days], 'note' => $line->note])->values()->all())`
  - `can_withdraw`: `$this->status->isOpen()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $proposal`
- **Service / Action Calls**: `$this->proposals->forTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/change-proposals/{id}/approve`

- **Route Name**: `api.v1.supplier-portal.change-proposals.approve`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OrderChangeProposalController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\ProposalDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']`
  - **Messaggi Custom**: `reason.required => (string) __('supplier_orders.validation.reason_required')`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource`
  - `id`: `$this->id`
  - `status`: `$this->status->value`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number, 'status' => (string) $this->purchaseOrder?->status, 'currency' => (string) $this->purchaseOrder?->currency])`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `header_note`: `$this->header_note`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `original_total_net`: `(string) $this->original_total_net`
  - `proposed_total_net`: `(string) $this->proposed_total_net`
  - `total_variance_percent`: `ProposalVariance::percent((string) $this->original_total_net, (string) $this->proposed_total_net)`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_reason`: `$this->decision_reason`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`
  - `confirmation_id`: `$this->confirmation_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OrderChangeProposalLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'line_number' => (int) $line->line_number, 'description' => $line->description, 'uom' => $line->uom, 'original' => ['quantity' => (string) $line->original_quantity, 'unit_price' => (string) $line->original_unit_price, 'delivery_date' => $line->original_delivery_date?->toDateString()], 'proposed' => ['quantity' => $line->proposed_quantity !== null ? (string) $line->proposed_quantity : null, 'unit_price' => $line->proposed_unit_price !== null ? (string) $line->proposed_unit_price : null, 'delivery_date' => $line->proposed_delivery_date?->toDateString()], 'variance' => ['quantity_percent' => $line->quantity_variance_percent !== null ? (string) $line->quantity_variance_percent : null, 'price_percent' => $line->price_variance_percent !== null ? (string) $line->price_variance_percent : null, 'delivery_days' => $line->delivery_variance_days], 'note' => $line->note])->values()->all())`
  - `can_withdraw`: `$this->status->isOpen()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $proposal`
- **Service / Action Calls**: `$this->proposals->forTenant()`, `$this->proposals->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/change-proposals/{id}/reject`

- **Route Name**: `api.v1.supplier-portal.change-proposals.reject`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OrderChangeProposalController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\ProposalDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']`
  - **Messaggi Custom**: `reason.required => (string) __('supplier_orders.validation.reason_required')`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource`
  - `id`: `$this->id`
  - `status`: `$this->status->value`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number, 'status' => (string) $this->purchaseOrder?->status, 'currency' => (string) $this->purchaseOrder?->currency])`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `header_note`: `$this->header_note`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `original_total_net`: `(string) $this->original_total_net`
  - `proposed_total_net`: `(string) $this->proposed_total_net`
  - `total_variance_percent`: `ProposalVariance::percent((string) $this->original_total_net, (string) $this->proposed_total_net)`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_reason`: `$this->decision_reason`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`
  - `confirmation_id`: `$this->confirmation_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OrderChangeProposalLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'line_number' => (int) $line->line_number, 'description' => $line->description, 'uom' => $line->uom, 'original' => ['quantity' => (string) $line->original_quantity, 'unit_price' => (string) $line->original_unit_price, 'delivery_date' => $line->original_delivery_date?->toDateString()], 'proposed' => ['quantity' => $line->proposed_quantity !== null ? (string) $line->proposed_quantity : null, 'unit_price' => $line->proposed_unit_price !== null ? (string) $line->proposed_unit_price : null, 'delivery_date' => $line->proposed_delivery_date?->toDateString()], 'variance' => ['quantity_percent' => $line->quantity_variance_percent !== null ? (string) $line->quantity_variance_percent : null, 'price_percent' => $line->price_variance_percent !== null ? (string) $line->price_variance_percent : null, 'delivery_days' => $line->delivery_variance_days], 'note' => $line->note])->values()->all())`
  - `can_withdraw`: `$this->status->isOpen()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $proposal`
- **Service / Action Calls**: `$this->proposals->forTenant()`, `$this->proposals->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/checks`

- **Route Name**: `api.v1.supplier-portal.checks.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\RiskController@checks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`
  - `check_type`
  - `result`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\SupplierCheckResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `check_type`: `$this->check_type`
  - `result`: `$this->result`
  - `checked_at`: `$this->checked_at?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierCheck::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/checks`

- **Route Name**: `api.v1.supplier-portal.checks.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\RiskController@storeCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\SupplierCheckRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `check_type`: `['required', Rule::in(SupplierCheck::Types)]`
    - `result`: `['required', Rule::in(SupplierCheck::Results)]`
    - `checked_at`: `['nullable', 'date_format:Y-m-d']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:checked_at']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\SupplierCheckResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `check_type`: `$this->check_type`
  - `result`: `$this->result`
  - `checked_at`: `$this->checked_at?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SupplierCheck::class`
- **Service / Action Calls**: `$this->ledger->record()`, `$this->risk->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/compliance/catalogue`

- **Route Name**: `api.v1.supplier-portal.compliance.catalogue`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ComplianceController@catalogue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => array_map(static fn(array $template): array => [...$template, 'exists' => $existing->has($template['code']), 'requirement_id' => $existing->get($template['code'])], SupplierDocumentCatalogue::all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DocumentRequirement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/compliance/documents`

- **Route Name**: `api.v1.supplier-portal.compliance.documents`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ComplianceController@documents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `verification_status`
  - `supplier_id`
  - `requirement_id`
  - `criticality`
  - `expiring_within_days`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\ComplianceFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `blocked`: `['nullable', 'boolean']`
    - `verification_status`: `['nullable', Rule::in(VerificationStatus::values())]`
    - `criticality`: `['nullable', Rule::in(Criticality::values())]`
    - `expiring_within_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `requirement_id`: `['nullable', 'uuid']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierDocumentSubmission::class`
- **Eager Loading (`with`/`load`)**: `['requirement', 'supplier']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/compliance/overrides`

- **Route Name**: `api.v1.supplier-portal.compliance.overrides.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ComplianceController@overrides`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ComplianceOverrideResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `scope`: `$this->scope`
  - `reason`: `$this->reason`
  - `granted_by`: `$this->granted_by`
  - `granted_at`: `$this->granted_at->toIso8601String()`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoked_by`: `$this->revoked_by`
  - `revoke_reason`: `$this->revoke_reason`
  - `is_active`: `$this->isActive()`
  - `use_count`: `$this->use_count`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DocumentRequirement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/compliance/overrides`

- **Route Name**: `api.v1.supplier-portal.compliance.overrides.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ComplianceController@grantOverride`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\ComplianceOverrideRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `scope`: `['required', Rule::in(ComplianceScope::values())]`
    - `reason`: `['required', 'string', 'min:5', 'max:2000']`
    - `expires_at`: `['required', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ComplianceOverrideResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `scope`: `$this->scope`
  - `reason`: `$this->reason`
  - `granted_by`: `$this->granted_by`
  - `granted_at`: `$this->granted_at->toIso8601String()`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoked_by`: `$this->revoked_by`
  - `revoke_reason`: `$this->revoke_reason`
  - `is_active`: `$this->isActive()`
  - `use_count`: `$this->use_count`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'grantOverride', ComplianceOverride::class`
- **Service / Action Calls**: `$this->overrides->grant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/compliance/overrides/{id}/revoke`

- **Route Name**: `api.v1.supplier-portal.compliance.overrides.revoke`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ComplianceController@revokeOverride`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\RevokeComplianceOverrideRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ComplianceOverrideResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `scope`: `$this->scope`
  - `reason`: `$this->reason`
  - `granted_by`: `$this->granted_by`
  - `granted_at`: `$this->granted_at->toIso8601String()`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoked_by`: `$this->revoked_by`
  - `revoke_reason`: `$this->revoke_reason`
  - `is_active`: `$this->isActive()`
  - `use_count`: `$this->use_count`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'revokeOverride', $override`
- **Service / Action Calls**: `$this->overrides->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/compliance/suppliers`

- **Route Name**: `api.v1.supplier-portal.compliance.suppliers`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ComplianceController@suppliers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `blocked`
  - `page` (default: `1`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\ComplianceFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `blocked`: `['nullable', 'boolean']`
    - `verification_status`: `['nullable', Rule::in(VerificationStatus::values())]`
    - `criticality`: `['nullable', Rule::in(Criticality::values())]`
    - `expiring_within_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `requirement_id`: `['nullable', 'uuid']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $rows->forPage($page, $perPage)->values()->all(), 'meta' => ['current_page' => $page, 'per_page' => $perPage, 'total' => $rows->count(), 'last_page' => max(1, (int) ceil($rows->count() / $perPage))]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DocumentRequirement::class`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->compliance->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('blocked'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/document-requirements`

- **Route Name**: `api.v1.supplier-portal.document-requirements.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\DocumentController@requirements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country`
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentRequirementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `is_mandatory`: `$this->is_mandatory`
  - `requires_expiry`: `$this->requires_expiry`
  - `validity_days`: `$this->validity_days`
  - `alert_days`: `$this->alert_days`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`
  - `criticality`: `$this->criticality`
  - `supplier_category_id`: `$this->supplier_category_id`
  - `legal_reference`: `$this->legal_reference`
  - `issuing_authority`: `$this->issuing_authority`
  - `alert_thresholds`: `$this->alert_thresholds`
  - `alert_steps`: `$this->effectiveAlertSteps()`
  - `name_key`: `$this->name_key`
  - `description_key`: `$this->description_key`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DocumentRequirement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/document-requirements`

- **Route Name**: `api.v1.supplier-portal.document-requirements.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\DocumentController@storeRequirement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\DocumentRequirementRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$steps = $this->input('alert_thresholds');
if (is_array($steps) && $steps !== [] && !$this->has('alert_days')) {
    $numeric = array_filter($steps, 'is_numeric');
    $this->merge(['alert_days' => $numeric === [] ? null : (int) max($numeric)]);
}`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Z0-9_]+$/', Rule::unique('sp_document_requirements', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))->whereNull('deleted_at')]`
    - `name`: `[$presence, 'string', 'max:150']`
    - `country`: `['nullable', 'string', 'size:2', 'in:IT,CH']`
    - `is_mandatory`: `['sometimes', 'boolean']`
    - `requires_expiry`: `['sometimes', 'boolean']`
    - `validity_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `alert_days`: `['sometimes', 'integer', 'min:1', 'max:365']`
    - `is_active`: `['sometimes', 'boolean']`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:65000']`
    - `criticality`: `['sometimes', Rule::in(Criticality::values())]`
    - `supplier_category_id`: `['nullable', 'uuid', Rule::exists('supplier_categories', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `legal_reference`: `['nullable', 'string', 'max:255']`
    - `issuing_authority`: `['nullable', 'string', 'max:150']`
    - `alert_thresholds`: `['nullable', 'array', 'max:8']`
    - `alert_thresholds.*`: `['integer', 'min:1', 'max:365', 'distinct']`
    - `name_key`: `['nullable', 'string', 'max:150', 'regex:/^[A-Z0-9_.]+$/']`
    - `description_key`: `['nullable', 'string', 'max:150', 'regex:/^[A-Z0-9_.]+$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentRequirementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `is_mandatory`: `$this->is_mandatory`
  - `requires_expiry`: `$this->requires_expiry`
  - `validity_days`: `$this->validity_days`
  - `alert_days`: `$this->alert_days`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`
  - `criticality`: `$this->criticality`
  - `supplier_category_id`: `$this->supplier_category_id`
  - `legal_reference`: `$this->legal_reference`
  - `issuing_authority`: `$this->issuing_authority`
  - `alert_thresholds`: `$this->alert_thresholds`
  - `alert_steps`: `$this->effectiveAlertSteps()`
  - `name_key`: `$this->name_key`
  - `description_key`: `$this->description_key`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', DocumentRequirement::class`
- **Service / Action Calls**: `$this->documents->announceRequirementChange()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/document-requirements/seed-defaults`

- **Route Name**: `api.v1.supplier-portal.document-requirements.seed-defaults`
- **Action**: `Modules\SupplierPortal\Http\Controllers\DocumentController@seedDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `apply_criticality`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\SeedDefaultRequirementsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `apply_criticality`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->documents->seedDefaultsDetailed($this->tenantId(), $request->boolean('apply_criticality')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', DocumentRequirement::class`
- **Service / Action Calls**: `$this->documents->seedDefaultsDetailed()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-portal/document-requirements/{id}`

- **Route Name**: `api.v1.supplier-portal.document-requirements.update`
- **Action**: `Modules\SupplierPortal\Http\Controllers\DocumentController@updateRequirement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\DocumentRequirementRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$steps = $this->input('alert_thresholds');
if (is_array($steps) && $steps !== [] && !$this->has('alert_days')) {
    $numeric = array_filter($steps, 'is_numeric');
    $this->merge(['alert_days' => $numeric === [] ? null : (int) max($numeric)]);
}`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Z0-9_]+$/', Rule::unique('sp_document_requirements', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))->whereNull('deleted_at')]`
    - `name`: `[$presence, 'string', 'max:150']`
    - `country`: `['nullable', 'string', 'size:2', 'in:IT,CH']`
    - `is_mandatory`: `['sometimes', 'boolean']`
    - `requires_expiry`: `['sometimes', 'boolean']`
    - `validity_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `alert_days`: `['sometimes', 'integer', 'min:1', 'max:365']`
    - `is_active`: `['sometimes', 'boolean']`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:65000']`
    - `criticality`: `['sometimes', Rule::in(Criticality::values())]`
    - `supplier_category_id`: `['nullable', 'uuid', Rule::exists('supplier_categories', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `legal_reference`: `['nullable', 'string', 'max:255']`
    - `issuing_authority`: `['nullable', 'string', 'max:150']`
    - `alert_thresholds`: `['nullable', 'array', 'max:8']`
    - `alert_thresholds.*`: `['integer', 'min:1', 'max:365', 'distinct']`
    - `name_key`: `['nullable', 'string', 'max:150', 'regex:/^[A-Z0-9_.]+$/']`
    - `description_key`: `['nullable', 'string', 'max:150', 'regex:/^[A-Z0-9_.]+$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentRequirementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `is_mandatory`: `$this->is_mandatory`
  - `requires_expiry`: `$this->requires_expiry`
  - `validity_days`: `$this->validity_days`
  - `alert_days`: `$this->alert_days`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`
  - `criticality`: `$this->criticality`
  - `supplier_category_id`: `$this->supplier_category_id`
  - `legal_reference`: `$this->legal_reference`
  - `issuing_authority`: `$this->issuing_authority`
  - `alert_thresholds`: `$this->alert_thresholds`
  - `alert_steps`: `$this->effectiveAlertSteps()`
  - `name_key`: `$this->name_key`
  - `description_key`: `$this->description_key`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $requirement`
- **Service / Action Calls**: `$this->documents->announceRequirementChange()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/documents`

- **Route Name**: `api.v1.supplier-portal.documents.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\DocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`
  - `requirement_id`
  - `status`
  - `expiring_within_days`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(SupplierDocumentSubmission::Statuses)]`
  - `expiring_within_days`: `['nullable', 'integer', 'min:0', 'max:3650']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierDocumentSubmission::class`
- **Eager Loading (`with`/`load`)**: `['requirement', 'supplier']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/documents`

- **Route Name**: `api.v1.supplier-portal.documents.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\DocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\SubmitDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `requirement_id`: `['required', 'uuid', $this->tenantOwns('sp_document_requirements')]`
    - `reference`: `['nullable', 'string', 'max:100']`
    - `issued_at`: `['nullable', 'date_format:Y-m-d']`
    - `expires_at`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:issued_at']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `file`: `['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:' . (int) config('supplier_portal.upload_max_kilobytes')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SupplierDocumentSubmission::class`
- **Eager Loading (`with`/`load`)**: `['requirement', 'supplier']`
- **Service / Action Calls**: `$this->documents->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/documents/{id}/accept`

- **Route Name**: `api.v1.supplier-portal.documents.accept`
- **Action**: `Modules\SupplierPortal\Http\Controllers\DocumentController@accept`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\AcceptDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reference`: `['nullable', 'string', 'max:100']`
    - `issued_at`: `['nullable', 'date_format:Y-m-d']`
    - `expires_at`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:issued_at']`
    - `reviewer_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $submission`
- **Eager Loading (`with`/`load`)**: `['requirement', 'supplier']`
- **Service / Action Calls**: `$this->documents->accept()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/documents/{id}/download`

- **Route Name**: `api.v1.supplier-portal.documents.download`
- **Action**: `Modules\SupplierPortal\Http\Controllers\DocumentController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $submission`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/documents/{id}/preview`

- **Route Name**: `api.v1.supplier-portal.documents.preview`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ComplianceController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $submission`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/documents/{id}/reject`

- **Route Name**: `api.v1.supplier-portal.documents.reject`
- **Action**: `Modules\SupplierPortal\Http\Controllers\DocumentController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\RejectDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`
    - `reviewer_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $submission`
- **Eager Loading (`with`/`load`)**: `['requirement', 'supplier']`
- **Service / Action Calls**: `$this->documents->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/magic-links`

- **Route Name**: `api.v1.supplier-portal.magic-links.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\MagicLinkController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\MagicLinkResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `purpose`: `(string) $this->purpose`
  - `subject_type`: `$this->subject_type`
  - `subject_id`: `$this->subject_id`
  - `sent_to`: `$this->sent_to`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `redeemed_at`: `$this->redeemed_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `is_usable`: `$this->isUsable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierMagicLink::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/magic-links`

- **Route Name**: `api.v1.supplier-portal.magic-links.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\MagicLinkController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\MagicLinkIssueRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid']`
    - `purpose`: `['required', Rule::in(SupplierMagicLink::Purposes)]`
    - `subject_id`: `['nullable', 'uuid', 'required_unless:purpose,' . SupplierMagicLink::PurposeLogin]`
    - `email`: `['nullable', 'email', 'max:190']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\MagicLinkResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `purpose`: `(string) $this->purpose`
  - `subject_type`: `$this->subject_type`
  - `subject_id`: `$this->subject_id`
  - `sent_to`: `$this->sent_to`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `redeemed_at`: `$this->redeemed_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `is_usable`: `$this->isUsable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SupplierMagicLink::class`
- **Service / Action Calls**: `$this->links->issue()`, `$this->activity->buyer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/magic-links/{id}/revoke`

- **Route Name**: `api.v1.supplier-portal.magic-links.revoke`
- **Action**: `Modules\SupplierPortal\Http\Controllers\MagicLinkController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\MagicLinkResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `purpose`: `(string) $this->purpose`
  - `subject_type`: `$this->subject_type`
  - `subject_id`: `$this->subject_id`
  - `sent_to`: `$this->sent_to`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `redeemed_at`: `$this->redeemed_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `is_usable`: `$this->isUsable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $link`
- **Service / Action Calls**: `$this->links->revoke()`, `$this->activity->buyer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/onboardings`

- **Route Name**: `api.v1.supplier-portal.onboardings.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OnboardingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `search` (default: `''`)
  - `status`
  - `country`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(OnboardingStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OnboardingResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `supplier_vat_number`: `$this->supplier?->vat_number`
  - `qualification_status`: `$this->supplier?->qualification_status`
  - `status`: `$this->status`
  - `country`: `$this->country`
  - `invitation_email`: `$this->invitation_email`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `registration`: `$this->registration`
  - `registration_submitted_at`: `$this->registration_submitted_at?->toIso8601String()`
  - `documents_submitted_at`: `$this->documents_submitted_at?->toIso8601String()`
  - `review_started_at`: `$this->review_started_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `status_reason`: `$this->status_reason`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->statusEnum()->transitions())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierOnboarding::class`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/onboardings`

- **Route Name**: `api.v1.supplier-portal.onboardings.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OnboardingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\InviteSupplierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `invitation_email`: `['nullable', 'email', 'max:255']`
    - `country`: `['required', 'string', 'size:2', 'in:IT,CH']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OnboardingResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `supplier_vat_number`: `$this->supplier?->vat_number`
  - `qualification_status`: `$this->supplier?->qualification_status`
  - `status`: `$this->status`
  - `country`: `$this->country`
  - `invitation_email`: `$this->invitation_email`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `registration`: `$this->registration`
  - `registration_submitted_at`: `$this->registration_submitted_at?->toIso8601String()`
  - `documents_submitted_at`: `$this->documents_submitted_at?->toIso8601String()`
  - `review_started_at`: `$this->review_started_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `status_reason`: `$this->status_reason`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->statusEnum()->transitions())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SupplierOnboarding::class`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->onboardings->invite()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/onboardings/{id}`

- **Route Name**: `api.v1.supplier-portal.onboardings.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OnboardingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentRequirementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `is_mandatory`: `$this->is_mandatory`
  - `requires_expiry`: `$this->requires_expiry`
  - `validity_days`: `$this->validity_days`
  - `alert_days`: `$this->alert_days`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`
  - `criticality`: `$this->criticality`
  - `supplier_category_id`: `$this->supplier_category_id`
  - `legal_reference`: `$this->legal_reference`
  - `issuing_authority`: `$this->issuing_authority`
  - `alert_thresholds`: `$this->alert_thresholds`
  - `alert_steps`: `$this->effectiveAlertSteps()`
  - `name_key`: `$this->name_key`
  - `description_key`: `$this->description_key`
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OnboardingResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `supplier_vat_number`: `$this->supplier?->vat_number`
  - `qualification_status`: `$this->supplier?->qualification_status`
  - `status`: `$this->status`
  - `country`: `$this->country`
  - `invitation_email`: `$this->invitation_email`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `registration`: `$this->registration`
  - `registration_submitted_at`: `$this->registration_submitted_at?->toIso8601String()`
  - `documents_submitted_at`: `$this->documents_submitted_at?->toIso8601String()`
  - `review_started_at`: `$this->review_started_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `status_reason`: `$this->status_reason`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->statusEnum()->transitions())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\QualificationAssessmentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `onboarding_id`: `$this->onboarding_id`
  - `status`: `$this->status`
  - `total_score`: `$this->total_score`
  - `band`: `$this->band`
  - `outcome`: `$this->outcome`
  - `assessed_by`: `$this->assessed_by`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `scores`: `$this->whenLoaded('scores', fn() => $this->scores->map(static fn(QualificationScore $score): array => ['criterion_id' => $score->criterion_id, 'criterion_code' => $score->criterion?->code, 'criterion_name' => $score->criterion?->name, 'weight' => $score->criterion?->weight, 'max_score' => $score->criterion?->max_score, 'score' => $score->score, 'notes' => $score->notes])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\RiskProfileResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `level`: `$this->level`
  - `score`: `$this->score`
  - `reasons`: `$this->reasons ?? []`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $onboarding`
- **Eager Loading (`with`/`load`)**: `['requirement', 'supplier']`, `'scores.criterion'`
- **Service / Action Calls**: `$this->documents->requirementsForSupplier()`, `$this->scoring->latestCompleted()`, `$this->onboardings->approvalBlockers()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/onboardings/{id}/approve`

- **Route Name**: `api.v1.supplier-portal.onboardings.approve`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OnboardingController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\OnboardingActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$needsReason ? 'required' : 'nullable', 'string', 'max:2000']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $onboarding`
- **Service / Action Calls**: `$this->onboardings->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/onboardings/{id}/block`

- **Route Name**: `api.v1.supplier-portal.onboardings.block`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OnboardingController@block`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\OnboardingActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$needsReason ? 'required' : 'nullable', 'string', 'max:2000']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $onboarding`
- **Service / Action Calls**: `$this->onboardings->block()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/onboardings/{id}/portal-access`

- **Route Name**: `api.v1.supplier-portal.onboardings.portal-access`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OnboardingController@portalAccess`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OnboardingResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `supplier_vat_number`: `$this->supplier?->vat_number`
  - `qualification_status`: `$this->supplier?->qualification_status`
  - `status`: `$this->status`
  - `country`: `$this->country`
  - `invitation_email`: `$this->invitation_email`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `registration`: `$this->registration`
  - `registration_submitted_at`: `$this->registration_submitted_at?->toIso8601String()`
  - `documents_submitted_at`: `$this->documents_submitted_at?->toIso8601String()`
  - `review_started_at`: `$this->review_started_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_notes`: `$this->decision_notes`
  - `status_reason`: `$this->status_reason`
  - `allowed_transitions`: `array_map(static fn($status): string => $status->value, $this->statusEnum()->transitions())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $onboarding`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->access->issueAccess()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/onboardings/{id}/reject`

- **Route Name**: `api.v1.supplier-portal.onboardings.reject`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OnboardingController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\OnboardingActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$needsReason ? 'required' : 'nullable', 'string', 'max:2000']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $onboarding`
- **Service / Action Calls**: `$this->onboardings->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/onboardings/{id}/request-documents`

- **Route Name**: `api.v1.supplier-portal.onboardings.request-documents`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OnboardingController@requestDocuments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\OnboardingActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$needsReason ? 'required' : 'nullable', 'string', 'max:2000']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $onboarding`
- **Service / Action Calls**: `$this->onboardings->requestDocuments()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/onboardings/{id}/start-review`

- **Route Name**: `api.v1.supplier-portal.onboardings.start-review`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OnboardingController@startReview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $onboarding`
- **Service / Action Calls**: `$this->onboardings->startReview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/supplier-portal/order-attachment-shares/{id}`

- **Route Name**: `api.v1.supplier-portal.order-attachments.destroy`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OrderAttachmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', OrderAttachmentShare::class`
- **Service / Action Calls**: `$this->attachments->unshare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/portal-users/{id}/reactivate`

- **Route Name**: `api.v1.supplier-portal.portal-users.reactivate`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@reactivate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\PortalUserResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `org_role`: `$this->org_role`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `two_factor_enabled`: `$this->two_factor_enabled`
  - `two_factor_method`: `$this->two_factor_method`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `last_login_at`: `$this->last_login_at?->toIso8601String()`
  - `last_login_ip`: `$this->last_login_ip`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'managePortalUsers', SupplierPortalUser::class`
- **Service / Action Calls**: `$this->users->reactivate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/portal-users/{id}/resend-invitation`

- **Route Name**: `api.v1.supplier-portal.portal-users.resend-invitation`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@resendInvitation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['sent' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'managePortalUsers', SupplierPortalUser::class`
- **Service / Action Calls**: `$this->users->resendInvitation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/portal-users/{id}/suspend`

- **Route Name**: `api.v1.supplier-portal.portal-users.suspend`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\PortalUserResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `org_role`: `$this->org_role`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `two_factor_enabled`: `$this->two_factor_enabled`
  - `two_factor_method`: `$this->two_factor_method`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `last_login_at`: `$this->last_login_at?->toIso8601String()`
  - `last_login_ip`: `$this->last_login_ip`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'managePortalUsers', SupplierPortalUser::class`
- **Service / Action Calls**: `$this->users->suspend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/profile-changes`

- **Route Name**: `api.v1.supplier-portal.profile-changes.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ProfileChangeReviewController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `supplier_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(SupplierProfileChange::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ProfileChangeResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `status`: `(string) $this->status`
  - `current_values`: `$this->current_values`
  - `requested_values`: `$this->requested_values`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierProfileChange::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/profile-changes/{id}/approve`

- **Route Name**: `api.v1.supplier-portal.profile-changes.approve`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ProfileChangeReviewController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `[$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ProfileChangeResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `status`: `(string) $this->status`
  - `current_values`: `$this->current_values`
  - `requested_values`: `$this->requested_values`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $change`
- **Service / Action Calls**: `$this->profiles->approve()`, `$this->activity->buyer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/profile-changes/{id}/reject`

- **Route Name**: `api.v1.supplier-portal.profile-changes.reject`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ProfileChangeReviewController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `[$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ProfileChangeResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `status`: `(string) $this->status`
  - `current_values`: `$this->current_values`
  - `requested_values`: `$this->requested_values`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $change`
- **Service / Action Calls**: `$this->profiles->reject()`, `$this->activity->buyer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/purchase-orders/{id}/attachments`

- **Route Name**: `api.v1.supplier-portal.order-attachments.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OrderAttachmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderAttachmentShareResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order_line_id`: `$this->purchase_order_line_id`
  - `kind`: `$this->kind`
  - `title`: `$this->title`
  - `file_name`: `$this->attachment?->original_name`
  - `mime_type`: `$this->attachment?->mime_type`
  - `size`: `$this->attachment?->size`
  - `attachment_id`: `$this->when(!$request->attributes->has('portalSupplier'), $this->attachment_id)`
  - `shared_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', OrderAttachmentShare::class`
- **Service / Action Calls**: `$this->attachments->listForOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/purchase-orders/{id}/attachments`

- **Route Name**: `api.v1.supplier-portal.order-attachments.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OrderAttachmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\OrderAttachmentUploadRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:20480', 'extensions:pdf,png,jpg,jpeg,dxf,dwg,step,stp,iges,igs,zip,txt']`
    - `kind`: `['required', Rule::in(OrderAttachmentKind::values())]`
    - `title`: `['nullable', 'string', 'max:255']`
    - `purchase_order_line_id`: `['nullable', 'uuid']`
  - **Messaggi Custom**: `file.max => (string) __('supplier_orders.validation.file_not_allowed')`, `file.extensions => (string) __('supplier_orders.validation.file_not_allowed')`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderAttachmentShareResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order_line_id`: `$this->purchase_order_line_id`
  - `kind`: `$this->kind`
  - `title`: `$this->title`
  - `file_name`: `$this->attachment?->original_name`
  - `mime_type`: `$this->attachment?->mime_type`
  - `size`: `$this->attachment?->size`
  - `attachment_id`: `$this->when(!$request->attributes->has('portalSupplier'), $this->attachment_id)`
  - `shared_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', OrderAttachmentShare::class`
- **Service / Action Calls**: `$this->attachments->upload()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/purchase-orders/{id}/attachments/share`

- **Route Name**: `api.v1.supplier-portal.order-attachments.share`
- **Action**: `Modules\SupplierPortal\Http\Controllers\OrderAttachmentController@share`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\OrderAttachmentShareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `attachment_id`: `['required', 'uuid']`
    - `kind`: `['required', Rule::in(OrderAttachmentKind::values())]`
    - `title`: `['nullable', 'string', 'max:255']`
    - `purchase_order_line_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderAttachmentShareResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order_line_id`: `$this->purchase_order_line_id`
  - `kind`: `$this->kind`
  - `title`: `$this->title`
  - `file_name`: `$this->attachment?->original_name`
  - `mime_type`: `$this->attachment?->mime_type`
  - `size`: `$this->attachment?->size`
  - `attachment_id`: `$this->when(!$request->attributes->has('portalSupplier'), $this->attachment_id)`
  - `shared_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', OrderAttachmentShare::class`
- **Service / Action Calls**: `$this->attachments->share()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/qualification-assessments`

- **Route Name**: `api.v1.supplier-portal.qualification-assessments.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\QualificationController@assessments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\QualificationAssessmentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `onboarding_id`: `$this->onboarding_id`
  - `status`: `$this->status`
  - `total_score`: `$this->total_score`
  - `band`: `$this->band`
  - `outcome`: `$this->outcome`
  - `assessed_by`: `$this->assessed_by`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `scores`: `$this->whenLoaded('scores', fn() => $this->scores->map(static fn(QualificationScore $score): array => ['criterion_id' => $score->criterion_id, 'criterion_code' => $score->criterion?->code, 'criterion_name' => $score->criterion?->name, 'weight' => $score->criterion?->weight, 'max_score' => $score->criterion?->max_score, 'score' => $score->score, 'notes' => $score->notes])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QualificationAssessment::class`
- **Eager Loading (`with`/`load`)**: `'scores.criterion'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/qualification-assessments`

- **Route Name**: `api.v1.supplier-portal.qualification-assessments.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\QualificationController@storeAssessment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\QualificationAssessmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('suppliers')]`
    - `onboarding_id`: `[$creating ? 'nullable' : 'prohibited', 'uuid', $this->tenantOwns('sp_onboardings')]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `scores`: `[$creating ? 'nullable' : 'required', 'array', 'max:100']`
    - `scores.*.criterion_id`: `['required', 'uuid', $this->tenantOwns('sp_qualification_criteria')]`
    - `scores.*.score`: `['required', 'numeric', 'min:0', 'max:100']`
    - `scores.*.notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\QualificationAssessmentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `onboarding_id`: `$this->onboarding_id`
  - `status`: `$this->status`
  - `total_score`: `$this->total_score`
  - `band`: `$this->band`
  - `outcome`: `$this->outcome`
  - `assessed_by`: `$this->assessed_by`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `scores`: `$this->whenLoaded('scores', fn() => $this->scores->map(static fn(QualificationScore $score): array => ['criterion_id' => $score->criterion_id, 'criterion_code' => $score->criterion?->code, 'criterion_name' => $score->criterion?->name, 'weight' => $score->criterion?->weight, 'max_score' => $score->criterion?->max_score, 'score' => $score->score, 'notes' => $score->notes])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QualificationAssessment::class`
- **Service / Action Calls**: `$this->scoring->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/qualification-assessments/{id}`

- **Route Name**: `api.v1.supplier-portal.qualification-assessments.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\QualificationController@showAssessment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\QualificationAssessmentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `onboarding_id`: `$this->onboarding_id`
  - `status`: `$this->status`
  - `total_score`: `$this->total_score`
  - `band`: `$this->band`
  - `outcome`: `$this->outcome`
  - `assessed_by`: `$this->assessed_by`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `scores`: `$this->whenLoaded('scores', fn() => $this->scores->map(static fn(QualificationScore $score): array => ['criterion_id' => $score->criterion_id, 'criterion_code' => $score->criterion?->code, 'criterion_name' => $score->criterion?->name, 'weight' => $score->criterion?->weight, 'max_score' => $score->criterion?->max_score, 'score' => $score->score, 'notes' => $score->notes])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $assessment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/qualification-assessments/{id}/complete`

- **Route Name**: `api.v1.supplier-portal.qualification-assessments.complete`
- **Action**: `Modules\SupplierPortal\Http\Controllers\QualificationController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\QualificationAssessmentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `onboarding_id`: `$this->onboarding_id`
  - `status`: `$this->status`
  - `total_score`: `$this->total_score`
  - `band`: `$this->band`
  - `outcome`: `$this->outcome`
  - `assessed_by`: `$this->assessed_by`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `scores`: `$this->whenLoaded('scores', fn() => $this->scores->map(static fn(QualificationScore $score): array => ['criterion_id' => $score->criterion_id, 'criterion_code' => $score->criterion?->code, 'criterion_name' => $score->criterion?->name, 'weight' => $score->criterion?->weight, 'max_score' => $score->criterion?->max_score, 'score' => $score->score, 'notes' => $score->notes])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $assessment`
- **Service / Action Calls**: `$this->scoring->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-portal/qualification-assessments/{id}/scores`

- **Route Name**: `api.v1.supplier-portal.qualification-assessments.scores`
- **Action**: `Modules\SupplierPortal\Http\Controllers\QualificationController@recordScores`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\QualificationAssessmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('suppliers')]`
    - `onboarding_id`: `[$creating ? 'nullable' : 'prohibited', 'uuid', $this->tenantOwns('sp_onboardings')]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `scores`: `[$creating ? 'nullable' : 'required', 'array', 'max:100']`
    - `scores.*.criterion_id`: `['required', 'uuid', $this->tenantOwns('sp_qualification_criteria')]`
    - `scores.*.score`: `['required', 'numeric', 'min:0', 'max:100']`
    - `scores.*.notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\QualificationAssessmentResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `onboarding_id`: `$this->onboarding_id`
  - `status`: `$this->status`
  - `total_score`: `$this->total_score`
  - `band`: `$this->band`
  - `outcome`: `$this->outcome`
  - `assessed_by`: `$this->assessed_by`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `scores`: `$this->whenLoaded('scores', fn() => $this->scores->map(static fn(QualificationScore $score): array => ['criterion_id' => $score->criterion_id, 'criterion_code' => $score->criterion?->code, 'criterion_name' => $score->criterion?->name, 'weight' => $score->criterion?->weight, 'max_score' => $score->criterion?->max_score, 'score' => $score->score, 'notes' => $score->notes])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $assessment`
- **Service / Action Calls**: `$this->scoring->recordScores()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('notes'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/qualification-criteria`

- **Route Name**: `api.v1.supplier-portal.qualification-criteria.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\QualificationController@criteria`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\QualificationCriterionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `weight`: `$this->weight`
  - `max_score`: `$this->max_score`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QualificationCriterion::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/qualification-criteria`

- **Route Name**: `api.v1.supplier-portal.qualification-criteria.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\QualificationController@storeCriterion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\QualificationCriterionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Z0-9_]+$/', Rule::unique('sp_qualification_criteria', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))->whereNull('deleted_at')]`
    - `name`: `[$presence, 'string', 'max:150']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `weight`: `[$presence, 'numeric', 'gt:0', 'max:1000']`
    - `max_score`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `is_active`: `['sometimes', 'boolean']`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:65000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\QualificationCriterionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `weight`: `$this->weight`
  - `max_score`: `$this->max_score`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QualificationCriterion::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-portal/qualification-criteria/{id}`

- **Route Name**: `api.v1.supplier-portal.qualification-criteria.update`
- **Action**: `Modules\SupplierPortal\Http\Controllers\QualificationController@updateCriterion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\QualificationCriterionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40', 'regex:/^[A-Z0-9_]+$/', Rule::unique('sp_qualification_criteria', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))->whereNull('deleted_at')]`
    - `name`: `[$presence, 'string', 'max:150']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `weight`: `[$presence, 'numeric', 'gt:0', 'max:1000']`
    - `max_score`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `is_active`: `['sometimes', 'boolean']`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:65000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\QualificationCriterionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `weight`: `$this->weight`
  - `max_score`: `$this->max_score`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $criterion`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/rfq-responses`

- **Route Name**: `api.v1.supplier-portal.rfq-responses.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\RfqResponseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(['issued', 'awarded', 'cancelled'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->responses->summaries($request->filled('status') ? (string) $request->query('status') : null)->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierRiskProfile::class`
- **Service / Action Calls**: `$this->responses->summaries()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/rfq-responses/{rfqId}/comparison`

- **Route Name**: `api.v1.supplier-portal.rfq-responses.comparison`
- **Action**: `Modules\SupplierPortal\Http\Controllers\RfqResponseController@comparison`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `rfqId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->responses->comparison($rfq)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierRiskProfile::class`
- **Service / Action Calls**: `$this->responses->comparison()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/risk`

- **Route Name**: `api.v1.supplier-portal.risk.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\RiskController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `min_level`
  - `level`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `level`: `['nullable', Rule::in(RiskLevel::values())]`
  - `min_level`: `['nullable', Rule::in(RiskLevel::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\RiskProfileResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `level`: `$this->level`
  - `score`: `$this->score`
  - `reasons`: `$this->reasons ?? []`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierRiskProfile::class`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/risk/recalculate`

- **Route Name**: `api.v1.supplier-portal.risk.recalculate`
- **Action**: `Modules\SupplierPortal\Http\Controllers\RiskController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['evaluated' => $this->risk->evaluateAll()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SupplierRiskProfile::class`
- **Service / Action Calls**: `$this->risk->evaluateAll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/self-billing/agreements`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.index`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `supplier_id`
  - `fiscal_regime`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::in(AgreementStatus::values())]`
    - `supplier_id`: `['nullable', 'uuid']`
    - `fiscal_regime`: `['nullable', Rule::in(FiscalRegime::values())]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SelfBillingAgreement::class`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/agreements`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.store`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `agreement_number`: `['nullable', 'string', 'max:40', Rule::unique('sp_self_billing_agreements', 'agreement_number')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore !== '' ? $ignore : null)]`
    - `fiscal_regime`: `['required', Rule::in(FiscalRegime::values())]`
    - `document_type`: `['nullable', 'required_if:fiscal_regime,IT', 'prohibited_if:fiscal_regime,CH', Rule::in(['TD01', 'TD20'])]`
    - `source_type`: `['required', Rule::in(SourceType::values())]`
    - `frequency`: `['required', Rule::in(Frequency::values())]`
    - `effective_from`: `['required', 'date_format:Y-m-d']`
    - `effective_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:effective_from']`
    - `series_prefix`: `['required', 'string', 'regex:/^[A-Za-z0-9]{1,8}$/', Rule::unique('sp_self_billing_agreements', 'series_prefix')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore !== '' ? $ignore : null)]`
    - `series_start_number`: `['nullable', 'integer', 'min:1', 'max:999999']`
    - `series_yearly_reset`: `['nullable', 'boolean']`
    - `series_padding`: `['nullable', 'integer', 'min:1', 'max:6']`
    - `currency`: `['required', 'string', 'size:3']`
    - `document_language`: `['nullable', Rule::in(SelfBillingPartyResolver::Languages)]`
    - `supplier_fiscal_regime`: `['nullable', 'regex:/^RF\d{2}$/']`
    - `default_vat_rate`: `['nullable', 'required_if:source_type,SAL', 'numeric', 'min:0', 'max:100']`
    - `default_vat_nature`: `['nullable', 'regex:/^N[1-7](\.[1-9])?$/']`
    - `vat_legal_reference`: `['nullable', 'string', 'max:200']`
    - `payment_terms_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `payment_terms_code`: `['nullable', 'string', 'max:30']`
    - `notes`: `['nullable', 'string', 'max:2000']`
  - **Messaggi Custom**: `series_prefix.regex => __('self_billing.validation.series_prefix')`, `series_prefix.unique => __('self_billing.validation.series_prefix_taken')`, `agreement_number.unique => __('self_billing.validation.agreement_number_taken')`, `document_type.required_if => __('self_billing.validation.document_type_required')`, `document_type.prohibited_if => __('self_billing.validation.document_type_swiss')`, `default_vat_rate.required_if => __('self_billing.validation.default_vat_rate_required')`, `default_vat_nature.regex => __('self_billing.validation.vat_nature')`, `supplier_fiscal_regime.regex => __('self_billing.validation.supplier_fiscal_regime')`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SelfBillingAgreement::class`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->agreements->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/self-billing/agreements/{id}`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.show`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $agreement`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-portal/self-billing/agreements/{id}`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.update`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `agreement_number`: `['nullable', 'string', 'max:40', Rule::unique('sp_self_billing_agreements', 'agreement_number')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore !== '' ? $ignore : null)]`
    - `fiscal_regime`: `['required', Rule::in(FiscalRegime::values())]`
    - `document_type`: `['nullable', 'required_if:fiscal_regime,IT', 'prohibited_if:fiscal_regime,CH', Rule::in(['TD01', 'TD20'])]`
    - `source_type`: `['required', Rule::in(SourceType::values())]`
    - `frequency`: `['required', Rule::in(Frequency::values())]`
    - `effective_from`: `['required', 'date_format:Y-m-d']`
    - `effective_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:effective_from']`
    - `series_prefix`: `['required', 'string', 'regex:/^[A-Za-z0-9]{1,8}$/', Rule::unique('sp_self_billing_agreements', 'series_prefix')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore !== '' ? $ignore : null)]`
    - `series_start_number`: `['nullable', 'integer', 'min:1', 'max:999999']`
    - `series_yearly_reset`: `['nullable', 'boolean']`
    - `series_padding`: `['nullable', 'integer', 'min:1', 'max:6']`
    - `currency`: `['required', 'string', 'size:3']`
    - `document_language`: `['nullable', Rule::in(SelfBillingPartyResolver::Languages)]`
    - `supplier_fiscal_regime`: `['nullable', 'regex:/^RF\d{2}$/']`
    - `default_vat_rate`: `['nullable', 'required_if:source_type,SAL', 'numeric', 'min:0', 'max:100']`
    - `default_vat_nature`: `['nullable', 'regex:/^N[1-7](\.[1-9])?$/']`
    - `vat_legal_reference`: `['nullable', 'string', 'max:200']`
    - `payment_terms_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `payment_terms_code`: `['nullable', 'string', 'max:30']`
    - `notes`: `['nullable', 'string', 'max:2000']`
  - **Messaggi Custom**: `series_prefix.regex => __('self_billing.validation.series_prefix')`, `series_prefix.unique => __('self_billing.validation.series_prefix_taken')`, `agreement_number.unique => __('self_billing.validation.agreement_number_taken')`, `document_type.required_if => __('self_billing.validation.document_type_required')`, `document_type.prohibited_if => __('self_billing.validation.document_type_swiss')`, `default_vat_rate.required_if => __('self_billing.validation.default_vat_rate_required')`, `default_vat_nature.regex => __('self_billing.validation.vat_nature')`, `supplier_fiscal_regime.regex => __('self_billing.validation.supplier_fiscal_regime')`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->agreements->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/supplier-portal/self-billing/agreements/{id}`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.destroy`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Service / Action Calls**: `$this->agreements->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/agreements/{id}/acceptance`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.acceptance`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@acceptance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementAcceptanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signed_on`: `['required', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `reference`: `['required', 'string', 'max:100']`
    - `document`: `['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:' . (int) config('supplier_portal.upload_max_kilobytes')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->agreements->recordAcceptance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/self-billing/agreements/{id}/acceptance-document`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.acceptance-document`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@acceptanceDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $agreement`
- **Service / Action Calls**: `$this->store->disk()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/agreements/{id}/approve`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.approve`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.reject', '*.suspend', '*.terminate') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $agreement`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->agreements->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/self-billing/agreements/{id}/history`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.history`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `event`: `$this->event`
  - `from_status`: `$this->from_status`
  - `to_status`: `$this->to_status`
  - `actor_id`: `$this->actor_id`
  - `actor_type`: `$this->actor_type`
  - `ip`: `$this->ip`
  - `payload`: `$this->payload`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $agreement`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/agreements/{id}/reject`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.reject`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.reject', '*.suspend', '*.terminate') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $agreement`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->agreements->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/agreements/{id}/resume`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.resume`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@resume`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.reject', '*.suspend', '*.terminate') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'govern', $agreement`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->agreements->resume()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/agreements/{id}/submit`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.submit`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.reject', '*.suspend', '*.terminate') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->agreements->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/agreements/{id}/suspend`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.suspend`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.reject', '*.suspend', '*.terminate') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'govern', $agreement`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->agreements->suspend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/agreements/{id}/terminate`

- **Route Name**: `api.v1.supplier-portal.self-billing.agreements.terminate`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController@terminate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.reject', '*.suspend', '*.terminate') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `series`: `['prefix' => $this->series_prefix, 'next_number' => $this->series_next_number, 'year' => $this->series_year, 'yearly_reset' => $this->series_yearly_reset, 'padding' => $this->series_padding]`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `supplier_fiscal_regime`: `$this->supplier_fiscal_regime`
  - `default_vat_rate`: `$this->default_vat_rate`
  - `default_vat_nature`: `$this->default_vat_nature`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `acceptance`: `['is_accepted' => $this->isAccepted(), 'source' => $this->acceptance_source, 'signed_on' => $this->acceptance_signed_on?->toDateString(), 'reference' => $this->acceptance_reference, 'has_document' => $this->acceptance_document_path !== null, 'accepted_at' => $this->accepted_at?->toIso8601String(), 'accepted_ip' => $this->accepted_ip, 'accepted_by' => $this->accepted_by_label]`
  - `created_by`: `$this->created_by`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `status_reason`: `$this->status_reason`
  - `last_period_to`: `$this->last_period_to?->toDateString()`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'govern', $agreement`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->agreements->terminate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/self-billing/runs`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.index`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `agreement_id`
  - `supplier_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\RunListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::in(RunStatus::values())]`
    - `agreement_id`: `['nullable', 'uuid']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `trigger`: `$this->trigger`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `line_count`: `$this->line_count`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `artifacts`: `['has_xml' => $this->xml_path !== null, 'has_pdf' => $this->pdf_path !== null, 'xml_sha256' => $this->xml_sha256, 'pdf_sha256' => $this->pdf_sha256, 'generation_count' => $this->generation_count]`
  - `sdi`: `$this->fiscal_regime === 'IT' ? ['file_name' => $this->sdi_file_name, 'identifier' => $this->sdi_identifier, 'status' => $this->sdi_status, 'sent_at' => $this->sdi_sent_at?->toIso8601String(), 'outcome_at' => $this->sdi_outcome_at?->toIso8601String(), 'error' => $this->sdi_error] : null`
  - `created_by`: `$this->created_by`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `generated_by`: `$this->generated_by`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `issued_by`: `$this->issued_by`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancelled_by`: `$this->cancelled_by`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_kind' => $line->source_kind, 'source_id' => $line->source_id, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'vat_nature' => $line->vat_nature, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SelfBillingRun::class`
- **Eager Loading (`with`/`load`)**: `['agreement', 'supplier']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/runs`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.store`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\RunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['required', 'uuid', $this->tenantOwns('sp_self_billing_agreements')]`
    - `period_from`: `['required', 'date_format:Y-m-d']`
    - `period_to`: `['required', 'date_format:Y-m-d', 'after_or_equal:period_from']`
    - `source_ids`: `['nullable', 'array', 'min:1', 'max:500']`
    - `source_ids.*`: `['uuid', 'distinct']`
    - `generate`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `trigger`: `$this->trigger`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `line_count`: `$this->line_count`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `artifacts`: `['has_xml' => $this->xml_path !== null, 'has_pdf' => $this->pdf_path !== null, 'xml_sha256' => $this->xml_sha256, 'pdf_sha256' => $this->pdf_sha256, 'generation_count' => $this->generation_count]`
  - `sdi`: `$this->fiscal_regime === 'IT' ? ['file_name' => $this->sdi_file_name, 'identifier' => $this->sdi_identifier, 'status' => $this->sdi_status, 'sent_at' => $this->sdi_sent_at?->toIso8601String(), 'outcome_at' => $this->sdi_outcome_at?->toIso8601String(), 'error' => $this->sdi_error] : null`
  - `created_by`: `$this->created_by`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `generated_by`: `$this->generated_by`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `issued_by`: `$this->issued_by`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancelled_by`: `$this->cancelled_by`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_kind' => $line->source_kind, 'source_id' => $line->source_id, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'vat_nature' => $line->vat_nature, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SelfBillingRun::class`
- **Eager Loading (`with`/`load`)**: `['agreement', 'supplier', 'lines']`
- **Service / Action Calls**: `$this->runs->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/runs/preview`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.preview`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\RunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['required', 'uuid', $this->tenantOwns('sp_self_billing_agreements')]`
    - `period_from`: `['required', 'date_format:Y-m-d']`
    - `period_to`: `['required', 'date_format:Y-m-d', 'after_or_equal:period_from']`
    - `source_ids`: `['nullable', 'array', 'min:1', 'max:500']`
    - `source_ids.*`: `['uuid', 'distinct']`
    - `generate`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->runs->preview($agreement, CarbonImmutable::parse((string) $request->validated('period_from')), CarbonImmutable::parse((string) $request->validated('period_to')), $request->validated('source_ids'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SelfBillingRun::class`
- **Service / Action Calls**: `$this->runs->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/self-billing/runs/{id}`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.show`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `trigger`: `$this->trigger`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `line_count`: `$this->line_count`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `artifacts`: `['has_xml' => $this->xml_path !== null, 'has_pdf' => $this->pdf_path !== null, 'xml_sha256' => $this->xml_sha256, 'pdf_sha256' => $this->pdf_sha256, 'generation_count' => $this->generation_count]`
  - `sdi`: `$this->fiscal_regime === 'IT' ? ['file_name' => $this->sdi_file_name, 'identifier' => $this->sdi_identifier, 'status' => $this->sdi_status, 'sent_at' => $this->sdi_sent_at?->toIso8601String(), 'outcome_at' => $this->sdi_outcome_at?->toIso8601String(), 'error' => $this->sdi_error] : null`
  - `created_by`: `$this->created_by`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `generated_by`: `$this->generated_by`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `issued_by`: `$this->issued_by`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancelled_by`: `$this->cancelled_by`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_kind' => $line->source_kind, 'source_id' => $line->source_id, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'vat_nature' => $line->vat_nature, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $run`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/runs/{id}/cancel`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.cancel`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\RunActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.cancel') ? 'required' : 'nullable', 'string', 'max:2000']`
    - `outcome`: `[$this->routeIs('*.sdi-outcome') ? 'required' : 'prohibited', Rule::in([SelfBillingRun::SdiDelivered, SelfBillingRun::SdiAccepted, SelfBillingRun::SdiRejected])]`
    - `message`: `['nullable', 'string', 'max:1000', 'required_if:outcome,' . SelfBillingRun::SdiRejected]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `trigger`: `$this->trigger`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `line_count`: `$this->line_count`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `artifacts`: `['has_xml' => $this->xml_path !== null, 'has_pdf' => $this->pdf_path !== null, 'xml_sha256' => $this->xml_sha256, 'pdf_sha256' => $this->pdf_sha256, 'generation_count' => $this->generation_count]`
  - `sdi`: `$this->fiscal_regime === 'IT' ? ['file_name' => $this->sdi_file_name, 'identifier' => $this->sdi_identifier, 'status' => $this->sdi_status, 'sent_at' => $this->sdi_sent_at?->toIso8601String(), 'outcome_at' => $this->sdi_outcome_at?->toIso8601String(), 'error' => $this->sdi_error] : null`
  - `created_by`: `$this->created_by`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `generated_by`: `$this->generated_by`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `issued_by`: `$this->issued_by`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancelled_by`: `$this->cancelled_by`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_kind' => $line->source_kind, 'source_id' => $line->source_id, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'vat_nature' => $line->vat_nature, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'issue', $run`
- **Eager Loading (`with`/`load`)**: `['agreement', 'supplier', 'lines']`
- **Service / Action Calls**: `$this->runs->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/self-billing/runs/{id}/download/{format}`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.download`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`, `format`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $run`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/runs/{id}/generate`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.generate`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\RunActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.cancel') ? 'required' : 'nullable', 'string', 'max:2000']`
    - `outcome`: `[$this->routeIs('*.sdi-outcome') ? 'required' : 'prohibited', Rule::in([SelfBillingRun::SdiDelivered, SelfBillingRun::SdiAccepted, SelfBillingRun::SdiRejected])]`
    - `message`: `['nullable', 'string', 'max:1000', 'required_if:outcome,' . SelfBillingRun::SdiRejected]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `trigger`: `$this->trigger`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `line_count`: `$this->line_count`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `artifacts`: `['has_xml' => $this->xml_path !== null, 'has_pdf' => $this->pdf_path !== null, 'xml_sha256' => $this->xml_sha256, 'pdf_sha256' => $this->pdf_sha256, 'generation_count' => $this->generation_count]`
  - `sdi`: `$this->fiscal_regime === 'IT' ? ['file_name' => $this->sdi_file_name, 'identifier' => $this->sdi_identifier, 'status' => $this->sdi_status, 'sent_at' => $this->sdi_sent_at?->toIso8601String(), 'outcome_at' => $this->sdi_outcome_at?->toIso8601String(), 'error' => $this->sdi_error] : null`
  - `created_by`: `$this->created_by`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `generated_by`: `$this->generated_by`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `issued_by`: `$this->issued_by`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancelled_by`: `$this->cancelled_by`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_kind' => $line->source_kind, 'source_id' => $line->source_id, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'vat_nature' => $line->vat_nature, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $run`
- **Eager Loading (`with`/`load`)**: `['agreement', 'supplier', 'lines']`
- **Service / Action Calls**: `$this->runs->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/self-billing/runs/{id}/history`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.history`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `event`: `$this->event`
  - `from_status`: `$this->from_status`
  - `to_status`: `$this->to_status`
  - `actor_id`: `$this->actor_id`
  - `actor_type`: `$this->actor_type`
  - `ip`: `$this->ip`
  - `payload`: `$this->payload`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $run`
- **Service / Action Calls**: `$this->runs->history()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/runs/{id}/issue`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.issue`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@issue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\RunActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.cancel') ? 'required' : 'nullable', 'string', 'max:2000']`
    - `outcome`: `[$this->routeIs('*.sdi-outcome') ? 'required' : 'prohibited', Rule::in([SelfBillingRun::SdiDelivered, SelfBillingRun::SdiAccepted, SelfBillingRun::SdiRejected])]`
    - `message`: `['nullable', 'string', 'max:1000', 'required_if:outcome,' . SelfBillingRun::SdiRejected]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `trigger`: `$this->trigger`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `line_count`: `$this->line_count`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `artifacts`: `['has_xml' => $this->xml_path !== null, 'has_pdf' => $this->pdf_path !== null, 'xml_sha256' => $this->xml_sha256, 'pdf_sha256' => $this->pdf_sha256, 'generation_count' => $this->generation_count]`
  - `sdi`: `$this->fiscal_regime === 'IT' ? ['file_name' => $this->sdi_file_name, 'identifier' => $this->sdi_identifier, 'status' => $this->sdi_status, 'sent_at' => $this->sdi_sent_at?->toIso8601String(), 'outcome_at' => $this->sdi_outcome_at?->toIso8601String(), 'error' => $this->sdi_error] : null`
  - `created_by`: `$this->created_by`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `generated_by`: `$this->generated_by`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `issued_by`: `$this->issued_by`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancelled_by`: `$this->cancelled_by`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_kind' => $line->source_kind, 'source_id' => $line->source_id, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'vat_nature' => $line->vat_nature, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'issue', $run`
- **Eager Loading (`with`/`load`)**: `['agreement', 'supplier', 'lines']`
- **Service / Action Calls**: `$this->runs->issue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/runs/{id}/regenerate`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.regenerate`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@regenerate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\RunActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.cancel') ? 'required' : 'nullable', 'string', 'max:2000']`
    - `outcome`: `[$this->routeIs('*.sdi-outcome') ? 'required' : 'prohibited', Rule::in([SelfBillingRun::SdiDelivered, SelfBillingRun::SdiAccepted, SelfBillingRun::SdiRejected])]`
    - `message`: `['nullable', 'string', 'max:1000', 'required_if:outcome,' . SelfBillingRun::SdiRejected]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `trigger`: `$this->trigger`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `line_count`: `$this->line_count`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `artifacts`: `['has_xml' => $this->xml_path !== null, 'has_pdf' => $this->pdf_path !== null, 'xml_sha256' => $this->xml_sha256, 'pdf_sha256' => $this->pdf_sha256, 'generation_count' => $this->generation_count]`
  - `sdi`: `$this->fiscal_regime === 'IT' ? ['file_name' => $this->sdi_file_name, 'identifier' => $this->sdi_identifier, 'status' => $this->sdi_status, 'sent_at' => $this->sdi_sent_at?->toIso8601String(), 'outcome_at' => $this->sdi_outcome_at?->toIso8601String(), 'error' => $this->sdi_error] : null`
  - `created_by`: `$this->created_by`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `generated_by`: `$this->generated_by`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `issued_by`: `$this->issued_by`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancelled_by`: `$this->cancelled_by`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_kind' => $line->source_kind, 'source_id' => $line->source_id, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'vat_nature' => $line->vat_nature, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $run`
- **Eager Loading (`with`/`load`)**: `['agreement', 'supplier', 'lines']`
- **Service / Action Calls**: `$this->runs->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/self-billing/runs/{id}/sdi-outcome`

- **Route Name**: `api.v1.supplier-portal.self-billing.runs.sdi-outcome`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController@sdiOutcome`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\RunActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('*.cancel') ? 'required' : 'nullable', 'string', 'max:2000']`
    - `outcome`: `[$this->routeIs('*.sdi-outcome') ? 'required' : 'prohibited', Rule::in([SelfBillingRun::SdiDelivered, SelfBillingRun::SdiAccepted, SelfBillingRun::SdiRejected])]`
    - `message`: `['nullable', 'string', 'max:1000', 'required_if:outcome,' . SelfBillingRun::SdiRejected]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `status`: `$this->status`
  - `trigger`: `$this->trigger`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `line_count`: `$this->line_count`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `artifacts`: `['has_xml' => $this->xml_path !== null, 'has_pdf' => $this->pdf_path !== null, 'xml_sha256' => $this->xml_sha256, 'pdf_sha256' => $this->pdf_sha256, 'generation_count' => $this->generation_count]`
  - `sdi`: `$this->fiscal_regime === 'IT' ? ['file_name' => $this->sdi_file_name, 'identifier' => $this->sdi_identifier, 'status' => $this->sdi_status, 'sent_at' => $this->sdi_sent_at?->toIso8601String(), 'outcome_at' => $this->sdi_outcome_at?->toIso8601String(), 'error' => $this->sdi_error] : null`
  - `created_by`: `$this->created_by`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `generated_by`: `$this->generated_by`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `issued_by`: `$this->issued_by`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancelled_by`: `$this->cancelled_by`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_kind' => $line->source_kind, 'source_id' => $line->source_id, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'vat_nature' => $line->vat_nature, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'issue', $run`
- **Eager Loading (`with`/`load`)**: `['agreement', 'supplier', 'lines']`
- **Service / Action Calls**: `$this->runs->recordSdiOutcome()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/self-billing/sources`

- **Route Name**: `api.v1.supplier-portal.self-billing.sources.index`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingSourceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\SourceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_id`: `['nullable', 'uuid', 'required_without:supplier_id']`
    - `supplier_id`: `['nullable', 'uuid', 'required_without:agreement_id']`
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $agreements->map(fn(SelfBillingAgreement $agreement): array => ['agreement_id' => (string) $agreement->id, 'agreement_number' => $agreement->agreement_number, 'supplier_id' => (string) $agreement->supplier_id, 'source_type' => $agreement->source_type, 'currency' => $agreement->currency, 'items' => array_map(static fn(SourceItem $item): array => $item->toArray(), $this->runs->unbilled($agreement, $from, $to))])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SelfBillingRun::class`
- **Service / Action Calls**: `$this->runs->unbilled()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/summary`

- **Route Name**: `api.v1.supplier-portal.summary`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SummaryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['onboardings_by_status' => collect(OnboardingStatus::values())->mapWithKeys(static fn(string $status): array => [$status => (int) ($onboardings[$status] ?? 0)]), 'documents_to_review' => SupplierDocumentSubmission::query()->where('tenant_id', $tenantId)->where('status', SupplierDocumentSubmission::Submitted)->count(), 'documents_expiring' => SupplierDocumentSubmission::query()->where('tenant_id', $tenantId)->whereIn('status', [SupplierDocumentSubmission::Accepted, SupplierDocumentSubmission::Expired])->whereNotNull('expires_at')->whereDate('expires_at', '<=', now()->addDays(30)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierOnboarding::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/suppliers/{supplierId}/compliance`

- **Route Name**: `api.v1.supplier-portal.compliance.dossier`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ComplianceController@dossier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `supplierId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ComplianceOverrideResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `scope`: `$this->scope`
  - `reason`: `$this->reason`
  - `granted_by`: `$this->granted_by`
  - `granted_at`: `$this->granted_at->toIso8601String()`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoked_by`: `$this->revoked_by`
  - `revoke_reason`: `$this->revoke_reason`
  - `is_active`: `$this->isActive()`
  - `use_count`: `$this->use_count`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DossierRowResource`
  - `requirement`: `['id' => $requirement->id, 'code' => $requirement->code, 'name' => $requirement->name, 'name_key' => $requirement->name_key, 'description_key' => $requirement->description_key, 'country' => $requirement->country, 'criticality' => $requirement->criticality, 'is_mandatory' => $requirement->is_mandatory, 'requires_expiry' => $requirement->requires_expiry, 'legal_reference' => $requirement->legal_reference, 'issuing_authority' => $requirement->issuing_authority, 'alert_steps' => $requirement->effectiveAlertSteps()]`
  - `status`: `$row['status']`
  - `reason`: `$row['reason']`
  - `is_blocking`: `$row['is_blocking']`
  - `days_to_expiry`: `$row['days_to_expiry']`
  - `override`: `$row['is_blocking'] && $this->override !== null ? (new ComplianceOverrideResource($this->override))->resolve() : null`
  - `document`: `$submission === null ? null : $this->document($submission)`
  - `pending_renewal`: `$pending === null ? null : $this->document($pending)`
  - **Nested Resource `Modules\SupplierPortal\Http\Resources\ComplianceOverrideResource`**:
    - `id`: `$this->id`
    - `supplier_id`: `$this->supplier_id`
    - `scope`: `$this->scope`
    - `reason`: `$this->reason`
    - `granted_by`: `$this->granted_by`
    - `granted_at`: `$this->granted_at->toIso8601String()`
    - `expires_at`: `$this->expires_at->toIso8601String()`
    - `revoked_at`: `$this->revoked_at?->toIso8601String()`
    - `revoked_by`: `$this->revoked_by`
    - `revoke_reason`: `$this->revoke_reason`
    - `is_active`: `$this->isActive()`
    - `use_count`: `$this->use_count`
    - `last_used_at`: `$this->last_used_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DocumentRequirement::class`
- **Service / Action Calls**: `$this->compliance->summary()`, `$this->compliance->countryOf()`, `$this->compliance->dossier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/suppliers/{supplierId}/compliance/requirements/{requirementId}/history`

- **Route Name**: `api.v1.supplier-portal.compliance.history`
- **Action**: `Modules\SupplierPortal\Http\Controllers\ComplianceController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `supplierId`, `requirementId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierDocumentSubmission::class`
- **Service / Action Calls**: `$this->documents->history()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/suppliers/{supplierId}/portal-users`

- **Route Name**: `api.v1.supplier-portal.portal-users.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `supplierId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\PortalUserResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `org_role`: `$this->org_role`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `two_factor_enabled`: `$this->two_factor_enabled`
  - `two_factor_method`: `$this->two_factor_method`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `last_login_at`: `$this->last_login_at?->toIso8601String()`
  - `last_login_ip`: `$this->last_login_ip`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DocumentRequirement::class`
- **Service / Action Calls**: `$this->users->listFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/suppliers/{supplierId}/portal-users`

- **Route Name**: `api.v1.supplier-portal.portal-users.invite`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalUserAdminController@invite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `supplierId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalUserInviteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `email`: `['required', 'string', 'email', 'max:255']`
    - `org_role`: `['required', Rule::in(PortalUserRole::values())]`
    - `locale`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\PortalUserResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `org_role`: `$this->org_role`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `two_factor_enabled`: `$this->two_factor_enabled`
  - `two_factor_method`: `$this->two_factor_method`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `last_login_at`: `$this->last_login_at?->toIso8601String()`
  - `last_login_ip`: `$this->last_login_ip`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'managePortalUsers', SupplierPortalUser::class`
- **Service / Action Calls**: `$this->users->invite()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/suppliers/{supplierId}/risk`

- **Route Name**: `api.v1.supplier-portal.risk.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\RiskController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `supplierId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\SupplierCheckResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `check_type`: `$this->check_type`
  - `result`: `$this->result`
  - `checked_at`: `$this->checked_at?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\RiskProfileResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `level`: `$this->level`
  - `score`: `$this->score`
  - `reasons`: `$this->reasons ?? []`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierRiskProfile::class`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->risk->evaluate()`, `$this->risk->latestChecks()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/vendor-rating/dashboard`

- **Route Name**: `api.v1.supplier-portal.vendor-rating.dashboard`
- **Action**: `Modules\SupplierPortal\Http\Controllers\VendorRatingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\VendorRatingDashboardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:100']`
    - `tier`: `['nullable', Rule::in([...VendorRatingTier::values(), VendorRatingDashboardService::Unrated])]`
    - `min_score`: `['nullable', 'numeric', 'between:0,100']`
    - `max_score`: `['nullable', 'numeric', 'between:0,100']`
    - `sort`: `['nullable', Rule::in(VendorRatingDashboardService::SortFields)]`
    - `direction`: `['nullable', Rule::in(['asc', 'desc'])]`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\VendorRatingDashboardRowResource`
  - `supplier_id`: `$this->id`
  - `supplier_code`: `$this->supplier_code`
  - `supplier_name`: `$this->company_name`
  - `supplier_status`: `$this->status`
  - `qualification_status`: `$this->qualification_status`
  - `rated`: `$tier !== null`
  - `snapshot_id`: `$this->getAttribute('snapshot_id')`
  - `tier`: `$tier`
  - `total_score`: `$this->getAttribute('rating_score') === null ? null : number_format((float) $this->getAttribute('rating_score'), 2, '.', '')`
  - `score_delta`: `$this->getAttribute('rating_delta') === null ? null : number_format((float) $this->getAttribute('rating_delta'), 2, '.', '')`
  - `previous_tier`: `$this->getAttribute('rating_previous_tier')`
  - `blocking_issues`: `is_string($blocking) ? count((array) json_decode($blocking, true)) : (is_array($blocking) ? count($blocking) : 0)`
  - `computed_at`: `$this->getAttribute('rating_computed_at') === null ? null : Carbon::parse((string) $this->getAttribute('rating_computed_at'))->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VendorRatingSnapshot::class`
- **Service / Action Calls**: `$this->dashboard->page()`, `$this->dashboard->distribution()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/vendor-rating/profile`

- **Route Name**: `api.v1.supplier-portal.vendor-rating.profile.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\VendorRatingProfileController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\VendorRatingProfileResource`
  - `id`: `$this->id`
  - `__spread_1__`: `$this->toValueObject()->toArray()`
  - `updated_by`: `$this->updated_by`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VendorRatingSnapshot::class`
- **Service / Action Calls**: `$this->profiles->ensureDefault()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-portal/vendor-rating/profile`

- **Route Name**: `api.v1.supplier-portal.vendor-rating.profile.update`
- **Action**: `Modules\SupplierPortal\Http\Controllers\VendorRatingProfileController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\VendorRatingProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `weights`: `['required', 'array']`
    - `weights.delivery`: `['required', 'numeric', 'between:0,100']`
    - `weights.quality`: `['required', 'numeric', 'between:0,100']`
    - `weights.price`: `['required', 'numeric', 'between:0,100']`
    - `weights.compliance`: `['required', 'numeric', 'between:0,100']`
    - `thresholds`: `['required', 'array']`
    - `thresholds.a`: `['required', 'numeric', 'between:0,100']`
    - `thresholds.b`: `['required', 'numeric', 'between:0,100']`
    - `thresholds.c`: `['required', 'numeric', 'between:0,100']`
    - `window_months`: `['sometimes', 'integer', 'between:1,60']`
  - **Messaggi Custom**: `weights.required => __('vendor_rating.validation.weights_required')`, `weights.*.required => __('vendor_rating.validation.weight_required')`, `weights.*.numeric => __('vendor_rating.validation.weight_numeric')`, `weights.*.between => __('vendor_rating.validation.weight_between')`, `thresholds.required => __('vendor_rating.validation.thresholds_required')`, `thresholds.*.required => __('vendor_rating.validation.threshold_required')`, `thresholds.*.numeric => __('vendor_rating.validation.threshold_numeric')`, `thresholds.*.between => __('vendor_rating.validation.threshold_between')`, `window_months.integer => __('vendor_rating.validation.window_integer')`, `window_months.between => __('vendor_rating.validation.window_between')`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\VendorRatingProfileResource`
  - `id`: `$this->id`
  - `__spread_1__`: `$this->toValueObject()->toArray()`
  - `updated_by`: `$this->updated_by`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageProfile', VendorRatingProfile::class`
- **Service / Action Calls**: `$this->profiles->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/vendor-rating/recalculate`

- **Route Name**: `api.v1.supplier-portal.vendor-rating.recalculate-all`
- **Action**: `Modules\SupplierPortal\Http\Controllers\VendorRatingController@recalculateAll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\VendorRatingRecalculateRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['queued' => $this->requester->forAllSuppliers($this->tenantId())], 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'recalculate', VendorRatingSnapshot::class`
- **Service / Action Calls**: `$this->requester->forAllSuppliers()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/vendor-rating/suppliers/{supplierId}`

- **Route Name**: `api.v1.supplier-portal.vendor-rating.suppliers.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\VendorRatingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `supplierId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\VendorRatingSnapshotResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `trigger`: `$this->trigger`
  - `total_score`: `$this->total_score`
  - `tier`: `$this->tier`
  - `previous_score`: `$this->previous_score`
  - `previous_tier`: `$this->previous_tier`
  - `score_delta`: `$this->score_delta`
  - `is_latest`: `$this->is_latest`
  - `kpis`: `self::kpiList($this->kpis)`
  - `profile`: `$this->weights`
  - `blocking_reasons`: `$this->blocking_reasons ?? []`
  - `computed_at`: `$this->computed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VendorRatingSnapshot::class`
- **Service / Action Calls**: `$this->reader->current()`, `$this->reader->trend()`, `$this->profiles->forTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-portal/vendor-rating/suppliers/{supplierId}/recalculate`

- **Route Name**: `api.v1.supplier-portal.vendor-rating.suppliers.recalculate`
- **Action**: `Modules\SupplierPortal\Http\Controllers\VendorRatingController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `supplierId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\VendorRatingRecalculateRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\VendorRatingSnapshotResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `trigger`: `$this->trigger`
  - `total_score`: `$this->total_score`
  - `tier`: `$this->tier`
  - `previous_score`: `$this->previous_score`
  - `previous_tier`: `$this->previous_tier`
  - `score_delta`: `$this->score_delta`
  - `is_latest`: `$this->is_latest`
  - `kpis`: `self::kpiList($this->kpis)`
  - `profile`: `$this->weights`
  - `blocking_reasons`: `$this->blocking_reasons ?? []`
  - `computed_at`: `$this->computed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'recalculate', VendorRatingSnapshot::class`
- **Service / Action Calls**: `$this->snapshots->capture()`, `$this->ledger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-portal/vendor-rating/suppliers/{supplierId}/snapshots`

- **Route Name**: `api.v1.supplier-portal.vendor-rating.suppliers.snapshots`
- **Action**: `Modules\SupplierPortal\Http\Controllers\VendorRatingController@snapshots`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:supplier_portal`

#### Parametri di Route e Query String
- **Route Params**: `supplierId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\VendorRatingHistoryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `trigger`: `['nullable', Rule::in(VendorRatingTrigger::values())]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\VendorRatingSnapshotResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `trigger`: `$this->trigger`
  - `total_score`: `$this->total_score`
  - `tier`: `$this->tier`
  - `previous_score`: `$this->previous_score`
  - `previous_tier`: `$this->previous_tier`
  - `score_delta`: `$this->score_delta`
  - `is_latest`: `$this->is_latest`
  - `kpis`: `self::kpiList($this->kpis)`
  - `profile`: `$this->weights`
  - `blocking_reasons`: `$this->blocking_reasons ?? []`
  - `computed_at`: `$this->computed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VendorRatingSnapshot::class`
- **Service / Action Calls**: `$this->reader->history()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/activity`

- **Route Name**: `api.v1.supplier-self-service.activity`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalSessionController@activity`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ActivityLogResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `$this->supplier_id`
  - `actor_type`: `(string) $this->actor_type`
  - `actor_id`: `$this->actor_id`
  - `action`: `(string) $this->action`
  - `subject_type`: `$this->subject_type`
  - `subject_id`: `$this->subject_id`
  - `ip_address`: `$this->ip_address`
  - `user_agent`: `$this->user_agent`
  - `diff`: `$this->diff`
  - `created_at`: `$this->created_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/asns`

- **Route Name**: `api.v1.supplier-self-service.asns.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAsnController@index`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `purchase_order_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(AsnStatus::values())]`
  - `purchase_order_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->asns->paginateForSupplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/asns`

- **Route Name**: `api.v1.supplier-self-service.asns.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAsnController@store`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\AsnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purchase_order_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid']`
    - `supplier_ddt_number`: `['required', 'string', 'max:60']`
    - `supplier_ddt_date`: `['nullable', 'date_format:Y-m-d']`
    - `ship_date`: `['required', 'date_format:Y-m-d']`
    - `expected_arrival_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:ship_date']`
    - `carrier_name`: `['nullable', 'string', 'max:150']`
    - `tracking_number`: `['nullable', 'string', 'max:100']`
    - `packages_count`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `gross_weight_kg`: `['nullable', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,3']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.purchase_order_line_id`: `['required', 'uuid']`
    - `lines.*.quantity_shipped`: `['required', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,4']`
    - `lines.*.supplier_lot_number`: `['nullable', 'string', 'max:100']`
    - `lines.*.production_date`: `['nullable', 'date_format:Y-m-d']`
    - `lines.*.lot_expiry_date`: `['nullable', 'date_format:Y-m-d']`
    - `lines.*.notes`: `['nullable', 'string', 'max:1000']`
    - `logistic_units`: `['nullable', 'array', 'max:500']`
    - `logistic_units.*.sscc`: `['required', 'string', 'max:30']`
    - `logistic_units.*.unit_type`: `['required', Rule::in(LogisticUnitType::values())]`
    - `logistic_units.*.gross_weight_kg`: `['nullable', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,3']`
    - `logistic_units.*.lines`: `['nullable', 'array', 'max:200']`
    - `logistic_units.*.lines.*.line_number`: `['required', 'integer', 'min:1']`
    - `logistic_units.*.lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,4']`
  - **Messaggi Custom**: `expected_arrival_date.after_or_equal => (string) __('supplier_orders.validation.arrival_after_ship')`, `lines.*.quantity_shipped.gt => (string) __('supplier_orders.validation.quantity_positive')`, `lines.*.quantity_shipped.decimal => (string) __('supplier_orders.validation.quantity_decimals')`, `logistic_units.*.lines.*.quantity.gt => (string) __('supplier_orders.validation.quantity_positive')`, `lines.required => (string) __('supplier_orders.validation.lines_required')`, `lines.min => (string) __('supplier_orders.validation.lines_required')`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->asns->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/asns/{id}`

- **Route Name**: `api.v1.supplier-self-service.asns.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAsnController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->asns->ownAsn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-self-service/asns/{id}`

- **Route Name**: `api.v1.supplier-self-service.asns.update`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAsnController@update`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\AsnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purchase_order_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid']`
    - `supplier_ddt_number`: `['required', 'string', 'max:60']`
    - `supplier_ddt_date`: `['nullable', 'date_format:Y-m-d']`
    - `ship_date`: `['required', 'date_format:Y-m-d']`
    - `expected_arrival_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:ship_date']`
    - `carrier_name`: `['nullable', 'string', 'max:150']`
    - `tracking_number`: `['nullable', 'string', 'max:100']`
    - `packages_count`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `gross_weight_kg`: `['nullable', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,3']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.purchase_order_line_id`: `['required', 'uuid']`
    - `lines.*.quantity_shipped`: `['required', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,4']`
    - `lines.*.supplier_lot_number`: `['nullable', 'string', 'max:100']`
    - `lines.*.production_date`: `['nullable', 'date_format:Y-m-d']`
    - `lines.*.lot_expiry_date`: `['nullable', 'date_format:Y-m-d']`
    - `lines.*.notes`: `['nullable', 'string', 'max:1000']`
    - `logistic_units`: `['nullable', 'array', 'max:500']`
    - `logistic_units.*.sscc`: `['required', 'string', 'max:30']`
    - `logistic_units.*.unit_type`: `['required', Rule::in(LogisticUnitType::values())]`
    - `logistic_units.*.gross_weight_kg`: `['nullable', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,3']`
    - `logistic_units.*.lines`: `['nullable', 'array', 'max:200']`
    - `logistic_units.*.lines.*.line_number`: `['required', 'integer', 'min:1']`
    - `logistic_units.*.lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,4']`
  - **Messaggi Custom**: `expected_arrival_date.after_or_equal => (string) __('supplier_orders.validation.arrival_after_ship')`, `lines.*.quantity_shipped.gt => (string) __('supplier_orders.validation.quantity_positive')`, `lines.*.quantity_shipped.decimal => (string) __('supplier_orders.validation.quantity_decimals')`, `logistic_units.*.lines.*.quantity.gt => (string) __('supplier_orders.validation.quantity_positive')`, `lines.required => (string) __('supplier_orders.validation.lines_required')`, `lines.min => (string) __('supplier_orders.validation.lines_required')`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->asns->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/asns/{id}/cancel`

- **Route Name**: `api.v1.supplier-self-service.asns.cancel`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAsnController@cancel`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\AsnCancelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->asns->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/asns/{id}/packing-list`

- **Route Name**: `api.v1.supplier-self-service.asns.packing-list`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAsnController@packingList`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->asns->ownAsn()`, `$this->documents->packingList()`, `$this->documents->packingListFileName()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/asns/{id}/sscc-labels`

- **Route Name**: `api.v1.supplier-self-service.asns.sscc-labels`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAsnController@ssccLabels`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `sscc`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->asns->ownAsn()`, `$this->documents->ssccLabels()`, `$this->documents->labelsFileName()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/asns/{id}/submit`

- **Route Name**: `api.v1.supplier-self-service.asns.submit`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAsnController@submit`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\NoPayloadRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\AsnResource`
  - `id`: `$this->id`
  - `asn_number`: `$this->asn_number`
  - `status`: `$this->status->value`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number])`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `supplier_ddt_number`: `$this->supplier_ddt_number`
  - `supplier_ddt_date`: `$this->supplier_ddt_date?->toDateString()`
  - `ship_date`: `$this->ship_date->toDateString()`
  - `expected_arrival_date`: `$this->expected_arrival_date?->toDateString()`
  - `carrier_name`: `$this->carrier_name`
  - `tracking_number`: `$this->tracking_number`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `notes`: `$this->notes`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `receiving_started_at`: `$this->receiving_started_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `last_purchase_receipt_id`: `$this->last_purchase_receipt_id`
  - `can_edit`: `$this->status->isEditable()`
  - `can_submit`: `$this->status === AsnStatus::Draft`
  - `can_cancel`: `in_array($this->status, [AsnStatus::Draft, AsnStatus::Submitted], true)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(AsnLine $line): array => ['id' => (string) $line->id, 'line_number' => (int) $line->line_number, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'item_sku' => $line->item_sku, 'description' => $line->description, 'uom' => $line->uom, 'quantity_shipped' => (string) $line->quantity_shipped, 'quantity_received' => (string) $line->quantity_received, 'supplier_lot_number' => $line->supplier_lot_number, 'production_date' => $line->production_date?->toDateString(), 'lot_expiry_date' => $line->lot_expiry_date?->toDateString(), 'notes' => $line->notes])->values()->all())`
  - `logistic_units`: `$this->whenLoaded('logisticUnits', fn(): array => $this->logisticUnits->map(fn(AsnLogisticUnit $unit): array => ['id' => (string) $unit->id, 'sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type, 'gross_weight_kg' => $unit->gross_weight_kg !== null ? (string) $unit->gross_weight_kg : null, 'lines' => $unit->unitLines->map(fn(AsnLogisticUnitLine $link): array => ['asn_line_id' => (string) $link->asn_line_id, 'line_number' => $this->lineNumberOf((string) $link->asn_line_id), 'quantity' => (string) $link->quantity])->values()->all()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->asns->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/auth/2fa/disable`

- **Route Name**: `api.v1.supplier-self-service.auth.2fa.disable`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAuthController@twoFactorDisable`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalTwoFactorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$method = ['required', Rule::in([PortalTwoFactorService::MethodTotp, PortalTwoFactorService::MethodEmail])];
$code = ['required', 'string', 'regex:/^\s*\d{3}\s?\d{3}\s*$/'];
return match ($this->route()?->getName()) {
    'api.v1.supplier-self-service.auth.2fa.setup' => ['method' => $method],
    'api.v1.supplier-self-service.auth.2fa.enable' => ['method' => $method, 'code' => $code],
    'api.v1.supplier-self-service.auth.2fa.disable' => ['code' => $code],
    default => [],
};`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => $this->auth->profile($user->refresh())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->disable()`, `$this->auth->profile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/auth/2fa/enable`

- **Route Name**: `api.v1.supplier-self-service.auth.2fa.enable`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAuthController@twoFactorEnable`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalTwoFactorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$method = ['required', Rule::in([PortalTwoFactorService::MethodTotp, PortalTwoFactorService::MethodEmail])];
$code = ['required', 'string', 'regex:/^\s*\d{3}\s?\d{3}\s*$/'];
return match ($this->route()?->getName()) {
    'api.v1.supplier-self-service.auth.2fa.setup' => ['method' => $method],
    'api.v1.supplier-self-service.auth.2fa.enable' => ['method' => $method, 'code' => $code],
    'api.v1.supplier-self-service.auth.2fa.disable' => ['code' => $code],
    default => [],
};`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => $this->auth->profile($user->refresh())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->enable()`, `$this->auth->profile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/auth/2fa/send-code`

- **Route Name**: `api.v1.supplier-self-service.auth.2fa.send-code`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAuthController@twoFactorSendCode`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['sent' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->sendDisableCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/auth/2fa/setup`

- **Route Name**: `api.v1.supplier-self-service.auth.2fa.setup`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAuthController@twoFactorSetup`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalTwoFactorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$method = ['required', Rule::in([PortalTwoFactorService::MethodTotp, PortalTwoFactorService::MethodEmail])];
$code = ['required', 'string', 'regex:/^\s*\d{3}\s?\d{3}\s*$/'];
return match ($this->route()?->getName()) {
    'api.v1.supplier-self-service.auth.2fa.setup' => ['method' => $method],
    'api.v1.supplier-self-service.auth.2fa.enable' => ['method' => $method, 'code' => $code],
    'api.v1.supplier-self-service.auth.2fa.disable' => ['code' => $code],
    default => [],
};`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => $this->twoFactor->begin($this->portalUser($request), (string) $request->validated('method'), $request->ip())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->begin()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/auth/exchange`

- **Route Name**: `api.v1.supplier-self-service.auth.exchange`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalSessionController@exchange`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\MagicLinkRedeemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `token`: `['required', 'string', 'min:32', 'max:128']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => $this->links->redeem((string) $request->validated('token'), $request)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->links->redeem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/auth/login-request`

- **Route Name**: `api.v1.supplier-self-service.auth.login-request`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAuthController@loginRequest`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalLoginRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `email`: `['required', 'string', 'email', 'max:255']`
    - `tenant_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => ['status' => 'CODE_SENT_IF_ACCOUNT_EXISTS', 'expires_in_seconds' => (int) config('supplier_qualification.login.code_ttl_minutes') * 60]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->auth->requestLogin()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/auth/logout`

- **Route Name**: `api.v1.supplier-self-service.auth.logout`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAuthController@logout`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['logged_out' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->auth->logout()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/auth/second-factor`

- **Route Name**: `api.v1.supplier-self-service.auth.second-factor`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAuthController@secondFactor`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalSecondFactorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `second_factor_token`: `['required', 'string', 'size:64']`
    - `code`: `['required', 'string', 'regex:/^\s*\d{3}\s?\d{3}\s*$/']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => $this->auth->verifySecondFactor((string) $request->validated('second_factor_token'), (string) $request->validated('code'), $request->ip(), $request->userAgent())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->auth->verifySecondFactor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/auth/session`

- **Route Name**: `api.v1.supplier-self-service.auth.session`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAuthController@session`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => ['auth_method' => $session === null ? 'token' : 'session', 'user' => $user === null ? null : $this->auth->profile($user), 'supplier' => ['id' => (string) $supplier->id, 'company_name' => (string) $supplier->company_name, 'tenant_id' => (string) $supplier->tenant_id], 'session' => $session === null ? null : ['expires_at' => $session->expires_at->toIso8601String(), 'two_factor_verified' => $session->two_factor_verified]]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->auth->profile()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/auth/verify`

- **Route Name**: `api.v1.supplier-self-service.auth.verify`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalAuthController@verify`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalVerifyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `email`: `['nullable', 'required_without:token', 'string', 'email', 'max:255']`
    - `code`: `['nullable', 'required_without:token', 'string', 'regex:/^\s*\d{3}\s?\d{3}\s*$/']`
    - `token`: `['nullable', 'required_without:code', 'string', 'size:64']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->auth->verifyLink()`, `$this->auth->verifyCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/bank-changes`

- **Route Name**: `api.v1.supplier-self-service.bank-changes.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@bankChanges`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => BankChangeRequest::query()->where('supplier_id', $supplier->id)->orderByDesc('created_at')->get()->map(static fn(BankChangeRequest $change): array => ['id' => (string) $change->id, 'status' => (string) $change->status, 'account_holder' => (string) $change->account_holder, 'iban_masked' => substr((string) $change->iban, 0, 4) . str_repeat('*', max(0, strlen((string) $change->iban) - 8)) . substr((string) $change->iban, -4), 'created_at' => $change->created_at?->toIso8601String(), 'rejection_reason' => $change->status === BankChangeRequest::Rejected ? $change->rejection_reason : null])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/bank-changes`

- **Route Name**: `api.v1.supplier-self-service.bank-changes.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@requestBankChange`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\BankChangeSubmitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$this->attributes->has('portalSupplier') ? 'prohibited' : 'required', 'uuid', $this->tenantOwns('suppliers')]`
    - `account_holder`: `['required', 'string', 'max:150']`
    - `iban`: `['required', 'string', 'max:42', new ValidIban()]`
    - `bic`: `['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/']`
    - `bank_name`: `['nullable', 'string', 'max:150']`
    - `reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 422)
- **Inline Response**: `response()->json(['data' => ['id' => (string) $change->id, 'status' => (string) $change->status, 'account_holder' => (string) $change->account_holder, 'created_at' => $change->created_at?->toIso8601String()]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bankChanges->request()`, `$this->self->onboardingOf()`, `$this->activity->supplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($onboarding !== null)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/change-proposals`

- **Route Name**: `api.v1.supplier-self-service.change-proposals.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalChangeProposalController@index`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `purchase_order_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(ProposalStatus::values())]`
  - `purchase_order_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource`
  - `id`: `$this->id`
  - `status`: `$this->status->value`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number, 'status' => (string) $this->purchaseOrder?->status, 'currency' => (string) $this->purchaseOrder?->currency])`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `header_note`: `$this->header_note`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `original_total_net`: `(string) $this->original_total_net`
  - `proposed_total_net`: `(string) $this->proposed_total_net`
  - `total_variance_percent`: `ProposalVariance::percent((string) $this->original_total_net, (string) $this->proposed_total_net)`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_reason`: `$this->decision_reason`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`
  - `confirmation_id`: `$this->confirmation_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OrderChangeProposalLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'line_number' => (int) $line->line_number, 'description' => $line->description, 'uom' => $line->uom, 'original' => ['quantity' => (string) $line->original_quantity, 'unit_price' => (string) $line->original_unit_price, 'delivery_date' => $line->original_delivery_date?->toDateString()], 'proposed' => ['quantity' => $line->proposed_quantity !== null ? (string) $line->proposed_quantity : null, 'unit_price' => $line->proposed_unit_price !== null ? (string) $line->proposed_unit_price : null, 'delivery_date' => $line->proposed_delivery_date?->toDateString()], 'variance' => ['quantity_percent' => $line->quantity_variance_percent !== null ? (string) $line->quantity_variance_percent : null, 'price_percent' => $line->price_variance_percent !== null ? (string) $line->price_variance_percent : null, 'delivery_days' => $line->delivery_variance_days], 'note' => $line->note])->values()->all())`
  - `can_withdraw`: `$this->status->isOpen()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->paginateForSupplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/change-proposals/{id}`

- **Route Name**: `api.v1.supplier-self-service.change-proposals.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalChangeProposalController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource`
  - `id`: `$this->id`
  - `status`: `$this->status->value`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number, 'status' => (string) $this->purchaseOrder?->status, 'currency' => (string) $this->purchaseOrder?->currency])`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `header_note`: `$this->header_note`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `original_total_net`: `(string) $this->original_total_net`
  - `proposed_total_net`: `(string) $this->proposed_total_net`
  - `total_variance_percent`: `ProposalVariance::percent((string) $this->original_total_net, (string) $this->proposed_total_net)`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_reason`: `$this->decision_reason`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`
  - `confirmation_id`: `$this->confirmation_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OrderChangeProposalLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'line_number' => (int) $line->line_number, 'description' => $line->description, 'uom' => $line->uom, 'original' => ['quantity' => (string) $line->original_quantity, 'unit_price' => (string) $line->original_unit_price, 'delivery_date' => $line->original_delivery_date?->toDateString()], 'proposed' => ['quantity' => $line->proposed_quantity !== null ? (string) $line->proposed_quantity : null, 'unit_price' => $line->proposed_unit_price !== null ? (string) $line->proposed_unit_price : null, 'delivery_date' => $line->proposed_delivery_date?->toDateString()], 'variance' => ['quantity_percent' => $line->quantity_variance_percent !== null ? (string) $line->quantity_variance_percent : null, 'price_percent' => $line->price_variance_percent !== null ? (string) $line->price_variance_percent : null, 'delivery_days' => $line->delivery_variance_days], 'note' => $line->note])->values()->all())`
  - `can_withdraw`: `$this->status->isOpen()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->ownProposal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/change-proposals/{id}/withdraw`

- **Route Name**: `api.v1.supplier-self-service.change-proposals.withdraw`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalChangeProposalController@withdraw`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\NoPayloadRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource`
  - `id`: `$this->id`
  - `status`: `$this->status->value`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number, 'status' => (string) $this->purchaseOrder?->status, 'currency' => (string) $this->purchaseOrder?->currency])`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `header_note`: `$this->header_note`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `original_total_net`: `(string) $this->original_total_net`
  - `proposed_total_net`: `(string) $this->proposed_total_net`
  - `total_variance_percent`: `ProposalVariance::percent((string) $this->original_total_net, (string) $this->proposed_total_net)`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_reason`: `$this->decision_reason`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`
  - `confirmation_id`: `$this->confirmation_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OrderChangeProposalLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'line_number' => (int) $line->line_number, 'description' => $line->description, 'uom' => $line->uom, 'original' => ['quantity' => (string) $line->original_quantity, 'unit_price' => (string) $line->original_unit_price, 'delivery_date' => $line->original_delivery_date?->toDateString()], 'proposed' => ['quantity' => $line->proposed_quantity !== null ? (string) $line->proposed_quantity : null, 'unit_price' => $line->proposed_unit_price !== null ? (string) $line->proposed_unit_price : null, 'delivery_date' => $line->proposed_delivery_date?->toDateString()], 'variance' => ['quantity_percent' => $line->quantity_variance_percent !== null ? (string) $line->quantity_variance_percent : null, 'price_percent' => $line->price_variance_percent !== null ? (string) $line->price_variance_percent : null, 'delivery_days' => $line->delivery_variance_days], 'note' => $line->note])->values()->all())`
  - `can_withdraw`: `$this->status->isOpen()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->withdraw()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/compliance`

- **Route Name**: `api.v1.supplier-self-service.compliance`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalSessionController@compliance`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $this->compliance->matrix($this->supplier($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compliance->matrix()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/dashboard`

- **Route Name**: `api.v1.supplier-self-service.dashboard`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalSessionController@dashboard`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $this->dashboard->summary($this->supplier($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dashboard->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/documents`

- **Route Name**: `api.v1.supplier-self-service.documents.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@uploadDocument`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `requirement_id`: `['required', 'uuid', $this->tenantOwns('sp_document_requirements')]`
    - `reference`: `['nullable', 'string', 'max:100']`
    - `issued_at`: `['nullable', 'date_format:Y-m-d']`
    - `expires_at`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:issued_at']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `file`: `['required', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:' . (int) config('supplier_portal.upload_max_kilobytes')]`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'requirement'`
- **Service / Action Calls**: `$this->documents->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$onboarding->statusEnum()->acceptsSupplierInput() && $onboarding->statusEnum() !== OnboardingStatus::Approved)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/dossier`

- **Route Name**: `api.v1.supplier-self-service.dossier.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalDossierController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DossierRowResource`
  - `requirement`: `['id' => $requirement->id, 'code' => $requirement->code, 'name' => $requirement->name, 'name_key' => $requirement->name_key, 'description_key' => $requirement->description_key, 'country' => $requirement->country, 'criticality' => $requirement->criticality, 'is_mandatory' => $requirement->is_mandatory, 'requires_expiry' => $requirement->requires_expiry, 'legal_reference' => $requirement->legal_reference, 'issuing_authority' => $requirement->issuing_authority, 'alert_steps' => $requirement->effectiveAlertSteps()]`
  - `status`: `$row['status']`
  - `reason`: `$row['reason']`
  - `is_blocking`: `$row['is_blocking']`
  - `days_to_expiry`: `$row['days_to_expiry']`
  - `override`: `$row['is_blocking'] && $this->override !== null ? (new ComplianceOverrideResource($this->override))->resolve() : null`
  - `document`: `$submission === null ? null : $this->document($submission)`
  - `pending_renewal`: `$pending === null ? null : $this->document($pending)`
  - **Nested Resource `Modules\SupplierPortal\Http\Resources\ComplianceOverrideResource`**:
    - `id`: `$this->id`
    - `supplier_id`: `$this->supplier_id`
    - `scope`: `$this->scope`
    - `reason`: `$this->reason`
    - `granted_by`: `$this->granted_by`
    - `granted_at`: `$this->granted_at->toIso8601String()`
    - `expires_at`: `$this->expires_at->toIso8601String()`
    - `revoked_at`: `$this->revoked_at?->toIso8601String()`
    - `revoked_by`: `$this->revoked_by`
    - `revoke_reason`: `$this->revoke_reason`
    - `is_active`: `$this->isActive()`
    - `use_count`: `$this->use_count`
    - `last_used_at`: `$this->last_used_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compliance->summary()`, `$this->compliance->dossier()`, `$this->compliance->countryOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/dossier/documents/{id}/file`

- **Route Name**: `api.v1.supplier-self-service.dossier.file`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalDossierController@file`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/dossier/requirements/{requirementId}/history`

- **Route Name**: `api.v1.supplier-self-service.dossier.history`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalDossierController@history`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `requirementId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->history()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/invoices`

- **Route Name**: `api.v1.supplier-self-service.invoices.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@invoices`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $this->self->invoices($this->supplier($request))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->self->invoices()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/invoices`

- **Route Name**: `api.v1.supplier-self-service.invoices.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalInvoiceController@store`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('supplier_portal.upload_max_kilobytes'), 'mimes:pdf,xml']`
    - `invoice_number`: `['required', 'string', 'max:50']`
    - `date`: `['required', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `due_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:date']`
    - `total_net`: `['nullable', 'numeric', 'min:0']`
    - `total_tax`: `['nullable', 'numeric', 'min:0']`
    - `total_amount`: `['required', 'numeric', 'gt:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `purchase_order_id`: `['nullable', 'uuid']`
    - `asn_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 422)
- **Inline Response**: `response()->json(['data' => $this->invoices->detail($supplier, (string) $invoice->id)], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->invoices->submit()`, `$this->activity->supplier()`, `$this->invoices->detail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/invoices/{id}`

- **Route Name**: `api.v1.supplier-self-service.invoices.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalInvoiceController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $this->invoices->detail($this->supplier($request), $id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->invoices->detail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/logout`

- **Route Name**: `api.v1.supplier-self-service.logout`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalSessionController@logout`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['logged_out' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->links->logout()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/me`

- **Route Name**: `api.v1.supplier-self-service.me`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@me`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `onboarding_id`: `$this->onboarding_id`
  - `requirement_id`: `$this->requirement_id`
  - `requirement_code`: `$this->whenLoaded('requirement', fn() => $this->requirement?->code)`
  - `requirement_name`: `$this->whenLoaded('requirement', fn() => $this->requirement?->name)`
  - `is_mandatory`: `$this->whenLoaded('requirement', fn() => (bool) $this->requirement?->is_mandatory)`
  - `status`: `$this->status`
  - `verification_status`: `$this->verificationStatus()->value`
  - `criticality`: `$this->whenLoaded('requirement', fn() => $this->requirement?->criticality)`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `days_to_expiry`: `$daysLeft`
  - `is_expired`: `$this->isExpired()`
  - `has_file`: `$this->file_path !== null`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `file_size`: `$this->file_size`
  - `submitted_via`: `$this->submitted_via`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `reviewer_notes`: `$this->reviewer_notes`
  - `expired_at`: `$this->expired_at?->toIso8601String()`
  - `superseded_by_id`: `$this->superseded_by_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->self->onboardingOf()`, `$this->documents->requirementsForSupplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/org/users`

- **Route Name**: `api.v1.supplier-self-service.org.users.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@index`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\PortalUserResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `org_role`: `$this->org_role`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `two_factor_enabled`: `$this->two_factor_enabled`
  - `two_factor_method`: `$this->two_factor_method`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `last_login_at`: `$this->last_login_at?->toIso8601String()`
  - `last_login_ip`: `$this->last_login_ip`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->listFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/org/users`

- **Route Name**: `api.v1.supplier-self-service.org.users.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@store`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalUserInviteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `email`: `['required', 'string', 'email', 'max:255']`
    - `org_role`: `['required', Rule::in(PortalUserRole::values())]`
    - `locale`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\PortalUserResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `org_role`: `$this->org_role`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `two_factor_enabled`: `$this->two_factor_enabled`
  - `two_factor_method`: `$this->two_factor_method`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `last_login_at`: `$this->last_login_at?->toIso8601String()`
  - `last_login_ip`: `$this->last_login_ip`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->invite()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/supplier-self-service/org/users/{id}`

- **Route Name**: `api.v1.supplier-self-service.org.users.update`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@update`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalUserUpdateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:150']`
    - `org_role`: `['sometimes', Rule::in(PortalUserRole::values())]`
    - `locale`: `['sometimes', 'nullable', Rule::in(['it', 'de', 'fr', 'en'])]`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\PortalUserResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `org_role`: `$this->org_role`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `two_factor_enabled`: `$this->two_factor_enabled`
  - `two_factor_method`: `$this->two_factor_method`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `last_login_at`: `$this->last_login_at?->toIso8601String()`
  - `last_login_ip`: `$this->last_login_ip`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/org/users/{id}/reactivate`

- **Route Name**: `api.v1.supplier-self-service.org.users.reactivate`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@reactivate`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\PortalUserResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `org_role`: `$this->org_role`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `two_factor_enabled`: `$this->two_factor_enabled`
  - `two_factor_method`: `$this->two_factor_method`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `last_login_at`: `$this->last_login_at?->toIso8601String()`
  - `last_login_ip`: `$this->last_login_ip`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->reactivate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/org/users/{id}/suspend`

- **Route Name**: `api.v1.supplier-self-service.org.users.suspend`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalOrgUserController@suspend`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\PortalUserResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `org_role`: `$this->org_role`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `two_factor_enabled`: `$this->two_factor_enabled`
  - `two_factor_method`: `$this->two_factor_method`
  - `invited_at`: `$this->invited_at?->toIso8601String()`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `last_login_at`: `$this->last_login_at?->toIso8601String()`
  - `last_login_ip`: `$this->last_login_ip`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->users->suspend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/profile`

- **Route Name**: `api.v1.supplier-self-service.profile`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalSessionController@profile`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $this->profile->current($this->supplier($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->profile->current()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/profile-changes`

- **Route Name**: `api.v1.supplier-self-service.profile-changes.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalSessionController@profileChanges`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ProfileChangeResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `status`: `(string) $this->status`
  - `current_values`: `$this->current_values`
  - `requested_values`: `$this->requested_values`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/profile-changes`

- **Route Name**: `api.v1.supplier-self-service.profile-changes.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalSessionController@requestProfileChange`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\ProfileChangeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `company_name`: `['nullable', 'string', 'max:190']`
    - `email`: `['nullable', 'email', 'max:190']`
    - `phone`: `['nullable', 'string', 'max:40']`
    - `pec`: `['nullable', 'email', 'max:190']`
    - `sdi_code`: `['nullable', 'string', 'max:7']`
    - `reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\ProfileChangeResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `status`: `(string) $this->status`
  - `current_values`: `$this->current_values`
  - `requested_values`: `$this->requested_values`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->profile->request()`, `$this->activity->supplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/purchase-orders`

- **Route Name**: `api.v1.supplier-self-service.purchase-orders.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@purchaseOrders`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $this->self->purchaseOrders($this->supplier($request))->map(static fn($order): array => ['id' => (string) $order->id, 'order_number' => (string) $order->order_number, 'status' => (string) $order->status, 'date' => $order->date?->toDateString(), 'expected_delivery_date' => $order->expected_delivery_date?->toDateString(), 'currency' => (string) $order->currency, 'total_net' => $order->total_net, 'total_gross' => $order->total_gross])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->self->purchaseOrders()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/purchase-orders/{id}`

- **Route Name**: `api.v1.supplier-self-service.purchase-orders.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@purchaseOrder`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => ['id' => (string) $order->id, 'order_number' => (string) $order->order_number, 'status' => (string) $order->status, 'date' => $order->date?->toDateString(), 'expected_delivery_date' => $order->expected_delivery_date?->toDateString(), 'currency' => (string) $order->currency, 'total_net' => $order->total_net, 'total_tax' => $order->total_tax, 'total_gross' => $order->total_gross, 'payment_terms_code' => $order->payment_terms_code, 'supplier_confirmation_number' => $order->supplier_confirmation_number, 'lines' => $this->self->orderLines($order)->map(static fn(PurchaseOrderLine $line)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->self->purchaseOrder()`, `$this->self->orderLines()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/purchase-orders/{id}/attachments`

- **Route Name**: `api.v1.supplier-self-service.purchase-orders.attachments.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalOrderWorkspaceController@attachments`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderAttachmentShareResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_order_line_id`: `$this->purchase_order_line_id`
  - `kind`: `$this->kind`
  - `title`: `$this->title`
  - `file_name`: `$this->attachment?->original_name`
  - `mime_type`: `$this->attachment?->mime_type`
  - `size`: `$this->attachment?->size`
  - `attachment_id`: `$this->when(!$request->attributes->has('portalSupplier'), $this->attachment_id)`
  - `shared_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attachments->listForSupplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/purchase-orders/{id}/attachments/{shareId}/download`

- **Route Name**: `api.v1.supplier-self-service.purchase-orders.attachments.download`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalOrderWorkspaceController@download`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`, `shareId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attachments->download()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/purchase-orders/{id}/change-proposals`

- **Route Name**: `api.v1.supplier-self-service.purchase-orders.change-proposals.store`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalChangeProposalController@store`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\ChangeProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `header_note`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.purchase_order_line_id`: `['required', 'uuid', 'distinct']`
    - `lines.*.quantity`: `['nullable', 'numeric', 'gt:0', 'max:999999999', 'decimal:0,4']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0', 'max:999999999', 'decimal:0,4']`
    - `lines.*.delivery_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:' . now()->toDateString()]`
    - `lines.*.note`: `['nullable', 'string', 'max:1000']`
  - **Messaggi Custom**: `lines.*.quantity.gt => (string) __('supplier_orders.validation.quantity_positive')`, `lines.*.quantity.decimal => (string) __('supplier_orders.validation.quantity_decimals')`, `lines.*.unit_price.min => (string) __('supplier_orders.validation.price_not_negative')`, `lines.*.unit_price.decimal => (string) __('supplier_orders.validation.price_decimals')`, `lines.*.delivery_date.after_or_equal => (string) __('supplier_orders.validation.date_not_past')`, `lines.*.delivery_date.date_format => (string) __('supplier_orders.validation.date_format')`, `lines.required => (string) __('supplier_orders.validation.lines_required')`, `lines.min => (string) __('supplier_orders.validation.lines_required')`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource`
  - `id`: `$this->id`
  - `status`: `$this->status->value`
  - `purchase_order`: `$this->whenLoaded('purchaseOrder', fn(): array => ['id' => (string) $this->purchase_order_id, 'order_number' => (string) $this->purchaseOrder?->order_number, 'status' => (string) $this->purchaseOrder?->status, 'currency' => (string) $this->purchaseOrder?->currency])`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('supplier', fn() => $this->supplier?->company_name)`
  - `header_note`: `$this->header_note`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `original_total_net`: `(string) $this->original_total_net`
  - `proposed_total_net`: `(string) $this->proposed_total_net`
  - `total_variance_percent`: `ProposalVariance::percent((string) $this->original_total_net, (string) $this->proposed_total_net)`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_reason`: `$this->decision_reason`
  - `withdrawn_at`: `$this->withdrawn_at?->toIso8601String()`
  - `confirmation_id`: `$this->confirmation_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(OrderChangeProposalLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'line_number' => (int) $line->line_number, 'description' => $line->description, 'uom' => $line->uom, 'original' => ['quantity' => (string) $line->original_quantity, 'unit_price' => (string) $line->original_unit_price, 'delivery_date' => $line->original_delivery_date?->toDateString()], 'proposed' => ['quantity' => $line->proposed_quantity !== null ? (string) $line->proposed_quantity : null, 'unit_price' => $line->proposed_unit_price !== null ? (string) $line->proposed_unit_price : null, 'delivery_date' => $line->proposed_delivery_date?->toDateString()], 'variance' => ['quantity_percent' => $line->quantity_variance_percent !== null ? (string) $line->quantity_variance_percent : null, 'price_percent' => $line->price_variance_percent !== null ? (string) $line->price_variance_percent : null, 'delivery_days' => $line->delivery_variance_days], 'note' => $line->note])->values()->all())`
  - `can_withdraw`: `$this->status->isOpen()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'purchaseOrder'`
- **Service / Action Calls**: `$this->proposals->propose()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/purchase-orders/{id}/confirm`

- **Route Name**: `api.v1.supplier-self-service.purchase-orders.confirm`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalOrderWorkspaceController@confirm`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\ConfirmOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `confirmation_number`: `['nullable', 'string', 'max:80']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderWorkspaceResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->confirmations->confirm()`, `$this->workspaces->workspace()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/purchase-orders/{id}/workspace`

- **Route Name**: `api.v1.supplier-self-service.purchase-orders.workspace`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalOrderWorkspaceController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\OrderWorkspaceResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workspaces->workspace()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/registration`

- **Route Name**: `api.v1.supplier-self-service.registration`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@register`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\RegistrationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_name`: `['required', 'string', 'max:255']`
    - `country`: `['required', 'string', 'size:2', 'in:IT,CH']`
    - `vat_number`: `['required', 'string', 'max:50']`
    - `tax_code`: `['nullable', 'string', 'max:50']`
    - `address_line`: `['required', 'string', 'max:255']`
    - `postal_code`: `['required', 'string', 'max:20']`
    - `city`: `['required', 'string', 'max:120']`
    - `contact_name`: `['required', 'string', 'max:150']`
    - `contact_email`: `['required', 'email', 'max:255']`
    - `contact_phone`: `['nullable', 'string', 'max:40']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => ['status' => (string) $updated->status, 'country' => (string) $updated->country]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->onboardings->submitRegistration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/rfqs`

- **Route Name**: `api.v1.supplier-self-service.rfqs.index`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@rfqs`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $this->self->rfqs($this->supplier($request))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->self->rfqs()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/rfqs/{id}`

- **Route Name**: `api.v1.supplier-self-service.rfqs.show`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@rfq`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $this->self->rfq($this->supplier($request), $id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->self->rfq()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/rfqs/{id}/attachments`

- **Route Name**: `api.v1.supplier-self-service.rfqs.attachments`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalRfqController@attachments`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $this->bids->attachments($this->supplier($request), $id)->map(static fn(RfqAttachment $attachment): array => ['id' => (string) $attachment->id, 'file_name' => (string) $attachment->file_name, 'mime_type' => (string) $attachment->mime_type, 'size_bytes' => (int) $attachment->file_size_bytes])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bids->attachments()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/rfqs/{id}/attachments/{attachmentId}/download`

- **Route Name**: `api.v1.supplier-self-service.rfqs.attachments.download`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalRfqController@download`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`, `attachmentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bids->attachment()`, `$this->activity->supplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/rfqs/{id}/bid`

- **Route Name**: `api.v1.supplier-self-service.rfqs.bid`
- **Action**: `Modules\SupplierPortal\Http\Controllers\PortalRfqController@bid`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalBidRequest`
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
    - `exchange_rate_to_rfq`: `['nullable', 'numeric', 'gt:0']`
    - `payment_terms_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `incoterms`: `['nullable', 'string', 'max:16']`
    - `shipping_cost`: `['nullable', 'numeric', 'min:0']`
    - `customs_duty_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `insurance_cost`: `['nullable', 'numeric', 'min:0']`
    - `other_landed_charges`: `['nullable', 'numeric', 'min:0']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:today']`
    - `general_notes`: `['nullable', 'string', 'max:4000']`
    - `quote_attachment`: `['nullable', 'file', 'max:' . (int) config('supplier_portal.upload_max_kilobytes'), 'mimes:pdf,doc,docx,xls,xlsx,png,jpg,jpeg']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.rfq_line_id`: `['required', 'uuid']`
    - `lines.*.is_no_bid`: `['nullable', 'boolean']`
    - `lines.*.quoted_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `lines.*.minimum_order_quantity`: `['nullable', 'numeric', 'gt:0']`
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
- **Service / Action Calls**: `$this->bids->submit()`, `$this->activity->supplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/rfqs/{id}/decline`

- **Route Name**: `api.v1.supplier-self-service.rfqs.decline`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@decline`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['declined' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->self->decline()`, `$this->activity->supplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/rfqs/{id}/quote`

- **Route Name**: `api.v1.supplier-self-service.rfqs.quote`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@submitQuote`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\Http\Requests\PortalQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quote_reference`: `['nullable', 'string', 'max:100']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:today']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:730']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.rfq_line_id`: `['required', 'uuid', 'distinct']`
    - `lines.*.unit_price`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `lines.*.quantity`: `['nullable', 'numeric', 'gt:0', 'max:999999999']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.lead_time_days`: `['nullable', 'integer', 'min:0', 'max:730']`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `response()->json(['data' => $quote], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->self->submitQuote()`, `$this->activity->supplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/self-billing/agreements`

- **Route Name**: `api.v1.supplier-self-service.self-billing.agreements.index`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@agreements`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\PortalAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `numbering_prefix`: `$this->series_prefix`
  - `is_accepted`: `$this->isAccepted()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `acceptance_signed_on`: `$this->acceptance_signed_on?->toDateString()`
  - `acceptance_reference`: `$this->acceptance_reference`
  - `can_accept`: `$this->accepted_at === null && in_array($this->status, ['PENDING_APPROVAL', 'ACTIVE', 'SUSPENDED'], true)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/self-billing/agreements/{id}`

- **Route Name**: `api.v1.supplier-self-service.self-billing.agreements.show`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@agreement`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\PortalAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `numbering_prefix`: `$this->series_prefix`
  - `is_accepted`: `$this->isAccepted()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `acceptance_signed_on`: `$this->acceptance_signed_on?->toDateString()`
  - `acceptance_reference`: `$this->acceptance_reference`
  - `can_accept`: `$this->accepted_at === null && in_array($this->status, ['PENDING_APPROVAL', 'ACTIVE', 'SUSPENDED'], true)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/self-billing/agreements/{id}/accept`

- **Route Name**: `api.v1.supplier-self-service.self-billing.agreements.accept`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@accept`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierPortal\SelfBilling\Http\Requests\PortalAcceptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `accepted`: `['required', 'accepted']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\PortalAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `status`: `$this->status`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `source_type`: `$this->source_type`
  - `frequency`: `$this->frequency`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `numbering_prefix`: `$this->series_prefix`
  - `is_accepted`: `$this->isAccepted()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `acceptance_signed_on`: `$this->acceptance_signed_on?->toDateString()`
  - `acceptance_reference`: `$this->acceptance_reference`
  - `can_accept`: `$this->accepted_at === null && in_array($this->status, ['PENDING_APPROVAL', 'ACTIVE', 'SUSPENDED'], true)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->agreements->acceptElectronically()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user instanceof SupplierPortalUser)`
  - Branch: `else (ramo negativo di `$user instanceof SupplierPortalUser`)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/self-billing/documents`

- **Route Name**: `api.v1.supplier-self-service.self-billing.documents.index`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@documents`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\PortalRunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `sdi_status`: `$this->fiscal_regime === 'IT' ? $this->sdi_status : null`
  - `downloads`: `['xml' => $this->xml_path !== null, 'pdf' => $this->pdf_path !== null]`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'agreement'`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/self-billing/documents/{id}`

- **Route Name**: `api.v1.supplier-self-service.self-billing.documents.show`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@document`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SupplierPortal\SelfBilling\Http\Resources\PortalRunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement_number`: `$this->whenLoaded('agreement', fn() => $this->agreement?->agreement_number)`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `currency`: `$this->currency`
  - `document_language`: `$this->document_language`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `vat_breakdown`: `$this->vat_breakdown ?? []`
  - `payment_reference`: `$this->payment_reference`
  - `payment_due_date`: `$this->payment_due_date?->toDateString()`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `sdi_status`: `$this->fiscal_regime === 'IT' ? $this->sdi_status : null`
  - `downloads`: `['xml' => $this->xml_path !== null, 'pdf' => $this->pdf_path !== null]`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(SelfBillingRunLine $line): array => ['line_number' => $line->line_number, 'source_reference' => $line->source_reference, 'description' => $line->description, 'quantity' => $line->quantity, 'uom' => $line->uom, 'unit_price' => $line->unit_price, 'net_amount' => $line->net_amount, 'vat_rate' => $line->vat_rate, 'performance_date' => $line->performance_date?->toDateString()])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/self-billing/documents/{id}/download/{format}`

- **Route Name**: `api.v1.supplier-self-service.self-billing.documents.download`
- **Action**: `Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController@download`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`, `format`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/submit-for-review`

- **Route Name**: `api.v1.supplier-self-service.submit-for-review`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalController@submitForReview`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => ['status' => (string) $updated->status]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->onboardings->submitForReview()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/vendor-rating`

- **Route Name**: `api.v1.supplier-self-service.vendor-rating`
- **Action**: `Modules\SupplierPortal\Http\Controllers\SupplierPortalVendorRatingController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SupplierPortal\Http\Resources\SupplierVendorRatingResource`
  - `rated`: `false`
  - `tier`: `null`
  - `total_score`: `null`
  - `hints`: `$this->resource['hints']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reader->current()`, `$this->feedback->hints()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

