<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Query\JoinClause;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\VendorRatingTier;

/**
 * Reads of the vendor rating for the buying staff: the dashboard list of all suppliers with their latest rating, sortable and
 * filterable, and the distribution of the tiers. Suppliers never rated come out as UNRATED.
 */
final class VendorRatingDashboardService
{
    public const string Unrated = 'UNRATED';

    /**
     * @var list<string>
     */
    public const array SortFields = ['score', 'name', 'tier', 'delta', 'computed_at'];

    /**
     * @param  array{search?: ?string, tier?: ?string, min_score?: ?string, max_score?: ?string, sort?: ?string, direction?: ?string, per_page?: int}  $filters
     * @return LengthAwarePaginator<int, Supplier>
     */
    public function page(string $tenantId, array $filters): LengthAwarePaginator
    {
        $direction = ($filters['direction'] ?? 'desc') === 'asc' ? 'asc' : 'desc';
        $tierOrder = "CASE vr.tier WHEN 'A' THEN 3 WHEN 'B' THEN 2 WHEN 'C' THEN 1 ELSE 0 END";

        $query = Supplier::query()
            ->leftJoin('sp_vendor_rating_snapshots as vr', static function (JoinClause $join): void {
                $join->on('vr.supplier_id', '=', 'suppliers.id')->on('vr.tenant_id', '=', 'suppliers.tenant_id')->where('vr.is_latest', true)->whereNull('vr.deleted_at');
            })
            ->where('suppliers.tenant_id', $tenantId)
            ->select([
                'suppliers.id', 'suppliers.tenant_id', 'suppliers.supplier_code', 'suppliers.company_name', 'suppliers.status', 'suppliers.qualification_status',
                'vr.id as snapshot_id', 'vr.total_score as rating_score', 'vr.tier as rating_tier', 'vr.score_delta as rating_delta',
                'vr.previous_tier as rating_previous_tier', 'vr.computed_at as rating_computed_at', 'vr.blocking_reasons as rating_blocking_reasons',
            ]);

        $this->filter($query, $filters);

        return $query
            ->orderByRaw('CASE WHEN vr.id IS NULL THEN 1 ELSE 0 END')
            ->when(($filters['sort'] ?? 'score') === 'name', static fn ($q) => $q->orderBy('suppliers.company_name', $direction))
            ->when(($filters['sort'] ?? 'score') === 'tier', static fn ($q) => $q->orderByRaw($tierOrder.' '.$direction)->orderBy('vr.total_score', $direction))
            ->when(($filters['sort'] ?? 'score') === 'delta', static fn ($q) => $q->orderBy('vr.score_delta', $direction))
            ->when(($filters['sort'] ?? 'score') === 'computed_at', static fn ($q) => $q->orderBy('vr.computed_at', $direction))
            ->when(($filters['sort'] ?? 'score') === 'score', static fn ($q) => $q->orderBy('vr.total_score', $direction))
            ->orderBy('suppliers.company_name')
            ->orderBy('suppliers.id')
            ->paginate(max(1, min(100, (int) ($filters['per_page'] ?? 25))));
    }

    /**
     * Number of suppliers per tier of their latest rating.
     *
     * @return array{A: int, B: int, C: int, BLOCKED: int, UNRATED: int, total: int}
     */
    public function distribution(string $tenantId): array
    {
        $rows = DB::table('suppliers as s')
            ->leftJoin('sp_vendor_rating_snapshots as vr', static function (JoinClause $join): void {
                $join->on('vr.supplier_id', '=', 's.id')->on('vr.tenant_id', '=', 's.tenant_id')->where('vr.is_latest', true)->whereNull('vr.deleted_at');
            })
            ->where('s.tenant_id', $tenantId)
            ->whereNull('s.deleted_at')
            ->selectRaw('vr.tier as tier, COUNT(*) as total')
            ->groupBy('vr.tier')
            ->get();

        $counts = ['A' => 0, 'B' => 0, 'C' => 0, 'BLOCKED' => 0, 'UNRATED' => 0, 'total' => 0];

        foreach ($rows as $row) {
            $key = in_array((string) $row->tier, VendorRatingTier::values(), true) ? (string) $row->tier : self::Unrated;
            $counts[$key] += (int) $row->total;
            $counts['total'] += (int) $row->total;
        }

        return $counts;
    }

    /**
     * @param  Builder<Supplier>  $query
     * @param  array{search?: ?string, tier?: ?string, min_score?: ?string, max_score?: ?string}  $filters
     */
    private function filter($query, array $filters): void
    {
        $search = trim((string) ($filters['search'] ?? ''));

        if ($search !== '') {
            $term = '%'.mb_strtolower($search).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(suppliers.company_name) LIKE ?', [$term])->orWhereRaw('LOWER(suppliers.supplier_code) LIKE ?', [$term]));
        }

        $tier = $filters['tier'] ?? null;

        if ($tier === self::Unrated) {
            $query->whereNull('vr.tier');
        } elseif ($tier !== null && $tier !== '') {
            $query->where('vr.tier', $tier);
        }

        if (($filters['min_score'] ?? null) !== null && $filters['min_score'] !== '') {
            $query->where('vr.total_score', '>=', $filters['min_score']);
        }

        if (($filters['max_score'] ?? null) !== null && $filters['max_score'] !== '') {
            $query->where('vr.total_score', '<=', $filters['max_score']);
        }
    }
}
