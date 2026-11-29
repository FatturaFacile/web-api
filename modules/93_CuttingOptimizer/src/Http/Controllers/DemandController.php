<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CuttingOptimizer\Application\Handlers\JobHandler;
use Modules\CuttingOptimizer\Application\Queries\CuttingQueries;
use Modules\CuttingOptimizer\Http\Controllers\Concerns\InteractsWithCutting;
use Modules\CuttingOptimizer\Http\Requests\ImportDemandRequest;
use Modules\CuttingOptimizer\Http\Requests\SaveDemandItemsRequest;
use Modules\CuttingOptimizer\Http\Requests\UpdateDemandItemRequest;
use Modules\CuttingOptimizer\Http\Resources\DemandItemResource;
use Modules\CuttingOptimizer\Models\DemandItem;
use OpenApi\Attributes as OA;

/**
 * Demand items of a job: manual entry, batch import from production orders (Mod 064) or a quote, change and delete.
 */
final class DemandController extends Controller
{
    use ApiResponse;
    use InteractsWithCutting;

    #[OA\Get(path: '/api/v1/manufacturing/cutting-jobs/{id}/demand-items', operationId: 'cuttingDemandIndex', summary: 'Demand items of a job', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Items')])]
    public function index(string $id, CuttingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', DemandItem::class);

        return $this->successResponse(DemandItemResource::collection($queries->items($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/cutting-jobs/{id}/demand-items', operationId: 'cuttingDemandStore', summary: 'Add manual demand items (length, width, angles, grain, DXF contour)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 201, description: 'Items')])]
    public function store(SaveDemandItemsRequest $request, string $id, JobHandler $handler): JsonResponse
    {
        Gate::authorize('create', DemandItem::class);

        return $this->createdResponse(DemandItemResource::collection($handler->addItems($id, $request->validated('items'))), $this->message('items_saved'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/cutting-jobs/{id}/demand-items/import', operationId: 'cuttingDemandImport', summary: 'Batch import the cut lines of several production orders or of a quote', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 201, description: 'Items')])]
    public function import(ImportDemandRequest $request, string $id, JobHandler $handler): JsonResponse
    {
        Gate::authorize('create', DemandItem::class);

        return $this->createdResponse(DemandItemResource::collection($handler->importSources($id, $request->validated('sources'))), $this->message('items_imported'));
    }

    #[OA\Put(path: '/api/v1/manufacturing/cutting-jobs/{id}/demand-items/{itemId}', operationId: 'cuttingDemandUpdate', summary: 'Change a demand item', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Item')])]
    public function update(UpdateDemandItemRequest $request, string $id, string $itemId, JobHandler $handler): JsonResponse
    {
        Gate::authorize('update', DemandItem::query()->findOrFail($itemId));

        return $this->successResponse(new DemandItemResource($handler->updateItem($id, $itemId, $request->validated())), $this->message('items_saved'));
    }

    #[OA\Delete(path: '/api/v1/manufacturing/cutting-jobs/{id}/demand-items/{itemId}', operationId: 'cuttingDemandDestroy', summary: 'Delete a demand item', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, string $itemId, JobHandler $handler): JsonResponse
    {
        Gate::authorize('delete', DemandItem::query()->findOrFail($itemId));
        $handler->deleteItem($id, $itemId);

        return $this->successResponse(null, $this->message('item_deleted'));
    }
}
