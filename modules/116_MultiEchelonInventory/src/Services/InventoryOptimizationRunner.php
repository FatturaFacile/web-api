<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Models\Warehouse;
use Modules\MultiEchelonInventory\Domain\Enums\AbcClass;
use Modules\MultiEchelonInventory\Domain\Enums\AbcCriterion;
use Modules\MultiEchelonInventory\Domain\Enums\SuggestedAction;
use Modules\MultiEchelonInventory\Domain\Enums\TransferSuggestionStatus;
use Modules\MultiEchelonInventory\Domain\Enums\XyzClass;
use Modules\MultiEchelonInventory\Domain\Services\AbcXyzClassifier;
use Modules\MultiEchelonInventory\Domain\Services\CrostonForecaster;
use Modules\MultiEchelonInventory\Domain\Services\EchelonBalancer;
use Modules\MultiEchelonInventory\Domain\Services\InverseNormal;
use Modules\MultiEchelonInventory\Domain\Services\SafetyStockCalculator;
use Modules\MultiEchelonInventory\Domain\Services\SeasonalIndexCalculator;
use Modules\MultiEchelonInventory\Models\AbcXyzClassification;
use Modules\MultiEchelonInventory\Models\InterBranchTransferSuggestion;
use Modules\MultiEchelonInventory\Models\InventoryOptimizationPolicy;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;
use Modules\MultiEchelonInventory\Models\SeasonalIndex;

/**
 * The monthly (and on demand) recalculation of one company: classifies every item over the company and inside every warehouse (ABC x XYZ), derives
 * the seasonal indices, computes the dynamic safety stock, reorder point and EOQ of every item in every warehouse, and balances the warehouses
 * (transfer vs. buy). The derived tables are replaced for the day / period (a rerun gives the same rows); the transfer suggestions that are still
 * pending are superseded, the approved ones count as stock in transit.
 *
 * Time unit: the classification works on whole months (CV and intermittence of the monthly series, the last `lookback_months` complete months);
 * the safety stock works on days (mean and deviation of the daily demand, supplier lead time in days). Croston's rate is per day.
 */
final class InventoryOptimizationRunner
{
    private const int INSERT_CHUNK = 400;

    public function __construct(
        private readonly TenantContext $tenants,
        private readonly OptimizationPolicyService $policies,
        private readonly InventoryDataGateway $data,
    ) {}

    /**
     * @param  string|null  $onlyWarehouseId  limits the rows written (warehouse classifications, safety stock, transfer suggestions) to one warehouse; the
     *                                        rest of the company is still read, a donor warehouse is a donor whether or not it is recalculated
     * @return array{period_year: int, period_month: int, classified: int, calculated: int, transfer_suggestions: int}
     */
    public function run(?string $onlyWarehouseId = null, ?CarbonImmutable $today = null): array
    {
        $today = ($today ?? CarbonImmutable::today())->startOfDay();
        $summary = ['period_year' => (int) $today->format('Y'), 'period_month' => (int) $today->format('n'), 'classified' => 0, 'calculated' => 0, 'transfer_suggestions' => 0];

        $warehouses = $this->data->warehouses();
        if ($warehouses->isEmpty() || ($onlyWarehouseId !== null && ! $warehouses->contains('id', $onlyWarehouseId))) {
            return $summary;
        }

        $default = $this->policies->defaultPolicy();
        /** @var array<string, InventoryOptimizationPolicy> $policies */
        $policies = [];
        foreach ($warehouses as $warehouse) {
            $policies[(string) $warehouse->id] = $this->policies->forWarehouse((string) $warehouse->id);
        }

        $eligible = array_flip($warehouses->pluck('id')->map(static fn ($id): string => (string) $id)->all());
        $binMap = array_filter($this->data->binWarehouseMap(), static fn (string $warehouseId): bool => isset($eligible[$warehouseId]));
        $items = $this->data->items();

        $windowEnd = $today->startOfMonth()->subDay();
        $historyMonths = max((int) config('multi_echelon_inventory.seasonality_history_months', 24), $default->lookback_months, ...array_map(static fn (InventoryOptimizationPolicy $policy): int => $policy->lookback_months, array_values($policies)));
        $historyStart = $today->startOfMonth()->subMonthsNoOverflow($historyMonths);

        $demand = $this->data->outboundDaily($historyStart, $windowEnd, $binMap);
        $stock = $this->data->stockLevels($binMap);
        $leadTimes = $this->data->leadTimeSamples($today->subMonthsNoOverflow(max($historyMonths, 24)));
        $catalogue = $this->data->catalogueTerms();
        $ruleLeadTimes = $this->data->reorderRuleLeadTimes();
        [$incoming, $outgoing] = $this->approvedTransfers();

        $classification = $this->classify($today, $windowEnd, $default, $policies, $warehouses->all(), $items->all(), $demand, $stock);
        $seasonal = $this->seasonalIndices($windowEnd, $historyStart, $items->all(), $demand, $stock, $policies);
        $calculations = $this->calculate($today, $policies, $items->all(), $stock, $classification['pairs'], $seasonal, $leadTimes, $catalogue, $ruleLeadTimes, $incoming, $outgoing);
        $balance = $this->balance($warehouses->all(), $calculations['rows'], $policies, $default);

        return DB::transaction(function () use ($summary, $today, $onlyWarehouseId, $classification, $seasonal, $calculations, $balance): array {
            $summary['classified'] = $this->persistClassifications($today, $onlyWarehouseId, $classification['rows']);
            $this->persistSeasonalIndices($today, $onlyWarehouseId, $seasonal['rows']);
            $summary['calculated'] = $this->persistCalculations($today, $onlyWarehouseId, $calculations['rows'], $balance);
            $summary['transfer_suggestions'] = $this->persistSuggestions($today, $onlyWarehouseId, $balance, $calculations['rows']);

            return $summary;
        });
    }

