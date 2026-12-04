<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Picking;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Picking\CartonTypeRequest;
use Modules\Wms\Http\Requests\Picking\PickingFilterRequest;
use Modules\Wms\Http\Resources\Picking\CartonTypeResource;
use Modules\Wms\Models\WmsCartonType;
use Modules\Wms\Picking\Services\CartonTypeService;
use OpenApi\Attributes as OA;

/**
 * The carton-type master of the packing workbench: the boxes the cartonization proposes parcels from.
 */
final class CartonTypeController extends Controller
{
    use InteractsWithWms;

    public function __construct(private readonly CartonTypeService $service) {}

    #[OA\Get(path: '/api/v1/wms/packing/carton-types', operationId: 'listWmsCartonTypes', description: 'Carton types of the company. Filters: is_active, search.', summary: 'List carton types', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], responses: [
        new OA\Response(response: 200, description: 'Carton types'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(PickingFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsCartonType::class);
        $filters = $request->validated();

        return CartonTypeResource::collection(
            WmsCartonType::query()
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['is_active']), static fn ($query) => $query->where('is_active', (bool) $filters['is_active']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $term = '%'.mb_strtolower(str_replace(['!', '%', '_'], ['!!', '!%', '!_'], (string) $filters['search'])).'%';
                    $query->whereRaw("(LOWER(COALESCE(code, '')) LIKE ? ESCAPE '!' OR LOWER(COALESCE(name, '')) LIKE ? ESCAPE '!')", [$term, $term]);
                })
                ->orderBy('code')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/packing/carton-types', operationId: 'storeWmsCartonType', description: 'Creates a carton type: inner dimensions in centimeters, tare and maximum gross weight in kilograms.', summary: 'Create a carton type', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], responses: [
        new OA\Response(response: 201, description: 'Carton type created'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(CartonTypeRequest $request): JsonResponse
    {
        $this->authorize('create', WmsCartonType::class);

        return (new CartonTypeResource($this->service->create($this->tenantId(), $request->validated())))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/packing/carton-types/{id}', operationId: 'showWmsCartonType', description: 'Return a carton type.', summary: 'Show a carton type', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Carton type'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): CartonTypeResource
    {
        $type = WmsCartonType::query()->findOrFail($id);
        $this->authorize('view', $type);

        return new CartonTypeResource($type);
    }

    #[OA\Put(path: '/api/v1/wms/packing/carton-types/{id}', operationId: 'updateWmsCartonType', description: 'Changes a carton type.', summary: 'Update a carton type', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Carton type updated'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(CartonTypeRequest $request, string $id): CartonTypeResource
    {
        $type = WmsCartonType::query()->findOrFail($id);
        $this->authorize('update', $type);

        return new CartonTypeResource($this->service->update($type, $request->validated()));
    }

    #[OA\Delete(path: '/api/v1/wms/packing/carton-types/{id}', operationId: 'deleteWmsCartonType', description: 'Deletes a carton type; parcels already packed keep the dimensions they were packed with.', summary: 'Delete a carton type', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Carton type deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function destroy(string $id): Response
    {
        $type = WmsCartonType::query()->findOrFail($id);
        $this->authorize('delete', $type);
        $this->service->delete($type);

        return response()->noContent();
    }
}
