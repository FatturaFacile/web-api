<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Sustainability\Http\Controllers\Concerns\InteractsWithSustainability;
use Modules\Sustainability\Http\Requests\EmissionEntryFilterRequest;
use Modules\Sustainability\Http\Requests\EmissionEntryRequest;
use Modules\Sustainability\Http\Resources\EmissionEntryResource;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Services\EmissionEntryService;
use Modules\Sustainability\Services\EmissionLedgerQuery;
use OpenApi\Attributes as OA;

/**
 * The carbon emission ledger of a reporting period: paginated entries with their audit trail, manual entries and the
 * audit verification toggle.
 */
final class EmissionEntryController extends Controller
{
    use InteractsWithSustainability;

    public function __construct(
        private readonly EmissionEntryService $entries,
        private readonly EmissionLedgerQuery $ledger,
    ) {}

    #[OA\Get(path: '/api/v1/sustainability/periods/{id}/emission-entries', operationId: 'listEsgEmissionEntries', description: 'Paginated carbon emission entries of a period. Filters: scope, category, source_document_type, origin (manual|auto|ocr), is_verified, activity_type, search; sort: activity_date, co2e_kg, scope, category.', summary: 'List the emission ledger of a period', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Emission entries with their audit trail', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
    ])]
    public function index(EmissionEntryFilterRequest $request, string $id): AnonymousResourceCollection
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('view', $period);

        return EmissionEntryResource::collection($this->ledger->paginate($period, $request->validated(), $this->perPage()));
    }

    #[OA\Get(path: '/api/v1/sustainability/emission-entries/{id}', operationId: 'showEsgEmissionEntry', description: 'One entry with the frozen factor, the formula, the source document and the official factor reference.', summary: 'Show an emission entry', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Emission entry', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
    ])]
    public function show(string $id): EmissionEntryResource
    {
        $record = EsgActivityRecord::query()->with('emissionFactor')->findOrFail($id);
        $this->authorize('view', $record);

        return new EmissionEntryResource($record);
    }

    #[OA\Post(path: '/api/v1/sustainability/periods/{id}/emission-entries', operationId: 'storeEsgEmissionEntry', description: 'Add a manual entry inside the period. CO2e is quantity x factor; Scope 2 entries also get the market-based result (zero with renewable_certificate).', summary: 'Add a manual emission entry', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 201, description: 'Entry created', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function store(EmissionEntryRequest $request, string $id): JsonResponse
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('update', $period);
        $record = $this->entries->create($period, $request->validated(), $this->userId());

        return (new EmissionEntryResource($record->load('emissionFactor')))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/sustainability/emission-entries/{id}', operationId: 'updateEsgEmissionEntry', description: 'Change an unverified entry; quantity, unit or factor changes freeze the factor again.', summary: 'Update an emission entry', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Entry updated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function update(EmissionEntryRequest $request, string $id): EmissionEntryResource
    {
        $record = EsgActivityRecord::query()->findOrFail($id);
        $this->authorize('update', $record);

        return new EmissionEntryResource($this->entries->update($record, $request->validated())->load('emissionFactor'));
    }

    #[OA\Post(path: '/api/v1/sustainability/emission-entries/{id}/verify', operationId: 'verifyEsgEmissionEntry', description: 'Mark the entry as verified by audit. Verified entries are kept by automatic recalculation.', summary: 'Verify an emission entry', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Entry verified', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function verify(string $id): EmissionEntryResource
    {
        $record = EsgActivityRecord::query()->findOrFail($id);
        $this->authorize('update', $record);

        return new EmissionEntryResource($this->entries->setVerified($record, true, $this->userId())->load('emissionFactor'));
    }

    #[OA\Post(path: '/api/v1/sustainability/emission-entries/{id}/unverify', operationId: 'unverifyEsgEmissionEntry', description: 'Remove the audit verification so the entry can change again.', summary: 'Remove the verification of an emission entry', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Verification removed', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function unverify(string $id): EmissionEntryResource
    {
        $record = EsgActivityRecord::query()->findOrFail($id);
        $this->authorize('update', $record);

        return new EmissionEntryResource($this->entries->setVerified($record, false, $this->userId())->load('emissionFactor'));
    }
}
