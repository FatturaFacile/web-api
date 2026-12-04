<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Controllers\Concerns\RespondsWithPages;
use Modules\MultiEchelonInventory\Http\Requests\ParametersRequest;
use Modules\MultiEchelonInventory\Http\Resources\ParameterResource;
use Modules\MultiEchelonInventory\Http\Resources\SeasonalIndexResource;
use Modules\MultiEchelonInventory\Services\OptimizationQueryService;
use OpenApi\Attributes as OA;

/**
 * Dynamic safety stock, reorder point and EOQ per item and warehouse, with the seasonality and the lead time breakdown of one calculation.
 */
final class ParameterController extends Controller
{
    use ApiResponse;
    use RespondsWithPages;

    public function __construct(private readonly OptimizationQueryService $queries) {}

    #[OA\Get(path: '/api/v1/inventory-optimization/parameters', operationId: 'inventoryOptimizationParameters', summary: 'Safety stock, reorder point and EOQ per item and warehouse', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Parameters')])]
    public function index(ParametersRequest $request): JsonResponse
    {
        return $this->pageResponse($this->queries->parameters($request->validated()), ParameterResource::class);
    }

    #[OA\Get(path: '/api/v1/inventory-optimization/parameters/{id}', operationId: 'inventoryOptimizationParametersShow', summary: 'One calculation with its 12-month seasonality and the supplier lead time breakdown', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Calculation'), new OA\Response(response: 404, description: 'Unknown calculation')])]
    public function show(string $id): JsonResponse
    {
        $detail = $this->queries->parameterDetail($id);

        return $this->successResponse(
            (new ParameterResource($detail['calculation']))->resolve() + [
                'seasonality' => SeasonalIndexResource::collection(collect($detail['seasonality']))->resolve(),
                'lead_time' => $detail['lead_time'],
            ],
            __('inventory_optimization.messages.ok'),
        );
    }
}
