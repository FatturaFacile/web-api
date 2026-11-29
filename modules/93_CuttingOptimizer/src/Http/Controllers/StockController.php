<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CuttingOptimizer\Application\Handlers\StockHandler;
use Modules\CuttingOptimizer\Application\Queries\CuttingQueries;
use Modules\CuttingOptimizer\Http\Controllers\Concerns\InteractsWithCutting;
use Modules\CuttingOptimizer\Http\Requests\DefectZonesRequest;
use Modules\CuttingOptimizer\Http\Requests\SaveRemnantRequest;
use Modules\CuttingOptimizer\Http\Requests\SaveStockProfileRequest;
use Modules\CuttingOptimizer\Http\Resources\RemnantResource;
use Modules\CuttingOptimizer\Http\Resources\StockProfileResource;
use Modules\CuttingOptimizer\Models\RemnantLot;
use Modules\CuttingOptimizer\Models\StockProfile;
use OpenApi\Attributes as OA;

/**
 * Commercial stock profiles / sheets and the WMS reusable remnant lots with their defect zone mapping.
 */
final class StockController extends Controller
{
    use ApiResponse;
    use InteractsWithCutting;

    #[OA\Get(path: '/api/v1/manufacturing/cutting-stock-profiles', operationId: 'cuttingProfilesIndex', summary: 'Commercial bars, profiles and sheets (filters: kind, material, active, search)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Profiles')])]
    public function profiles(CuttingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', StockProfile::class);

        return $this->paged($queries->profiles($this->filters(), $this->perPage()), StockProfileResource::class);
    }

    #[OA\Post(path: '/api/v1/manufacturing/cutting-stock-profiles', operationId: 'cuttingProfilesStore', summary: 'Create a stock profile or sheet format', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 201, description: 'Profile')])]
    public function storeProfile(SaveStockProfileRequest $request, StockHandler $handler): JsonResponse
    {
        Gate::authorize('create', StockProfile::class);

        return $this->createdResponse(new StockProfileResource($handler->createProfile($request->validated())), $this->message('profile_saved'));
    }

    #[OA\Get(path: '/api/v1/manufacturing/cutting-stock-profiles/{id}', operationId: 'cuttingProfilesShow', summary: 'A stock profile', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function showProfile(string $id, CuttingQueries $queries): JsonResponse
    {
        $profile = $queries->profile($id);
        Gate::authorize('view', $profile);

        return $this->successResponse(new StockProfileResource($profile), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/manufacturing/cutting-stock-profiles/{id}', operationId: 'cuttingProfilesUpdate', summary: 'Change a stock profile', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function updateProfile(SaveStockProfileRequest $request, string $id, StockHandler $handler): JsonResponse
    {
        Gate::authorize('update', StockProfile::query()->findOrFail($id));

        return $this->successResponse(new StockProfileResource($handler->updateProfile($id, $request->validated())), $this->message('profile_saved'));
    }

    #[OA\Delete(path: '/api/v1/manufacturing/cutting-stock-profiles/{id}', operationId: 'cuttingProfilesDestroy', summary: 'Delete a stock profile', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyProfile(string $id, StockHandler $handler): JsonResponse
    {
        Gate::authorize('delete', StockProfile::query()->findOrFail($id));
        $handler->deleteProfile($id);

        return $this->successResponse(null, $this->message('profile_deleted'));
    }

    #[OA\Get(path: '/api/v1/wms/reusable-remnants', operationId: 'wmsRemnantsIndex', summary: 'Reusable remnant lots (filters: status, kind, material, location, min_length, search)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Remnants')])]
    public function remnants(CuttingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', RemnantLot::class);

        return $this->paged($queries->remnants($this->filters(), $this->perPage()), RemnantResource::class);
    }

    #[OA\Post(path: '/api/v1/wms/reusable-remnants', operationId: 'wmsRemnantsStore', summary: 'Register a reusable remnant lot (barcode generated when omitted)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 201, description: 'Remnant')])]
    public function storeRemnant(SaveRemnantRequest $request, StockHandler $handler): JsonResponse
    {
        Gate::authorize('create', RemnantLot::class);

        return $this->createdResponse(new RemnantResource($handler->createRemnant($request->validated())), $this->message('remnant_saved'));
    }

    #[OA\Get(path: '/api/v1/wms/reusable-remnants/{id}', operationId: 'wmsRemnantsShow', summary: 'A reusable remnant lot', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Remnant')])]
    public function showRemnant(string $id, CuttingQueries $queries): JsonResponse
    {
        $lot = $queries->remnant($id);
        Gate::authorize('view', $lot);

        return $this->successResponse(new RemnantResource($lot), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/wms/reusable-remnants/{id}', operationId: 'wmsRemnantsUpdate', summary: 'Change a remnant lot (location, valuation, scrap it)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Remnant')])]
    public function updateRemnant(SaveRemnantRequest $request, string $id, StockHandler $handler): JsonResponse
    {
        Gate::authorize('update', RemnantLot::query()->findOrFail($id));

        return $this->successResponse(new RemnantResource($handler->updateRemnant($id, $request->validated())), $this->message('remnant_saved'));
    }

    #[OA\Put(path: '/api/v1/wms/reusable-remnants/{id}/defect-zones', operationId: 'wmsRemnantsDefectZones', summary: 'Map the surface defect zones (knots, cracks, veins) of a slab', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Remnant')])]
    public function defectZones(DefectZonesRequest $request, string $id, StockHandler $handler): JsonResponse
    {
        Gate::authorize('update', RemnantLot::query()->findOrFail($id));

        return $this->successResponse(new RemnantResource($handler->mapDefects($id, $request->validated('zones'))), $this->message('defects_saved'));
    }

    #[OA\Delete(path: '/api/v1/wms/reusable-remnants/{id}', operationId: 'wmsRemnantsDestroy', summary: 'Delete a remnant lot that is not reserved or consumed', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyRemnant(string $id, StockHandler $handler): JsonResponse
    {
        Gate::authorize('delete', RemnantLot::query()->findOrFail($id));
        $handler->deleteRemnant($id);

        return $this->successResponse(null, $this->message('remnant_deleted'));
    }
}
