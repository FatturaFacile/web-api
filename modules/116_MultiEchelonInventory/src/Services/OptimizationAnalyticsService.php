<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Modules\MultiEchelonInventory\Domain\Services\AbcXyzClassifier;
use Modules\MultiEchelonInventory\Domain\Services\WorkingCapitalCalculator;
use Modules\MultiEchelonInventory\Models\AbcXyzClassification;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;

/**
 * Working capital of the stock: immobilized capital, inventory turnover (ITR), days sales of inventory (DSI), the SLOB ageing, and the what-if of the
 * target service levels (the cash a different service level per quadrant would tie up or free), which changes nothing until it is applied.
 *
 * The average inventory value is the value of the stock now: the module keeps no month-end history of the stock to average. COGS is the cost of the
 * stock issued over the last 12 months.
 */
final readonly class OptimizationAnalyticsService
{
    public function __construct(
        private InventoryDataGateway $data,
        private OptimizationPolicyService $policies,
        private OptimizationQueryService $queries,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function analytics(?string $warehouseId, ?CarbonImmutable $today = null): array
    {
        $today = ($today ?? CarbonImmutable::today())->startOfDay();
        $warehouses = $this->data->warehouses($warehouseId);
        $eligible = array_flip($warehouses->pluck('id')->map(static fn ($id): string => (string) $id)->all());
        $binMap = array_filter($this->data->binWarehouseMap(), static fn (string $id): bool => isset($eligible[$id]));

        $items = $this->data->items();
        $stock = $this->data->stockLevels($binMap);
        $lastOutbound = $this->data->lastOutbound($binMap);
        $classZ = $this->classZ($warehouseId);

        $capital = 0.0;
        $slobStock = [];
        foreach ($stock as $itemId => $perWarehouse) {
            $item = $items->get($itemId);
            if ($item === null) {
                continue;
            }

            foreach ($perWarehouse as $location => $level) {
                if ($level['on_hand'] <= 0.0) {
                    continue;
                }

                $value = $level['on_hand'] * $item['unit_cost'];
                $capital += $value;

                // The idle clock of a warehouse is its last issue, or the arrival of its oldest stock when nothing ever left it.
                $reference = $lastOutbound[$itemId][$location] ?? $level['since'] ?? $today;
                $slobStock[] = [
                    'value' => $value,
                    'idle_days' => max(0, (int) $reference->startOfDay()->diffInDays($today)),
                    'is_class_z' => $classZ[$itemId.'|'.$location] ?? $classZ[$itemId] ?? true,
                ];
            }
        }

        $cogs = 0.0;
        foreach ($this->data->outboundDaily($today->subYear(), $today, $binMap) as $perWarehouse) {
            foreach ($perWarehouse as $days) {
                foreach ($days as $cell) {
                    $cogs += $cell['value'];
                }
            }
        }

        $safetyStockValue = 0.0;
        foreach ($this->latestCalculations($warehouseId)->get(['safety_stock_qty', 'unit_cost']) as $row) {
            $safetyStockValue += $row->safety_stock_qty * $row->unit_cost;
        }

        return [
            'currency' => $this->queries->currency(),
            'immobilized_capital' => round($capital, 2),
            'inventory_turnover_ratio' => round(WorkingCapitalCalculator::inventoryTurnover($cogs, $capital), 4),
            'days_sales_of_inventory' => round(WorkingCapitalCalculator::daysSalesOfInventory($cogs, $capital), 1),
            'cogs_annual' => round($cogs, 2),
            'average_inventory_value' => round($capital, 2),
            'slob' => WorkingCapitalCalculator::slob($slobStock),
            'safety_stock_value' => round($safetyStockValue, 2),
        ];
    }

    /**
     * What the service levels would do to the working capital, without changing the policy.
     *
     * @param  array<string, float|int|string>  $serviceLevels  percent per quadrant; a quadrant not given keeps its service level
     * @return array<string, mixed>
     */
    public function simulate(?string $warehouseId, array $serviceLevels): array
    {
        $current = $this->policies->forWarehouse($warehouseId)->service_levels;
        $rows = [];
        $cycleStock = 0.0;
        $safetyStock = 0.0;

        foreach ($this->latestCalculations($warehouseId)->get() as $calculation) {
            $quadrant = (string) $calculation->combined_quadrant;
            $rows[] = [
                'quadrant' => $quadrant,
                'z_score' => $calculation->z_score,
                'lead_time_days' => $calculation->avg_lead_time_days,
                'demand_std_dev' => $calculation->demand_std_dev,
                'seasonal_daily_demand' => $calculation->seasonal_daily_demand,
                'lead_time_std_dev_days' => $calculation->lead_time_std_dev_days,
                'unit_cost' => $calculation->unit_cost,
            ];
            $cycleStock += $calculation->economic_order_quantity / 2.0 * $calculation->unit_cost;
            $safetyStock += $calculation->safety_stock_qty * $calculation->unit_cost;
        }

        $levels = array_map(static fn ($level): float => (float) $level, array_intersect_key($serviceLevels, array_flip(AbcXyzClassifier::quadrants())));
        $result = WorkingCapitalCalculator::whatIf($rows, $levels, array_map(static fn ($level): float => (float) $level, $current));

        $currentAverage = $cycleStock + $safetyStock;

        return [
            'currency' => $this->queries->currency(),
            'current' => ['safety_stock_value' => round($safetyStock, 2), 'average_inventory_value' => round($currentAverage, 2)],
            'projected' => ['safety_stock_value' => round($safetyStock + $result['delta'], 2), 'average_inventory_value' => round($currentAverage + $result['delta'], 2)],
            'delta_working_capital' => $result['delta'],
            'quadrants' => $result['quadrants'],
        ];
    }

    /**
     * @return Builder<SafetyStockCalculation>
     */
    private function latestCalculations(?string $warehouseId): Builder
    {
        return SafetyStockCalculation::query()->latestPerWarehouse()->when($warehouseId !== null, static fn (Builder $query) => $query->where('warehouse_id', $warehouseId));
    }

    /**
     * Whether an item is class Z, from the latest classification: per item and warehouse ("item|warehouse") and per item over the company ("item").
     * Without a classification an item counts as Z (nothing is known to move it).
     *
     * @return array<string, bool>
     */
    private function classZ(?string $warehouseId): array
    {
        $latest = AbcXyzClassification::query()->orderByDesc('period_year')->orderByDesc('period_month')->first(['period_year', 'period_month']);
        if ($latest === null) {
            return [];
        }

        $map = [];
        $rows = AbcXyzClassification::query()
            ->where('period_year', $latest->period_year)->where('period_month', $latest->period_month)
            ->when($warehouseId !== null, static fn (Builder $query) => $query->where(static fn (Builder $inner) => $inner->where('warehouse_id', $warehouseId)->orWhereNull('warehouse_id')))
            ->get(['stock_item_id', 'warehouse_id', 'xyz_class']);

        foreach ($rows as $row) {
            $key = $row->warehouse_id === null ? (string) $row->stock_item_id : $row->stock_item_id.'|'.$row->warehouse_id;
            $map[$key] = $row->xyz_class === 'Z';
        }

        return $map;
    }
}
