<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Services;

use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\IndustrialCostAccounting\Application\Commands\ComputeActivityBasedProductCostingCommand;
use Modules\IndustrialCostAccounting\Domain\Services\ActivityCostMath;
use Modules\IndustrialCostAccounting\Models\AbcActivityPool;
use Modules\IndustrialCostAccounting\Models\AbcProductCostCalculation;

/**
 * Activity based costing: the rate of every pool (activity cost over driver volume), the cost of each batch from its actual driver consumption against
 * the traditional volume-based overhead, and the three level contribution margin statement by product, product family or customer.
 */
final class ActivityBasedProductCostingService
{
    public function __construct(private readonly MethodologyResolver $methodologies) {}

    /**
     * Recomputes the rate per driver unit of every pool.
     *
     * @return Collection<int, AbcActivityPool>
     */
    public function refreshRates(): Collection
    {
        return AbcActivityPool::query()->get()->each(function (AbcActivityPool $pool): void {
            $rate = ActivityCostMath::poolRate((float) $pool->total_activity_cost, (float) $pool->total_driver_volume);

            if ((float) $pool->calculated_rate_per_driver_unit !== $rate) {
                $pool->calculated_rate_per_driver_unit = (string) $rate;
                $pool->save();
            }
        });
    }

    /**
     * @return list<array{calculation: AbcProductCostCalculation, detail: array<string, mixed>}>
     */
    public function compute(ComputeActivityBasedProductCostingCommand $command): array
    {
        $pools = [];
        $poolCost = 0.0;

        foreach ($this->refreshRates() as $pool) {
            $pools[$pool->code] = ['rate' => (float) $pool->calculated_rate_per_driver_unit, 'name' => $pool->name, 'unit' => ''];
            $poolCost += (float) $pool->total_activity_cost;
        }

        $items = array_map(static fn (array $item): array => [
            'quantity' => (float) $item['quantity'],
            'selling_price' => (float) ($item['selling_price'] ?? 0),
            'direct_material' => (float) ($item['direct_material'] ?? 0),
            'direct_labor' => (float) ($item['direct_labor'] ?? 0),
            'direct_machine' => (float) ($item['direct_machine'] ?? 0),
            'sub_activity_cost' => (float) ($item['sub_activity_cost'] ?? 0),
            'consumption' => array_map('floatval', $item['consumption'] ?? []),
        ], $command->items);

        $totalQuantity = array_sum(array_column($items, 'quantity'));
        $traditionalPerUnit = $totalQuantity > 0 ? $poolCost / $totalQuantity : 0.0;
        $strategy = $this->methodologies->for($command->standard);
        $adminRate = (float) config('industrial_cost_accounting.admin_overhead_rate_pct');
        $threshold = (float) config('industrial_cost_accounting.low_volume_margin_threshold_pct');

        return DB::transaction(function () use ($command, $items, $pools, $traditionalPerUnit, $strategy, $adminRate, $threshold): array {
            $out = [];

            foreach ($items as $i => $item) {
                $raw = $command->items[$i];
                $cost = ActivityCostMath::costBatch($item, $pools, $traditionalPerUnit, $strategy, $adminRate, $threshold);

                $attributes = [
                    'run_id' => $command->runId,
                    'product_id' => $raw['product_id'] ?? null,
                    'production_order_id' => $raw['production_order_id'] ?? null,
                    'lot_number' => $raw['lot_number'] ?? null,
                    'product_family' => $raw['product_family'] ?? null,
                    'customer_id' => $raw['customer_id'] ?? null,
                    'valuation_strategy' => $command->standard,
                    'batch_quantity' => $item['quantity'],
                    'direct_material_cost' => $item['direct_material'],
                    'direct_labor_cost' => $item['direct_labor'],
                    'direct_machine_cost' => $item['direct_machine'],
                    'abc_indirect_activities_json' => $cost['abc_activities'],
                    'total_industrial_cost' => $cost['structure']['inventory_cost'],
                    'commercial_admin_overhead_cost' => $cost['structure']['excluded_admin_commercial'],
                    'full_commercial_cost' => $cost['structure']['full_cost'],
                    'unit_industrial_cost' => $cost['unit_industrial_cost'],
                    'unit_full_cost' => $cost['unit_full_cost'],
                    'traditional_unit_cost' => $cost['traditional_unit_cost'],
                    'selling_price' => $item['selling_price'],
                    'contribution_margin_1' => $cost['cm1'],
                    'contribution_margin_2' => $cost['cm2'],
                    'contribution_margin_3' => $cost['cm3'],
                    'is_low_volume_margin_erosion' => $cost['low_volume_margin_erosion'],
                    'created_by' => $command->createdBy,
                ];

                $calculation = new AbcProductCostCalculation($attributes);

                if ($command->persist) {
                    $calculation->save();
                }

                $out[] = ['calculation' => $calculation, 'detail' => [
                    'abc_overhead' => $cost['abc_overhead'], 'traditional_overhead' => $cost['traditional_overhead'], 'revenue' => $cost['revenue'],
                    'abc_margin_pct' => $cost['abc_margin_pct'], 'traditional_margin_pct' => $cost['traditional_margin_pct'],
                    'excluded_sub_activity' => $cost['structure']['excluded_sub_activity'],
                ]];
            }

            return $out;
        });
    }