    /**
     * ABC x XYZ of every item over the company and inside every warehouse.
     *
     * @param  array<string, InventoryOptimizationPolicy>  $policies
     * @param  list<Warehouse>  $warehouses
     * @param  array<string, array<string, mixed>>  $items
     * @param  array<string, array<string, array<string, array{qty: float, value: float, picks: int}>>>  $demand
     * @param  array<string, array<string, array{on_hand: float, reserved: float, since: ?CarbonImmutable}>>  $stock
     * @return array{rows: list<array<string, mixed>>, pairs: array<string, array<string, array<string, mixed>>>}
     */
    private function classify(CarbonImmutable $today, CarbonImmutable $windowEnd, InventoryOptimizationPolicy $default, array $policies, array $warehouses, array $items, array $demand, array $stock): array
    {
        $rows = [];
        $pairs = [];
        $year = (int) $today->format('Y');
        $month = (int) $today->format('n');

        // The whole company, with the default policy.
        $from = $today->startOfMonth()->subMonthsNoOverflow($default->lookback_months);
        $analysis = [];
        $metrics = [];
        foreach ($items as $itemId => $item) {
            $merged = DemandWindow::merge(array_values($demand[$itemId] ?? []));
            $analysis[$itemId] = DemandWindow::analyze($merged, $from, $windowEnd);
            $metrics[$itemId] = $this->metric($analysis[$itemId], $item, $default->abc_criterion);
        }

        $abc = AbcXyzClassifier::classifyAbc($metrics, $default->abc_a_pct, $default->abc_b_pct);
        foreach ($items as $itemId => $item) {
            $stockValue = 0.0;
            foreach ($stock[$itemId] ?? [] as $level) {
                $stockValue += max(0.0, $level['on_hand']) * $item['unit_cost'];
            }

            $rows[] = $this->classificationRow($year, $month, $itemId, null, $abc[$itemId], $analysis[$itemId], $default, $stockValue);
        }

        // Inside each warehouse, with its policy: the items that have demand or stock there.
        foreach ($warehouses as $warehouse) {
            $warehouseId = (string) $warehouse->id;
            $policy = $policies[$warehouseId];
            $windowFrom = $today->startOfMonth()->subMonthsNoOverflow($policy->lookback_months);
            $local = [];
            $localMetrics = [];
            foreach ($items as $itemId => $item) {
                if (! isset($demand[$itemId][$warehouseId]) && ! isset($stock[$itemId][$warehouseId])) {
                    continue;
                }

                $local[$itemId] = DemandWindow::analyze($demand[$itemId][$warehouseId] ?? [], $windowFrom, $windowEnd);
                $localMetrics[$itemId] = $this->metric($local[$itemId], $item, $policy->abc_criterion);
            }

            $localAbc = AbcXyzClassifier::classifyAbc($localMetrics, $policy->abc_a_pct, $policy->abc_b_pct);
            foreach ($local as $itemId => $window) {
                $stockValue = max(0.0, $stock[$itemId][$warehouseId]['on_hand'] ?? 0.0) * $items[$itemId]['unit_cost'];
                $row = $this->classificationRow($year, $month, $itemId, $warehouseId, $localAbc[$itemId], $window, $policy, $stockValue);
                $rows[] = $row;
                $pairs[$itemId][$warehouseId] = $row + ['window' => $window];
            }
        }

        return ['rows' => $rows, 'pairs' => $pairs];
    }

