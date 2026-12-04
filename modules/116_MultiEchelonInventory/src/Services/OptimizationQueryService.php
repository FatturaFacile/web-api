<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\Inventory\Models\StockItem;
use Modules\MultiEchelonInventory\Domain\Services\AbcXyzClassifier;
use Modules\MultiEchelonInventory\Domain\Services\InverseNormal;
use Modules\MultiEchelonInventory\Models\AbcXyzClassification;
use Modules\MultiEchelonInventory\Models\InterBranchTransferSuggestion;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;
use Modules\MultiEchelonInventory\Models\SeasonalIndex;

/**
 * Read side of the optimization workspace: the 9-quadrant matrix, the classified items, the seasonal indices, the safety stock parameters (with the
 * lead time breakdown of one item) and the transfer suggestions.
 */
final readonly class OptimizationQueryService
{
    public function __construct(
        private OptimizationPolicyService $policies,
        private InventoryDataGateway $data,
        private TransferSuggestionService $suggestions,
        private TenantContext $tenants,
    ) {}

    /**
     * The matrix of the latest classification, over the company or inside one warehouse.
     *
     * @return array{period_year: ?int, period_month: ?int, calculated_at: ?string, warehouse_id: ?string, quadrants: list<array<string, mixed>>, totals: array<string, mixed>}
     */
    public function matrix(?string $warehouseId): array
    {
        $period = $this->latestPeriod($warehouseId);
        $policy = $this->policies->forWarehouse($warehouseId);

        $rows = $period === null ? collect() : $this->classifications($warehouseId, $period)
            ->selectRaw('combined_quadrant, COUNT(*) AS item_count, SUM(stock_value) AS stock_value, SUM(CASE WHEN is_intermittent_croston THEN 1 ELSE 0 END) AS intermittent_count, MAX(target_service_level_pct) AS service_level, MAX(z_score) AS z_score, MAX(created_at) AS calculated_at')
            ->groupBy('combined_quadrant')
            ->toBase()
            ->get()
            ->keyBy('combined_quadrant');

        $totalValue = (float) $rows->sum(static fn (object $row): float => (float) $row->stock_value);
        $quadrants = [];
        $calculatedAt = null;
        foreach (AbcXyzClassifier::quadrants() as $quadrant) {
            $row = $rows->get($quadrant);
            $serviceLevel = $row !== null ? (float) $row->service_level : $policy->serviceLevel($quadrant);
            $value = $row !== null ? (float) $row->stock_value : 0.0;
            $calculatedAt = $row !== null && ($calculatedAt === null || (string) $row->calculated_at > $calculatedAt) ? (string) $row->calculated_at : $calculatedAt;

            $quadrants[] = [
                'quadrant' => $quadrant,
                'abc_class' => $quadrant[0],
                'xyz_class' => $quadrant[1],
                'item_count' => $row !== null ? (int) $row->item_count : 0,
                'stock_value' => round($value, 2),
                'share_pct' => $totalValue > 0.0 ? round($value / $totalValue * 100.0, 2) : 0.0,
                'service_level_pct' => $serviceLevel,
                'z_score' => $row !== null ? (float) $row->z_score : round(InverseNormal::zScoreForServiceLevel($serviceLevel), 5),
                'intermittent_count' => $row !== null ? (int) $row->intermittent_count : 0,
            ];
        }

        return [
            'period_year' => $period['year'] ?? null,
            'period_month' => $period['month'] ?? null,
            'calculated_at' => $calculatedAt !== null ? CarbonImmutable::parse($calculatedAt)->toIso8601String() : null,
            'warehouse_id' => $warehouseId,
            'quadrants' => $quadrants,
            'totals' => [
                'items' => array_sum(array_column($quadrants, 'item_count')),
                'stock_value' => round($totalValue, 2),
                'intermittent_count' => array_sum(array_column($quadrants, 'intermittent_count')),
            ],
        ];
    }

    /**
     * @param  array{quadrant?: string, warehouse_id?: string, search?: string, page?: int, per_page?: int}  $filters
     * @return LengthAwarePaginator<int, AbcXyzClassification>
     */
    public function matrixItems(array $filters): LengthAwarePaginator
    {
        $warehouseId = $filters['warehouse_id'] ?? null;
        $period = $this->latestPeriod($warehouseId);

        $query = $period === null
            ? AbcXyzClassification::query()->whereRaw('1 = 0')
            : $this->classifications($warehouseId, $period);

        return $query
            ->with(['item:id,sku,name', 'warehouse:id,name'])
            ->when(isset($filters['quadrant']), static fn (Builder $builder) => $builder->where('combined_quadrant', $filters['quadrant']))
            ->when(! empty($filters['search']), fn (Builder $builder) => $this->searchItem($builder, (string) $filters['search']))
            ->orderBy('combined_quadrant')
            ->orderByDesc('metric_value')
            ->orderBy('id')
            ->paginate($this->perPage($filters), ['*'], 'page', (int) ($filters['page'] ?? 1));
    }

    /**
     * @return list<SeasonalIndex>
     */
    public function seasonalIndices(?string $itemId, ?string $warehouseId): array
    {
        return SeasonalIndex::query()
            ->when($itemId !== null, static fn (Builder $query) => $query->where('stock_item_id', $itemId))
            ->when($warehouseId !== null, static fn (Builder $query) => $query->where('warehouse_id', $warehouseId))
            ->orderBy('stock_item_id')
            ->orderBy('warehouse_id')
            ->orderBy('month')
            ->limit(2400)
            ->get()
            ->all();
    }

    /**
     * @param  array{warehouse_id?: string, quadrant?: string, reorder_status?: string, suggested_action?: string, search?: string, page?: int, per_page?: int}  $filters
     * @return LengthAwarePaginator<int, SafetyStockCalculation>
     */
    public function parameters(array $filters): LengthAwarePaginator
    {
        return SafetyStockCalculation::query()
            ->latestPerWarehouse()
            ->with(['item:id,sku,name', 'warehouse:id,name'])
            ->when(isset($filters['warehouse_id']), static fn (Builder $query) => $query->where('warehouse_id', $filters['warehouse_id']))
            ->when(isset($filters['quadrant']), static fn (Builder $query) => $query->where('combined_quadrant', $filters['quadrant']))
            ->when(isset($filters['suggested_action']), static fn (Builder $query) => $query->where('suggested_action', $filters['suggested_action']))
            ->when(($filters['reorder_status'] ?? null) === 'below_rop', static fn (Builder $query) => $query->where('reorder_point_qty', '>', 0)->whereColumn('available_stock_qty', '<=', 'reorder_point_qty'))
            ->when(($filters['reorder_status'] ?? null) === 'ok', static fn (Builder $query) => $query->where(static fn (Builder $inner) => $inner->where('reorder_point_qty', '<=', 0)->orWhereColumn('available_stock_qty', '>', 'reorder_point_qty')))
            ->when(! empty($filters['search']), fn (Builder $builder) => $this->searchItem($builder, (string) $filters['search']))
            ->orderByRaw('CASE WHEN reorder_point_qty > 0 AND available_stock_qty <= reorder_point_qty THEN 0 ELSE 1 END')
            ->orderBy('combined_quadrant')
            ->orderBy('id')
            ->paginate($this->perPage($filters), ['*'], 'page', (int) ($filters['page'] ?? 1));
    }

    /**
     * One calculation with the 12 seasonal indices of its item in its warehouse and the lead time breakdown.
     *
     * @return array{calculation: SafetyStockCalculation, seasonality: list<SeasonalIndex>, lead_time: array<string, mixed>}
     */
    public function parameterDetail(string $id): array
    {
        $calculation = SafetyStockCalculation::query()->with(['item:id,sku,name', 'warehouse:id,name'])->findOrFail($id);
        $samples = $this->data->leadTimeSamples(CarbonImmutable::today()->subMonthsNoOverflow(24), (string) $calculation->stock_item_id)[(string) $calculation->stock_item_id] ?? [];
        usort($samples, static fn (array $left, array $right): int => strcmp($right['received_on'], $left['received_on']));

        return [
            'calculation' => $calculation,
            'seasonality' => $this->seasonalIndices((string) $calculation->stock_item_id, (string) $calculation->warehouse_id),
            'lead_time' => [
                'mean_days' => $calculation->avg_lead_time_days,
                'std_dev_days' => $calculation->lead_time_std_dev_days,
                'sample_size' => $calculation->lead_time_sample_size,
                'source' => $calculation->lead_time_source,
                'samples' => array_slice($samples, 0, 50),
            ],
        ];
    }

    /**
     * @param  array{status?: string, warehouse_id?: string, search?: string, page?: int, per_page?: int}  $filters
     * @return LengthAwarePaginator<int, InterBranchTransferSuggestion>
     */
    public function transfers(array $filters): LengthAwarePaginator
    {
        $this->suggestions->syncExecuted();

        return InterBranchTransferSuggestion::query()
            ->with(['item:id,sku,name', 'sourceWarehouse:id,name', 'destinationWarehouse:id,name', 'transferOrder:id,transfer_number'])
            ->when(isset($filters['status']), static fn (Builder $query) => $query->where('status', $filters['status']))
            ->when(isset($filters['warehouse_id']), static fn (Builder $query) => $query->where(static fn (Builder $inner) => $inner->where('source_warehouse_id', $filters['warehouse_id'])->orWhere('destination_warehouse_id', $filters['warehouse_id'])))
            ->when(! empty($filters['search']), fn (Builder $builder) => $this->searchItem($builder, (string) $filters['search']))
            ->orderByRaw("CASE status WHEN 'PENDING' THEN 0 WHEN 'APPROVED' THEN 1 ELSE 2 END")
            ->orderByDesc('estimated_po_savings')
            ->orderBy('id')
            ->paginate($this->perPage($filters), ['*'], 'page', (int) ($filters['page'] ?? 1));
    }

    public function currency(): string
    {
        $tenant = $this->tenants->getTenant();

        $currency = $tenant instanceof Tenant ? (string) $tenant->default_currency : '';

        return $currency !== '' ? $currency : 'EUR';
    }

    /**
     * @return array{year: int, month: int}|null
     */
    private function latestPeriod(?string $warehouseId): ?array
    {
        $row = AbcXyzClassification::query()
            ->when($warehouseId === null, static fn (Builder $query) => $query->whereNull('warehouse_id'), static fn (Builder $query) => $query->where('warehouse_id', $warehouseId))
            ->orderByDesc('period_year')
            ->orderByDesc('period_month')
            ->first(['period_year', 'period_month']);

        return $row === null ? null : ['year' => (int) $row->period_year, 'month' => (int) $row->period_month];
    }

    /**
     * @param  array{year: int, month: int}  $period
     * @return Builder<AbcXyzClassification>
     */
    private function classifications(?string $warehouseId, array $period): Builder
    {
        return AbcXyzClassification::query()
            ->where('period_year', $period['year'])
            ->where('period_month', $period['month'])
            ->when($warehouseId === null, static fn (Builder $query) => $query->whereNull('warehouse_id'), static fn (Builder $query) => $query->where('warehouse_id', $warehouseId));
    }

    /**
     * @param  Builder<*>  $builder
     * @return Builder<*>
     */
    private function searchItem(Builder $builder, string $term): Builder
    {
        $like = '%'.mb_strtolower(str_replace(['\\', '%', '_'], ['\\\\', '\\%', '\\_'], $term)).'%';

        return $builder->whereIn('stock_item_id', StockItem::query()->where(static fn ($query) => $query->whereRaw("LOWER(sku) LIKE ? ESCAPE '\\'", [$like])->orWhereRaw("LOWER(name) LIKE ? ESCAPE '\\'", [$like]))->select('id'));
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    private function perPage(array $filters): int
    {
        return max(1, min((int) ($filters['per_page'] ?? config('multi_echelon_inventory.per_page', 25)), (int) config('multi_echelon_inventory.max_per_page', 200)));
    }
}
