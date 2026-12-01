<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Queries;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Domain\Enums\ObligationStatus;
use Modules\Contracts\Domain\Support\CancellationDeadlineCalculator;
use Modules\Contracts\Models\ClmContractObligation;
use Modules\Contracts\Models\ContractAgreement;

final class GetUpcomingCancellationNoticeDeadlinesHandler
{
    /**
     * @return array<string, mixed>
     */
    public function handle(GetUpcomingCancellationNoticeDeadlinesQuery $query): array
    {
        $today = ($query->asOf ?? CarbonImmutable::today())->startOfDay();

        $contracts = ContractAgreement::query()
            ->whereIn('status', [ContractAgreementStatus::Active->value, ContractAgreementStatus::PendingSignature->value])
            ->whereNotNull('last_valid_cancellation_date')
            ->when($query->legalEntityId, static fn (Builder $q, string $le): Builder => $q->where('legal_entity_id', $le))
            ->orderBy('last_valid_cancellation_date')
            ->get();

        $buckets = [
            CancellationDeadlineCalculator::BUCKET_CRITICAL_30 => [],
            CancellationDeadlineCalculator::BUCKET_WARNING_60 => [],
            CancellationDeadlineCalculator::BUCKET_WATCH_90 => [],
            CancellationDeadlineCalculator::BUCKET_OVERDUE => [],
        ];

        foreach ($contracts as $contract) {
            $bucket = CancellationDeadlineCalculator::classifyBucket($contract->last_valid_cancellation_date, $today);
            if ($bucket === null || $bucket === CancellationDeadlineCalculator::BUCKET_SAFE) {
                continue;
            }

            $buckets[$bucket][] = [
                'id' => $contract->id,
                'contract_number' => $contract->contract_number,
                'title' => $contract->title,
                'counterparty_type' => $contract->counterparty_type->value,
                'counterparty_name' => $contract->counterparty_name,
                'category' => $contract->category->value,
                'renewal_type' => $contract->renewal_type->value,
                'last_valid_cancellation_date' => $contract->last_valid_cancellation_date?->toDateString(),
                'days_remaining' => CancellationDeadlineCalculator::daysRemaining($contract->last_valid_cancellation_date, $today),
                'total_contract_value' => (string) $contract->total_contract_value,
                'currency' => $contract->currency,
            ];
        }

        $overdueObligationsCount = ClmContractObligation::query()
            ->where(static function (Builder $q) use ($today): void {
                $q->where('status', ObligationStatus::Overdue->value)
                    ->orWhere(static function (Builder $inner) use ($today): void {
                        $inner->whereIn('status', [ObligationStatus::Pending->value, ObligationStatus::InProgress->value])
                            ->whereDate('due_date', '<', $today->toDateString());
                    });
            })
            ->count();

        $summarize = static fn (array $items): array => [
            'count' => count($items),
            'total_value' => number_format(array_sum(array_map(static fn (array $i): float => (float) $i['total_contract_value'], $items)), 2, '.', ''),
            'contracts' => $items,
        ];

        return [
            'as_of' => $today->toDateString(),
            'overdue_obligations_count' => $overdueObligationsCount,
            'buckets' => [
                CancellationDeadlineCalculator::BUCKET_CRITICAL_30 => $summarize($buckets[CancellationDeadlineCalculator::BUCKET_CRITICAL_30]),
                CancellationDeadlineCalculator::BUCKET_WARNING_60 => $summarize($buckets[CancellationDeadlineCalculator::BUCKET_WARNING_60]),
                CancellationDeadlineCalculator::BUCKET_WATCH_90 => $summarize($buckets[CancellationDeadlineCalculator::BUCKET_WATCH_90]),
                CancellationDeadlineCalculator::BUCKET_OVERDUE => $summarize($buckets[CancellationDeadlineCalculator::BUCKET_OVERDUE]),
            ],
        ];
    }
}
