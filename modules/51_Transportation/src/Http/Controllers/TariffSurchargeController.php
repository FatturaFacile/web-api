<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Validation\Rule;
use Modules\Transportation\Http\Controllers\Concerns\InteractsWithTransportation;
use Modules\Transportation\Http\Requests\TariffSurchargeRequest;
use Modules\Transportation\Http\Resources\TariffSurchargeResource;
use Modules\Transportation\Models\TmsTariffSurcharge;
use Modules\Transportation\Services\TariffSurchargeService;
use OpenApi\Attributes as OA;

/**
 * Typed tariff surcharges (adr, tail_lift, island, toll, fuel, other) of the carriers of the active company.
 */
final class TariffSurchargeController extends Controller
{
    use InteractsWithTransportation;

    public function __construct(private readonly TariffSurchargeService $service) {}

    #[OA\Get(path: '/api/v1/transportation/tariff-surcharges', operationId: 'listTransportationTariffSurcharges', description: 'Typed surcharges of the active company. Filters: carrier_id, tariff_table_id, surcharge_type.', summary: 'List tariff surcharges', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(name: 'carrier_id', in: 'query', schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'tariff_table_id', in: 'query', schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'surcharge_type', in: 'query', schema: new OA\Schema(type: 'string'))], responses: [
        new OA\Response(response: 200, description: 'Tariff surcharges', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/TransportationTariffSurcharge'))])),
        new OA\Response(ref: '#/components/responses/TransportationUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/TransportationForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', TmsTariffSurcharge::class);
        $filters = $request->validate(['carrier_id' => ['nullable', 'uuid'], 'tariff_table_id' => ['nullable', 'uuid'], 'surcharge_type' => ['nullable', Rule::in(TmsTariffSurcharge::Types)]]);

        return TariffSurchargeResource::collection(
            TmsTariffSurcharge::query()
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['carrier_id']), static fn ($query) => $query->where('carrier_id', $filters['carrier_id']))
                ->when(isset($filters['tariff_table_id']), static fn ($query) => $query->where('tariff_table_id', $filters['tariff_table_id']))
                ->when(isset($filters['surcharge_type']), static fn ($query) => $query->where('surcharge_type', $filters['surcharge_type']))
                ->orderBy('surcharge_type')
                ->orderBy('id')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/transportation/tariff-surcharges', operationId: 'storeTransportationTariffSurcharge', description: 'Create a typed surcharge of a carrier.', summary: 'Create a tariff surcharge', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/TransportationTariffSurchargeRequest')), responses: [
        new OA\Response(response: 201, description: 'Surcharge created', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/TransportationTariffSurcharge')])),
        new OA\Response(ref: '#/components/responses/TransportationUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/TransportationForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/TransportationUnprocessable', response: 422),
    ])]
    public function store(TariffSurchargeRequest $request): JsonResponse
    {
        $this->authorize('create', TmsTariffSurcharge::class);

        return (new TariffSurchargeResource($this->service->create($this->tenantId(), $request->validated())))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/transportation/tariff-surcharges/{id}', operationId: 'showTransportationTariffSurcharge', description: 'Return a tariff surcharge.', summary: 'Show a tariff surcharge', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(ref: '#/components/parameters/TransportationId')], responses: [
        new OA\Response(response: 200, description: 'Tariff surcharge', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/TransportationTariffSurcharge')])),
        new OA\Response(ref: '#/components/responses/TransportationNotFound', response: 404),
    ])]
    public function show(string $id): TariffSurchargeResource
    {
        $record = TmsTariffSurcharge::query()->findOrFail($id);
        $this->authorize('view', $record);

        return new TariffSurchargeResource($record);
    }

    #[OA\Put(path: '/api/v1/transportation/tariff-surcharges/{id}', operationId: 'updateTransportationTariffSurcharge', description: 'Change a tariff surcharge; only the fields sent are validated and changed.', summary: 'Update a tariff surcharge', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(ref: '#/components/parameters/TransportationId')], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/TransportationTariffSurchargeRequest')), responses: [
        new OA\Response(response: 200, description: 'Surcharge updated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/TransportationTariffSurcharge')])),
        new OA\Response(ref: '#/components/responses/TransportationNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/TransportationUnprocessable', response: 422),
    ])]
    public function update(TariffSurchargeRequest $request, string $id): TariffSurchargeResource
    {
        $record = TmsTariffSurcharge::query()->findOrFail($id);
        $this->authorize('update', $record);

        return new TariffSurchargeResource($this->service->update($record, $request->validated()));
    }

    #[OA\Delete(path: '/api/v1/transportation/tariff-surcharges/{id}', operationId: 'deleteTransportationTariffSurcharge', description: 'Delete a tariff surcharge (soft delete).', summary: 'Delete a tariff surcharge', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(ref: '#/components/parameters/TransportationId')], responses: [
        new OA\Response(response: 204, description: 'Surcharge deleted'),
        new OA\Response(ref: '#/components/responses/TransportationNotFound', response: 404),
    ])]
    public function destroy(string $id): Response
    {
        $record = TmsTariffSurcharge::query()->findOrFail($id);
        $this->authorize('delete', $record);
        $this->service->delete($record);

        return response()->noContent();
    }
}
