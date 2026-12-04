<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Transportation\Http\Controllers\Concerns\InteractsWithTransportation;
use Modules\Transportation\Http\Requests\ZoneRequest;
use Modules\Transportation\Http\Resources\ZoneResource;
use Modules\Transportation\Models\TmsZone;
use Modules\Transportation\Services\ZoneResolver;
use Modules\Transportation\Services\ZoneService;
use OpenApi\Attributes as OA;

/**
 * Rating zones: the global reference zones (read only) and the ones of the active company, with the postcode resolution of an address.
 */
final class ZoneController extends Controller
{
    use InteractsWithTransportation;

    public function __construct(private readonly ZoneService $service, private readonly ZoneResolver $resolver) {}

    #[OA\Get(path: '/api/v1/transportation/zones', operationId: 'listTransportationZones', description: 'Global reference zones and zones of the active company with their postcode prefixes. Filters: country, search.', summary: 'List rating zones', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(name: 'country', in: 'query', schema: new OA\Schema(type: 'string')), new OA\Parameter(name: 'search', in: 'query', schema: new OA\Schema(type: 'string'))], responses: [
        new OA\Response(response: 200, description: 'Zones', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/TransportationZone'))])),
        new OA\Response(ref: '#/components/responses/TransportationUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/TransportationForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', TmsZone::class);
        $filters = $request->validate(['country' => ['nullable', 'string', 'size:2'], 'search' => ['nullable', 'string', 'max:100']]);
        $tenantId = $this->tenantId();

        return ZoneResource::collection(
            TmsZone::query()
                ->with('prefixes')
                ->where(static fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
                ->when(isset($filters['country']), static fn ($query) => $query->where('country', strtoupper($filters['country'])))
                ->when(isset($filters['search']), static fn ($query) => $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', ['%'.strtolower($filters['search']).'%'])->orWhereRaw('LOWER(name) LIKE ?', ['%'.strtolower($filters['search']).'%'])))
                ->orderBy('country')
                ->orderBy('code')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Get(path: '/api/v1/transportation/zones/resolve', operationId: 'resolveTransportationZone', description: 'The rating zone of an address: the longest postcode prefix of the country that the postcode starts with (zone is null without a match).', summary: 'Resolve the zone of a postcode', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(name: 'country', in: 'query', required: true, schema: new OA\Schema(type: 'string')), new OA\Parameter(name: 'postcode', in: 'query', required: true, schema: new OA\Schema(type: 'string'))], responses: [
        new OA\Response(response: 200, description: 'The zone code', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', properties: [new OA\Property(property: 'zone', type: 'string', nullable: true)], type: 'object')])),
        new OA\Response(ref: '#/components/responses/TransportationUnprocessable', response: 422),
    ])]
    public function resolve(Request $request): JsonResponse
    {
        $this->authorize('viewAny', TmsZone::class);
        $data = $request->validate(['country' => ['required', 'string', 'size:2'], 'postcode' => ['required', 'string', 'max:12']]);

        return response()->json(['data' => ['zone' => $this->resolver->resolve($this->tenantId(), $data['country'], $data['postcode'])]]);
    }

    #[OA\Post(path: '/api/v1/transportation/zones', operationId: 'storeTransportationZone', description: 'Create a rating zone of the company.', summary: 'Create a zone', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/TransportationZoneRequest')), responses: [
        new OA\Response(response: 201, description: 'Zone created', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/TransportationZone')])),
        new OA\Response(ref: '#/components/responses/TransportationUnprocessable', response: 422),
    ])]
    public function store(ZoneRequest $request): JsonResponse
    {
        $this->authorize('create', TmsZone::class);

        return (new ZoneResource($this->service->create($this->tenantId(), $request->validated())->load('prefixes')))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/transportation/zones/{id}', operationId: 'showTransportationZone', description: 'Return a zone with its prefixes.', summary: 'Show a zone', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(ref: '#/components/parameters/TransportationId')], responses: [
        new OA\Response(response: 200, description: 'Zone', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/TransportationZone')])),
        new OA\Response(ref: '#/components/responses/TransportationNotFound', response: 404),
    ])]
    public function show(string $id): ZoneResource
    {
        $record = TmsZone::query()->with('prefixes')->findOrFail($id);
        abort_unless($record->tenant_id === null || $this->authorizeOwn('view', $record), 403);

        return new ZoneResource($record);
    }

    #[OA\Put(path: '/api/v1/transportation/zones/{id}', operationId: 'updateTransportationZone', description: 'Change a zone of the company; the global reference zones are read only (403).', summary: 'Update a zone', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(ref: '#/components/parameters/TransportationId')], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/TransportationZoneRequest')), responses: [
        new OA\Response(response: 200, description: 'Zone updated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/TransportationZone')])),
        new OA\Response(ref: '#/components/responses/TransportationNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/TransportationUnprocessable', response: 422),
    ])]
    public function update(ZoneRequest $request, string $id): ZoneResource
    {
        $record = TmsZone::query()->findOrFail($id);
        $this->authorize('update', $record);

        return new ZoneResource($this->service->update($record, $request->validated())->load('prefixes'));
    }

    #[OA\Delete(path: '/api/v1/transportation/zones/{id}', operationId: 'deleteTransportationZone', description: 'Delete a zone of the company and its prefixes; refused while a tariff band names the zone.', summary: 'Delete a zone', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], parameters: [new OA\Parameter(ref: '#/components/parameters/TransportationId')], responses: [
        new OA\Response(response: 204, description: 'Zone deleted'),
        new OA\Response(ref: '#/components/responses/TransportationNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/TransportationUnprocessable', response: 422),
    ])]
    public function destroy(string $id): Response
    {
        $record = TmsZone::query()->findOrFail($id);
        $this->authorize('delete', $record);
        $this->service->delete($record);

        return response()->noContent();
    }

    private function authorizeOwn(string $ability, TmsZone $record): bool
    {
        $this->authorize($ability, $record);

        return true;
    }
}
