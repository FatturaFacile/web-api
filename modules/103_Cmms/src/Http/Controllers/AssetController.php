<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\Cmms\Application\Queries\ReliabilityQuery;
use Modules\Cmms\Application\Services\AssetService;
use Modules\Cmms\Application\Services\MeterService;
use Modules\Cmms\Application\Services\SparePartService;
use Modules\Cmms\Domain\Enums\ReadingSource;
use Modules\Cmms\Http\Controllers\Concerns\InteractsWithCmms;
use Modules\Cmms\Http\Requests\ListFilterRequest;
use Modules\Cmms\Http\Requests\MeterReadingRequest;
use Modules\Cmms\Http\Requests\MoveAssetRequest;
use Modules\Cmms\Http\Requests\ReportRequest;
use Modules\Cmms\Http\Requests\SaveAssetRequest;
use Modules\Cmms\Http\Requests\SaveSparePartRequest;
use Modules\Cmms\Http\Resources\AssetResource;
use Modules\Cmms\Http\Resources\MeterReadingResource;
use Modules\Cmms\Http\Resources\SparePartResource;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsSparePart;
use OpenApi\Attributes as OA;

/**
 * Asset registry (plant > production line > machine > sub-assembly > component), its meters and its spare parts.
 */
final class AssetController extends Controller
{
    use ApiResponse;
    use InteractsWithCmms;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/cmms/assets', operationId: 'cmmsAssetsIndex', summary: 'Assets of the registry', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Assets')])]
    public function index(ListFilterRequest $request, AssetService $service): JsonResponse
    {
        Gate::authorize('viewAny', CmmsAsset::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), AssetResource::class);
    }

    #[OA\Get(path: '/api/v1/cmms/assets/tree', operationId: 'cmmsAssetsTree', summary: 'Nested asset hierarchy for the tree view', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Tree')])]
    public function tree(ListFilterRequest $request, AssetService $service): JsonResponse
    {
        Gate::authorize('viewAny', CmmsAsset::class);

        return $this->successResponse($service->tree($request->validated('root_id')), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/cmms/assets', operationId: 'cmmsAssetsStore', summary: 'Register an asset', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Asset')])]
    public function store(SaveAssetRequest $request, AssetService $service): JsonResponse
    {
        Gate::authorize('create', CmmsAsset::class);

        return $this->createdResponse(new AssetResource($service->create($request->validated(), $this->userId())), $this->message('asset_saved'));
    }

    #[OA\Get(path: '/api/v1/cmms/assets/{id}', operationId: 'cmmsAssetsShow', summary: 'An asset', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function show(string $id, AssetService $service): JsonResponse
    {
        $asset = $service->find($id);
        Gate::authorize('view', $asset);

        return $this->successResponse(new AssetResource($asset), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/cmms/assets/{id}', operationId: 'cmmsAssetsUpdate', summary: 'Change an asset', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function update(SaveAssetRequest $request, string $id, AssetService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AssetResource($service->update($id, $request->validated())), $this->message('asset_saved'));
    }

    #[OA\Delete(path: '/api/v1/cmms/assets/{id}', operationId: 'cmmsAssetsDestroy', summary: 'Delete an asset without children and without work orders', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, AssetService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('asset_deleted'));
    }

    #[OA\Post(path: '/api/v1/cmms/assets/{id}/move', operationId: 'cmmsAssetsMove', summary: 'Move an asset and its subtree under another parent', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function move(MoveAssetRequest $request, string $id, AssetService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AssetResource($service->move($id, $request->validated('parent_id'))), $this->message('asset_moved'));
    }

    #[OA\Get(path: '/api/v1/cmms/assets/{id}/summary', operationId: 'cmmsAssetsSummary', summary: 'KPI summary of an asset and its subtree', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Summary')])]
    public function summary(ReportRequest $request, string $id, AssetService $service, ReliabilityQuery $query): JsonResponse
    {
        $asset = $service->find($id);
        Gate::authorize('view', $asset);
        [$from, $to] = $query->period($request->validated('from'), $request->validated('to'));

        return $this->successResponse($query->summary($asset, $from, $to), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/cmms/assets/{id}/meter-readings', operationId: 'cmmsAssetsReadingsIndex', summary: 'Meter readings of an asset', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Readings')])]
    public function readings(string $id, AssetService $service, MeterService $meters): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->paged($meters->paginate($id, $this->perPage()), MeterReadingResource::class);
    }

    #[OA\Post(path: '/api/v1/cmms/assets/{id}/meter-readings', operationId: 'cmmsAssetsReadingsStore', summary: 'Enter a meter reading by hand', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Reading')])]
    public function storeReading(MeterReadingRequest $request, string $id, AssetService $service, MeterService $meters): JsonResponse
    {
        $asset = $service->find($id);
        Gate::authorize('update', $asset);
        $data = $request->validated();

        return $this->createdResponse(new MeterReadingResource($meters->record($asset, (float) $data['reading_value'], ReadingSource::Manual, $data['recorded_at'] ?? null, $this->userId(), null, $data['notes'] ?? null)), $this->message('reading_saved'));
    }

    #[OA\Get(path: '/api/v1/cmms/assets/{id}/spare-parts', operationId: 'cmmsAssetsSparePartsIndex', summary: 'Spare parts of the asset with the live stock availability', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Spare parts')])]
    public function spareParts(string $id, AssetService $service, SparePartService $parts): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse(SparePartResource::collection($parts->forAsset($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/cmms/assets/{id}/spare-parts', operationId: 'cmmsAssetsSparePartsStore', summary: 'Add a spare part to the bill of materials of the asset', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Spare part')])]
    public function storeSparePart(SaveSparePartRequest $request, string $id, AssetService $service, SparePartService $parts): JsonResponse
    {
        Gate::authorize('create', CmmsSparePart::class);
        $service->find($id);

        return $this->createdResponse(new SparePartResource($parts->create($id, $request->validated(), $this->userId())), $this->message('spare_part_saved'));
    }
}
