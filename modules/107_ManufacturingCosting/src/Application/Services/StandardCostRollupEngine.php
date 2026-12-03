<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Services;

use Modules\Manufacturing\Contracts\BillOfMaterialsServiceInterface;
use Modules\Manufacturing\Contracts\RoutingServiceInterface;
use Modules\Manufacturing\Models\MfgBom;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Models\MfgOperation;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Domain\Enums\ProductType;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Domain\Services\JointCostAllocator;

/**
 * Bottom-up multi-level standard cost explosion of items. A purchased item (or one without an effective BOM) costs its standard price as material. A
 * manufactured item costs, per unit of output: its components at their own rolled-up cost (scrap and yield included, phantoms exploded through), the
 * direct labor, the machine setup and run time and the overhead surcharge of its effective routing at the work center rates, the agreed cost of its
 * subcontracted operations, minus the by-product credit and the cost shifted to co-products. A circular BOM is refused with the item path of the cycle.
 *
 * The engine only computes: it returns the item summaries and the exploded tree, the handler stores them.
 */
final class StandardCostRollupEngine
{
    /** @var array<string, array<string, mixed>> */
    private array $memo = [];

    /** @var array<string, string> item id => cost allocated to a co-product through its main product */
    private array $coProductCosts = [];

    public function __construct(
        private readonly BillOfMaterialsServiceInterface $boms,
        private readonly RoutingServiceInterface $routings,
        private readonly JointCostAllocator $allocator,
        private readonly BomOutputRules $rules,
    ) {}

    private function resetState(): void
    {
        $this->memo = [];
        $this->coProductCosts = [];
    }

    /**
     * Rolls up the items (every manufactured item with an effective BOM when none is given).
     *
     * @param  list<string>  $itemIds
     * @return array{items: array<string, array<string, mixed>>, roots: list<string>}
     */
    public function rollup(string $tenantId, string $date, array $itemIds = []): array
    {
        $this->resetState();

        $query = MfgItem::query()->where('tenant_id', $tenantId)->where('is_active', true);
        if ($itemIds !== []) {
            $query->whereIn('id', $itemIds);
        }

        $roots = [];
        /** @var MfgItem $item */
        foreach ($query->orderBy('item_code')->get() as $item) {
            if ($itemIds === [] && $item->procurementType() === 'buy') {
                continue;
            }
            if ($itemIds === [] && $this->boms->effectiveBomFor($item, $date) === null) {
                continue;
            }
            $this->breakdown($item, $date, []);
            $roots[] = (string) $item->id;
        }

        // Co-products take the cost shifted to them by their main product unless they are manufactured on their own.
        foreach ($this->coProductCosts as $coProductId => $unitCost) {
            if (isset($this->memo[$coProductId])) {
                continue;
            }
            $coProduct = MfgItem::query()->where('tenant_id', $tenantId)->where('id', $coProductId)->first();
            if ($coProduct === null) {
                continue;
            }
            $this->memo[$coProductId] = $this->summary($coProduct, null, null, $unitCost, '0', '0', '0', '0', '0', '1', 0, [], []);
        }

        if ($itemIds === []) {
            $roots = $this->topLevel($roots);
        }

        return ['items' => $this->memo, 'roots' => $roots];
    }

    /**
     * The exploded tree of a root item as flat rows (parent referenced by a temporary key), item nodes and routing operation nodes in depth-first order.
     *
     * @return list<array<string, mixed>>
     */
    public function tree(string $rootItemId, int $maxNodes): array
    {
        $rows = [];
        $this->appendNode($rows, $rootItemId, null, 0, '1', '0', $maxNodes);

        return $rows;
    }

