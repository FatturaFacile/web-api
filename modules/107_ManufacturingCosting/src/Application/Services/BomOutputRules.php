<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Services;

use Modules\Manufacturing\Models\MfgBom;
use Modules\Manufacturing\Models\MfgBomCoProduct;
use Modules\Manufacturing\Models\MfgItem;
use Modules\ManufacturingCosting\Domain\Enums\AllocationMethod;
use Modules\ManufacturingCosting\Domain\Enums\ProductType;
use Modules\ManufacturingCosting\Models\CoProductCostAllocationRule;

/**
 * The outputs of a BOM for joint cost allocation: the main product first, then its co-products and by-products. They come from the allocation rules of
 * the BOM or, when there are none, from the co/by-products of the BOM itself with their cost percentage (the main product carries the remainder).
 */
final class BomOutputRules
{
    /**
     * @return list<array{product_item_id: string, product_type: ProductType, allocation_method: AllocationMethod, output_ratio_qty: string, unit_sales_price: string, further_processing_cost_unit: string, selling_cost_unit: string, physical_basis_unit: string, fixed_percentage: string|null}>
     */
    public function outputs(MfgItem $item, MfgBom $bom): array
    {
        $outputs = [];
        $rules = CoProductCostAllocationRule::query()->where('bom_id', $bom->id)->where('is_active', true)->get();
        $mainRule = $rules->first(static fn (CoProductCostAllocationRule $rule): bool => $rule->product_type === ProductType::MainProduct);

        foreach ($rules as $rule) {
            if ($rule->product_type === ProductType::MainProduct) {
                continue;
            }
            $outputs[] = $this->output((string) $rule->product_item_id, $rule->product_type, $rule->allocation_method, (string) $rule->output_ratio_qty, (string) $rule->unit_sales_price, (string) $rule->further_processing_cost_unit, (string) $rule->selling_cost_unit, (string) $rule->physical_basis_unit, $rule->fixed_percentage !== null ? (string) $rule->fixed_percentage : null);
        }

        if ($outputs === []) {
            foreach (MfgBomCoProduct::query()->where('bom_id', $bom->id)->get() as $legacy) {
                $type = $legacy->product_type === ProductType::ByProduct->value ? ProductType::ByProduct : ProductType::CoProduct;
                $outputs[] = $this->output((string) $legacy->product_item_id, $type, AllocationMethod::FixedPercentage, (string) $legacy->output_ratio_qty, '0', '0', '0', '0', (string) $legacy->cost_allocation_percentage);
            }
        }
        if ($outputs === []) {
            return [];
        }

        $method = $mainRule?->allocation_method ?? $this->dominantMethod($outputs);
        array_unshift($outputs, $this->output(
            (string) $item->id,
            ProductType::MainProduct,
            $method,
            '1',
            $mainRule !== null ? (string) $mainRule->unit_sales_price : '0',
            $mainRule !== null ? (string) $mainRule->further_processing_cost_unit : '0',
            $mainRule !== null ? (string) $mainRule->selling_cost_unit : '0',
            $mainRule !== null ? (string) $mainRule->physical_basis_unit : '0',
            $mainRule?->fixed_percentage !== null ? (string) $mainRule->fixed_percentage : null,
        ));

        return $outputs;
    }

    /**
     * @param  list<array{product_type: ProductType, allocation_method: AllocationMethod}>  $outputs
     */
    private function dominantMethod(array $outputs): AllocationMethod
    {
        foreach ($outputs as $output) {
            if ($output['allocation_method'] !== AllocationMethod::FixedPercentage && $output['product_type'] === ProductType::CoProduct) {
                return $output['allocation_method'];
            }
        }

        return AllocationMethod::FixedPercentage;
    }

    /**
     * @return array{product_item_id: string, product_type: ProductType, allocation_method: AllocationMethod, output_ratio_qty: string, unit_sales_price: string, further_processing_cost_unit: string, selling_cost_unit: string, physical_basis_unit: string, fixed_percentage: string|null}
     */
    private function output(string $itemId, ProductType $type, AllocationMethod $method, string $quantity, string $price, string $further, string $selling, string $physical, ?string $fixed): array
    {
        return [
            'product_item_id' => $itemId, 'product_type' => $type, 'allocation_method' => $method, 'output_ratio_qty' => $quantity, 'unit_sales_price' => $price,
            'further_processing_cost_unit' => $further, 'selling_cost_unit' => $selling, 'physical_basis_unit' => $physical, 'fixed_percentage' => $fixed,
        ];
    }
}
