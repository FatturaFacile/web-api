<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use Illuminate\Support\Collection;
use Modules\QualityInspection\Application\Queries\GetCopqAnalyticsQuery;
use Modules\QualityInspection\Domain\Enums\EightDStatus;
use Modules\QualityInspection\Domain\Enums\InspectionResult;
use Modules\QualityInspection\Domain\Enums\InspectionStatus;
use Modules\QualityInspection\Domain\Enums\NcrStatus;
use Modules\QualityInspection\Models\QiEightD;
use Modules\QualityInspection\Models\QiInspection;
use Modules\QualityInspection\Models\QiNcr;

/**
 * Handler of GetCopqAnalyticsQuery: the cost of poor quality (COPQ) of the NCRs opened in the period, grouped by month, severity,
 * source type, disposition, product and supplier, with the KPIs of the quality dashboard. Aggregation happens in PHP so the same code
 * runs on SQLite and PostgreSQL.
 */
final class CopqService
{
    /**
     * @return array<string, mixed>
     */
    public function analytics(GetCopqAnalyticsQuery $query): array
    {
        $ncrs = QiNcr::query()
            ->when($query->from !== null, static fn ($builder) => $builder->whereDate('opened_at', '>=', $query->from))
            ->when($query->to !== null, static fn ($builder) => $builder->whereDate('opened_at', '<=', $query->to))
            ->when($query->productId !== null, static fn ($builder) => $builder->where('product_id', $query->productId))
            ->when($query->supplierId !== null, static fn ($builder) => $builder->where('supplier_id', $query->supplierId))
            ->get();

        $inspections = QiInspection::query()
            ->where('status', InspectionStatus::COMPLETED->value)
            ->when($query->from !== null, static fn ($builder) => $builder->whereDate('completed_at', '>=', $query->from))
            ->when($query->to !== null, static fn ($builder) => $builder->whereDate('completed_at', '<=', $query->to))
            ->when($query->productId !== null, static fn ($builder) => $builder->where('product_id', $query->productId))
            ->get(['id', 'result']);

        $passed = $inspections->where('result', InspectionResult::PASS->value)->count();

        return [
            'kpis' => [
                'total_copq' => $this->sum($ncrs, 'total_copq'),
                'open_ncrs' => QiNcr::query()->whereIn('status', [NcrStatus::OPEN->value, NcrStatus::DISPOSITIONED->value])->count(),
                'active_8d' => QiEightD::query()->whereIn('status', [EightDStatus::OPEN->value, EightDStatus::IN_PROGRESS->value])->count(),
                'first_pass_yield_pct' => $inspections->isEmpty() ? null : round($passed / $inspections->count() * 100, 2),
                'inspections_completed' => $inspections->count(),
                'quarantine_stock_value' => round($ncrs->where('is_quarantined', true)->sum(static fn (QiNcr $ncr): float => (float) $ncr->quantity * (float) $ncr->unit_cost), 2),
            ],
            'breakdown' => [
                'scrap' => $this->sum($ncrs, 'scrap_cost'),
                'rework' => round($this->sum($ncrs, 'rework_labor_cost') + $this->sum($ncrs, 'rework_material_cost'), 2),
                'administrative' => $this->sum($ncrs, 'admin_cost'),
                'return' => $this->sum($ncrs, 'return_cost'),
            ],
            'by_period' => $this->group($ncrs, static fn (QiNcr $ncr): string => $ncr->opened_at?->format('Y-m') ?? 'n/a', true),
            'by_severity' => $this->group($ncrs, static fn (QiNcr $ncr): string => $ncr->severity),
            'by_source_type' => $this->group($ncrs, static fn (QiNcr $ncr): string => $ncr->source_type),
            'by_disposition' => $this->group($ncrs, static fn (QiNcr $ncr): string => $ncr->disposition),
            'by_product' => $this->group($ncrs->whereNotNull('product_id'), static fn (QiNcr $ncr): string => (string) $ncr->product_id, false, 10),
            'by_supplier' => $this->group($ncrs->whereNotNull('supplier_id'), static fn (QiNcr $ncr): string => (string) $ncr->supplier_id, false, 10),
        ];
    }

    /**
     * @param  Collection<int, QiNcr>  $ncrs
     */
    private function sum(Collection $ncrs, string $column): float
    {
        return round($ncrs->sum(static fn (QiNcr $ncr): float => (float) $ncr->{$column}), 2);
    }

    /**
     * @param  Collection<int, QiNcr>  $ncrs
     * @param  callable(QiNcr): string  $key
     * @return list<array{key: string, count: int, total_copq: float}>
     */
    private function group(Collection $ncrs, callable $key, bool $chronological = false, ?int $top = null): array
    {
        $rows = $ncrs->groupBy($key)->map(fn (Collection $group, string $name): array => [
            'key' => $name,
            'count' => $group->count(),
            'total_copq' => $this->sum($group, 'total_copq'),
        ])->values();

        $rows = $chronological ? $rows->sortBy('key') : $rows->sortByDesc('total_copq');

        return ($top === null ? $rows : $rows->take($top))->values()->all();
    }
}
