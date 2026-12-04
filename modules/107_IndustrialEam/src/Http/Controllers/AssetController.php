<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialEam\Application\Services\AssetService;
use Modules\IndustrialEam\Application\Services\CounterService;
use Modules\IndustrialEam\Application\Services\EamKpiCalculatorService;
use Modules\IndustrialEam\Application\Services\WorkOrderService;
use Modules\IndustrialEam\Http\Controllers\Concerns\InteractsWithEam;
use Modules\IndustrialEam\Http\Requests\CounterReadingRequest;
use Modules\IndustrialEam\Http\Requests\ListFilterRequest;
use Modules\IndustrialEam\Http\Requests\SaveAssetRequest;
use Modules\IndustrialEam\Http\Resources\AssetResource;
use Modules\IndustrialEam\Http\Resources\WorkOrderResource;
use Modules\IndustrialEam\Models\EamAsset;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * The functional asset hierarchy of the plant: CRUD, the tree, the QR lookup, the counters and the reliability KPIs.
 */
final class AssetController extends Controller
{
    use ApiResponse;
    use InteractsWithEam;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eam/assets', operationId: 'eamAssetsIndex', summary: 'Assets of the plant (filters: q, status, criticality, level, parent, jurisdiction)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Assets')])]
    public function index(ListFilterRequest $request, AssetService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamAsset::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), AssetResource::class);
    }

    #[OA\Get(path: '/api/v1/eam/assets/tree', operationId: 'eamAssetsTree', summary: 'The whole hierarchy plant > department > line > machine > sub-assembly as nested nodes', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Tree')])]
    public function tree(AssetService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamAsset::class);

        return $this->successResponse(AssetResource::collection($service->tree()), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eam/assets/by-qr/{tag}', operationId: 'eamAssetsByQr', summary: 'Asset behind a scanned QR tag', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function byQr(string $tag, AssetService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamAsset::class);

        return $this->successResponse(new AssetResource($service->findByQr($tag)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/eam/assets', operationId: 'eamAssetsStore', summary: 'Register an asset in the hierarchy', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 201, description: 'Asset')])]
    public function store(SaveAssetRequest $request, AssetService $service): JsonResponse
    {
        Gate::authorize('create', EamAsset::class);

        return $this->successResponse(new AssetResource($service->create($request->validated(), $this->userId())), $this->message('asset_saved'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/eam/assets/{id}', operationId: 'eamAssetsShow', summary: 'One asset', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function show(string $id, AssetService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamAsset::class);

        return $this->successResponse(new AssetResource($service->find($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/eam/assets/{id}', operationId: 'eamAssetsUpdate', summary: 'Change an asset', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function update(string $id, SaveAssetRequest $request, AssetService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AssetResource($service->update($id, $request->validated(), $this->userId())), $this->message('asset_saved'));
    }

    #[OA\Delete(path: '/api/v1/eam/assets/{id}', operationId: 'eamAssetsDestroy', summary: 'Delete an asset without children or open work orders', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, AssetService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('asset_deleted'));
    }

    #[OA\Post(path: '/api/v1/eam/assets/{id}/counters', operationId: 'eamAssetsCounters', summary: 'Record running hours, strokes and IoT metrics of an asset (manual, MES, IoT or API)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function counters(string $id, CounterReadingRequest $request, CounterService $counters, AssetService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $counters->record($id, $request->validated(), $this->userId());

        return $this->successResponse(new AssetResource($service->find($id)), $this->message('counters_saved'));
    }

    #[OA\Get(path: '/api/v1/eam/assets/{id}/kpis', operationId: 'eamAssetsKpis', summary: 'MTBF, MTTR, availability and annual maintenance cost against the replacement value of an asset', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'KPIs')])]
    public function kpis(string $id, AssetService $service, EamKpiCalculatorService $kpis, WorkOrderService $workOrders): JsonResponse
    {
        Gate::authorize('viewAny', EamAsset::class);

        $asset = $service->find($id);

        return $this->successResponse(
            ['asset_id' => (string) $asset->id] + $kpis->compute($asset) + ['recent_work_orders' => WorkOrderResource::collection($workOrders->recentForAsset((string) $asset->id))],
            $this->message('loaded'),
        );
    }
}
