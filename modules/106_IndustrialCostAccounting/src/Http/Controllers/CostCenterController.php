<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\IndustrialCostAccounting\Application\Services\MasterDataService;
use Modules\IndustrialCostAccounting\Http\Controllers\Concerns\InteractsWithIndustrialCosting;
use Modules\IndustrialCostAccounting\Http\Requests\SaveCostCenterRequest;
use Modules\IndustrialCostAccounting\Http\Resources\CostCenterResource;
use OpenApi\Attributes as OA;

/**
 * Hierarchical cost centers of the BAB (production, auxiliary service, structure overhead).
 */
final class CostCenterController extends Controller
{
    use ApiResponse;
    use InteractsWithIndustrialCosting;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/industrial-accounting/cost-centers', operationId: 'industrialCostCentersIndex', summary: 'Cost centers ordered by step-down sequence', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Cost centers')])]
    public function index(MasterDataService $service): JsonResponse
    {
        return $this->successResponse(CostCenterResource::collection($service->centers()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/industrial-accounting/cost-centers', operationId: 'industrialCostCentersStore', summary: 'Create a cost center', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 201, description: 'Cost center')])]
    public function store(SaveCostCenterRequest $request, MasterDataService $service): JsonResponse
    {
        return $this->createdResponse(new CostCenterResource($service->saveCenter(null, $request->validated(), $this->userId())), $this->message('saved'));
    }

    #[OA\Put(path: '/api/v1/industrial-accounting/cost-centers/{id}', operationId: 'industrialCostCentersUpdate', summary: 'Change a cost center', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Cost center')])]
    public function update(SaveCostCenterRequest $request, string $id, MasterDataService $service): JsonResponse
    {
        return $this->successResponse(new CostCenterResource($service->saveCenter($id, $request->validated(), $this->userId())), $this->message('saved'));
    }

    #[OA\Delete(path: '/api/v1/industrial-accounting/cost-centers/{id}', operationId: 'industrialCostCentersDestroy', summary: 'Delete a cost center without children or results', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, MasterDataService $service): JsonResponse
    {
        $service->deleteCenter($id);

        return $this->successResponse(null, $this->message('deleted'));
    }
}
