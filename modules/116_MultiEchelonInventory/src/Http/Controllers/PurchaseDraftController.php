<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Controllers\Concerns\RespondsWithPages;
use Modules\MultiEchelonInventory\Http\Requests\CreatePurchaseDraftsRequest;
use Modules\MultiEchelonInventory\Http\Resources\PurchaseDraftExecutionResource;
use Modules\MultiEchelonInventory\Models\PurchaseDraftExecution;
use Modules\MultiEchelonInventory\Services\PurchaseDraftService;
use OpenApi\Attributes as OA;

/**
 * The "buy" execution of the suggested purchase quantities: purchase requisition drafts and the log of what was already drafted.
 */
final class PurchaseDraftController extends Controller
{
    use ApiResponse;
    use RespondsWithPages;

    public function __construct(private readonly PurchaseDraftService $drafts) {}

    #[OA\Get(path: '/api/v1/inventory-optimization/purchase-drafts', operationId: 'inventoryOptimizationPurchaseDrafts', summary: 'Suggested purchase quantities already turned into purchase requisition drafts', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Executions')])]
    public function index(): JsonResponse
    {
        return $this->pageResponse(PurchaseDraftExecution::query()->with(['item:id,sku,name', 'warehouse:id,name'])->orderByDesc('created_at')->paginate(50), PurchaseDraftExecutionResource::class);
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/purchase-drafts', operationId: 'inventoryOptimizationPurchaseDraftsStore', summary: 'Approve suggested purchase quantities: creates one purchase requisition draft', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 201, description: 'Requisition draft'), new OA\Response(response: 409, description: 'A calculation has nothing to buy or was already executed')])]
    public function store(CreatePurchaseDraftsRequest $request): JsonResponse
    {
        return $this->successResponse($this->drafts->createFromCalculations($request->validated('calculation_ids'), $request->user()?->id), __('inventory_optimization.messages.purchase_draft_created'), 201);
    }
}