    /**
     * @param  list<string>  $path  item codes from the root to the parent
     * @return array<string, mixed>
     */
    private function breakdown(MfgItem $item, string $date, array $path): array
    {
        $id = (string) $item->id;
        if (in_array($item->item_code, $path, true)) {
            throw ManufacturingCostingException::circularBom([...array_slice($path, (int) array_search($item->item_code, $path, true)), $item->item_code]);
        }
        if (isset($this->memo[$id])) {
            return $this->memo[$id];
        }

        $bom = $item->procurementType() === 'buy' ? null : $this->boms->effectiveBomFor($item, $date);
        if ($bom === null) {
            $price = Money::isPositive($item->standard_cost) ? $item->standard_cost : $item->current_cost;

            return $this->memo[$id] = $this->summary($item, null, null, $price, '0', '0', '0', '0', '0', '1', 0, [], []);
        }

        $base = Money::isPositive($bom->base_quantity) ? Money::of($bom->base_quantity) : '1';
        $material = '0';
        $children = [];
        $height = 0;

        foreach ($this->boms->componentRequirements($bom, $base, $date) as $row) {
            $component = MfgItem::query()->where('tenant_id', $item->tenant_id)->findOrFail($row['component_item_id']);
            $componentBreakdown = $this->breakdown($component, $date, [...$path, $item->item_code]);
            $material = Money::add($material, Money::mul($row['effective_quantity'], $componentBreakdown['total_standard_unit_cost']));
            $height = max($height, ((int) $componentBreakdown['low_level']) + 1);
            $children[] = [
                'item_id' => (string) $component->id,
                'quantity_per_parent' => Money::round(Money::div($row['effective_quantity'], $base), 6),
                'scrap_factor' => Money::round(Money::div($row['scrap_percentage'], '100'), 6),
                'bom_id' => (string) $bom->id,
            ];
        }

        $routing = $this->routings->effectiveRoutingFor($item, $date);
        $labor = '0';
        $machine = '0';
        $overhead = '0';
        $subcontracting = '0';
        $operations = [];

        if ($routing !== null) {
            /** @var MfgOperation $operation */
            foreach (MfgOperation::query()->with('workCenter')->where('routing_id', $routing->id)->orderBy('sequence')->get() as $operation) {
                $cost = $this->operationCost($operation, $base);
                $labor = Money::add($labor, $cost['labor']);
                $machine = Money::add($machine, $cost['machine']);
                $overhead = Money::add($overhead, $cost['overhead']);
                $subcontracting = Money::add($subcontracting, $cost['subcontracting']);
                $operations[] = $cost + [
                    'operation_id' => (string) $operation->id,
                    'routing_id' => (string) $routing->id,
                    'label' => $operation->operation_code.' · '.$operation->name,
                    'work_center_id' => (string) $operation->work_center_id,
                    'cost_center_id' => $operation->workCenter?->cost_center_id !== null ? (string) $operation->workCenter->cost_center_id : null,
                    'is_subcontracted' => (bool) $operation->is_subcontracted,
                ];
            }
        }

        $joint = Money::add(Money::add(Money::add($material, $labor), Money::add($machine, $overhead)), $subcontracting);
        $credit = '0';
        $allocation = $this->allocate($item, $bom, $joint);
        if ($allocation !== null) {
            $main = $allocation['outputs'][(string) $item->id] ?? null;
            if ($main !== null) {
                // Per base quantity of the main product; the credit is what the main product does not carry of the joint cost.
                $credit = Money::sub($main['allocated_cost'], $joint);
            }
            foreach ($allocation['outputs'] as $outputId => $output) {
                if ($outputId !== (string) $item->id && $output['product_type'] === ProductType::CoProduct->value) {
                    $this->coProductCosts[$outputId] = $output['unit_cost'];
                }
            }
        }

        return $this->memo[$id] = $this->summary($item, $bom, $routing?->id !== null ? (string) $routing->id : null, $material, $labor, $machine, $subcontracting, $overhead, $credit, $base, $height, $children, $operations);
    }