    /**
     * @param  array<string, mixed>  $window
     * @param  array<string, mixed>  $item
     */
    private function metric(array $window, array $item, string $criterion): float
    {
        return match (AbcCriterion::tryFrom($criterion) ?? AbcCriterion::Revenue) {
            AbcCriterion::Revenue => (float) $window['qty'] * (float) $item['sale_price'],
            AbcCriterion::ContributionMargin => (float) $window['qty'] * ((float) $item['sale_price'] - (float) $item['unit_cost']),
            AbcCriterion::PickFrequency => (float) $window['picks'],
        };
    }

    /**
     * @param  array{class: AbcClass, rank: int, cumulative_share_pct: float, metric: float}  $abc
     * @param  array<string, mixed>  $window
     * @return array<string, mixed>
     */
    private function classificationRow(int $year, int $month, string $itemId, ?string $warehouseId, array $abc, array $window, InventoryOptimizationPolicy $policy, float $stockValue): array
    {
        $monthly = $window['monthly'];
        $xyz = AbcXyzClassifier::classifyXyz($monthly, $policy->xyz_x_max_cv, $policy->xyz_y_max_cv, $policy->intermittent_zero_ratio);
        $intermittent = $xyz === XyzClass::Z && AbcXyzClassifier::isIntermittent($monthly, $policy->intermittent_zero_ratio) && count($window['days']) >= 2;
        $quadrant = AbcXyzClassifier::quadrant($abc['class'], $xyz);
        $serviceLevel = $policy->serviceLevel($quadrant);

        return [
            'stock_item_id' => $itemId,
            'warehouse_id' => $warehouseId,
            'period_year' => $year,
            'period_month' => $month,
            'abc_class' => $abc['class']->value,
            'xyz_class' => $xyz->value,
            'combined_quadrant' => $quadrant,
            'metric_value' => round($abc['metric'], 4),
            'cumulative_share_pct' => $abc['cumulative_share_pct'],
            'mean_demand' => round($monthly->mean, 6),
            'std_dev_demand' => round($monthly->stdDev, 6),
            'coefficient_of_variation' => round($monthly->coefficientOfVariation, 6),
            'is_intermittent_croston' => $intermittent,
            'croston_demand_rate' => $intermittent ? round(CrostonForecaster::forecast(DemandWindow::dailySeries($window['days'], $window['from'], $window['to']), $this->alpha($policy))['rate'], 6) : null,
            'target_service_level_pct' => $serviceLevel,
            'z_score' => round(InverseNormal::zScoreForServiceLevel($serviceLevel), 5),
            'stock_value' => round($stockValue, 2),
        ];
    }

    private function alpha(InventoryOptimizationPolicy $policy): float
    {
        return min(0.3, max(0.1, $policy->croston_alpha));
    }

