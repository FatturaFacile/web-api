<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Requests\UpdatePolicyRequest;
use Modules\MultiEchelonInventory\Http\Requests\WarehouseScopeRequest;
use Modules\MultiEchelonInventory\Http\Resources\PolicyResource;
use Modules\MultiEchelonInventory\Services\OptimizationPolicyService;
use OpenApi\Attributes as OA;

/**
 * Optimization policies: the default of the company and the overrides per warehouse.
 */
final class PolicyController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly OptimizationPolicyService $policies) {}

    #[OA\Get(path: '/api/v1/inventory-optimization/policies', operationId: 'inventoryOptimizationPoliciesShow', summary: 'The default optimization policy and the policies of the warehouses', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Policies')])]
    public function show(WarehouseScopeRequest $request): JsonResponse
    {
        $all = $this->policies->all();

        return $this->successResponse([
            'default' => (new PolicyResource($all['default']))->resolve(),
            'warehouses' => PolicyResource::collection(collect($all['warehouses']))->resolve(),
        ], __('inventory_optimization.messages.ok'));
    }

    #[OA\Put(path: '/api/v1/inventory-optimization/policies', operationId: 'inventoryOptimizationPoliciesUpdate', summary: 'Save the default policy, or the policy of one warehouse', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Policy saved'), new OA\Response(response: 422, description: 'Validation')])]
    public function update(UpdatePolicyRequest $request): JsonResponse
    {
        $data = $request->validated();
        $policy = $this->policies->save($data, $data['warehouse_id'] ?? null, $request->user()?->id);

        return $this->successResponse(new PolicyResource($policy), __('inventory_optimization.messages.policy_saved'));
    }
}
