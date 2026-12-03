<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\IndustrialCostAccounting\Application\Commands\ComputeActivityBasedProductCostingCommand;
use Modules\IndustrialCostAccounting\Application\Handlers\ComputeActivityBasedProductCostingHandler;
use Modules\IndustrialCostAccounting\Application\Queries\IndustrialCostQueries;
use Modules\IndustrialCostAccounting\Application\Services\ActivityBasedProductCostingService;
use Modules\IndustrialCostAccounting\Application\Services\MasterDataService;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Http\Controllers\Concerns\InteractsWithIndustrialCosting;
use Modules\IndustrialCostAccounting\Http\Requests\ComputeAbcCostingRequest;
use Modules\IndustrialCostAccounting\Http\Requests\SaveActivityPoolRequest;
use Modules\IndustrialCostAccounting\Http\Resources\ActivityPoolResource;
use Modules\IndustrialCostAccounting\Http\Resources\ProductCostCalculationResource;
use OpenApi\Attributes as OA;

/**
 * Activity based costing: pools, batch costing against the traditional costing, and the contribution margin statement.
 */
final class AbcController extends Controller
{
    use ApiResponse;
    use InteractsWithIndustrialCosting;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/industrial-accounting/abc/pools', operationId: 'industrialAbcPoolsIndex', summary: 'Activity pools with the rate per driver unit', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Pools')])]
    public function pools(MasterDataService $service): JsonResponse
    {
        return $this->successResponse(ActivityPoolResource::collection($service->pools()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/industrial-accounting/abc/pools', operationId: 'industrialAbcPoolsStore', summary: 'Create an activity pool', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 201, description: 'Pool')])]
    public function storePool(SaveActivityPoolRequest $request, MasterDataService $service): JsonResponse
    {
        return $this->createdResponse(new ActivityPoolResource($service->savePool(null, $request->validated(), $this->userId())), $this->message('saved'));
    }

    #[OA\Put(path: '/api/v1/industrial-accounting/abc/pools/{id}', operationId: 'industrialAbcPoolsUpdate', summary: 'Change an activity pool', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Pool')])]
    public function updatePool(SaveActivityPoolRequest $request, string $id, MasterDataService $service): JsonResponse
    {
        return $this->successResponse(new ActivityPoolResource($service->savePool($id, $request->validated(), $this->userId())), $this->message('saved'));
    }

    #[OA\Delete(path: '/api/v1/industrial-accounting/abc/pools/{id}', operationId: 'industrialAbcPoolsDestroy', summary: 'Delete an activity pool', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyPool(string $id, MasterDataService $service): JsonResponse
    {
        $service->deletePool($id);

        return $this->successResponse(null, $this->message('deleted'));
    }

    #[OA\Post(path: '/api/v1/industrial-accounting/abc/calculations/compute', operationId: 'industrialAbcCompute', summary: 'Compute the ABC cost of batches (stored unless persist is false)', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Calculations')])]
    public function compute(ComputeAbcCostingRequest $request, ComputeActivityBasedProductCostingHandler $handler): JsonResponse
    {
        $data = $request->validated();
        $items = array_map(static function (array $item): array {
            $consumption = [];

            foreach ($item['consumption'] ?? [] as $row) {
                $consumption[$row['pool_code']] = ($consumption[$row['pool_code']] ?? 0.0) + (float) $row['driver_volume'];
            }

            $item['consumption'] = $consumption;

            return $item;
        }, $data['items']);

        $results = $handler->handle(new ComputeActivityBasedProductCostingCommand(
            AccountingStandard::from($data['accounting_standard']), $items, $data['run_id'] ?? null, (bool) ($data['persist'] ?? true), $this->userId(),
        ));

        return $this->successResponse(array_map(static fn (array $r): array => [
            'calculation' => new ProductCostCalculationResource($r['calculation']), 'detail' => $r['detail'],
        ], $results), $this->message('computed'));
    }

    #[OA\Get(path: '/api/v1/industrial-accounting/abc/calculations', operationId: 'industrialAbcCalculationsIndex', summary: 'Stored ABC calculations', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Calculations')])]
    public function calculations(IndustrialCostQueries $queries): JsonResponse
    {
        $eroding = request()->query('eroding');

        return $this->paged($queries->calculations($this->stringQuery('product_family'), $eroding === null ? null : filter_var($eroding, FILTER_VALIDATE_BOOLEAN), $this->perPage()), ProductCostCalculationResource::class);
    }

    #[OA\Get(path: '/api/v1/industrial-accounting/abc/contribution-margin', operationId: 'industrialAbcContributionMargin', summary: 'Contribution margin 1 / 2 / 3 by product, family or customer', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Statement')])]
    public function contributionMargin(ActivityBasedProductCostingService $service): JsonResponse
    {
        $groupBy = in_array($this->stringQuery('group_by'), ['product', 'family', 'customer'], true) ? (string) $this->stringQuery('group_by') : 'product';

        return $this->successResponse($service->contributionMargin($groupBy, $this->stringQuery('from'), $this->stringQuery('to')), $this->message('loaded'), 200, ['group_by' => $groupBy]);
    }
}
