<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Picking;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Picking\PackingScaleReadingRequest;
use Modules\Wms\Http\Requests\Picking\PackingStationRequest;
use Modules\Wms\Http\Requests\Picking\PickingFilterRequest;
use Modules\Wms\Http\Resources\Picking\PackingStationResource;
use Modules\Wms\Models\PackingStation;
use Modules\Wms\Picking\Services\PackingScaleService;
use Modules\Wms\Picking\Services\PackingStationService;
use OpenApi\Attributes as OA;

/**
 * Packing stations of the active company and their scales.
 */
final class PackingStationController extends Controller
{
    use InteractsWithWms;

    public function __construct(private readonly PackingStationService $service, private readonly PackingScaleService $scales) {}

    #[OA\Get(path: '/api/v1/wms/packing/stations', operationId: 'listPackingStations', description: 'Packing stations. Filters: warehouse_id, is_active, search.', summary: 'List packing stations', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], responses: [
        new OA\Response(response: 200, description: 'Packing stations'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(PickingFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', PackingStation::class);
        $filters = $request->validated();

        return PackingStationResource::collection(
            PackingStation::query()
                ->with(['warehouse:id,code,name'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['is_active']), static fn ($query) => $query->where('is_active', (bool) $filters['is_active']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $term = '%'.mb_strtolower(str_replace(['!', '%', '_'], ['!!', '!%', '!_'], (string) $filters['search'])).'%';
                    $query->whereRaw("(LOWER(COALESCE(code, '')) LIKE ? ESCAPE '!' OR LOWER(COALESCE(name, '')) LIKE ? ESCAPE '!')", [$term, $term]);
                })
                ->orderBy('code')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/packing/stations', operationId: 'storePackingStation', description: 'Creates a packing station.', summary: 'Create a packing station', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], responses: [
        new OA\Response(response: 201, description: 'Station created'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(PackingStationRequest $request): JsonResponse
    {
        $this->authorize('create', PackingStation::class);

        return (new PackingStationResource($this->service->create($this->tenantId(), $request->validated())->load('warehouse:id,code,name')))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/packing/stations/{id}', operationId: 'showPackingStation', description: 'Return a packing station.', summary: 'Show a packing station', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Station'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): PackingStationResource
    {
        $station = PackingStation::query()->with('warehouse:id,code,name')->findOrFail($id);
        $this->authorize('view', $station);

        return new PackingStationResource($station);
    }

    #[OA\Put(path: '/api/v1/wms/packing/stations/{id}', operationId: 'updatePackingStation', description: 'Changes a packing station.', summary: 'Update a packing station', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Station updated'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(PackingStationRequest $request, string $id): PackingStationResource
    {
        $station = PackingStation::query()->findOrFail($id);
        $this->authorize('update', $station);

        return new PackingStationResource($this->service->update($station, $request->validated())->load('warehouse:id,code,name'));
    }

    #[OA\Delete(path: '/api/v1/wms/packing/stations/{id}', operationId: 'deletePackingStation', description: 'Deletes a station without an open packing session.', summary: 'Delete a packing station', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Station deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function destroy(string $id): Response
    {
        $station = PackingStation::query()->findOrFail($id);
        $this->authorize('delete', $station);
        $this->service->delete($station);

        return response()->noContent();
    }

    #[OA\Get(path: '/api/v1/wms/packing/stations/{id}/scale', operationId: 'readPackingStationScale', description: 'The current reading of the scale of the station (bridge push or network scale); available=false when there is none.', summary: 'Read the station scale', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Scale reading'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function scale(string $id): JsonResponse
    {
        $station = PackingStation::query()->findOrFail($id);
        $this->authorize('view', $station);

        return response()->json(['data' => $this->scales->read($station)]);
    }

    #[OA\Post(path: '/api/v1/wms/packing/stations/{id}/scale-reading', operationId: 'pushPackingStationScaleReading', description: 'Stores a weight pushed by the serial bridge of the workbench.', summary: 'Push a scale reading', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Reading stored'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function pushScale(PackingScaleReadingRequest $request, string $id): JsonResponse
    {
        $station = PackingStation::query()->findOrFail($id);
        $this->authorize('update', $station);
        $this->scales->push($station, (string) $request->validated('weight_kg'));

        return response()->json(['data' => $this->scales->read($station->refresh())]);
    }
}
