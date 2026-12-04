<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Controllers\Concerns\RespondsWithPages;
use Modules\MultiEchelonInventory\Http\Requests\MatrixItemsRequest;
use Modules\MultiEchelonInventory\Http\Requests\SeasonalIndicesRequest;
use Modules\MultiEchelonInventory\Http\Requests\WarehouseScopeRequest;
use Modules\MultiEchelonInventory\Http\Resources\ClassificationResource;
use Modules\MultiEchelonInventory\Http\Resources\SeasonalIndexResource;
use Modules\MultiEchelonInventory\Services\OptimizationQueryService;
use OpenApi\Attributes as OA;

/**
 * The 9-quadrant ABC x XYZ matrix, the classified items of a quadrant and the seasonal indices.
 */
final class MatrixController extends Controller
{
    use ApiResponse;
    use RespondsWithPages;

    public function __construct(private readonly OptimizationQueryService $queries) {}

    #[OA\Get(path: '/api/v1/inventory-optimization/matrix', operationId: 'inventoryOptimizationMatrix', summary: 'The 9-quadrant ABC x XYZ matrix: items, stock value, share and service level per quadrant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Matrix')])]
    public function summary(WarehouseScopeRequest $request): JsonResponse
    {
        return $this->successResponse($this->queries->matrix($request->validated('warehouse_id')), __('inventory_optimization.messages.ok'));
    }

    #[OA\Get(path: '/api/v1/inventory-optimization/matrix/items', operationId: 'inventoryOptimizationMatrixItems', summary: 'Paginated item classifications, filterable by quadrant, warehouse and search', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Classified items')])]
    public function items(MatrixItemsRequest $request): JsonResponse
    {
        return $this->pageResponse($this->queries->matrixItems($request->validated()), ClassificationResource::class);
    }

    #[OA\Get(path: '/api/v1/inventory-optimization/seasonal-indices', operationId: 'inventoryOptimizationSeasonalIndices', summary: 'Seasonal demand indices per item, warehouse and month', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Indices')])]
    public function seasonalIndices(SeasonalIndicesRequest $request): JsonResponse
    {
        $indices = $this->queries->seasonalIndices($request->validated('stock_item_id'), $request->validated('warehouse_id'));

        return $this->successResponse(SeasonalIndexResource::collection(collect($indices)), __('inventory_optimization.messages.ok'));
    }
}
