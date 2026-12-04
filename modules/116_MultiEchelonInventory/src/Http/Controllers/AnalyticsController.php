<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Requests\SimulateRequest;
use Modules\MultiEchelonInventory\Http\Requests\WarehouseScopeRequest;
use Modules\MultiEchelonInventory\Http\Resources\PolicyResource;
use Modules\MultiEchelonInventory\Services\OptimizationAnalyticsService;
use Modules\MultiEchelonInventory\Services\OptimizationPolicyService;
use OpenApi\Attributes as OA;

/**
 * Working capital, inventory turnover, SLOB ageing and the service level what-if simulator.
 */
final class AnalyticsController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly OptimizationAnalyticsService $analytics, private readonly OptimizationPolicyService $policies) {}

    #[OA\Get(path: '/api/v1/inventory-optimization/analytics', operationId: 'inventoryOptimizationAnalytics', summary: 'Immobilized capital, inventory turnover (ITR), days sales of inventory and the SLOB breakdown', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Analytics')])]
    public function show(WarehouseScopeRequest $request): JsonResponse
    {
        return $this->successResponse($this->analytics->analytics($request->validated('warehouse_id')), __('inventory_optimization.messages.ok'));
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/simulate', operationId: 'inventoryOptimizationSimulate', summary: 'What-if: the working capital delta of other target service levels per quadrant (no change to the policy)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function simulate(SimulateRequest $request): JsonResponse
    {
        $data = $request->validated();

        return $this->successResponse($this->analytics->simulate($data['warehouse_id'] ?? null, $data['service_levels']), __('inventory_optimization.messages.simulated'));
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/simulate/apply', operationId: 'inventoryOptimizationSimulateApply', summary: 'Apply the simulated service levels to the policy', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Policy updated'), new OA\Response(response: 403, description: 'Inventory manager required')])]
    public function apply(SimulateRequest $request): JsonResponse
    {
        $data = $request->validated();
        $policy = $this->policies->applyServiceLevels($data['service_levels'], $data['warehouse_id'] ?? null, $request->user()?->id);

        return $this->successResponse(new PolicyResource($policy), __('inventory_optimization.messages.simulation_applied'));
    }
}