    /**
     * Seasonal indices per item and warehouse (the category's when the item has too little history of its own).
     *
     * @param  array<string, array<string, mixed>>  $items
     * @param  array<string, array<string, array<string, array{qty: float, value: float, picks: int}>>>  $demand
     * @param  array<string, array<string, array{on_hand: float, reserved: float, since: ?CarbonImmutable}>>  $stock
     * @param  array<string, InventoryOptimizationPolicy>  $policies
     * @return array{rows: list<array<string, mixed>>, months: array<string, array<string, array<int, array{seasonality_index: float, historical_avg_demand: float, de_seasonalized_demand: float}>>>}
     */
    private function seasonalIndices(CarbonImmutable $windowEnd, CarbonImmutable $historyStart, array $items, array $demand, array $stock, array $policies): array
    {
        $rows = [];
        $months = [];
        $categoryDays = [];
        $categoryIndices = [];

        foreach ($items as $itemId => $item) {
            foreach ($demand[$itemId] ?? [] as $warehouseId => $days) {
                $categoryDays[(string) $item['category_id']][$warehouseId][] = $days;
            }
        }

        foreach ($items as $itemId => $item) {
            $warehouseIds = array_unique(array_merge(array_keys($demand[$itemId] ?? []), array_keys($stock[$itemId] ?? [])));
            foreach ($warehouseIds as $warehouseId) {
                if (! isset($policies[$warehouseId])) {
                    continue;
                }

                $calendar = DemandWindow::calendarMonths($demand[$itemId][$warehouseId] ?? [], $historyStart, $windowEnd);
                $own = SeasonalIndexCalculator::calculate($calendar['totals'], $calendar['occurrences'], $calendar['months']);
                $categoryId = $item['category_id'];
                $result = $own;
                $fallback = false;

                if ($own['is_default'] && $categoryId !== '') {
                    $key = $categoryId.'|'.$warehouseId;
                    if (! isset($categoryIndices[$key])) {
                        $categoryCalendar = DemandWindow::calendarMonths(DemandWindow::merge($categoryDays[$categoryId][$warehouseId] ?? []), $historyStart, $windowEnd);
                        $categoryIndices[$key] = SeasonalIndexCalculator::calculate($categoryCalendar['totals'], $categoryCalendar['occurrences'], $categoryCalendar['months']);
                    }

                    if (! $categoryIndices[$key]['is_default']) {
                        $fallback = true;
                        // The category's shape, the item's own average demand per month.
                        $result = ['is_default' => false, 'months' => []];
                        foreach ($categoryIndices[$key]['months'] as $month => $values) {
                            $average = $own['months'][$month]['historical_avg_demand'];
                            $result['months'][$month] = [
                                'seasonality_index' => $values['seasonality_index'],
                                'historical_avg_demand' => $average,
                                'de_seasonalized_demand' => $values['seasonality_index'] > 0 ? $average / $values['seasonality_index'] : 0.0,
                            ];
                        }
                    }
                }

                $months[$itemId][$warehouseId] = $result['months'];
                foreach ($result['months'] as $month => $values) {
                    $rows[] = [
                        'stock_item_id' => $itemId,
                        'category_id' => $fallback ? $categoryId : null,
                        'warehouse_id' => $warehouseId,
                        'month' => $month,
                        'seasonality_index' => $values['seasonality_index'],
                        'historical_avg_demand' => round($values['historical_avg_demand'], 6),
                        'de_seasonalized_demand' => round($values['de_seasonalized_demand'], 6),
                        'is_default' => $result['is_default'],
                    ];
                }
            }
        }

        return ['rows' => $rows, 'months' => $months];
    }

