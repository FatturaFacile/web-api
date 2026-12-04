<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Requests\RecalculateRequest;
use Modules\MultiEchelonInventory\Services\InventoryOptimizationRunner;
use OpenApi\Attributes as OA;

/**
 * Runs the optimization now (the monthly schedule runs the same engine for every company).
 */
final class RecalculationController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly InventoryOptimizationRunner $runner) {}

    #[OA\Post(path: '/api/v1/inventory-optimization/recalculate', operationId: 'inventoryOptimizationRecalculate', summary: 'Recalculate the ABC x XYZ classification, the seasonal indices, the safety stocks and the transfer suggestions', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Recalculated'), new OA\Response(response: 403, description: 'Inventory manager required')])]
    public function store(RecalculateRequest $request): JsonResponse
    {
        $summary = $this->runner->run($request->validated('warehouse_id'));

        return $this->successResponse($summary, __('inventory_optimization.messages.recalculated'));
    }
}
