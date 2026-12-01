<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\StoredFileHeaders;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Support\Facades\Storage;
use Modules\SupplierPortal\Enums\ComplianceScope;
use Modules\SupplierPortal\Enums\VerificationStatus;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\ComplianceFilterRequest;
use Modules\SupplierPortal\Http\Requests\ComplianceOverrideRequest;
use Modules\SupplierPortal\Http\Requests\RevokeComplianceOverrideRequest;
use Modules\SupplierPortal\Http\Resources\ComplianceOverrideResource;
use Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource;
use Modules\SupplierPortal\Http\Resources\DossierRowResource;
use Modules\SupplierPortal\Models\ComplianceOverride;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Models\SupplierOnboarding;
use Modules\SupplierPortal\Services\ComplianceOverrideService;
use Modules\SupplierPortal\Services\SupplierComplianceService;
use Modules\SupplierPortal\Services\SupplierDocumentService;
use Modules\SupplierPortal\Support\SupplierDocumentCatalogue;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Compliance dossier of the suppliers for the purchasing and quality staff: the checklist matrix per supplier, the
 * document list with the verification statuses, the history and the preview of a document, the standard templates and the
 * emergency overrides of the compliance block.
 */
final class ComplianceController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(
        private readonly SupplierComplianceService $compliance,
        private readonly SupplierDocumentService $documents,
        private readonly ComplianceOverrideService $overrides,
    ) {}

    #[OA\Get(path: '/api/v1/supplier-portal/suppliers/{supplierId}/compliance', operationId: 'showSupplierComplianceDossier', description: 'The dossier matrix of a supplier: every requirement that applies to it (country and supplier category) with the document that counts, its status (APPROVED, PENDING_REVIEW, REJECTED, EXPIRED, MISSING), the days to expiry, the criticality, whether the line blocks orders and payments and the active override. The summary lists the blocking issues and the completeness percentage.', summary: 'Compliance dossier of a supplier', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalSupplierId')], responses: [
        new OA\Response(response: 200, description: 'Dossier', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function dossier(string $supplierId): JsonResponse
    {
        $this->authorize('viewAny', DocumentRequirement::class);
        $supplier = $this->supplier($supplierId);
        $summary = $this->compliance->summary($supplier);
        $override = $summary['overrides'][0] ?? null;

        return response()->json(['data' => [
            'supplier' => ['id' => (string) $supplier->id, 'company_name' => (string) $supplier->company_name, 'country' => $this->compliance->countryOf($supplier), 'qualification_status' => (string) $supplier->qualification_status],
            'summary' => [
                'is_blocked' => $summary['is_blocked'],
                'blocking_issues' => $summary['blocking_issues'],
                'completeness_percent' => $summary['completeness_percent'],
                'required_count' => $summary['required_count'],
                'approved_count' => $summary['approved_count'],
                'warning_count' => $summary['warning_count'],
            ],
            'overrides' => ComplianceOverrideResource::collection(collect($summary['overrides']))->resolve(),
            'rows' => array_map(fn (array $row): array => (new DossierRowResource($row, true, $override))->resolve(), $this->compliance->dossier($supplier)),
        ]]);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/compliance/suppliers', operationId: 'listSupplierComplianceSummaries', description: 'Suppliers with an onboarding and their compliance summary (blocked or not, blocking issues, completeness). Filters: blocked=1 only the blocked ones, blocked=0 only the compliant ones.', summary: 'Compliance of the suppliers', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'blocked', in: 'query', required: false, schema: new OA\Schema(type: 'boolean')),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Suppliers', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object')), new OA\Property(property: 'meta', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function suppliers(ComplianceFilterRequest $request): JsonResponse
    {
        $this->authorize('viewAny', DocumentRequirement::class);

        $rows = SupplierOnboarding::query()
            ->with('supplier')
            ->where('tenant_id', $this->tenantId())
            ->orderBy('created_at')
            ->get()
            ->filter(static fn (SupplierOnboarding $onboarding): bool => $onboarding->supplier !== null)
            ->map(function (SupplierOnboarding $onboarding): array {
                $summary = $this->compliance->summary($onboarding->supplier);

                return [
                    'supplier_id' => (string) $onboarding->supplier_id,
                    'company_name' => (string) $onboarding->supplier->company_name,
                    'country' => (string) $onboarding->country,
                    'onboarding_status' => (string) $onboarding->status,
                    'is_blocked' => $summary['is_blocked'],
                    'blocking_issues' => $summary['blocking_issues'],
                    'completeness_percent' => $summary['completeness_percent'],
                    'warning_count' => $summary['warning_count'],
                    'has_active_override' => $summary['overrides'] !== [],
                ];
            })
            ->values();

        if ($request->filled('blocked')) {
            $rows = $rows->filter(fn (array $row): bool => $row['is_blocked'] === $request->boolean('blocked'))->values();
        }

        $perPage = $this->perPage();
        $page = max(1, (int) $request->query('page', 1));

        return response()->json([
            'data' => $rows->forPage($page, $perPage)->values()->all(),
            'meta' => ['current_page' => $page, 'per_page' => $perPage, 'total' => $rows->count(), 'last_page' => max(1, (int) ceil($rows->count() / $perPage))],
        ]);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/compliance/documents', operationId: 'listSupplierComplianceDocuments', description: 'Paginated documents of the suppliers with their verification status (PENDING_REVIEW, APPROVED, REJECTED, EXPIRED, SUPERSEDED). Filters: supplier_id, requirement_id, verification_status, criticality, expiring_within_days (approved documents expiring within the days, soonest first).', summary: 'List documents by verification status', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'requirement_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'verification_status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['PENDING_REVIEW', 'APPROVED', 'REJECTED', 'EXPIRED', 'SUPERSEDED'])),
        new OA\Parameter(name: 'criticality', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['BLOCKING', 'WARNING'])),
        new OA\Parameter(name: 'expiring_within_days', in: 'query', required: false, schema: new OA\Schema(type: 'integer', maximum: 3650)),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Documents', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpDocumentSubmission'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function documents(ComplianceFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', SupplierDocumentSubmission::class);

        $today = now()->toDateString();
        $expiring = $request->filled('expiring_within_days');
        $status = $request->filled('verification_status') ? VerificationStatus::from((string) $request->query('verification_status')) : null;

        return DocumentSubmissionResource::collection(
            SupplierDocumentSubmission::query()
                ->with(['requirement', 'supplier'])
                ->where('tenant_id', $this->tenantId())
                ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->query('supplier_id')))
                ->when($request->filled('requirement_id'), static fn ($query) => $query->where('requirement_id', (string) $request->query('requirement_id')))
                ->when($request->filled('criticality'), static fn ($query) => $query->whereHas('requirement', static fn ($inner) => $inner->where('criticality', (string) $request->query('criticality'))))
                ->when($status === VerificationStatus::Approved, static fn ($query) => $query->where('status', SupplierDocumentSubmission::Accepted)->where(static fn ($inner) => $inner->whereNull('expires_at')->orWhere('expires_at', '>=', $today)))
                ->when($status === VerificationStatus::Expired, static fn ($query) => $query->where(static fn ($inner) => $inner->where('status', SupplierDocumentSubmission::Expired)->orWhere(static fn ($accepted) => $accepted->where('status', SupplierDocumentSubmission::Accepted)->whereNotNull('expires_at')->where('expires_at', '<', $today))))
                ->when($status !== null && $status !== VerificationStatus::Approved && $status !== VerificationStatus::Expired, static fn ($query) => $query->whereIn('status', $status->storedStatuses()))
                ->when($expiring, static fn ($query) => $query->where('status', SupplierDocumentSubmission::Accepted)->whereNotNull('expires_at')->whereDate('expires_at', '<=', now()->addDays((int) $request->query('expiring_within_days'))->toDateString())->orderBy('expires_at'))
                ->when(! $expiring, static fn ($query) => $query->orderByDesc('created_at'))
                ->gridPaginate($this->perPage())
        );
    }

    #[OA\Get(path: '/api/v1/supplier-portal/suppliers/{supplierId}/compliance/requirements/{requirementId}/history', operationId: 'listSupplierComplianceHistory', description: 'Every document of a supplier for a requirement, newest first: reviews, rejections, replacements and expiries stay as history.', summary: 'History of a requirement of a supplier', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalSupplierId'),
        new OA\Parameter(name: 'requirementId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'History', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpDocumentSubmission'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function history(string $supplierId, string $requirementId): AnonymousResourceCollection
    {
        $this->authorize('viewAny', SupplierDocumentSubmission::class);
        $supplier = $this->supplier($supplierId);
        DocumentRequirement::query()->where('tenant_id', $this->tenantId())->findOrFail($requirementId);

        return DocumentSubmissionResource::collection($this->documents->history((string) $supplier->id, $requirementId));
    }

    #[OA\Get(path: '/api/v1/supplier-portal/documents/{id}/preview', operationId: 'previewSupplierDocument', description: 'Streams the file of a document inline for the preview pane: only PDF and raster images are shown inline, any other type is sent as a download (safe type headers, no sniffing).', summary: 'Preview a supplier document', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'The file', content: new OA\MediaType(mediaType: 'application/octet-stream', schema: new OA\Schema(type: 'string', format: 'binary'))),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function preview(string $id): StreamedResponse
    {
        $submission = SupplierDocumentSubmission::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
        $this->authorize('view', $submission);

        $disk = Storage::disk((string) config('supplier_portal.documents_disk'));
        abort_if($submission->file_path === null || ! $disk->exists($submission->file_path), 404);

        $name = (string) preg_replace('/[^A-Za-z0-9._-]/', '_', (string) ($submission->original_name ?? 'document'));
        $headers = StoredFileHeaders::for($submission->mime_type, $name, true);

        return $disk->response($submission->file_path, $name, ['Content-Type' => $headers['Content-Type'], 'Content-Disposition' => $headers['Content-Disposition'], 'X-Content-Type-Options' => $headers['X-Content-Type-Options']]);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/compliance/catalogue', operationId: 'listSupplierComplianceCatalogue', description: 'The standard compliance templates (Italy, Switzerland, generic) with criticality, legal reference, issuing authority, alert steps and translation keys, and whether the company already has each of them.', summary: 'Standard compliance templates', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], responses: [
        new OA\Response(response: 200, description: 'Templates', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function catalogue(): JsonResponse
    {
        $this->authorize('viewAny', DocumentRequirement::class);
        $existing = DocumentRequirement::query()->where('tenant_id', $this->tenantId())->pluck('id', 'code');

        return response()->json(['data' => array_map(static fn (array $template): array => [...$template, 'exists' => $existing->has($template['code']), 'requirement_id' => $existing->get($template['code'])], SupplierDocumentCatalogue::all())]);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/compliance/overrides', operationId: 'listSupplierComplianceOverrides', description: 'Emergency overrides of the compliance block, newest first. Filters: supplier_id, active=1 (not revoked, not expired).', summary: 'List compliance overrides', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'active', in: 'query', required: false, schema: new OA\Schema(type: 'boolean')),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Overrides', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function overrides(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', DocumentRequirement::class);

        return ComplianceOverrideResource::collection(
            ComplianceOverride::query()
                ->where('tenant_id', $this->tenantId())
                ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->query('supplier_id')))
                ->when($request->boolean('active'), static fn ($query) => $query->active())
                ->orderByDesc('created_at')
                ->gridPaginate($this->perPage())
        );
    }

    #[OA\Post(path: '/api/v1/supplier-portal/compliance/overrides', operationId: 'grantSupplierComplianceOverride', description: 'Lets a supplier with a blocking document issue still receive purchase orders and/or payments until the expiry. A reason and an expiry (at most the configured maximum, 90 days) are mandatory; every grant, revocation and use is audited. Owners, administrators, procurement managers or supplier_portal.compliance_override.', summary: 'Grant an emergency override', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [
        new OA\Property(property: 'supplier_id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'scope', type: 'string', enum: ['PURCHASE_ORDER', 'PAYMENT', 'BOTH']),
        new OA\Property(property: 'reason', type: 'string'),
        new OA\Property(property: 'expires_at', type: 'string', format: 'date-time'),
    ])), tags: ['Supplier Portal'], responses: [
        new OA\Response(response: 201, description: 'Override granted', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function grantOverride(ComplianceOverrideRequest $request): JsonResponse
    {
        $this->authorize('grantOverride', ComplianceOverride::class);
        $supplier = $this->supplier((string) $request->validated('supplier_id'));

        $override = $this->overrides->grant(
            $this->tenantId(),
            $supplier,
            ComplianceScope::from((string) $request->validated('scope')),
            (string) $request->validated('reason'),
            CarbonImmutable::parse((string) $request->validated('expires_at')),
            (string) $this->userId(),
        );

        return (new ComplianceOverrideResource($override->refresh()))->response()->setStatusCode(201);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/compliance/overrides/{id}/revoke', operationId: 'revokeSupplierComplianceOverride', description: 'Ends an emergency override at once; the compliance block applies again.', summary: 'Revoke an emergency override', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [new OA\Property(property: 'reason', type: 'string', nullable: true)])), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Override revoked', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function revokeOverride(RevokeComplianceOverrideRequest $request, string $id): ComplianceOverrideResource
    {
        $override = ComplianceOverride::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
        $this->authorize('revokeOverride', $override);

        return new ComplianceOverrideResource($this->overrides->revoke($override, (string) $this->userId(), $request->validated('reason'))->refresh());
    }
}
