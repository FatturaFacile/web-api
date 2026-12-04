<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Controllers\Concerns\RespondsWithPages;
use Modules\MultiEchelonInventory\Http\Requests\StoreConsortiumRequest;
use Modules\MultiEchelonInventory\Http\Requests\SyncPriceBreaksRequest;
use Modules\MultiEchelonInventory\Http\Requests\UpdateConsortiumRequest;
use Modules\MultiEchelonInventory\Http\Resources\ConsortiumResource;
use Modules\MultiEchelonInventory\Models\PurchasingConsortium;
use Modules\MultiEchelonInventory\Services\ConsortiumService;
use OpenApi\Attributes as OA;

/**
 * Purchasing consortia of the coordinating company: agreement, supplier price breaks and members.
 */
final class ConsortiumController extends Controller
{
    use ApiResponse;
    use RespondsWithPages;

    public function __construct(private readonly ConsortiumService $consortia) {}

    #[OA\Get(path: '/api/v1/inventory-optimization/consortia', operationId: 'inventoryOptimizationConsortia', summary: 'Purchasing consortia coordinated by the company', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Consortia')])]
    public function index(): JsonResponse
    {
        return $this->pageResponse(PurchasingConsortium::query()->with('members.memberTenant:id,name')->orderBy('code')->paginate(50), ConsortiumResource::class);
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/consortia', operationId: 'inventoryOptimizationConsortiaStore', summary: 'Create a purchasing consortium; the company becomes its coordinator and first member', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 201, description: 'Created'), new OA\Response(response: 422, description: 'Code already used')])]
    public function store(StoreConsortiumRequest $request): JsonResponse
    {
        $consortium = $this->consortia->create($request->validated(), $request->user()?->id);

        return $this->successResponse(new ConsortiumResource($consortium), __('inventory_optimization.messages.consortium_saved'), 201);
    }

    #[OA\Get(path: '/api/v1/inventory-optimization/consortia/{id}', operationId: 'inventoryOptimizationConsortiaShow', summary: 'A consortium with its members and price breaks', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Consortium'), new OA\Response(response: 404, description: 'Unknown')])]
    public function show(string $id): JsonResponse
    {
        $consortium = PurchasingConsortium::query()->with(['members.memberTenant:id,name', 'priceBreaks'])->findOrFail($id);

        return $this->successResponse(new ConsortiumResource($consortium), __('inventory_optimization.messages.ok'));
    }

    #[OA\Put(path: '/api/v1/inventory-optimization/consortia/{id}', operationId: 'inventoryOptimizationConsortiaUpdate', summary: 'Update the agreement of a consortium', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Updated')])]
    public function update(UpdateConsortiumRequest $request, string $id): JsonResponse
    {
        $consortium = $this->consortia->update(PurchasingConsortium::query()->findOrFail($id), $request->validated(), $request->user()?->id);

        return $this->successResponse(new ConsortiumResource($consortium->load(['members.memberTenant:id,name', 'priceBreaks'])), __('inventory_optimization.messages.consortium_saved'));
    }

    #[OA\Put(path: '/api/v1/inventory-optimization/consortia/{id}/price-breaks', operationId: 'inventoryOptimizationConsortiaPriceBreaks', summary: 'Replace the supplier price breaks of a consortium agreement', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Price breaks')])]
    public function syncPriceBreaks(SyncPriceBreaksRequest $request, string $id): JsonResponse
    {
        $consortium = PurchasingConsortium::query()->findOrFail($id);
        $this->consortia->syncPriceBreaks($consortium, $request->validated('breaks'), $request->user()?->id);

        return $this->successResponse(new ConsortiumResource($consortium->load(['members.memberTenant:id,name', 'priceBreaks'])), __('inventory_optimization.messages.consortium_saved'));
    }
}
