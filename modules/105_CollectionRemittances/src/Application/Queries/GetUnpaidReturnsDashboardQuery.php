<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\CollectionRemittances\Domain\Enums\RiskStatus;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Models\CustomerCollectionRating;
use Modules\CollectionRemittances\Models\PenaltyDebitNote;
use Modules\CollectionRemittances\Models\UnpaidReturnAndRecall;

/**
 * Unpaid returns dashboard: the KPIs of the period (unpaid amount and count, bank charges, penalties billed and recovered, high risk customers), the
 * ISO 20022 / CBI reason breakdown and the paged list of the returns with the reopened receivable, the journal entry, the debit note and the rating of the customer.
 */
final readonly class GetUnpaidReturnsDashboardQuery
{
    /**
     * @param  array<string, mixed>  $filters  from, to, customer_id, reason_code, return_type
     * @return array{kpis: array<string, mixed>, reasons: list<array<string, mixed>>, page: LengthAwarePaginator<int, UnpaidReturnAndRecall>}
     */
    public function __invoke(array $filters, int $perPage): array
    {
        $base = fn () => UnpaidReturnAndRecall::query()
            ->when(! empty($filters['from']), static fn ($query) => $query->whereDate('return_date', '>=', (string) $filters['from']))
            ->when(! empty($filters['to']), static fn ($query) => $query->whereDate('return_date', '<=', (string) $filters['to']))
            ->when(! empty($filters['customer_id']), static fn ($query) => $query->where('customer_id', (string) $filters['customer_id']))
            ->when(! empty($filters['reason_code']), static fn ($query) => $query->where('return_reason_code_iso', (string) $filters['reason_code']))
            ->when(! empty($filters['return_type']), static fn ($query) => $query->where('return_type', (string) $filters['return_type']));

        $rows = $base()->get(['id', 'original_amount', 'bank_unpaid_charges_amount', 'customer_penalty_rebill_amount', 'return_reason_code_iso', 'penalty_debit_note_id']);
        $amount = $charges = $penalties = '0.00';
        $reasons = [];

        foreach ($rows as $row) {
            $amount = Calc::add($amount, (string) $row->original_amount);
            $charges = Calc::add($charges, (string) $row->bank_unpaid_charges_amount);
            $penalties = Calc::add($penalties, (string) $row->customer_penalty_rebill_amount);
            $reasons[$row->return_reason_code_iso]['count'] = ($reasons[$row->return_reason_code_iso]['count'] ?? 0) + 1;
            $reasons[$row->return_reason_code_iso]['amount'] = Calc::add($reasons[$row->return_reason_code_iso]['amount'] ?? '0.00', (string) $row->original_amount);
        }

        $recovered = '0.00';
        $noteIds = $rows->pluck('penalty_debit_note_id')->filter()->all();

        if ($noteIds !== []) {
            foreach (PenaltyDebitNote::query()->whereIn('id', $noteIds)->where('status', 'PAID')->get(['amount']) as $note) {
                $recovered = Calc::add($recovered, (string) $note->amount);
            }
        }

        $breakdown = [];

        foreach ($reasons as $code => $figures) {
            $breakdown[] = ['reason_code' => $code, 'count' => $figures['count'], 'amount' => $figures['amount']];
        }

        usort($breakdown, static fn (array $left, array $right): int => $right['count'] <=> $left['count']);

        return [
            'kpis' => [
                'total_unpaid_amount' => $amount,
                'unpaid_count' => $rows->count(),
                'bank_charges_incurred' => $charges,
                'penalties_billed' => $penalties,
                'penalties_recovered' => $recovered,
                'high_risk_customers' => CustomerCollectionRating::query()->whereIn('risk_status', [RiskStatus::HIGH->value, RiskStatus::BLOCKED->value])->count(),
            ],
            'reasons' => $breakdown,
            'page' => $base()->with(['customer', 'reopenedInstallment', 'penaltyDebitNote', 'batch'])->orderByDesc('return_date')->orderByDesc('created_at')->paginate($perPage),
        ];
    }
}
