<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Queries;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * The queue of returns for warehouse operators and customer service, newest first (oldest first with sort=aging). Filters: status, queue stage
 * (pending_approval, in_transit, awaiting_inspection, ready_for_settlement), return channel, carrier, minimum age in days, legal entity, fiscal
 * country, customer and a search term over the RMA number, tracking number and customer name.
 */
final class GetRmaInspectionQueueQuery
{
    /** Queue stage of the workbench KPI strip => the statuses it holds. */
    public const array Stages = [
        'pending_approval' => ['requested'],
        'in_transit' => ['approved', 'in_transit'],
        'awaiting_inspection' => ['received'],
        'ready_for_settlement' => ['inspected'],
    ];

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, RmaAuthorization>
     */
    public function handle(array $filters, int $perPage = 25): LengthAwarePaginator
    {
        $query = $this->filtered($filters)->with(['customer', 'lines']);
        $sort = $filters['sort'] ?? null;

        return ($sort === 'aging' ? $query->orderBy('requested_at') : $query->orderByDesc('requested_at'))->paginate($perPage);
    }

    /**
     * KPI strip: how many returns wait in every stage, how many of them are older than the aging threshold, and what is waiting to be refunded.
     *
     * @param  array<string, mixed>  $filters
     * @return array<string, mixed>
     */
    public function summary(array $filters, int $overdueAfterDays = 5): array
    {
        $summary = [];

        foreach (self::Stages as $stage => $statuses) {
            $base = $this->filtered(array_diff_key($filters, ['status' => 1, 'stage' => 1]))->whereIn('status', $statuses);
            $summary[$stage] = [
                'count' => (clone $base)->count(),
                'overdue' => (clone $base)->where('requested_at', '<', now()->subDays($overdueAfterDays))->count(),
            ];
        }

        $summary['settled_this_month'] = $this->filtered(array_diff_key($filters, ['status' => 1, 'stage' => 1]))
            ->where('status', RmaStatus::Settled->value)
            ->where('settled_at', '>=', now()->startOfMonth())
            ->count();
        $summary['refunded_this_month'] = (string) $this->filtered(array_diff_key($filters, ['status' => 1, 'stage' => 1]))
            ->where('status', RmaStatus::Settled->value)
            ->where('settled_at', '>=', now()->startOfMonth())
            ->sum('total_refund_amount');

        return $summary;
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<RmaAuthorization>
     */
    private function filtered(array $filters): Builder
    {
        $query = RmaAuthorization::query();

        if (is_string($filters['stage'] ?? null) && isset(self::Stages[$filters['stage']])) {
            $query->whereIn('status', self::Stages[$filters['stage']]);
        }

        if (is_string($filters['status'] ?? null) && $filters['status'] !== '') {
            $query->whereIn('status', array_filter(explode(',', $filters['status'])));
        }

        foreach (['return_channel' => 'channel', 'carrier_code' => 'carrier_code', 'legal_entity_id' => 'legal_entity_id', 'fiscal_country' => 'fiscal_country', 'customer_id' => 'customer_id'] as $column => $key) {
            if (is_string($filters[$key] ?? null) && $filters[$key] !== '') {
                $query->where($column, $filters[$key]);
            }
        }

        if (is_numeric($filters['aging_days'] ?? null)) {
            $query->where('requested_at', '<=', now()->subDays((int) $filters['aging_days']))->whereNotIn('status', ['settled', 'rejected']);
        }

        if (is_string($filters['from'] ?? null) && $filters['from'] !== '') {
            $query->whereDate('requested_at', '>=', $filters['from']);
        }

        if (is_string($filters['to'] ?? null) && $filters['to'] !== '') {
            $query->whereDate('requested_at', '<=', $filters['to']);
        }

        if (is_string($filters['search'] ?? null) && trim($filters['search']) !== '') {
            $term = '%'.mb_strtolower(trim($filters['search'])).'%';
            $query->where(static function (Builder $inner) use ($term): void {
                $inner->whereRaw('LOWER(rma_number) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(COALESCE(tracking_number, \'\')) LIKE ?', [$term])
                    ->orWhereHas('customer', static fn (Builder $customer) => $customer->whereRaw('LOWER(COALESCE(company_name, \'\')) LIKE ?', [$term])->orWhereRaw('LOWER(COALESCE(last_name, \'\')) LIKE ?', [$term]));
            });
        }

        return $query;
    }
}
