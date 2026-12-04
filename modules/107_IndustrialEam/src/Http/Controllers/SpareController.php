<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialEam\Application\Services\SpareService;
use Modules\IndustrialEam\Http\Controllers\Concerns\InteractsWithEam;
use Modules\IndustrialEam\Http\Requests\ListFilterRequest;
use Modules\IndustrialEam\Http\Requests\SaveSpareRequest;
use Modules\IndustrialEam\Http\Resources\SpareResource;
use Modules\IndustrialEam\Models\EamCriticalSpare;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * MRO critical spare parts: configuration per asset, stock status against the minimum and the reorder alerts.
 */
final class SpareController extends Controller
{
    use ApiResponse;
    use InteractsWithEam;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eam/mro-spares', operationId: 'eamSparesIndex', summary: 'Critical spare parts with on hand, reserved and available stock and the health against the minimum', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Spare parts')])]
    public function index(ListFilterRequest $request, SpareService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamCriticalSpare::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage(), max(1, (int) $request->query('page', 1))), SpareResource::class);
    }

    #[OA\Get(path: '/api/v1/eam/mro-spares/alerts', operationId: 'eamSparesAlerts', summary: 'Critical spare parts at or under their minimum stock (reorder alerts)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Alerts')])]
    public function alerts(SpareService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamCriticalSpare::class);

        return $this->successResponse(SpareResource::collection($service->alerts()), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/eam/mro-spares', operationId: 'eamSparesStore', summary: 'Configure a critical spare part of an asset', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 201, description: 'Spare part')])]
    public function store(SaveSpareRequest $request, SpareService $service): JsonResponse
    {
        Gate::authorize('create', EamCriticalSpare::class);

        return $this->successResponse(new SpareResource($service->create($request->validated(), $this->userId())), $this->message('spare_saved'), Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/eam/mro-spares/{id}', operationId: 'eamSparesUpdate', summary: 'Change the minimum stock, the reorder quantity or the lead time of a critical spare part', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Spare part')])]
    public function update(string $id, SaveSpareRequest $request, SpareService $service): JsonResponse
    {
        Gate::authorize('create', EamCriticalSpare::class);

        return $this->successResponse(new SpareResource($service->update($id, $request->validated(), $this->userId())), $this->message('spare_saved'));
    }

    #[OA\Delete(path: '/api/v1/eam/mro-spares/{id}', operationId: 'eamSparesDestroy', summary: 'Remove a critical spare part configuration', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, SpareService $service): JsonResponse
    {
        Gate::authorize('create', EamCriticalSpare::class);
        $service->delete($id);

        return $this->successResponse(null, $this->message('spare_deleted'));
    }
}
