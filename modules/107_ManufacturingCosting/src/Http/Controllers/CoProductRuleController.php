<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ManufacturingCosting\Application\Queries\CostingQueries;
use Modules\ManufacturingCosting\Domain\Enums\AllocationMethod;
use Modules\ManufacturingCosting\Domain\Enums\ProductType;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Http\Controllers\Concerns\InteractsWithManufacturingCosting;
use Modules\ManufacturingCosting\Http\Requests\StoreCoProductRuleRequest;
use Modules\ManufacturingCosting\Http\Requests\UpdateCoProductRuleRequest;
use Modules\ManufacturingCosting\Http\Resources\CoProductRuleResource;
use Modules\ManufacturingCosting\Models\CoProductCostAllocationRule;
use OpenApi\Attributes as OA;

/**
 * Joint cost allocation rules of the BOMs: main product, co-products (relative sales value, net realizable value, physical quantity, fixed percentage) and
 * by-products (net realizable value credited to the main product).
 */
final class CoProductRuleController extends Controller
{
    use ApiResponse;
    use InteractsWithManufacturingCosting;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/manufacturing/costing/co-product-rules', operationId: 'manufacturingCostingRulesIndex', summary: 'Co-product and by-product allocation rules', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function index(CostingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', CoProductCostAllocationRule::class);

        return $this->successResponse(CoProductRuleResource::collection($queries->rules($this->stringQuery('bom_id'))), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/costing/co-product-rules', operationId: 'manufacturingCostingRulesStore', summary: 'Create or replace the rule of an output of a BOM', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function store(StoreCoProductRuleRequest $request): JsonResponse
    {
        Gate::authorize('create', CoProductCostAllocationRule::class);
        $data = $request->validated();

        $rule = CoProductCostAllocationRule::query()->where('bom_id', $data['bom_id'])->where('product_item_id', $data['product_item_id'])->first() ?? new CoProductCostAllocationRule;
        $rule->fill($this->attributes($data) + ['bom_id' => $data['bom_id'], 'product_item_id' => $data['product_item_id'], 'created_by' => $this->userId()])->save();

        return $this->createdResponse(new CoProductRuleResource($rule), $this->message('saved'));
    }

    #[OA\Put(path: '/api/v1/manufacturing/costing/co-product-rules/{id}', operationId: 'manufacturingCostingRulesUpdate', summary: 'Change an allocation rule', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function update(UpdateCoProductRuleRequest $request, string $id): JsonResponse
    {
        $rule = CoProductCostAllocationRule::query()->whereKey($id)->first() ?? throw ManufacturingCostingException::notFound('rule_not_found');
        Gate::authorize('update', $rule);
        $rule->fill($this->attributes($request->validated()))->save();

        return $this->successResponse(new CoProductRuleResource($rule), $this->message('saved'));
    }

    #[OA\Delete(path: '/api/v1/manufacturing/costing/co-product-rules/{id}', operationId: 'manufacturingCostingRulesDestroy', summary: 'Delete an allocation rule', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id): JsonResponse
    {
        $rule = CoProductCostAllocationRule::query()->whereKey($id)->first() ?? throw ManufacturingCostingException::notFound('rule_not_found');
        Gate::authorize('delete', $rule);
        $rule->delete();

        return $this->successResponse(null, $this->message('deleted'));
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        return [
            'product_type' => ProductType::from($data['product_type']),
            'allocation_method' => AllocationMethod::from($data['allocation_method']),
            'output_ratio_qty' => $data['output_ratio_qty'],
            'unit_sales_price' => $data['unit_sales_price'] ?? 0,
            'further_processing_cost_unit' => $data['further_processing_cost_unit'] ?? 0,
            'selling_cost_unit' => $data['selling_cost_unit'] ?? 0,
            'physical_basis_unit' => $data['physical_basis_unit'] ?? 0,
            'fixed_percentage' => $data['fixed_percentage'] ?? null,
            'is_active' => $data['is_active'] ?? true,
        ];
    }
}
