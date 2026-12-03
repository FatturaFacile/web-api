<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Services;

use Modules\Manufacturing\Models\MfgBom;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Models\MfgProductionOrderLine;
use Modules\Manufacturing\Models\MfgProductionOrderOperation;
use Modules\Manufacturing\Models\MfgWorkCenter;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;
use Modules\ManufacturingCosting\Domain\Enums\ProductType;
use Modules\ManufacturingCosting\Domain\Services\JointCostAllocator;
use Modules\ManufacturingCosting\Domain\Services\VarianceCalculator;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;

/**
 * Computes, without writing anything, what the settlement of a production order does: the split of the WIP between the main product, the co-products
 * and the by-products, the actual unit cost, the value of the finished goods under the chosen valuation method and the decomposition of the variance.
 *
 * Standard + Σ variances = actual cost of the main product, where the actual cost is the cost charged to the order minus what the by-products and the
 * co-products take out of WIP. The material lines carry the usage, price and scrap variances; the labor and machine operations the efficiency and rate
 * variances; the overhead its absorption variance; a joint cost credit line carries the difference between the by-product / co-product credit that was
 * planned in the standard and the one actually taken.
 */
final readonly class ProductionOrderSettlementPlanner
{
    public function __construct(
        private VarianceCalculator $variances,
        private JointCostAllocator $allocator,
        private BomOutputRules $rules,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function plan(MfgProductionOrder $order, ?ProductionOrderCostLedger $ledger, CostValuationMethod $method): array
    {
        $output = Money::qty($order->completed_quantity);
        $target = Money::of($order->target_quantity);
        $flex = Money::isPositive($target) ? Money::div($output, $target) : '0';

        $gross = [
            'material' => Money::of($order->actual_material_cost),
            'labor' => Money::of($order->actual_labor_cost),
            'subcontracting' => Money::of($order->actual_subcontract_cost),
            'overhead_total' => Money::of($order->actual_overhead_cost),
        ];
        $machineActual = Money::min($ledger?->actual_machine_cost ?? '0', $gross['overhead_total']);
        $overheadApplied = Money::sub($gross['overhead_total'], $machineActual);
        $grossTotal = Money::add(Money::add($gross['material'], $gross['labor']), Money::add($gross['subcontracting'], $gross['overhead_total']));
        $byProduct = Money::of($ledger?->by_product_scrap_credit ?? '0');

        $co = $this->coProducts($order, Money::sub($grossTotal, $byProduct), $output);
        $mainActual = Money::round(Money::sub(Money::sub($grossTotal, $byProduct), $co['allocated']), 4);

        $std = [
            'material' => Money::mul($order->std_unit_material_cost, $output),
            'labor' => Money::mul($order->std_unit_labor_cost, $output),
            'subcontracting' => Money::mul($order->std_unit_subcontract_cost, $output),
            'overhead_total' => Money::mul($order->std_unit_overhead_cost, $output),
        ];
        $machineStd = Money::min(Money::mul($ledger?->planned_machine_cost ?? '0', $flex), $std['overhead_total']);
        $standardTotal = Money::round(Money::add(Money::add($std['material'], $std['labor']), Money::add($std['subcontracting'], $std['overhead_total'])), 4);

        $decomposition = $this->variances->decompose(
            ...$this->lines($order, $ledger, $flex, $output, $std, $machineStd, $gross, $machineActual, $overheadApplied, Money::add($byProduct, $co['allocated'])),
            expectedTotalVariance: Money::sub($mainActual, $standardTotal),
        );

        $varianceTotal = $decomposition['totals']['total_variance'];
        $received = Money::of($order->received_value);
        $wipBefore = Money::round($order->wipBalance(), 4);
        // WIP left once the main product at standard and the by-products and co-products are out: what the settlement must still place.
        $residual = Money::round(Money::sub($wipBefore, $co['allocated']), 4);

        $effective = $method === CostValuationMethod::ActualCost && Money::isPositive($output) ? CostValuationMethod::ActualCost : CostValuationMethod::StandardCost;
        $finishedGoods = $effective === CostValuationMethod::ActualCost ? $mainActual : $standardTotal;

        return [
            'production_order_id' => (string) $order->id,
            'order_number' => $order->order_number,
            'valuation_method' => $effective->value,
            'requested_method' => $method->value,
            'output_quantity' => $output,
            'target_quantity' => Money::qty($target),
            'actual' => [
                'material' => Money::round($gross['material'], 4), 'labor' => Money::round($gross['labor'], 4), 'machine' => Money::round($machineActual, 4),
                'subcontracting' => Money::round($gross['subcontracting'], 4), 'overhead' => Money::round($overheadApplied, 4), 'gross_total' => Money::round($grossTotal, 4),
                'by_product_credit' => Money::round($byProduct, 4), 'co_product_allocated' => Money::round($co['allocated'], 4), 'main_product' => $mainActual,
            ],
            'standard_for_output' => $standardTotal,
            'received_value' => Money::round($received, 4),
            'wip_before' => $wipBefore,
            'residual_after_co_products' => $residual,
            'actual_unit_cost' => Money::isPositive($output) ? Money::round(Money::div($mainActual, $output), 6) : '0.000000',
            'standard_unit_cost' => Money::round($order->standardUnitCost(), 6),
            'finished_goods_value' => Money::round($finishedGoods, 4),
            'total_variance' => $varianceTotal,
            'co_products' => $co['rows'],
            'variance_lines' => $decomposition['lines'],
            'variance_totals' => $decomposition['totals'],
            'identity_holds' => Money::compare(Money::add($standardTotal, $varianceTotal), $mainActual) === 0 && Money::compare(Money::abs(Money::sub($decomposition['totals']['actual_cost'], $mainActual)), '0.05') <= 0,
        ];
    }

    /**
     * Co-products of the order BOM take their share of the actual joint cost (net of by-products); quantities scale with the output.
     *
     * @return array{allocated: string, rows: list<array{item_id: string, quantity: string, share_percentage: string, allocated_cost: string, unit_cost: string}>}
     */
    private function coProducts(MfgProductionOrder $order, string $jointNet, string $output): array
    {
        $bom = MfgBom::query()->find($order->bom_id);
        $item = MfgItem::query()->find($order->mfg_item_id);
        if ($bom === null || $item === null || ! Money::isPositive($output)) {
            return ['allocated' => '0', 'rows' => []];
        }

        $outputs = array_values(array_filter($this->rules->outputs($item, $bom), static fn (array $row): bool => $row['product_type'] !== ProductType::ByProduct));
        if (count($outputs) < 2) {
            return ['allocated' => '0', 'rows' => []];
        }

        $allocation = $this->allocator->allocate($jointNet, $outputs);
        $base = Money::isPositive($bom->base_quantity) ? Money::of($bom->base_quantity) : '1';
        $rows = [];
        $allocated = '0';

        foreach ($outputs as $row) {
            if ($row['product_type'] !== ProductType::CoProduct) {
                continue;
            }
            $result = $allocation['outputs'][$row['product_item_id']];
            $quantity = Money::qty(Money::mul(Money::div($row['output_ratio_qty'], $base), $output));
            $cost = Money::round($result['allocated_cost'], 4);
            $allocated = Money::add($allocated, $cost);
            $rows[] = [
                'item_id' => $row['product_item_id'], 'quantity' => $quantity, 'share_percentage' => $result['share_percentage'], 'allocated_cost' => $cost,
                'unit_cost' => Money::isPositive($quantity) ? Money::round(Money::div($cost, $quantity), 6) : '0.000000',
            ];
        }

        return ['allocated' => Money::round($allocated, 4), 'rows' => $rows];
    }

    /**
     * The five inputs of the variance calculator.
     *
     * @param  array<string, string>  $std
     * @param  array<string, string>  $gross
     * @return array{0: list<array<string, mixed>>, 1: list<array<string, mixed>>, 2: list<array<string, mixed>>, 3: array{standard: string, actual: string}, 4: array{standard: string, applied: string}}
     */
    private function lines(MfgProductionOrder $order, ?ProductionOrderCostLedger $ledger, string $flex, string $output, array $std, string $machineStd, array $gross, string $machineActual, string $overheadApplied, string $jointCredit): array
    {
        $materials = [];
        $materialStd = '0';
        foreach (MfgProductionOrderLine::query()->where('production_order_id', $order->id)->get() as $line) {
            $flexed = Money::mul($line->required_quantity, $flex);
            $plannedScrap = Money::max(Money::sub($flexed, Money::mul($line->quantity_per_unit, $output)), '0');
            $materials[] = [
                'key' => 'line:'.$line->id, 'label' => null, 'item_id' => (string) $line->mfg_item_id, 'standard_quantity' => $flexed, 'standard_price' => (string) $line->unit_cost,
                'actual_quantity' => (string) $line->consumed_quantity, 'actual_cost' => (string) $line->issued_cost, 'planned_scrap_quantity' => $plannedScrap,
                'actual_scrap_quantity' => (string) $line->scrapped_quantity,
            ];
            $materialStd = Money::add($materialStd, Money::round(Money::mul($flexed, $line->unit_cost), 4));
        }
        $linesActual = array_reduce($materials, static fn (string $sum, array $row): string => Money::add($sum, Money::round($row['actual_cost'], 4)), '0');

        // Standard of the material not carried by lines (the planned by-product / co-product credit sits in the standard material cost of the item) and
        // the actual credit taken: both on one joint cost credit line. Material cost that no line carries is a price-type difference of the same line.
        $standardGap = Money::sub($std['material'], $materialStd);
        $actualGap = Money::sub(Money::sub($gross['material'], $linesActual), $jointCredit);
        if (! Money::isZero(Money::round($standardGap, 4)) || ! Money::isZero(Money::round($actualGap, 4))) {
            $materials[] = [
                'key' => 'joint_cost_credit', 'label' => null, 'item_id' => null, 'standard_quantity' => '1', 'standard_price' => $standardGap, 'actual_quantity' => '1',
                'actual_cost' => $actualGap,
            ];
        }

        [$labor, $machines] = $this->timeLines($order, $flex, $std['labor'], $machineStd, $gross['labor'], $machineActual);

        return [
            $materials, $labor, $machines,
            ['standard' => $std['subcontracting'], 'actual' => $gross['subcontracting']],
            ['standard' => Money::sub($std['overhead_total'], $machineStd), 'applied' => $overheadApplied],
        ];
    }

    /**
     * Labor and machine lines per operation, completed by a line for the part of the standard or the actual that no operation carries.
     *
     * @return array{0: list<array<string, mixed>>, 1: list<array<string, mixed>>}
     */
    private function timeLines(MfgProductionOrder $order, string $flex, string $laborStandard, string $machineStandard, string $laborActual, string $machineActual): array
    {
        $labor = [];
        $machines = [];
        $laborStdSum = '0';
        $laborActualSum = '0';
        $machineStdSum = '0';
        $machineActualSum = '0';
        $centers = MfgWorkCenter::query()->whereIn('id', MfgProductionOrderOperation::query()->where('production_order_id', $order->id)->pluck('work_center_id'))->get()->keyBy('id');

        /** @var MfgProductionOrderOperation $operation */
        foreach (MfgProductionOrderOperation::query()->where('production_order_id', $order->id)->orderBy('sequence')->get() as $operation) {
            $center = $centers->get($operation->work_center_id);
            $label = trim(($operation->operation_code ?? '').' · '.($operation->name ?? ''), ' ·');
            $standardMinutes = Money::mul($operation->planned_labor_minutes, $flex);
            $labor[] = [
                'key' => 'operation:'.$operation->id, 'label' => $label, 'work_center_id' => (string) $operation->work_center_id, 'department_code' => $center?->department_code,
                'standard_minutes' => $standardMinutes, 'standard_rate' => (string) $operation->labor_rate, 'actual_minutes' => (string) $operation->actual_labor_minutes,
                'actual_cost' => (string) $operation->actual_labor_cost,
            ];
            $laborStdSum = Money::add($laborStdSum, Money::round(Money::mul(Money::div($standardMinutes, '60'), $operation->labor_rate), 4));
            $laborActualSum = Money::add($laborActualSum, Money::round($operation->actual_labor_cost, 4));

            $setupRate = $center?->hourly_setup_cost_rate ?? '0';
            $runRate = $center?->hourly_machine_run_cost_rate ?? '0';
            $plannedMinutes = Money::add($operation->planned_setup_minutes, $operation->planned_run_minutes);
            $plannedCost = Money::add(Money::mul(Money::div($operation->planned_setup_minutes, '60'), $setupRate), Money::mul(Money::div($operation->planned_run_minutes, '60'), $runRate));
            $actualCost = Money::add(Money::mul(Money::div($operation->actual_setup_minutes, '60'), $setupRate), Money::mul(Money::div($operation->actual_run_minutes, '60'), $runRate));
            if (! Money::isPositive($plannedCost) && ! Money::isPositive($actualCost)) {
                continue;
            }
            $flexedMinutes = Money::mul($plannedMinutes, $flex);
            $effectiveRate = Money::isPositive($plannedMinutes) ? Money::div(Money::mul($plannedCost, '60'), $plannedMinutes) : '0';
            $machines[] = [
                'key' => 'machine:'.$operation->id, 'label' => $label, 'work_center_id' => (string) $operation->work_center_id, 'department_code' => $center?->department_code,
                'standard_minutes' => $flexedMinutes, 'standard_rate' => $effectiveRate,
                'actual_minutes' => Money::add($operation->actual_setup_minutes, $operation->actual_run_minutes), 'actual_cost' => Money::round($actualCost, 4),
            ];
            $machineStdSum = Money::add($machineStdSum, Money::round(Money::mul(Money::div($flexedMinutes, '60'), $effectiveRate), 4));
            $machineActualSum = Money::add($machineActualSum, Money::round($actualCost, 4));
        }

        $this->completeTimeLines($labor, 'labor', Money::sub($laborStandard, $laborStdSum), Money::sub($laborActual, $laborActualSum));
        $this->completeTimeLines($machines, 'machine', Money::sub($machineStandard, $machineStdSum), Money::sub($machineActual, $machineActualSum));

        return [$labor, $machines];
    }

    /**
     * A line for the standard and the actual cost that no operation carries (manual postings, standard times that differ from the order standard).
     *
     * @param  list<array<string, mixed>>  $lines
     */
    private function completeTimeLines(array &$lines, string $kind, string $standardGap, string $actualGap): void
    {
        if (Money::isZero(Money::round($standardGap, 4)) && Money::isZero(Money::round($actualGap, 4))) {
            return;
        }

        // One hour at the gap as rate: the standard is the gap, the actual cost the actual gap, no hours of its own.
        $lines[] = [
            'key' => $kind.'_unassigned', 'label' => null, 'work_center_id' => null, 'department_code' => null, 'standard_minutes' => '60', 'standard_rate' => $standardGap,
            'actual_minutes' => '60', 'actual_cost' => $actualGap,
        ];
    }
}