    /**
     * Safety stock, reorder point and EOQ of every item in every warehouse that has demand or stock of it.
     *
     * @param  array<string, InventoryOptimizationPolicy>  $policies
     * @param  array<string, array<string, mixed>>  $items
     * @param  array<string, array<string, array{on_hand: float, reserved: float, since: ?CarbonImmutable}>>  $stock
     * @param  array<string, array<string, array<string, mixed>>>  $pairs
     * @param  array{rows: list<array<string, mixed>>, months: array<string, array<string, array<int, array{seasonality_index: float}>>>}  $seasonal
     * @param  array<string, list<array{po_id: string, po_number: ?string, supplier_name: ?string, ordered_on: string, received_on: string, days: int}>>  $leadTimes
     * @param  array<string, array{lead_time_days: ?float, moq: float}>  $catalogue
     * @param  array<string, array<string, float>>  $ruleLeadTimes
     * @param  array<string, array<string, float>>  $incoming
     * @param  array<string, array<string, float>>  $outgoing
     * @return array{rows: array<string, array<string, mixed>>}
     */
    private function calculate(CarbonImmutable $today, array $policies, array $items, array $stock, array $pairs, array $seasonal, array $leadTimes, array $catalogue, array $ruleLeadTimes, array $incoming, array $outgoing): array
    {
        $rows = [];

        foreach ($items as $itemId => $item) {
            foreach ($pairs[$itemId] ?? [] as $warehouseId => $pair) {
                $policy = $policies[$warehouseId];
                $window = $pair['window'];
                $level = $stock[$itemId][$warehouseId] ?? ['on_hand' => 0.0, 'reserved' => 0.0, 'since' => null];

                $lead = $this->leadTime($itemId, (string) $item['sku'], $warehouseId, $leadTimes, $ruleLeadTimes, $catalogue, $policy);
                $dailyMean = $window['daily']->mean;
                if ($pair['is_intermittent_croston'] && $pair['croston_demand_rate'] !== null) {
                    $dailyMean = (float) $pair['croston_demand_rate'];
                }

                $sigmaD = $window['daily']->stdDev;
                $factor = SeasonalIndexCalculator::horizonFactor($seasonal['months'][$itemId][$warehouseId] ?? [], $today, $lead['mean']);
                $seasonalDaily = $dailyMean * $factor;
                $z = (float) $pair['z_score'];
                $safetyStock = SafetyStockCalculator::safetyStock($z, $lead['mean'], $sigmaD, $seasonalDaily, $lead['std_dev']);
                $rop = SafetyStockCalculator::reorderPoint($seasonalDaily, $lead['mean'], $safetyStock);
                $annualDemand = $dailyMean * 365.0;
                $holding = SafetyStockCalculator::unitHoldingCost($item['unit_cost'], $policy->holding_cost_rate_pct);
                $eoq = SafetyStockCalculator::economicOrderQuantity($annualDemand, $policy->ordering_cost, $holding, (float) ($catalogue[$item['sku']]['moq'] ?? 0.0), (float) $item['pack_multiple']);

                $available = max(0.0, $level['on_hand'] - $level['reserved']);
                $projected = $available + ($incoming[$itemId][$warehouseId] ?? 0.0) - ($outgoing[$itemId][$warehouseId] ?? 0.0);

                $rows[$itemId.'|'.$warehouseId] = [
                    'stock_item_id' => $itemId,
                    'warehouse_id' => $warehouseId,
                    'combined_quadrant' => $pair['combined_quadrant'],
                    'avg_daily_demand' => round($dailyMean, 6),
                    'seasonal_daily_demand' => round($seasonalDaily, 6),
                    'demand_std_dev' => round($sigmaD, 6),
                    'avg_lead_time_days' => round($lead['mean'], 4),
                    'lead_time_std_dev_days' => round($lead['std_dev'], 4),
                    'lead_time_source' => $lead['source'],
                    'lead_time_sample_size' => $lead['sample_size'],
                    'target_service_level_pct' => $pair['target_service_level_pct'],
                    'z_score' => $z,
                    'safety_stock_qty' => round($safetyStock, 4),
                    'reorder_point_qty' => round($rop, 4),
                    'economic_order_quantity' => round($eoq, 4),
                    'annual_demand' => round($annualDemand, 4),
                    'ordering_cost' => $policy->ordering_cost,
                    'unit_holding_cost' => round($holding, 4),
                    'unit_cost' => round($item['unit_cost'], 4),
                    'current_stock_qty' => round($level['on_hand'], 4),
                    'available_stock_qty' => round($projected, 4),
                    'needed_qty' => 0.0,
                    'suggested_po_qty' => 0.0,
                    'suggested_action' => SuggestedAction::Ok->value,
                ];
            }
        }

        return ['rows' => $rows];
    }

    /**
     * Mean and sample deviation of the supplier lead time in days; fewer than two receipts on record fall back to the configured lead time (reorder
     * rule, supplier catalogue, policy) with no deviation.
     *
     * @param  array<string, list<array{days: int}>>  $samples
     * @param  array<string, array<string, float>>  $ruleLeadTimes
     * @param  array<string, array{lead_time_days: ?float, moq: float}>  $catalogue
     * @return array{mean: float, std_dev: float, source: string, sample_size: int}
     */
    private function leadTime(string $itemId, string $sku, string $warehouseId, array $samples, array $ruleLeadTimes, array $catalogue, InventoryOptimizationPolicy $policy): array
    {
        $days = array_map(static fn (array $sample): int => $sample['days'], $samples[$itemId] ?? []);
        $count = count($days);

        if ($count >= 2) {
            $mean = array_sum($days) / $count;
            $variance = array_sum(array_map(static fn (int $value): float => ($value - $mean) ** 2, $days)) / ($count - 1);

            return ['mean' => $mean, 'std_dev' => sqrt($variance), 'source' => 'history', 'sample_size' => $count];
        }

        $configured = $ruleLeadTimes[$itemId][$warehouseId] ?? $catalogue[$sku]['lead_time_days'] ?? null;

        return $configured !== null
            ? ['mean' => (float) $configured, 'std_dev' => 0.0, 'source' => 'catalog', 'sample_size' => $count]
            : ['mean' => (float) $policy->default_lead_time_days, 'std_dev' => 0.0, 'source' => 'policy', 'sample_size' => $count];
    }

