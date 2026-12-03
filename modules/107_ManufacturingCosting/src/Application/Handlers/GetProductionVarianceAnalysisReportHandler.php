<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Handlers;

use Illuminate\Support\Collection;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Models\MfgProductionOrderOperation;
use Modules\Manufacturing\Models\MfgWorkCenter;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Application\Queries\GetProductionVarianceAnalysisReportQuery;
use Modules\ManufacturingCosting\Domain\Enums\LedgerStatus;
use Modules\ManufacturingCosting\Domain\Services\StatutoryWipValuer;
use Modules\ManufacturingCosting\Models\ProductionCostVarianceBreakdown;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;

/**
 * Multi-dimensional production variance analytics: KPIs, the Pareto ranking of the variances by work center, department, item and cause, the waterfall
 * from standard to actual cost and the statutory WIP valuation schedule of the open orders (OIC 13 / art. 92 TUIR, art. 960c CO / Swiss GAAP FER 17).
 * A positive variance is unfavorable (actual above standard).
 */
final readonly class GetProductionVarianceAnalysisReportHandler
{
    /** Variance columns of each category (cause group). */
    public const array Categories = [
        'material' => ['material_usage_variance', 'material_price_variance', 'scrap_yield_variance'],
        'labor' => ['labor_efficiency_variance', 'labor_rate_variance'],
        'machine' => ['machine_efficiency_variance', 'machine_rate_variance'],
        'subcontracting' => ['subcontracting_variance'],
        'overhead' => ['overhead_absorption_variance'],
    ];

    public function __construct(private StatutoryWipValuer $valuer) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetProductionVarianceAnalysisReportQuery $query): array
    {
        $orders = $this->orderRows($query);
        $orderIds = $orders->pluck('production_order_id')->all();
        $lines = $orderIds === [] ? collect() : ProductionCostVarianceBreakdown::query()->where('scope', 'line')->whereIn('production_order_id', $orderIds)
            ->when($query->workCenterId !== null, static fn ($builder) => $builder->where('work_center_id', $query->workCenterId))->get();

        $columns = $query->category !== null ? (self::Categories[$query->category] ?? []) : array_merge(...array_values(self::Categories));
        $value = static function (ProductionCostVarianceBreakdown $row) use ($columns): string {
            $sum = '0';
            foreach ($columns as $column) {
                $sum = Money::add($sum, (string) $row->getAttribute($column));
            }

            return $sum;
        };

        return [
            'filters' => ['from' => $query->from, 'to' => $query->to, 'department_code' => $query->departmentCode, 'work_center_id' => $query->workCenterId, 'item_id' => $query->itemId, 'category' => $query->category, 'standard' => $query->standard->value],
            'kpis' => $this->kpis($orders),
            'pareto' => [
                'category' => $this->paretoByCategory($orders, $columns),
                'work_center' => $this->paretoBy($lines->filter(static fn ($row): bool => $row->work_center_id !== null), 'work_center_id', $value, $this->workCenterLabels($lines->pluck('work_center_id')->filter()->unique()->all())),
                'department' => $this->paretoBy($lines->filter(static fn ($row): bool => $row->department_code !== null), 'department_code', $value, []),
                'item' => $this->paretoBy($orders->filter(static fn ($row): bool => $row->mfg_item_id !== null), 'mfg_item_id', $value, $this->itemLabels($orders->pluck('mfg_item_id')->filter()->unique()->all())),
            ],
            'waterfall' => $this->waterfall($orders, $columns),
            'orders' => $orders->map(fn (ProductionCostVarianceBreakdown $row): array => $this->orderRow($row))->values()->all(),
            'wip_schedule' => $this->wipSchedule($query),
        ];
    }

    /**
     * The statutory valuation of the work in progress of the open orders.
     *
     * @return array<string, mixed>
     */
    public function wipSchedule(GetProductionVarianceAnalysisReportQuery $query): array
    {
        $policy = (array) config('manufacturing_costing.standards.'.$query->standard->value);
        $rate = (string) config('manufacturing_costing.excluded_non_production_rate', 0.08);
        $cutoff = $query->fiscalYear !== null ? $query->fiscalYear.'-12-31 23:59:59' : ($query->to !== null ? $query->to.' 23:59:59' : null);

        $ledgers = ProductionOrderCostLedger::query()
            ->with('productionOrder.mfgItem')
            ->whereIn('status', [LedgerStatus::Open->value, LedgerStatus::WipActive->value])
            ->when($cutoff !== null, static fn ($builder) => $builder->where('created_at', '<=', $cutoff))
            ->orderBy('created_at')
            ->get();

        $rows = [];
        $totals = ['direct_production_cost' => '0', 'absorbed_industrial_overhead' => '0', 'excluded_non_production_cost' => '0', 'production_cost' => '0', 'write_down' => '0', 'valuation' => '0', 'wip_balance' => '0'];

        foreach ($ledgers as $ledger) {
            $order = $ledger->productionOrder;
            if ($order === null) {
                continue;
            }
            $department = $this->departmentOfOrder((string) $order->id);
            if ($query->departmentCode !== null && $department !== $query->departmentCode) {
                continue;
            }
            if ($query->itemId !== null && (string) $order->mfg_item_id !== $query->itemId) {
                continue;
            }

            $valuation = $this->valuer->value([
                'material' => (string) $ledger->actual_material_cost, 'labor' => (string) $ledger->actual_labor_cost, 'machine' => (string) $ledger->actual_machine_cost,
                'subcontracting' => (string) $ledger->actual_subcontracting_cost, 'overhead' => (string) $ledger->applied_overhead_cost,
            ], $query->standard, $policy + ['legal_basis' => '', 'include_indirect_overhead' => true], $rate);

            // The WIP of the order is the cost charged less what already left it: the valuation applies to that share of the production cost.
            $wip = Money::max((string) $ledger->current_wip_balance, '0');
            $share = Money::isPositive($valuation['production_cost']) ? Money::min('1', Money::div($wip, $valuation['production_cost'])) : '0';
            $row = [
                'production_order_id' => (string) $order->id, 'order_number' => $order->order_number, 'item_code' => $order->mfgItem?->item_code, 'item_name' => $order->mfgItem?->name,
                'department_code' => $department, 'status' => $order->status, 'wip_balance' => Money::round($wip, 4),
            ];
            foreach (['direct_production_cost', 'absorbed_industrial_overhead', 'excluded_non_production_cost', 'production_cost', 'write_down', 'valuation'] as $key) {
                $row[$key] = Money::round(Money::mul($valuation[$key], $share), 4);
            }
            $rows[] = $row;

            foreach ($totals as $key => $sum) {
                $totals[$key] = Money::round(Money::add($sum, $row[$key]), 4);
            }
        }

        return ['standard' => $query->standard->value, 'legal_basis' => (string) ($policy['legal_basis'] ?? ''), 'rows' => $rows, 'totals' => $totals];
    }

    /**
     * @return Collection<int, ProductionCostVarianceBreakdown>
     */
    private function orderRows(GetProductionVarianceAnalysisReportQuery $query): Collection
    {
        $builder = ProductionCostVarianceBreakdown::query()->where('scope', 'order')
            ->when($query->from !== null, static fn ($q) => $q->where('settled_on', '>=', $query->from))
            ->when($query->to !== null, static fn ($q) => $q->where('settled_on', '<=', $query->to))
            ->when($query->itemId !== null, static fn ($q) => $q->where('mfg_item_id', $query->itemId))
            ->when($query->departmentCode !== null, static fn ($q) => $q->whereIn('production_order_id', ProductionCostVarianceBreakdown::query()->where('scope', 'line')->where('department_code', $query->departmentCode)->select('production_order_id')))
            ->when($query->workCenterId !== null, static fn ($q) => $q->whereIn('production_order_id', ProductionCostVarianceBreakdown::query()->where('scope', 'line')->where('work_center_id', $query->workCenterId)->select('production_order_id')));

        return $builder->orderByDesc('settled_on')->limit(2000)->get();
    }

    /**
     * @param  Collection<int, ProductionCostVarianceBreakdown>  $orders
     * @return array<string, string>
     */
    private function kpis(Collection $orders): array
    {
        $sum = static fn (array $columns): string => $orders->reduce(static function (string $carry, ProductionCostVarianceBreakdown $row) use ($columns): string {
            foreach ($columns as $column) {
                $carry = Money::add($carry, (string) $row->getAttribute($column));
            }

            return $carry;
        }, '0');

        $total = $sum(['total_variance']);
        $unfavorable = $orders->reduce(static fn (string $carry, ProductionCostVarianceBreakdown $row): string => Money::isPositive($row->total_variance) ? Money::add($carry, $row->total_variance) : $carry, '0');
        $favorable = Money::sub($total, $unfavorable);
        $material = $sum(self::Categories['material']);
        $wip = ProductionOrderCostLedger::query()->whereIn('status', [LedgerStatus::Open->value, LedgerStatus::WipActive->value])->sum('current_wip_balance');

        return [
            'orders_count' => (string) $orders->count(),
            'standard_cost' => Money::round($sum(['standard_cost_for_output']), 4),
            'actual_cost' => Money::round($sum(['actual_cost']), 4),
            'total_variance' => Money::round($total, 4),
            'unfavorable_variance' => Money::round($unfavorable, 4),
            'favorable_variance' => Money::round($favorable, 4),
            'material_variance' => Money::round($material, 4),
            'conversion_variance' => Money::round(Money::sub($total, $material), 4),
            'wip_balance' => Money::round(Money::of($wip), 4),
        ];
    }

    /**
     * @param  Collection<int, ProductionCostVarianceBreakdown>  $orders
     * @param  list<string>  $columns
     * @return list<array{key: string, label: string, value: string, cumulative_percentage: string}>
     */
    private function paretoByCategory(Collection $orders, array $columns): array
    {
        $entries = [];
        foreach ($columns as $column) {
            $sum = $orders->reduce(static fn (string $carry, ProductionCostVarianceBreakdown $row): string => Money::add($carry, (string) $row->getAttribute($column)), '0');
            $entries[$column] = ['label' => $column, 'value' => $sum];
        }

        return $this->pareto($entries);
    }

    /**
     * @param  Collection<int, ProductionCostVarianceBreakdown>  $rows
     * @param  callable(ProductionCostVarianceBreakdown): string  $value
     * @param  array<string, string>  $labels
     * @return list<array{key: string, label: string, value: string, cumulative_percentage: string}>
     */
    private function paretoBy(Collection $rows, string $attribute, callable $value, array $labels): array
    {
        $entries = [];
        foreach ($rows as $row) {
            $key = (string) $row->getAttribute($attribute);
            $entries[$key] ??= ['label' => $labels[$key] ?? $key, 'value' => '0'];
            $entries[$key]['value'] = Money::add($entries[$key]['value'], $value($row));
        }

        return $this->pareto($entries);
    }

    /**
     * Entries sorted by absolute variance, with the cumulative percentage of the absolute total.
     *
     * @param  array<string, array{label: string, value: string}>  $entries
     * @return list<array{key: string, label: string, value: string, cumulative_percentage: string}>
     */
    private function pareto(array $entries): array
    {
        uasort($entries, static fn (array $a, array $b): int => Money::compare(Money::abs($b['value']), Money::abs($a['value'])));
        $total = array_reduce($entries, static fn (string $carry, array $entry): string => Money::add($carry, Money::abs($entry['value'])), '0');
        $running = '0';
        $result = [];

        foreach ($entries as $key => $entry) {
            if (Money::isZero($entry['value'])) {
                continue;
            }
            $running = Money::add($running, Money::abs($entry['value']));
            $result[] = [
                'key' => (string) $key, 'label' => $entry['label'], 'value' => Money::round($entry['value'], 4),
                'cumulative_percentage' => Money::isPositive($total) ? Money::round(Money::mul(Money::div($running, $total), '100'), 2) : '0.00',
            ];
        }

        return $result;
    }

    /**
     * Standard cost, one step per cause and the actual cost; with a category filter the last step is the standard plus the shown variances.
     *
     * @param  Collection<int, ProductionCostVarianceBreakdown>  $orders
     * @param  list<string>  $columns
     * @return list<array{key: string, type: string, value: string}>
     */
    private function waterfall(Collection $orders, array $columns): array
    {
        $standard = $orders->reduce(static fn (string $carry, ProductionCostVarianceBreakdown $row): string => Money::add($carry, $row->standard_cost_for_output), '0');
        $steps = [['key' => 'standard_cost', 'type' => 'total', 'value' => Money::round($standard, 4)]];
        $running = $standard;

        foreach ($columns as $column) {
            $delta = $orders->reduce(static fn (string $carry, ProductionCostVarianceBreakdown $row): string => Money::add($carry, (string) $row->getAttribute($column)), '0');
            $steps[] = ['key' => $column, 'type' => 'delta', 'value' => Money::round($delta, 4)];
            $running = Money::add($running, $delta);
        }

        $steps[] = ['key' => 'actual_cost', 'type' => 'total', 'value' => Money::round($running, 4)];

        return $steps;
    }

    /**
     * @return array<string, mixed>
     */
    private function orderRow(ProductionCostVarianceBreakdown $row): array
    {
        $data = ['production_order_id' => (string) $row->production_order_id, 'order_number' => $row->label, 'mfg_item_id' => $row->mfg_item_id, 'department_code' => $row->department_code, 'settled_on' => $row->settled_on->toDateString(), 'standard_cost_for_output' => (string) $row->standard_cost_for_output, 'actual_cost' => (string) $row->actual_cost];
        foreach (array_merge(...array_values(self::Categories)) as $column) {
            $data[$column] = (string) $row->getAttribute($column);
        }

        return $data + ['total_variance' => (string) $row->total_variance];
    }

    /**
     * @param  list<mixed>  $ids
     * @return array<string, string>
     */
    private function workCenterLabels(array $ids): array
    {
        $labels = [];
        foreach (MfgWorkCenter::query()->whereIn('id', $ids)->get() as $center) {
            $labels[(string) $center->id] = $center->work_center_code.' · '.$center->name;
        }

        return $labels;
    }

    /**
     * @param  list<mixed>  $ids
     * @return array<string, string>
     */
    private function itemLabels(array $ids): array
    {
        $labels = [];
        foreach (MfgItem::query()->whereIn('id', $ids)->get() as $item) {
            $labels[(string) $item->id] = $item->item_code.' · '.$item->name;
        }

        return $labels;
    }

    private function departmentOfOrder(string $orderId): ?string
    {
        $row = MfgWorkCenter::query()
            ->whereIn('id', MfgProductionOrderOperation::query()->where('production_order_id', $orderId)->select('work_center_id'))
            ->whereNotNull('department_code')
            ->orderBy('department_code')
            ->first();

        return $row?->department_code;
    }
}
