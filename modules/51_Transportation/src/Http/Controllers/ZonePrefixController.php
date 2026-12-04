<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Transportation\Http\Controllers\Concerns\InteractsWithTransportation;
use Modules\Transportation\Http\Requests\ZonePrefixRequest;
use Modules\Transportation\Http\Resources\ZonePrefixResource;
use Modules\Transportation\Models\TmsZonePrefix;
use Modules\Transportation\Services\ZonePrefixService;
use OpenApi\Attributes as OA;

/**
 * Postcode prefixes of the rating zones of the active company (the global reference prefixes are read only).
 */
final class ZonePrefixController extends Controller
{
    use InteractsWithTransportation;

    public function __construct(private readonly ZonePrefixService $service) {}

    #[OA\Get(path: '/api/v1/transportation/zone-prefixes', operationId: 'listTransportationZonePrefixes', description: 'Postcode prefixes of the global reference zones and of the zones of the company. Filters: zone_id, country.', summary: 'List zone postcode prefixes', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(name: 'zone_id', in: 'query', schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'country', in: 'query', schema: new OA\Schema(type: 'string'))], responses: [
        new OA\Response(response: 200, description: 'Zone prefixes', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/TransportationZonePrefix'))])),
        new OA\Response(ref: '#/components/responses/TransportationForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', TmsZonePrefix::class);
        $filters = $request->validate(['zone_id' => ['nullable', 'uuid'], 'country' => ['nullable', 'string', 'size:2']]);
        $tenantId = $this->tenantId();

        return ZonePrefixResource::collection(
            TmsZonePrefix::query()
                ->where(static fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
                ->when(isset($filters['zone_id']), static fn ($query) => $query->where('zone_id', $filters['zone_id']))
                ->when(isset($filters['country']), static fn ($query) => $query->where('country', strtoupper($filters['country'])))
                ->orderBy('country')
                ->orderBy('postcode_prefix')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/transportation/zone-prefixes', operationId: 'storeTransportationZonePrefix', description: 'Add a postcode prefix to a zone of the company.', summary: 'Create a zone prefix', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/TransportationZonePrefixRequest')), responses: [
        new OA\Response(response: 201, description: 'Prefix created', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/TransportationZonePrefix')])),
        new OA\Response(ref: '#/components/responses/TransportationUnprocessable', response: 422),
    ])]
    public function store(ZonePrefixRequest $request): JsonResponse
    {
        $this->authorize('create', TmsZonePrefix::class);

        return (new ZonePrefixResource($this->service->create($this->tenantId(), $request->validated())))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/transportation/zone-prefixes/{id}', operationId: 'updateTransportationZonePrefix', description: 'Change a postcode prefix of a zone of the company.', summary: 'Update a zone prefix', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(ref: '#/components/parameters/TransportationId')], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/TransportationZonePrefixRequest')), responses: [
        new OA\Response(response: 200, description: 'Prefix updated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/TransportationZonePrefix')])),
        new OA\Response(ref: '#/components/responses/TransportationNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/TransportationUnprocessable', response: 422),
    ])]
    public function update(ZonePrefixRequest $request, string $id): ZonePrefixResource
    {
        $record = TmsZonePrefix::query()->findOrFail($id);
        $this->authorize('update', $record);

        return new ZonePrefixResource($this->service->update($record, $request->validated()));
    }

    #[OA\Delete(path: '/api/v1/transportation/zone-prefixes/{id}', operationId: 'deleteTransportationZonePrefix', description: 'Delete a postcode prefix of a zone of the company.', summary: 'Delete a zone prefix', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(ref: '#/components/parameters/TransportationId')], responses: [
        new OA\Response(response: 204, description: 'Prefix deleted'),
        new OA\Response(ref: '#/components/responses/TransportationNotFound', response: 404),
    ])]
    public function destroy(string $id): Response
    {
        $record = TmsZonePrefix::query()->findOrFail($id);
        $this->authorize('delete', $record);
        $this->service->delete($record);

        return response()->noContent();
    }
}