    /**
     * Cost components per base quantity of an operation of the routing.
     *
     * @return array{labor: string, machine: string, overhead: string, subcontracting: string}
     */
    private function operationCost(MfgOperation $operation, string $base): array
    {
        if ($operation->is_subcontracted) {
            return ['labor' => '0', 'machine' => '0', 'overhead' => '0', 'subcontracting' => Money::mul($operation->subcontract_unit_cost, $base)];
        }

        $workCenter = $operation->workCenter;
        $machineMinutes = $operation->machineMinutesFor($base);
        $setupMinutes = Money::min($operation->setup_time_minutes, $machineMinutes);
        $runMinutes = Money::sub($machineMinutes, $setupMinutes);

        return [
            'labor' => Money::mul(Money::div($operation->laborMinutesFor($base), '60'), $workCenter->hourly_cost_rate ?? '0'),
            'machine' => Money::add(
                Money::mul(Money::div($setupMinutes, '60'), $workCenter->hourly_setup_cost_rate ?? '0'),
                Money::mul(Money::div($runMinutes, '60'), $workCenter->hourly_machine_run_cost_rate ?? '0'),
            ),
            'overhead' => Money::mul(Money::div($machineMinutes, '60'), $workCenter->hourly_overhead_rate ?? '0'),
            'subcontracting' => '0',
        ];
    }

    /**
     * Joint cost allocation of the BOM outputs; null when the BOM has no secondary output.
     *
     * @return array{joint_cost: string, by_product_credit: string, net_joint_cost: string, outputs: array<string, array{product_type: string, share_percentage: string, allocated_cost: string, unit_cost: string, credit: string}>}|null
     */
    private function allocate(MfgItem $item, MfgBom $bom, string $joint): ?array
    {
        $outputs = $this->rules->outputs($item, $bom);

        return $outputs === [] ? null : $this->allocator->allocate($joint, $outputs);
    }

    /**
     * The summary of an item per unit of output (components divided by the base quantity).
     *
     * @param  list<array<string, mixed>>  $children
     * @param  list<array<string, mixed>>  $operations
     * @return array<string, mixed>
     */
    private function summary(MfgItem $item, ?MfgBom $bom, ?string $routingId, string $material, string $labor, string $machine, string $subcontracting, string $overhead, string $credit, string $base, int $height, array $children, array $operations): array
    {
        $unit = static fn (string $amount): string => Money::round(Money::div($amount, $base), 6);
        $isManufactured = $bom !== null;
        // A purchased item or a co-product costs its price / allocated cost as material, there is no per-base division to apply.
        $perUnit = $isManufactured
            ? ['material' => $unit($material), 'labor' => $unit($labor), 'machine' => $unit($machine), 'subcontracting' => $unit($subcontracting), 'overhead' => $unit($overhead), 'credit' => $unit($credit)]
            : ['material' => Money::round($material, 6), 'labor' => '0.000000', 'machine' => '0.000000', 'subcontracting' => '0.000000', 'overhead' => '0.000000', 'credit' => '0.000000'];
        $total = Money::round(Money::add(Money::add(Money::add($perUnit['material'], $perUnit['labor']), Money::add($perUnit['machine'], $perUnit['subcontracting'])), Money::add($perUnit['overhead'], $perUnit['credit'])), 6);

        return [
            'mfg_item_id' => (string) $item->id,
            'item_code' => $item->item_code,
            'item_name' => $item->name,
            'bom_id' => $bom !== null ? (string) $bom->id : null,
            'routing_id' => $routingId,
            'is_manufactured' => $isManufactured,
            'low_level' => $height,
            'base_quantity' => Money::round($base, 6),
            'component_material_cost' => $perUnit['material'],
            'direct_labor_cost' => $perUnit['labor'],
            'machine_run_and_setup_cost' => $perUnit['machine'],
            'subcontracting_cost' => $perUnit['subcontracting'],
            'manufacturing_overhead_surcharge' => $perUnit['overhead'],
            'co_product_by_product_credit' => $perUnit['credit'],
            'total_standard_unit_cost' => $total,
            'excluded_non_production_cost' => Money::round(Money::mul($total, (string) config('manufacturing_costing.excluded_non_production_rate', 0.08)), 6),
            'children' => $children,
            'operations' => array_map(static fn (array $operation): array => $operation + ['base' => $base], $operations),
        ];
    }

