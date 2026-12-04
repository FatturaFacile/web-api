<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Models\EsgReportingPeriod;

/**
 * The paginated, filterable emission ledger of a reporting period (activity records dated inside the period).
 */
final class EmissionLedgerQuery
{
    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, EsgActivityRecord>
     */
    public function paginate(EsgReportingPeriod $period, array $filters, int $perPage): LengthAwarePaginator
    {
        $sort = (string) ($filters['sort'] ?? 'activity_date');
        $direction = ($filters['direction'] ?? 'desc') === 'asc' ? 'asc' : 'desc';

        return EsgActivityRecord::query()
            ->with('emissionFactor')
            ->where('tenant_id', $period->tenant_id)
            ->whereDate('activity_date', '>=', $period->starts_on->toDateString())
            ->whereDate('activity_date', '<=', $period->ends_on->toDateString())
            ->when(isset($filters['scope']), static fn ($query) => $query->where('scope', (int) $filters['scope']))
            ->when(isset($filters['category']), static fn ($query) => $query->where('category', $filters['category']))
            ->when(isset($filters['activity_type']), static fn ($query) => $query->where('activity_type', $filters['activity_type']))
            ->when(isset($filters['source_document_type']), static fn ($query) => $query->where('source_type', $filters['source_document_type']))
            ->when(isset($filters['origin']), static fn ($query) => $query->where('origin', $filters['origin']))
            ->when(isset($filters['is_verified']), static fn ($query) => $query->where('is_verified', (bool) $filters['is_verified']))
            ->when(isset($filters['search']), static fn ($query) => $query->where(static fn ($inner) => $inner
                ->where('reference', 'like', '%'.$filters['search'].'%')
                ->orWhere('source_document_number', 'like', '%'.$filters['search'].'%')
                ->orWhere('factor_code', 'like', '%'.$filters['search'].'%')
                ->orWhere('site', 'like', '%'.$filters['search'].'%')))
            ->orderBy($sort, $direction)
            ->orderBy('id')
            ->paginate($perPage);
    }
}
