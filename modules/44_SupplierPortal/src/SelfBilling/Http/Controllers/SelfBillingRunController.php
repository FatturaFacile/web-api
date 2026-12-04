<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Controllers;

use App\Http\Controllers\Controller;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\SelfBilling\Http\Controllers\Concerns\RespondsWithArtifacts;
use Modules\SupplierPortal\SelfBilling\Http\Requests\RunActionRequest;
use Modules\SupplierPortal\SelfBilling\Http\Requests\RunListRequest;
use Modules\SupplierPortal\SelfBilling\Http\Requests\RunRequest;
use Modules\SupplierPortal\SelfBilling\Http\Resources\EventResource;
use Modules\SupplierPortal\SelfBilling\Http\Resources\RunResource;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingArtifactStore;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingRunService;
use OpenApi\Attributes as OA;

/**
 * Billing runs of the self-billing agreements: dry-run preview, creation, generation, issue, cancellation, history and the
 * download of the generated files.
 */
final class SelfBillingRunController extends Controller
{
    use InteractsWithSupplierPortal;
    use RespondsWithArtifacts;

    public function __construct(private readonly SelfBillingRunService $runs, private readonly SelfBillingArtifactStore $store) {}

    #[OA\Get(path: '/api/v1/supplier-portal/self-billing/runs', operationId: 'listSelfBillingRuns', description: 'Paginated billing runs, newest first. Filters: status, agreement_id, supplier_id.', summary: 'List self-billing runs', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['DRAFT', 'GENERATED', 'ISSUED', 'CANCELLED'])),
        new OA\Parameter(name: 'agreement_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Runs', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function index(RunListRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', SelfBillingRun::class);

        return RunResource::collection(
            SelfBillingRun::query()
                ->with(['agreement', 'supplier'])
                ->where('tenant_id', $this->tenantId())
                ->when($request->filled('status'), static fn ($query) => $query->where('status', (string) $request->query('status')))
                ->when($request->filled('agreement_id'), static fn ($query) => $query->where('agreement_id', (string) $request->query('agreement_id')))
                ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->query('supplier_id')))
                ->orderByDesc('created_at')
                ->paginate($this->perPage())
        );
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/runs/preview', operationId: 'previewSelfBillingRun', description: 'Dry run: the sources a run would bill for an agreement and period (or for the chosen source ids), with the totals by VAT rate in exact decimals. Nothing is written and no source is claimed.', summary: 'Preview a run', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbRunRequest')), tags: ['Supplier Portal Self-Billing'], responses: [
        new OA\Response(response: 200, description: 'Preview', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function preview(RunRequest $request): JsonResponse
    {
        $this->authorize('create', SelfBillingRun::class);
        $agreement = $this->agreement((string) $request->validated('agreement_id'));

        return response()->json(['data' => $this->runs->preview(
            $agreement,
            CarbonImmutable::parse((string) $request->validated('period_from')),
            CarbonImmutable::parse((string) $request->validated('period_to')),
            $request->validated('source_ids'),
        )]);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/runs', operationId: 'storeSelfBillingRun', description: 'Creates a draft run for an active agreement: the chosen (or all unbilled) sources of the period are claimed, so no source can be billed twice. With generate=true the run is numbered and its XML and PDF are stored at once.', summary: 'Create a run', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbRunRequest')), tags: ['Supplier Portal Self-Billing'], responses: [
        new OA\Response(response: 201, description: 'Run created', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function store(RunRequest $request): JsonResponse
    {
        $this->authorize('create', SelfBillingRun::class);
        $agreement = $this->agreement((string) $request->validated('agreement_id'));

        $run = $this->runs->create(
            $agreement,
            CarbonImmutable::parse((string) $request->validated('period_from')),
            CarbonImmutable::parse((string) $request->validated('period_to')),
            $request->validated('source_ids'),
            'MANUAL',
            $this->userId(),
            (bool) $request->validated('generate', false),
        );

        return (new RunResource($run->load(['agreement', 'supplier', 'lines'])))->response()->setStatusCode(201);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/self-billing/runs/{id}', operationId: 'showSelfBillingRun', description: 'A run with its lines, totals by VAT rate, artefacts and SDI state.', summary: 'Show a run', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Run', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(string $id): RunResource
    {
        $run = $this->find($id);
        $this->authorize('view', $run);

        return new RunResource($run);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/runs/{id}/generate', operationId: 'generateSelfBillingRun', description: 'Numbers a draft run from the series of its agreement (race-safe, progressive, yearly reset) and stores the FatturaPA XML (Italy) or the credit document XML (Switzerland), the PDF and the structured JSON.', summary: 'Generate the document of a run', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Run', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function generate(RunActionRequest $request, string $id): RunResource
    {
        $run = $this->find($id);
        $this->authorize('update', $run);

        return new RunResource($this->runs->generate($run, $this->userId())->load(['agreement', 'supplier', 'lines']));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/runs/{id}/regenerate', operationId: 'regenerateSelfBillingRun', description: 'Rebuilds the files of a generated run that is not issued yet, under the same number.', summary: 'Regenerate the document of a run', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Run', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function regenerate(RunActionRequest $request, string $id): RunResource
    {
        $run = $this->find($id);
        $this->authorize('update', $run);

        return new RunResource($this->runs->generate($run, $this->userId(), true)->load(['agreement', 'supplier', 'lines']));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/runs/{id}/issue', operationId: 'issueSelfBillingRun', description: 'Issues a generated run. Italy: the FatturaPA file is handed to the SDI channel of the company (the run stays generated if the channel refuses it). Switzerland: the credit document becomes visible and downloadable for the supplier on its portal. Owners, administrators, accountants or supplier_portal.self_billing_issue.', summary: 'Issue a run', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Run', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function issue(RunActionRequest $request, string $id): RunResource
    {
        $run = $this->find($id);
        $this->authorize('issue', $run);

        return new RunResource($this->runs->issue($run, $this->userId())->load(['agreement', 'supplier', 'lines']));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/runs/{id}/cancel', operationId: 'cancelSelfBillingRun', description: 'Cancels a run and releases its sources. Refused for an Italian document that SDI received (sent, delivered or accepted): only a credit note can correct it.', summary: 'Cancel a run', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbReasonRequest')), tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Run', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function cancel(RunActionRequest $request, string $id): RunResource
    {
        $run = $this->find($id);
        $this->authorize('issue', $run);

        return new RunResource($this->runs->cancel($run, (string) $request->validated('reason'), $this->userId())->load(['agreement', 'supplier', 'lines']));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/self-billing/runs/{id}/sdi-outcome', operationId: 'recordSelfBillingSdiOutcome', description: 'Records what SDI answered about an issued Italian document: DELIVERED, ACCEPTED or REJECTED (with the reason). A rejected document can then be cancelled and billed again.', summary: 'Record the SDI outcome', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbSdiOutcomeRequest')), tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Run', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function sdiOutcome(RunActionRequest $request, string $id): RunResource
    {
        $run = $this->find($id);
        $this->authorize('issue', $run);

        return new RunResource($this->runs->recordSdiOutcome($run, (string) $request->validated('outcome'), $request->validated('message'), $this->userId())->load(['agreement', 'supplier', 'lines']));
    }

    #[OA\Get(path: '/api/v1/supplier-portal/self-billing/runs/{id}/history', operationId: 'historySelfBillingRun', description: 'The history of a run: creation, generation, regeneration, issue, SDI outcome, cancellation, oldest first.', summary: 'History of a run', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'History', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function history(string $id): AnonymousResourceCollection
    {
        $run = $this->find($id);
        $this->authorize('view', $run);

        return EventResource::collection($this->runs->history($run));
    }

    #[OA\Get(path: '/api/v1/supplier-portal/self-billing/runs/{id}/download/{format}', operationId: 'downloadSelfBillingRun', description: 'Downloads a stored artefact of the run: xml (FatturaPA for Italy, structured XML for Switzerland), pdf or json (structured document).', summary: 'Download a run file', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal Self-Billing'], parameters: [
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalId'),
        new OA\Parameter(name: 'format', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['xml', 'pdf', 'json'])),
    ], responses: [
        new OA\Response(response: 200, description: 'File'),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function download(string $id, string $format): Response
    {
        $run = $this->find($id);
        $this->authorize('view', $run);

        return $this->artifactResponse($this->store, $run, $format);
    }

    private function find(string $id): SelfBillingRun
    {
        return SelfBillingRun::query()->with(['agreement', 'supplier', 'lines'])->where('tenant_id', $this->tenantId())->findOrFail($id);
    }

    private function agreement(string $id): SelfBillingAgreement
    {
        return SelfBillingAgreement::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
    }
}
