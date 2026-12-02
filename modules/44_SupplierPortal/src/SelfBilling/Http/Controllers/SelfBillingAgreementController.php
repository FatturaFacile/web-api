<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Support\Facades\Storage;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementAcceptanceRequest;
use Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementActionRequest;
use Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementListRequest;
use Modules\SupplierPortal\SelfBilling\Http\Requests\AgreementRequest;
use Modules\SupplierPortal\SelfBilling\Http\Resources\AgreementResource;
use Modules\SupplierPortal\SelfBilling\Http\Resources\EventResource;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingEvent;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingAgreementService;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingArtifactStore;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Self-billing agreements with the contracted suppliers: the prior formal agreement without which no document is issued
 * on behalf of a supplier. Maker-checker approval, suspension, termination and the evidence of the supplier's acceptance.
 */
final class SelfBillingAgreementController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly SelfBillingAgreementService $agreements, private readonly SelfBillingArtifactStore $store) {}

    #[OA\Get(path: '/api/v1/supplier-portal/self-billing/agreements', operationId: 'listSelfBillingAgreements', description: 'Paginated self-billing agreements, newest first. Filters: status, supplier_id, fiscal_regime.', summary: 'List self-billing agreements', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['DRAFT', 'PENDING_APPROVAL', 'ACTIVE', 'SUSPENDED', 'EXPIRED', 'TERMINATED'])),
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'fiscal_regime', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['IT', 'CH'])),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Agreements', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function index(AgreementListRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', SelfBillingAgreement::class);

        return AgreementResource::collection(
            SelfBillingAgreement::query()
                ->with('supplier')
                ->where('tenant_id', $this->tenantId())
                ->when($request->filled('status'), static fn ($query) => $query->where('status', (string) $request->query('status')))
                ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->query('supplier_id')))
                ->when($request->filled('fiscal_regime'), static fn ($query) => $query->where('fiscal_regime', (string) $request->query('fiscal_regime')))
                ->orderByDesc('created_at')
                ->paginate($this->perPage())
        );
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/agreements', operationId: 'storeSelfBillingAgreement', description: 'Creates a draft agreement for a supplier: fiscal procedure (IT or CH), Italian document type (TD01 or TD20), billed sources (goods receipts or SAL), frequency, validity, numbering series, payment terms and VAT defaults.', summary: 'Create a self-billing agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbAgreementRequest')), tags: ['Supplier Portal Self-Billing'], responses: [
        new OA\Response(response: 201, description: 'Agreement created', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function store(AgreementRequest $request): JsonResponse
    {
        $this->authorize('create', SelfBillingAgreement::class);
        $agreement = $this->agreements->create($this->tenantId(), $request->validated(), $this->userId());

        return (new AgreementResource($agreement->load('supplier')))->response()->setStatusCode(201);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/self-billing/agreements/{id}', operationId: 'showSelfBillingAgreement', description: 'An agreement with its numbering series, acceptance evidence and approval trail.', summary: 'Show a self-billing agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(string $id): AgreementResource
    {
        $agreement = $this->find($id);
        $this->authorize('view', $agreement);

        return new AgreementResource($agreement);
    }

    #[OA\Put(path: '/api/v1/supplier-portal/self-billing/agreements/{id}', operationId: 'updateSelfBillingAgreement', description: 'Replaces the terms of a draft agreement. Only drafts can change.', summary: 'Update a draft agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbAgreementRequest')), tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function update(AgreementRequest $request, string $id): AgreementResource
    {
        $agreement = $this->find($id);
        $this->authorize('update', $agreement);

        return new AgreementResource($this->agreements->update($agreement, $request->validated(), $this->userId())->load('supplier'));
    }

    #[OA\Delete(path: '/api/v1/supplier-portal/self-billing/agreements/{id}', operationId: 'deleteSelfBillingAgreement', description: 'Deletes a draft agreement that has no run.', summary: 'Delete a draft agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 204, description: 'Deleted'),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function destroy(string $id): JsonResponse
    {
        $agreement = $this->find($id);
        $this->authorize('update', $agreement);
        $this->agreements->delete($agreement, $this->userId());

        return response()->json(null, 204);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/agreements/{id}/submit', operationId: 'submitSelfBillingAgreement', description: 'Sends a draft agreement to approval. The author and the submitter can never approve it.', summary: 'Submit an agreement for approval', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function submit(AgreementActionRequest $request, string $id): AgreementResource
    {
        $agreement = $this->find($id);
        $this->authorize('update', $agreement);

        return new AgreementResource($this->agreements->submit($agreement, $this->userId())->load('supplier'));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/agreements/{id}/approve', operationId: 'approveSelfBillingAgreement', description: 'Approves a pending agreement and activates it (maker-checker: neither the author nor the submitter). The acceptance of the supplier must be on file.', summary: 'Approve an agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function approve(AgreementActionRequest $request, string $id): AgreementResource
    {
        $agreement = $this->find($id);
        $this->authorize('approve', $agreement);

        return new AgreementResource($this->agreements->approve($agreement, $this->userId())->load('supplier'));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/agreements/{id}/reject', operationId: 'rejectSelfBillingAgreement', description: 'Sends a pending agreement back to draft with the reason (maker-checker).', summary: 'Reject an agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbReasonRequest')), tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function reject(AgreementActionRequest $request, string $id): AgreementResource
    {
        $agreement = $this->find($id);
        $this->authorize('approve', $agreement);

        return new AgreementResource($this->agreements->reject($agreement, (string) $request->validated('reason'), $this->userId())->load('supplier'));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/agreements/{id}/suspend', operationId: 'suspendSelfBillingAgreement', description: 'Stops an active agreement from billing until it is resumed.', summary: 'Suspend an agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbReasonRequest')), tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function suspend(AgreementActionRequest $request, string $id): AgreementResource
    {
        $agreement = $this->find($id);
        $this->authorize('govern', $agreement);

        return new AgreementResource($this->agreements->suspend($agreement, (string) $request->validated('reason'), $this->userId())->load('supplier'));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/agreements/{id}/resume', operationId: 'resumeSelfBillingAgreement', description: 'Makes a suspended agreement active again, when it is still inside its validity.', summary: 'Resume an agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function resume(AgreementActionRequest $request, string $id): AgreementResource
    {
        $agreement = $this->find($id);
        $this->authorize('govern', $agreement);

        return new AgreementResource($this->agreements->resume($agreement, $this->userId())->load('supplier'));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/agreements/{id}/terminate', operationId: 'terminateSelfBillingAgreement', description: 'Ends an agreement for good. Runs already generated can still be cancelled but not issued.', summary: 'Terminate an agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbReasonRequest')), tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function terminate(AgreementActionRequest $request, string $id): AgreementResource
    {
        $agreement = $this->find($id);
        $this->authorize('govern', $agreement);

        return new AgreementResource($this->agreements->terminate($agreement, (string) $request->validated('reason'), $this->userId())->load('supplier'));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/agreements/{id}/acceptance', operationId: 'recordSelfBillingAcceptance', description: 'Records the evidence that the supplier signed the agreement: signing date, reference and, optionally, the scanned document (multipart).', summary: 'Record the supplier acceptance', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(ref: '#/components/schemas/SbAcceptanceRequest'))), tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function acceptance(AgreementAcceptanceRequest $request, string $id): AgreementResource
    {
        $agreement = $this->find($id);
        $this->authorize('update', $agreement);

        return new AgreementResource($this->agreements->recordAcceptance($agreement, (string) $request->validated('signed_on'), (string) $request->validated('reference'), $request->file('document'), $this->userId())->load('supplier'));
    }

    #[OA\Get(path: '/api/v1/supplier-portal/self-billing/agreements/{id}/acceptance-document', operationId: 'downloadSelfBillingAcceptanceDocument', description: 'The scanned signed agreement, when one was attached.', summary: 'Download the signed agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'File'),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function acceptanceDocument(string $id): StreamedResponse
    {
        $agreement = $this->find($id);
        $this->authorize('view', $agreement);
        $path = (string) $agreement->acceptance_document_path;
        $disk = Storage::disk($this->store->disk());

        abort_if($path === '' || ! str_starts_with($path, "self-billing/{$agreement->tenant_id}/agreements/{$agreement->id}/") || ! $disk->exists($path), 404);

        return $disk->download($path, 'agreement-'.preg_replace('/[^A-Za-z0-9._-]/', '_', $agreement->agreement_number).'.'.pathinfo($path, PATHINFO_EXTENSION), ['X-Content-Type-Options' => 'nosniff']);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/self-billing/agreements/{id}/history', operationId: 'historySelfBillingAgreement', description: 'The history of an agreement: who did what and when, oldest first.', summary: 'History of an agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'History', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function history(string $id): AnonymousResourceCollection
    {
        $agreement = $this->find($id);
        $this->authorize('view', $agreement);

        return EventResource::collection(
            SelfBillingEvent::query()
                ->where('tenant_id', $this->tenantId())
                ->where('subject_type', SelfBillingEvent::AgreementSubject)
                ->where('subject_id', $agreement->id)
                ->orderBy('created_at')
                ->orderBy('id')
                ->get()
        );
    }

    private function find(string $id): SelfBillingAgreement
    {
        return SelfBillingAgreement::query()->with('supplier')->where('tenant_id', $this->tenantId())->findOrFail($id);
    }
}
