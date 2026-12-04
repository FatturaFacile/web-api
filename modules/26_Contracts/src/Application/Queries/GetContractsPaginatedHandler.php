<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Queries;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\Contracts\Domain\Support\CancellationDeadlineCalculator;
use Modules\Contracts\Models\ContractAgreement;

final class GetContractsPaginatedHandler
{
    /**
     * @return LengthAwarePaginator<int, ContractAgreement>
     */
    public function handle(GetContractsPaginatedQuery $query): LengthAwarePaginator
    {
        $today = CarbonImmutable::today();

        $builder = ContractAgreement::query()
            ->with(['owner'])
            ->withCount(['obligations', 'clauses', 'linkedRecords'])
            ->when($query->status, static fn (Builder $q, string $v): Builder => $q->where('status', $v))
            ->when($query->category, static fn (Builder $q, string $v): Builder => $q->where('category', $v))
            ->when($query->counterpartyType, static fn (Builder $q, string $v): Builder => $q->where('counterparty_type', $v))
            ->when($query->counterpartyId, static fn (Builder $q, string $v): Builder => $q->where('counterparty_id', $v))
            ->when($query->legalEntityId, static fn (Builder $q, string $v): Builder => $q->where('legal_entity_id', $v))
            ->when($query->currency, static fn (Builder $q, string $v): Builder => $q->where('currency', strtoupper($v)))
            ->when($query->indexationRule, static fn (Builder $q, string $v): Builder => $q->where('indexation_rule', $v))
            ->when($query->governingLaw, static fn (Builder $q, string $v): Builder => $q->where('governing_law', $v))
            ->when($query->requiresDoubleSignatureArt1341 !== null, static fn (Builder $q): Builder => $q->where('requires_double_signature_art_1341', (bool) $query->requiresDoubleSignatureArt1341))
            ->when($query->deadlineWithinDays !== null, static fn (Builder $q): Builder => $q
                ->whereNotNull('last_valid_cancellation_date')
                ->whereDate('last_valid_cancellation_date', '>=', $today->toDateString())
                ->whereDate('last_valid_cancellation_date', '<=', $today->addDays((int) $query->deadlineWithinDays)->toDateString()))
            ->when($query->radarBucket, static function (Builder $q, string $bucket) use ($today): Builder {
                $q->whereNotNull('last_valid_cancellation_date');

                return match ($bucket) {
                    CancellationDeadlineCalculator::BUCKET_CRITICAL_30 => $q
                        ->whereDate('last_valid_cancellation_date', '>=', $today->toDateString())
                        ->whereDate('last_valid_cancellation_date', '<=', $today->addDays(30)->toDateString()),
                    CancellationDeadlineCalculator::BUCKET_WARNING_60 => $q
                        ->whereDate('last_valid_cancellation_date', '>=', $today->addDays(31)->toDateString())
                        ->whereDate('last_valid_cancellation_date', '<=', $today->addDays(60)->toDateString()),
                    CancellationDeadlineCalculator::BUCKET_WATCH_90 => $q
                        ->whereDate('last_valid_cancellation_date', '>=', $today->addDays(61)->toDateString())
                        ->whereDate('last_valid_cancellation_date', '<=', $today->addDays(90)->toDateString()),
                    CancellationDeadlineCalculator::BUCKET_OVERDUE => $q
                        ->whereDate('last_valid_cancellation_date', '<', $today->toDateString()),
                    default => $q,
                };
            })
            ->when($query->search, static function (Builder $q, string $term): Builder {
                $needle = '%'.mb_strtolower(trim($term)).'%';

                return $q->where(static function (Builder $inner) use ($needle): void {
                    $inner->whereRaw('LOWER(contract_number) LIKE ?', [$needle])
                        ->orWhereRaw('LOWER(title) LIKE ?', [$needle])
                        ->orWhereRaw('LOWER(COALESCE(counterparty_name, \'\')) LIKE ?', [$needle]);
                });
            })
            ->orderByRaw('CASE WHEN last_valid_cancellation_date IS NULL THEN 1 ELSE 0 END ASC')
            ->orderBy('last_valid_cancellation_date')
            ->orderByDesc('created_at');

        return $builder->paginate(min(100, max(5, $query->perPage)));
    }
}
