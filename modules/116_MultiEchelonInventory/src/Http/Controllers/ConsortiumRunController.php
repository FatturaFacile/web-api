<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Controllers\Concerns\RespondsWithPages;
use Modules\MultiEchelonInventory\Http\Requests\ConsortiumDecisionRequest;
use Modules\MultiEchelonInventory\Http\Resources\ConsortiumRunResource;
use Modules\MultiEchelonInventory\Models\ConsortiumRun;
use Modules\MultiEchelonInventory\Models\PurchasingConsortium;
use Modules\MultiEchelonInventory\Services\ConsortiumRunService;
use Modules\MultiEchelonInventory\Services\ConsortiumStatementService;
use OpenApi\Attributes as OA;

/**
 * Consolidated demand runs of a consortium: generate, approve, order (purchase requisition draft), cancel, and the allocation statements.
 */
final class ConsortiumRunController extends Controller
{
    use ApiResponse;
    use RespondsWithPages;

    public function __construct(private readonly ConsortiumRunService $runs, private readonly ConsortiumStatementService $statements) {}

    #[OA\Get(path: '/api/v1/inventory-optimization/consortia/{id}/runs', operationId: 'inventoryOptimizationConsortiumRuns', summary: 'Consolidated demand runs of a consortium', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Runs')])]
    public function index(string $id): JsonResponse
    {
        $consortium = PurchasingConsortium::query()->findOrFail($id);

        return $this->pageResponse(ConsortiumRun::query()->where('consortium_id', $consortium->id)->orderByDesc('created_at')->paginate(25), ConsortiumRunResource::class);
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/consortia/{id}/runs', operationId: 'inventoryOptimizationConsortiumRunGenerate', summary: 'Consolidate the net requirements of the consenting members, apply the price break and allocate the cost', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Run'), new OA\Response(response: 422, description: 'No demand or invalid fixed shares')])]
    public function generate(ConsortiumDecisionRequest $request, string $id): JsonResponse
    {
        $run = $this->runs->generate(PurchasingConsortium::query()->findOrFail($id), $request->user()?->id);

        return $this->successResponse(new ConsortiumRunResource($run->load('lines')), __('inventory_optimization.messages.consortium_run_generated'), 201);
    }

    #[OA\Get(path: '/api/v1/inventory-optimization/consortium-runs/{id}', operationId: 'inventoryOptimizationConsortiumRunShow', summary: 'A run with its consolidated lines', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Run'), new OA\Response(response: 404, description: 'Unknown')])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new ConsortiumRunResource(ConsortiumRun::query()->with('lines')->findOrFail($id)), __('inventory_optimization.messages.ok'));
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/consortium-runs/{id}/approve', operationId: 'inventoryOptimizationConsortiumRunApprove', summary: 'Approve a draft run', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Approved'), new OA\Response(response: 409, description: 'Not a draft')])]
    public function approve(ConsortiumDecisionRequest $request, string $id): JsonResponse
    {
        $run = $this->runs->approve(ConsortiumRun::query()->findOrFail($id), $request->user()?->id);

        return $this->successResponse(new ConsortiumRunResource($run->load('lines')), __('inventory_optimization.messages.consortium_run_approved'));
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/consortium-runs/{id}/order', operationId: 'inventoryOptimizationConsortiumRunOrder', summary: 'Create the purchase requisition draft of an approved run', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Ordered'), new OA\Response(response: 409, description: 'Not approved')])]
    public function order(ConsortiumDecisionRequest $request, string $id): JsonResponse
    {
        $run = $this->runs->order(ConsortiumRun::query()->findOrFail($id), $request->user()?->id);

        return $this->successResponse(new ConsortiumRunResource($run->load('lines')), __('inventory_optimization.messages.consortium_run_ordered'));
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/consortium-runs/{id}/cancel', operationId: 'inventoryOptimizationConsortiumRunCancel', summary: 'Cancel a draft or approved run', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Cancelled'), new OA\Response(response: 409, description: 'Already ordered or cancelled')])]
    public function cancel(ConsortiumDecisionRequest $request, string $id): JsonResponse
    {
        $run = $this->runs->cancel(ConsortiumRun::query()->findOrFail($id), $request->user()?->id);

        return $this->successResponse(new ConsortiumRunResource($run), __('inventory_optimization.messages.consortium_run_cancelled'));
    }

    #[OA\Get(path: '/api/v1/inventory-optimization/consortium-runs/{id}/statements', operationId: 'inventoryOptimizationConsortiumRunStatements', summary: 'Allocation statement of every member of a run', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Statements')])]
    public function statements(string $id): JsonResponse
    {
        return $this->successResponse($this->statements->forRun(ConsortiumRun::query()->findOrFail($id)), __('inventory_optimization.messages.ok'));
    }

    #[OA\Get(path: '/api/v1/inventory-optimization/consortium-statements', operationId: 'inventoryOptimizationConsortiumOwnStatements', summary: 'What the company is charged by the consortia it consented to', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Statements per run')])]
    public function ownStatements(): JsonResponse
    {
        return $this->successResponse($this->statements->forCurrentCompany(), __('inventory_optimization.messages.ok'));
    }
}
