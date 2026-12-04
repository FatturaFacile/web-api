<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GroupConsolidation\Application\Handlers\CalculateIntercompanyUnrealizedInventoryProfitHandler;
use Modules\GroupConsolidation\Application\Queries\CalculateIntercompanyUnrealizedInventoryProfitQuery;
use Modules\GroupConsolidation\Application\Services\InputMaintenanceService;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Http\Controllers\Concerns\InteractsWithGroupConsolidation;
use Modules\GroupConsolidation\Http\Requests\SaveLotRequest;
use Modules\GroupConsolidation\Http\Resources\LotResource;
use OpenApi\Attributes as OA;

/**
 * Unrealized profit lots: intercompany inventory and fixed asset transfers with the profit and deferred tax asset they create.
 */
final class LotController extends Controller
{
    use ApiResponse;
    use InteractsWithGroupConsolidation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/inventory-eliminations', operationId: 'groupConsolidationLotsIndex', summary: 'Unrealized profit lots of the perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Lots')])]
    public function index(string $id, PerimeterGuard $guard, InputMaintenanceService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('view', $perimeter);

        return $this->successResponse(LotResource::collection($service->lots($perimeter)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters/{id}/inventory-eliminations', operationId: 'groupConsolidationLotsStore', summary: 'Add an unrealized profit lot (inventory or fixed asset)', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 201, description: 'Lot')])]
    public function store(SaveLotRequest $request, string $id, PerimeterGuard $guard, InputMaintenanceService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('update', $perimeter);

        return $this->createdResponse(new LotResource($service->createLot($perimeter, $request->validated(), $this->userId())), $this->message('lot_saved'));
    }

    #[OA\Put(path: '/api/v1/group-consolidation/inventory-eliminations/{lotId}', operationId: 'groupConsolidationLotsUpdate', summary: 'Change an unrealized profit lot', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Lot')])]
    public function update(SaveLotRequest $request, string $lotId, InputMaintenanceService $service): JsonResponse
    {
        Gate::authorize('update', $service->findLot($lotId));

        return $this->successResponse(new LotResource($service->updateLot($lotId, $request->validated(), $this->userId())), $this->message('lot_saved'));
    }

    #[OA\Delete(path: '/api/v1/group-consolidation/inventory-eliminations/{lotId}', operationId: 'groupConsolidationLotsDestroy', summary: 'Delete an unrealized profit lot', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $lotId, InputMaintenanceService $service): JsonResponse
    {
        Gate::authorize('delete', $service->findLot($lotId));
        $service->deleteLot($lotId, $this->userId());

        return $this->successResponse(null, $this->message('lot_deleted'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters/{id}/inventory-eliminations/calculate', operationId: 'groupConsolidationLotsCalculate', summary: 'Preview the unrealized profit and the deferred tax asset of the lots', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function calculate(string $id, PerimeterGuard $guard, CalculateIntercompanyUnrealizedInventoryProfitHandler $handler): JsonResponse
    {
        Gate::authorize('view', $guard->find($id));

        return $this->successResponse($handler->handle(new CalculateIntercompanyUnrealizedInventoryProfitQuery($id)), $this->message('lots_calculated'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters/{id}/inventory-eliminations/import-sources', operationId: 'groupConsolidationLotsImportSources', summary: 'Import the intragroup transactions of the intercompany module as unrealized profit lots', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 201, description: 'Lots')])]
    public function importSources(string $id, PerimeterGuard $guard, InputMaintenanceService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('update', $perimeter);

        return $this->createdResponse(LotResource::collection($service->importFromIntercompany($perimeter, $this->userId())), $this->message('lots_imported'));
    }
}