    /**
     * Contribution margin statement of the stored calculations, grouped by product, family or customer.
     *
     * @return list<array<string, mixed>>
     */
    public function contributionMargin(string $groupBy, ?string $from = null, ?string $to = null): array
    {
        $column = match ($groupBy) {
            'family' => 'product_family',
            'customer' => 'customer_id',
            default => 'product_id',
        };

        $query = AbcProductCostCalculation::query();

        if ($from !== null) {
            $query->whereDate('created_at', '>=', $from);
        }

        if ($to !== null) {
            $query->whereDate('created_at', '<=', $to);
        }

        /** @var array<string, array{group: string|null, batches: int, quantity: float, revenue: float, cm1: float, cm2: float, cm3: float, eroding_batches: int}> $groups */
        $groups = [];

        foreach ($query->get() as $row) {
            $key = (string) ($row->{$column} ?? '');
            $g = $groups[$key] ?? ['group' => $key === '' ? null : $key, 'batches' => 0, 'quantity' => 0.0, 'revenue' => 0.0, 'cm1' => 0.0, 'cm2' => 0.0, 'cm3' => 0.0, 'eroding_batches' => 0];
            $g['batches']++;
            $g['quantity'] += (float) $row->batch_quantity;
            $g['revenue'] += (float) $row->batch_quantity * (float) $row->selling_price;
            $g['cm1'] += (float) $row->contribution_margin_1;
            $g['cm2'] += (float) $row->contribution_margin_2;
            $g['cm3'] += (float) $row->contribution_margin_3;
            $g['eroding_batches'] += $row->is_low_volume_margin_erosion ? 1 : 0;
            $groups[$key] = $g;
        }

        return array_values(array_map(static fn (array $g): array => [
            'group' => $g['group'],
            'batches' => $g['batches'],
            'quantity' => round($g['quantity'], 6),
            'revenue' => round($g['revenue'], 4),
            'cm1' => round($g['cm1'], 4),
            'cm2' => round($g['cm2'], 4),
            'cm3' => round($g['cm3'], 4),
            'cm1_pct' => $g['revenue'] > 0 ? round($g['cm1'] / $g['revenue'] * 100, 2) : 0.0,
            'cm2_pct' => $g['revenue'] > 0 ? round($g['cm2'] / $g['revenue'] * 100, 2) : 0.0,
            'cm3_pct' => $g['revenue'] > 0 ? round($g['cm3'] / $g['revenue'] * 100, 2) : 0.0,
            'eroding_batches' => $g['eroding_batches'],
        ], $groups));
    }
}
