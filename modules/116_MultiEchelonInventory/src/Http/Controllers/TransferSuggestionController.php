<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Controllers\Concerns\RespondsWithPages;
use Modules\MultiEchelonInventory\Http\Requests\ApproveTransferRequest;
use Modules\MultiEchelonInventory\Http\Requests\BulkApproveTransfersRequest;
use Modules\MultiEchelonInventory\Http\Requests\RejectTransferRequest;
use Modules\MultiEchelonInventory\Http\Requests\TransfersRequest;
use Modules\MultiEchelonInventory\Http\Resources\TransferSuggestionResource;
use Modules\MultiEchelonInventory\Models\InterBranchTransferSuggestion;
use Modules\MultiEchelonInventory\Services\OptimizationQueryService;
use Modules\MultiEchelonInventory\Services\TransferSuggestionService;
use OpenApi\Attributes as OA;

/**
 * Inter-branch transfer suggestions (transfer vs. buy): list, approve (creates the transfer order), reject, bulk approve.
 */
final class TransferSuggestionController extends Controller
{
    use ApiResponse;
    use RespondsWithPages;

    public function __construct(private readonly OptimizationQueryService $queries, private readonly TransferSuggestionService $suggestions) {}

    #[OA\Get(path: '/api/v1/inventory-optimization/transfers', operationId: 'inventoryOptimizationTransfers', summary: 'Inter-branch transfer suggestions with the savings against an external purchase order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Suggestions')])]
    public function index(TransfersRequest $request): JsonResponse
    {
        return $this->pageResponse($this->queries->transfers($request->validated()), TransferSuggestionResource::class);
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/transfers/{id}/approve', operationId: 'inventoryOptimizationTransfersApprove', summary: 'Approve a suggestion: creates and approves the transfer order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Approved'), new OA\Response(response: 409, description: 'Not pending or the source stock is no longer there')])]
    public function approve(ApproveTransferRequest $request, string $id): JsonResponse
    {
        $suggestion = $this->suggestions->approve(InterBranchTransferSuggestion::query()->findOrFail($id), $request->user()?->id);

        return $this->successResponse(new TransferSuggestionResource($suggestion->load(['item:id,sku,name', 'sourceWarehouse:id,name', 'destinationWarehouse:id,name', 'transferOrder:id,transfer_number'])), __('inventory_optimization.messages.transfer_approved'));
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/transfers/{id}/reject', operationId: 'inventoryOptimizationTransfersReject', summary: 'Reject a suggestion: the quantity goes back to the purchase order suggestion', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Rejected'), new OA\Response(response: 409, description: 'Not pending')])]
    public function reject(RejectTransferRequest $request, string $id): JsonResponse
    {
        $suggestion = $this->suggestions->reject(InterBranchTransferSuggestion::query()->findOrFail($id), $request->validated('reason'), $request->user()?->id);

        return $this->successResponse(new TransferSuggestionResource($suggestion->load(['item:id,sku,name', 'sourceWarehouse:id,name', 'destinationWarehouse:id,name', 'transferOrder:id,transfer_number'])), __('inventory_optimization.messages.transfer_rejected'));
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/transfers/bulk-approve', operationId: 'inventoryOptimizationTransfersBulkApprove', summary: 'Approve several suggestions; the ones of the same source and destination share a transfer order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Approved count and the suggestions that failed')])]
    public function bulkApprove(BulkApproveTransfersRequest $request): JsonResponse
    {
        return $this->successResponse($this->suggestions->approveMany($request->validated('ids'), $request->user()?->id), __('inventory_optimization.messages.transfers_bulk_approved'));
    }
}
