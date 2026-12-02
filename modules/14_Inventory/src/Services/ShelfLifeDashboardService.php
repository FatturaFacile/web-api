<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Database\Query\Builder;
use Illuminate\Pagination\LengthAwarePaginator;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Enums\ShelfLifeTrafficLight;
use Modules\Inventory\Support\Decimal;

/**
 * The shelf-life dashboard: stock of dated lots grouped by traffic-light class (green above 90 days, yellow 30 to 90,
 * red below 30, black expired) with its quantity and value, the value held in quarantine / scrap areas and a filterable
 * matrix of lot-in-bin rows. The class is computed in SQL from the lot's governing date, so it filters and counts
 * without loading the stock.
 */
final class ShelfLifeDashboardService
{
    /** Zones that hold stock set apart from picking. */
    private const array SEGREGATED_ZONES = ['quarantine', 'scrap_expired'];

    public function __construct(
        private readonly ShelfLifeCalculatorService $calculator,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  array{traffic_light?: ?string, warehouse_id?: ?string, stock_item_id?: ?string, search?: ?string, status?: ?string}  $filters
     * @return array{kpis: array<string, mixed>, rows: LengthAwarePaginator}
     */
    public function dashboard(array $filters, int $perPage = 25, ?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();

        return [
            'kpis' => $this->kpis($today, $filters),
            'rows' => $this->matrix($filters, $perPage, $today),
        ];
    }

    /**
     * @param  array{warehouse_id?: ?string, stock_item_id?: ?string, search?: ?string, status?: ?string}  $filters
     * @return array<string, mixed>
     */
    public function kpis(CarbonImmutable $today, array $filters = []): array
    {
        $buckets = [];
        foreach (ShelfLifeTrafficLight::values() as $key) {
            $buckets[$key] = ['lots' => 0, 'quantity' => '0.0000', 'value' => '0.0000'];
        }

        $scoped = $this->base();
        $this->applyFilters($scoped, $today, Arr::except($filters, ['traffic_light']));
        $bucket = $this->bucketSql($today);
        $cost = $this->costSql();

        $rows = $scoped
            ->select([DB::raw("{$bucket} as bucket"), DB::raw('COUNT(DISTINCT l.id) as lots'), DB::raw('SUM(q.quantity_on_hand) as quantity'), DB::raw("SUM(q.quantity_on_hand * {$cost}) as value")])
            ->groupBy(DB::raw($bucket))
            ->get();

        foreach ($rows as $row) {
            $buckets[(string) $row->bucket] = [
                'lots' => (int) $row->lots,
                'quantity' => bcadd((string) $row->quantity, '0', 4),
                'value' => bcadd((string) $row->value, '0', 4),
            ];
        }

        $quarantineValue = (string) ($this->base()
            ->whereIn('z.zone_type', self::SEGREGATED_ZONES)
            ->selectRaw("COALESCE(SUM(q.quantity_on_hand * {$cost}), 0) as value")
            ->value('value') ?? '0');

        return [
            'buckets' => $buckets,
            'expiring_soon_value' => $buckets[ShelfLifeTrafficLight::Red->value]['value'],
            'quarantine_value' => bcadd($quarantineValue, '0', 4),
            'total_value' => array_reduce($buckets, static fn (string $sum, array $bucket): string => Decimal::add($sum, $bucket['value']), '0.0000'),
            'as_of' => $today->toDateString(),
        ];
    }

    /**
     * @param  array{traffic_light?: ?string, warehouse_id?: ?string, stock_item_id?: ?string, search?: ?string, status?: ?string}  $filters
     */
    public function matrix(array $filters, int $perPage, CarbonImmutable $today): LengthAwarePaginator
    {
        $query = $this->base();
        $this->applyFilters($query, $today, $filters);
        $governing = $this->governingSql();

        $paginator = $query
            ->select([
                'q.id as quant_id',
                'l.id as lot_id',
                'l.lot_number',
                'l.production_date',
                'l.best_before_date',
                'l.expiration_date',
                'l.removal_alert_date',
                'l.compliance_status',
                'l.quarantined_at',
                'i.id as stock_item_id',
                'i.sku',
                'i.name as item_name',
                'i.shelf_life_days',
                'w.id as warehouse_id',
                'w.name as warehouse_name',
                'b.id as bin_id',
                'b.code as bin_code',
                'z.zone_type',
                'q.quantity_on_hand',
                'q.quantity_reserved',
                DB::raw("{$governing} as governing_date"),
                DB::raw("{$this->bucketSql($today)} as bucket"),
                DB::raw("(q.quantity_on_hand * {$this->costSql()}) as stock_value"),
            ])
            ->orderByRaw("{$governing} ASC")
            ->orderBy('l.lot_number')
            ->orderBy('q.id')
            ->paginate($perPage);

        $paginator->through(fn (object $row): array => $this->present($row, $today));

        return $paginator;
    }

    /**
     * @return array<string, mixed>
     */
    private function present(object $row, CarbonImmutable $today): array
    {

        $assessment = $this->calculator->assess(
            CarbonImmutable::parse((string) $row->governing_date),
            $row->production_date === null ? null : CarbonImmutable::parse((string) $row->production_date),
            $row->shelf_life_days === null ? null : (int) $row->shelf_life_days,
            $today,
        );

        return [
            'quant_id' => $row->quant_id,
            'lot_id' => $row->lot_id,
            'lot_number' => $row->lot_number,
            'stock_item_id' => $row->stock_item_id,
            'sku' => $row->sku,
            'item_name' => $row->item_name,
            'warehouse_id' => $row->warehouse_id,
            'warehouse_name' => $row->warehouse_name,
            'bin_id' => $row->bin_id,
            'bin_code' => $row->bin_code,
            'zone_type' => $row->zone_type,
            'quantity_on_hand' => bcadd((string) $row->quantity_on_hand, '0', 4),
            'quantity_reserved' => bcadd((string) $row->quantity_reserved, '0', 4),
            'stock_value' => bcadd((string) $row->stock_value, '0', 4),
            'production_date' => $this->day($row->production_date),
            'best_before_date' => $this->day($row->best_before_date),
            'expiration_date' => $this->day($row->expiration_date),
            'removal_alert_date' => $this->day($row->removal_alert_date),
            'compliance_status' => $row->compliance_status,
            'is_quarantined_location' => in_array($row->zone_type, self::SEGREGATED_ZONES, true),
            'remaining_days' => $assessment->remainingDays,
            'total_days' => $assessment->totalDays,
            'residual_percent' => $assessment->residualPercent,
            'traffic_light' => (string) $row->bucket,
        ];

    }

    /**
     * Stock rows of dated lots of the active tenant.
     */
    private function base(): Builder
    {
        $tenantId = (string) $this->tenantContext->getTenantId();

        return DB::table('stock_quants as q')
            ->join('stock_lots as l', 'l.id', '=', 'q.lot_id')
            ->join('stock_items as i', 'i.id', '=', 'q.stock_item_id')
            ->join('warehouse_bins as b', 'b.id', '=', 'q.warehouse_bin_id')
            ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
            ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
            ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
            ->join('warehouses as w', 'w.id', '=', 'z.warehouse_id')
            ->where('q.tenant_id', $tenantId)
            ->whereNull('q.deleted_at')
            ->whereNull('l.deleted_at')
            ->where('q.quantity_on_hand', '>', 0)
            ->whereRaw("{$this->governingSql()} IS NOT NULL");
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    private function applyFilters(Builder $query, CarbonImmutable $today, array $filters): void
    {

        if (! empty($filters['warehouse_id'])) {
            $query->where('w.id', $filters['warehouse_id']);
        }

        if (! empty($filters['stock_item_id'])) {
            $query->where('i.id', $filters['stock_item_id']);
        }

        if (! empty($filters['status'])) {
            $query->where('l.compliance_status', $filters['status']);
        }

        if (! empty($filters['search'])) {
            $needle = '%'.mb_strtolower((string) $filters['search']).'%';
            $query->where(static function (Builder $search) use ($needle): void {
                $search->whereRaw('LOWER(l.lot_number) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(i.name) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(i.sku) LIKE ?', [$needle]);
            });
        }

        if (! empty($filters['traffic_light'])) {
            $governing = $this->governingSql();
            $soon = $today->addDays(ShelfLifeTrafficLight::YELLOW_FROM_DAYS)->toDateString();
            $far = $today->addDays(ShelfLifeTrafficLight::GREEN_ABOVE_DAYS)->toDateString();
            $now = $today->toDateString();

            match ((string) $filters['traffic_light']) {
                'black' => $query->whereRaw("{$governing} < ?", [$now]),
                'red' => $query->whereRaw("{$governing} >= ?", [$now])->whereRaw("{$governing} < ?", [$soon]),
                'yellow' => $query->whereRaw("{$governing} >= ?", [$soon])->whereRaw("{$governing} <= ?", [$far]),
                'green' => $query->whereRaw("{$governing} > ?", [$far]),
                default => null,
            };
        }
    }

    /**
     * The date that governs the lot: best-before for items kept by TMC / MHD, else expiry, each falling back to the other.
     */
    private function governingSql(): string
    {
        return "(CASE WHEN i.expiry_basis = 'best_before_date' THEN COALESCE(l.best_before_date, l.expiration_date) ELSE COALESCE(l.expiration_date, l.best_before_date) END)";
    }

    private function bucketSql(CarbonImmutable $today): string
    {
        $governing = $this->governingSql();
        $now = $today->toDateString();
        $soon = $today->addDays(ShelfLifeTrafficLight::YELLOW_FROM_DAYS)->toDateString();
        $far = $today->addDays(ShelfLifeTrafficLight::GREEN_ABOVE_DAYS)->toDateString();

        return "(CASE WHEN {$governing} < '{$now}' THEN 'black' WHEN {$governing} < '{$soon}' THEN 'red' WHEN {$governing} <= '{$far}' THEN 'yellow' ELSE 'green' END)";
    }

    private function costSql(): string
    {
        return 'COALESCE(NULLIF(i.current_moving_average_cost, 0), i.standard_cost, 0)';
    }

    private function day(mixed $value): ?string
    {
        return $value === null ? null : substr((string) $value, 0, 10);
    }
}
