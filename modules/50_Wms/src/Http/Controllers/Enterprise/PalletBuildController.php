<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Enterprise;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Enterprise\Services\PalletConsolidationService;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest;
use Modules\Wms\Http\Requests\Enterprise\PalletConsolidationRequest;
use Modules\Wms\Http\Requests\Picking\PickingActionRequest;
use Modules\Wms\Http\Resources\Enterprise\PalletBuildResource;
use Modules\Wms\Models\WmsPalletBuild;
use OpenApi\Attributes as OA;

/**
 * Multi-order pallet consolidation: plan the pallets of the closed parcels that go to the same destination with the same
 * carrier, build them as load units, and take a built pallet apart.
 */
final class PalletBuildController extends Controller
{
    use InteractsWithWms;

    public function __construct(private readonly PalletConsolidationService $service) {}

    #[OA\Post(path: '/api/v1/wms/pallet-builds/plan', operationId: 'planWmsPalletBuilds', description: 'Plans the pallets of the closed, not yet palletized parcels of a warehouse, grouped by destination (country and postal code, or the whole address) and carrier, within the weight, height and footprint limits; non-stackable parcels stay in the top layer. Nothing is created.', summary: 'Plan pallet consolidation', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Pallets'], responses: [
        new OA\Response(response: 200, description: 'Pallet plan'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function plan(PalletConsolidationRequest $request): JsonResponse
    {
        $this->authorize('viewAny', WmsPalletBuild::class);

        return response()->json(['data' => $this->service->plan($this->tenantId(), $this->criteria($request))]);
    }

    #[OA\Post(path: '/api/v1/wms/pallet-builds', operationId: 'storeWmsPalletBuilds', description: 'Builds the planned pallets: one load unit (LPN and SSCC) per pallet with the parcels pinned to their layer, so a parcel is never palletized twice.', summary: 'Build the planned pallets', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Pallets'], responses: [
        new OA\Response(response: 201, description: 'Pallets built'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(PalletConsolidationRequest $request): JsonResponse
    {
        $this->authorize('create', WmsPalletBuild::class);
        $builds = $this->service->build($this->tenantId(), $this->criteria($request), $request->validated('bin_id'));

        return PalletBuildResource::collection($builds)->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/pallet-builds', operationId: 'listWmsPalletBuilds', description: 'Built pallets. Filters: warehouse_id, status, search (destination or carrier).', summary: 'List built pallets', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Pallets'], responses: [
        new OA\Response(response: 200, description: 'Built pallets'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(EnterpriseFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsPalletBuild::class);
        $filters = $request->validated();

        return PalletBuildResource::collection(
            WmsPalletBuild::query()
                ->with(PalletConsolidationService::Relations)
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $term = '%'.mb_strtolower(str_replace(['!', '%', '_'], ['!!', '!%', '!_'], (string) $filters['search'])).'%';
                    $query->whereRaw("(LOWER(COALESCE(destination_key, '')) LIKE ? ESCAPE '!' OR LOWER(COALESCE(carrier, '')) LIKE ? ESCAPE '!')", [$term, $term]);
                })
                ->orderByDesc('created_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Get(path: '/api/v1/wms/pallet-builds/{id}', operationId: 'showWmsPalletBuild', description: 'A built pallet with its parcels by layer.', summary: 'Show a built pallet', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Pallets'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Built pallet'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): PalletBuildResource
    {
        $build = WmsPalletBuild::query()->with(PalletConsolidationService::Relations)->findOrFail($id);
        $this->authorize('view', $build);

        return new PalletBuildResource($build);
    }

    #[OA\Post(path: '/api/v1/wms/pallet-builds/{id}/dissolve', operationId: 'dissolveWmsPalletBuild', description: 'Takes a built pallet apart: its parcels are free for another pallet and its load unit is deleted. Refused once the load unit is staged or shipped.', summary: 'Dissolve a built pallet', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Pallets'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Pallet dissolved'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function dissolve(PickingActionRequest $request, string $id): PalletBuildResource
    {
        $build = WmsPalletBuild::query()->findOrFail($id);
        $this->authorize('update', $build);

        return new PalletBuildResource($this->service->dissolve($build));
    }

    /**
     * @return array{warehouse_id: string, sales_order_ids?: list<string>|null, destination_keys?: list<string>|null, carrier?: string|null, group_by?: string|null, container_type?: string|null, max_weight_kg?: string|float|int|null, max_height_cm?: string|float|int|null}
     */
    private function criteria(PalletConsolidationRequest $request): array
    {
        /** @var array{warehouse_id: string, sales_order_ids?: list<string>|null, destination_keys?: list<string>|null, carrier?: string|null, group_by?: string|null, container_type?: string|null, max_weight_kg?: string|float|int|null, max_height_cm?: string|float|int|null} $criteria */
        $criteria = array_diff_key($request->validated(), ['bin_id' => true]);

        return $criteria;
    }
}