    /**
     * Transfer vs. buy over the calculated rows.
     *
     * @param  list<Warehouse>  $warehouses
     * @param  array<string, array<string, mixed>>  $rows
     * @param  array<string, InventoryOptimizationPolicy>  $policies
     * @return array<string, array{needed_qty: float, transferred_qty: float, po_qty: float, transfers: list<array<string, mixed>>}>
     */
    private function balance(array $warehouses, array $rows, array $policies, InventoryOptimizationPolicy $default): array
    {
        $hubs = [];
        foreach ($warehouses as $warehouse) {
            $hubs[(string) $warehouse->id] = (bool) $warehouse->is_primary;
        }

        $needs = [];
        $donors = [];
        foreach ($rows as $key => $row) {
            $needs[] = [
                'key' => $key,
                'stock_item_id' => $row['stock_item_id'],
                'warehouse_id' => $row['warehouse_id'],
                'projected_available' => $row['available_stock_qty'],
                'rop' => $row['reorder_point_qty'],
                'safety_stock' => $row['safety_stock_qty'],
                'eoq' => $row['economic_order_quantity'],
                'ordering_cost' => $row['ordering_cost'],
                'unit_cost' => $row['unit_cost'],
                'unit_holding_cost' => $row['unit_holding_cost'],
            ];

            if ($row['available_stock_qty'] > 0.0) {
                $donors[] = [
                    'stock_item_id' => $row['stock_item_id'],
                    'warehouse_id' => $row['warehouse_id'],
                    'is_hub' => $hubs[$row['warehouse_id']] ?? false,
                    'available' => $row['available_stock_qty'],
                    'rop' => $row['reorder_point_qty'],
                    'seasonal_daily_demand' => $row['seasonal_daily_demand'],
                    'excess_days' => $policies[$row['warehouse_id']]->excess_stock_days,
                ];
            }
        }

        return EchelonBalancer::balance(
            $needs,
            $donors,
            $default->excess_stock_days,
            (float) config('multi_echelon_inventory.transfer_fixed_cost_ratio', 0.25),
            (float) config('multi_echelon_inventory.transfer_handling_rate_pct', 1.0),
        );
    }