    /**
     * Roots that no other rolled item uses as a component.
     *
     * @param  list<string>  $roots
     * @return list<string>
     */
    private function topLevel(array $roots): array
    {
        $used = [];
        foreach ($this->memo as $summary) {
            foreach ($summary['children'] as $child) {
                $used[$child['item_id']] = true;
            }
        }

        return array_values(array_filter($roots, static fn (string $id): bool => ! isset($used[$id])));
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     */
    private function appendNode(array &$rows, string $itemId, ?string $parentKey, int $level, string $quantityPerParent, string $scrapFactor, int $maxNodes): void
    {
        if (count($rows) >= $maxNodes) {
            throw ManufacturingCostingException::unprocessable('tree_too_large', ['max' => $maxNodes]);
        }

        $summary = $this->memo[$itemId];
        $key = (string) count($rows);
        $rows[] = [
            'key' => $key, 'parent_key' => $parentKey, 'node_type' => 'item', 'level' => $level, 'item_id' => $itemId, 'bom_id' => $summary['bom_id'], 'routing_id' => $summary['routing_id'],
            'subcontracting_phase_id' => null, 'cost_center_id' => null, 'label' => $summary['item_code'].' · '.$summary['item_name'],
            'quantity_per_parent' => $quantityPerParent, 'scrap_factor' => $scrapFactor,
            'component_material_cost' => $summary['component_material_cost'], 'direct_labor_cost' => $summary['direct_labor_cost'],
            'machine_run_and_setup_cost' => $summary['machine_run_and_setup_cost'], 'subcontracting_cost' => $summary['subcontracting_cost'],
            'manufacturing_overhead_surcharge' => $summary['manufacturing_overhead_surcharge'], 'co_product_by_product_credit' => $summary['co_product_by_product_credit'],
            'total_standard_unit_cost' => $summary['total_standard_unit_cost'],
            'extended_cost' => Money::round(Money::mul($quantityPerParent, $summary['total_standard_unit_cost']), 6),
        ];

        foreach ($summary['operations'] as $operation) {
            $base = $operation['base'];
            $per = static fn (string $amount): string => Money::round(Money::div($amount, $base), 6);
            $total = Money::add(Money::add($per($operation['labor']), $per($operation['machine'])), Money::add($per($operation['overhead']), $per($operation['subcontracting'])));
            $rows[] = [
                'key' => (string) count($rows), 'parent_key' => $key, 'node_type' => 'operation', 'level' => $level + 1, 'item_id' => $itemId, 'bom_id' => null,
                'routing_id' => $operation['routing_id'], 'subcontracting_phase_id' => $operation['is_subcontracted'] ? $operation['operation_id'] : null,
                'cost_center_id' => $operation['cost_center_id'], 'label' => $operation['label'], 'quantity_per_parent' => '1.000000', 'scrap_factor' => '0.000000',
                'component_material_cost' => '0.000000', 'direct_labor_cost' => $per($operation['labor']), 'machine_run_and_setup_cost' => $per($operation['machine']),
                'subcontracting_cost' => $per($operation['subcontracting']), 'manufacturing_overhead_surcharge' => $per($operation['overhead']),
                'co_product_by_product_credit' => '0.000000', 'total_standard_unit_cost' => Money::round($total, 6), 'extended_cost' => Money::round($total, 6),
            ];
        }

        foreach ($summary['children'] as $child) {
            $this->appendNode($rows, $child['item_id'], $key, $level + 1, $child['quantity_per_parent'], $child['scrap_factor'], $maxNodes);
        }
    }
}
