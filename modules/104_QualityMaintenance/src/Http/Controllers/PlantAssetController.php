<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\FilterRequest;
use Modules\QualityMaintenance\Http\Requests\RecordMeterRequest;
use Modules\QualityMaintenance\Http\Requests\SaveAssetProfileRequest;
use Modules\QualityMaintenance\Http\Resources\AssetHistoryResource;
use Modules\QualityMaintenance\Http\Resources\ConditionReadingResource;
use Modules\QualityMaintenance\Http\Resources\PlantAssetResource;
use Modules\QualityMaintenance\Models\PlantAssetProfile;
use Modules\QualityMaintenance\Services\ConditionMonitoringService;
use Modules\QualityMaintenance\Services\PlantAssetService;
use OpenApi\Attributes as OA;

/**
 * Plant asset profiles: criticality, status, tree, meters and history.
 */
final class PlantAssetController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/assets', operationId: 'qmcAssetsIndex', summary: 'Plant assets (flat paginated list, or nested with tree=1)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Plant assets')])]
    public function index(FilterRequest $request, PlantAssetService $service): JsonResponse
    {
        Gate::authorize('viewAny', PlantAssetProfile::class);
        $filters = $request->validated();

        if (! empty($filters['tree'])) {
            return $this->successResponse(PlantAssetResource::collection($service->tree($filters)), $this->message('listed'));
        }

        return $this->paged($service->paginate($filters, $this->perPage(50)), PlantAssetResource::class);
    }

    #[OA\Get(path: '/api/v1/qmc/assets/{assetId}/profile', operationId: 'qmcAssetsProfileShow', summary: 'Plant profile of an asset (defaults when it has none)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Plant asset')])]
    public function showProfile(string $assetId, PlantAssetService $service): JsonResponse
    {
        Gate::authorize('viewAny', PlantAssetProfile::class);

        return $this->successResponse(new PlantAssetResource($service->profile($assetId)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/qmc/assets/{assetId}/profile', operationId: 'qmcAssetsProfileSave', summary: 'Create or change the plant profile of an asset', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Plant asset')])]
    public function saveProfile(SaveAssetProfileRequest $request, string $assetId, PlantAssetService $service): JsonResponse
    {
        Gate::authorize('create', PlantAssetProfile::class);

        return $this->successResponse(new PlantAssetResource($service->saveProfile($assetId, $request->validated())), $this->message('asset_saved'));
    }

    #[OA\Post(path: '/api/v1/qmc/assets/{assetId}/meter', operationId: 'qmcAssetsMeter', summary: 'Update running hours and cycles (also written as meter readings)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Plant asset')])]
    public function recordMeter(RecordMeterRequest $request, string $assetId, PlantAssetService $service): JsonResponse
    {
        Gate::authorize('create', PlantAssetProfile::class);

        return $this->successResponse(new PlantAssetResource($service->recordMeter($assetId, $request->validated(), $this->userId())), $this->message('meter_recorded'));
    }

    #[OA\Get(path: '/api/v1/qmc/assets/{assetId}/history', operationId: 'qmcAssetsHistory', summary: 'Plans, work orders, meter and condition readings of an asset', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Asset history')])]
    public function history(string $assetId, PlantAssetService $service): JsonResponse
    {
        Gate::authorize('viewAny', PlantAssetProfile::class);

        return $this->successResponse(new AssetHistoryResource($service->history($assetId)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/qmc/assets/{assetId}/readings', operationId: 'qmcAssetsReadings', summary: 'Condition readings of an asset', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated condition readings')])]
    public function readings(FilterRequest $request, string $assetId, ConditionMonitoringService $service): JsonResponse
    {
        Gate::authorize('viewAny', PlantAssetProfile::class);

        return $this->paged($service->paginateReadings([...$request->validated(), 'asset_id' => $assetId], $this->perPage(50)), ConditionReadingResource::class);
    }
}