    /**
     * Quantity of approved transfers still on the way, per item: incoming at the destination and outgoing from the source.
     *
     * @return array{0: array<string, array<string, float>>, 1: array<string, array<string, float>>}
     */
    private function approvedTransfers(): array
    {
        $incoming = [];
        $outgoing = [];
        foreach (InterBranchTransferSuggestion::query()->where('status', TransferSuggestionStatus::Approved->value)->get(['stock_item_id', 'source_warehouse_id', 'destination_warehouse_id', 'suggested_qty']) as $suggestion) {
            $incoming[(string) $suggestion->stock_item_id][(string) $suggestion->destination_warehouse_id] = ($incoming[(string) $suggestion->stock_item_id][(string) $suggestion->destination_warehouse_id] ?? 0.0) + $suggestion->suggested_qty;
            $outgoing[(string) $suggestion->stock_item_id][(string) $suggestion->source_warehouse_id] = ($outgoing[(string) $suggestion->stock_item_id][(string) $suggestion->source_warehouse_id] ?? 0.0) + $suggestion->suggested_qty;
        }

        return [$incoming, $outgoing];
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     */
    private function persistClassifications(CarbonImmutable $today, ?string $only, array $rows): int
    {
        $year = (int) $today->format('Y');
        $month = (int) $today->format('n');

        AbcXyzClassification::query()->where('period_year', $year)->where('period_month', $month)
            ->when($only !== null, static fn ($query) => $query->where(static fn ($inner) => $inner->whereNull('warehouse_id')->orWhere('warehouse_id', $only)))
            ->forceDelete();

        $rows = array_values(array_filter($rows, static fn (array $row): bool => $only === null || $row['warehouse_id'] === null || $row['warehouse_id'] === $only));
        $this->insert('abc_xyz_classifications', $rows);

        return count($rows);
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     */
    private function persistSeasonalIndices(CarbonImmutable $today, ?string $only, array $rows): void
    {
        SeasonalIndex::query()->when($only !== null, static fn ($query) => $query->where('warehouse_id', $only))->forceDelete();

        $calculatedAt = $today->toDateTimeString();
        $rows = array_values(array_filter($rows, static fn (array $row): bool => $only === null || $row['warehouse_id'] === $only));
        $this->insert('seasonal_indices', array_map(static fn (array $row): array => $row + ['calculated_at' => $calculatedAt], $rows));
    }

    /**
     * @param  array<string, array<string, mixed>>  $rows
     * @param  array<string, array{needed_qty: float, transferred_qty: float, po_qty: float, transfers: list<array<string, mixed>>}>  $balance
     */
    private function persistCalculations(CarbonImmutable $today, ?string $only, array $rows, array $balance): int
    {
        SafetyStockCalculation::query()->where('calculation_date', $today->toDateString())
            ->when($only !== null, static fn ($query) => $query->where('warehouse_id', $only))
            ->forceDelete();

        $insert = [];
        foreach ($rows as $key => $row) {
            if ($only !== null && $row['warehouse_id'] !== $only) {
                continue;
            }

            $result = $balance[$key] ?? null;
            if ($result !== null) {
                $row['needed_qty'] = round($result['needed_qty'], 4);
                $row['suggested_po_qty'] = round($result['po_qty'], 4);
                $row['suggested_action'] = $result['transferred_qty'] > 0.0 ? SuggestedAction::InternalTransfer->value : SuggestedAction::ExternalPo->value;
            }

            $insert[] = $row + ['calculation_date' => $today->toDateString()];
        }

        $this->insert('safety_stock_calculations', $insert);

        return count($insert);
    }

    /**
     * @param  array<string, array{needed_qty: float, transferred_qty: float, po_qty: float, transfers: list<array<string, mixed>>}>  $balance
     * @param  array<string, array<string, mixed>>  $rows
     */
    private function persistSuggestions(CarbonImmutable $today, ?string $only, array $balance, array $rows): int
    {
        // The suggestions of the previous runs that nobody decided on are superseded by the new ones.
        InterBranchTransferSuggestion::query()->where('status', TransferSuggestionStatus::Pending->value)
            ->when($only !== null, static fn ($query) => $query->where('destination_warehouse_id', $only))
            ->delete();

        $count = 0;
        foreach ($balance as $key => $result) {
            $row = $rows[$key];
            if ($only !== null && $row['warehouse_id'] !== $only) {
                continue;
            }

            foreach ($result['transfers'] as $transfer) {
                InterBranchTransferSuggestion::query()->create([
                    'stock_item_id' => $row['stock_item_id'],
                    'source_warehouse_id' => $transfer['source_warehouse_id'],
                    'destination_warehouse_id' => $row['warehouse_id'],
                    'suggested_qty' => $transfer['qty'],
                    'source_available_qty' => round($transfer['source_available_qty'], 4),
                    'source_excess_qty' => round($transfer['source_excess_qty'], 4),
                    'destination_current_qty' => $row['available_stock_qty'],
                    'destination_rop' => $row['reorder_point_qty'],
                    'estimated_transfer_cost' => $transfer['estimated_transfer_cost'],
                    'estimated_po_savings' => $transfer['estimated_po_savings'],
                    'status' => TransferSuggestionStatus::Pending->value,
                    'calculation_date' => $today->toDateString(),
                ]);
                $count++;
            }
        }

        return $count;
    }

    /**
     * Bulk insert of derived rows (ids, tenant and timestamps added).
     *
     * @param  list<array<string, mixed>>  $rows
     */
    private function insert(string $table, array $rows): void
    {
        $tenantId = $this->tenants->getTenantId();
        $now = CarbonImmutable::now()->toDateTimeString();

        foreach (array_chunk($rows, self::INSERT_CHUNK) as $chunk) {
            DB::table($table)->insert(array_map(static fn (array $row): array => $row + [
                'id' => (string) Str::uuid7(),
                'tenant_id' => $tenantId,
                'created_at' => $now,
                'updated_at' => $now,
            ], $chunk));
        }
    }
}
