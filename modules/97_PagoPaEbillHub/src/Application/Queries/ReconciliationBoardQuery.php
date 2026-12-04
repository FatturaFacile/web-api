<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Queries;

use App\Models\BankStatementLine;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Modules\PagoPaEbillHub\Domain\Enums\FdrStatus;
use Modules\PagoPaEbillHub\Domain\Enums\GpdSyncStatus;
use Modules\PagoPaEbillHub\Domain\Enums\PaymentStatus;
use Modules\PagoPaEbillHub\Domain\Enums\ReceiptStatus;
use Modules\PagoPaEbillHub\Domain\Enums\ReconState;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaFdrFlow;
use Modules\PagoPaEbillHub\Models\PagoPaRtReceipt;

/**
 * Data of the three-column reconciliation cockpit: the issued notices, the receipts and reporting flows, the bank credits, and for every notice the chain
 * that links it to its receipt, its flow and its credit with the state of the chain (reconciled, partial, discrepancy or open).
 */
final class ReconciliationBoardQuery
{
    private const int NOTICE_LIMIT = 200;

    private const int FLOW_LIMIT = 100;

    /**
     * @param  array<string, mixed>  $filters  config_id, from, to
     * @return array{notices: Collection<int, PagoPaDebtPosition>, receipts: Collection<int, PagoPaRtReceipt>, flows: Collection<int, PagoPaFdrFlow>, credits: Collection<int, BankStatementLine>, links: list<array{debt_position_id: string, receipt_id: string|null, flow_id: string|null, credit_id: string|null, state: string}>, summary: array<string, int>}
     */
    public function handle(array $filters): array
    {
        $notices = $this->notices($filters);
        $ids = $notices->pluck('id')->all();
        $receipts = PagoPaRtReceipt::query()->whereIn('debt_position_id', $ids)->orderByDesc('payment_timestamp')->get();
        $flows = $this->flows($filters, $ids);
        $items = $flows->flatMap(static fn (PagoPaFdrFlow $flow) => $flow->items)->filter(static fn ($item): bool => $item->debt_position_id !== null)->groupBy('debt_position_id');
        $credits = $this->credits($flows);

        $links = [];
        $summary = ['open' => 0, 'partial' => 0, 'discrepancy' => 0, 'reconciled' => 0, 'total_cents' => 0, 'reconciled_cents' => 0];

        foreach ($notices as $notice) {
            $receipt = $receipts->firstWhere('debt_position_id', $notice->id);
            $flow = $flows->firstWhere('id', $items->get($notice->id)?->first()?->fdr_flow_id);
            $state = $this->state($notice, $receipt, $flow);

            $links[] = [
                'debt_position_id' => (string) $notice->id,
                'receipt_id' => $receipt?->id,
                'flow_id' => $flow?->id,
                'credit_id' => $flow?->matched_bank_transaction_id,
                'state' => $state->value,
            ];

            $summary[$state->value]++;
            $summary['total_cents'] += $notice->amount_cents;
            $summary['reconciled_cents'] += $state === ReconState::Reconciled ? $notice->amount_cents : 0;
        }

        return ['notices' => $notices, 'receipts' => $receipts, 'flows' => $flows, 'credits' => $credits, 'links' => $links, 'summary' => $summary];
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Collection<int, PagoPaDebtPosition>
     */
    private function notices(array $filters): Collection
    {
        $query = PagoPaDebtPosition::query()->with(['installments', 'config', 'invoice'])
            ->where('gpd_sync_status', '!=', GpdSyncStatus::Cancelled->value);

        $this->dated($query, $filters, 'due_date');

        if (! empty($filters['config_id'])) {
            $query->where('config_id', (string) $filters['config_id']);
        }

        return $query->orderBy('due_date')->limit(self::NOTICE_LIMIT)->get();
    }

    /**
     * @param  array<string, mixed>  $filters
     * @param  list<string>  $positionIds
     * @return Collection<int, PagoPaFdrFlow>
     */
    private function flows(array $filters, array $positionIds): Collection
    {
        $query = PagoPaFdrFlow::query()->with('items');

        if (! empty($filters['config_id'])) {
            $query->where('config_id', (string) $filters['config_id']);
        }

        // The flows that pay one of the notices of the board, and the recent ones still waiting for their notices.
        $query->where(static function (Builder $inner) use ($positionIds, $filters): void {
            $inner->whereHas('items', static fn (Builder $items) => $items->whereIn('debt_position_id', $positionIds));
            $window = ! empty($filters['from']) ? (string) $filters['from'] : now()->subDays(60)->toDateString();
            $inner->orWhereDate('flow_date', '>=', $window);
        });

        return $query->orderByDesc('flow_date')->limit(self::FLOW_LIMIT)->get();
    }

    /**
     * @param  Collection<int, PagoPaFdrFlow>  $flows
     * @return Collection<int, BankStatementLine>
     */
    private function credits(Collection $flows): Collection
    {
        $matched = $flows->pluck('matched_bank_transaction_id')->filter()->all();
        $iurs = $flows->pluck('iur')->filter()->unique()->values();

        return BankStatementLine::query()
            ->where('direction', BankStatementLine::CREDIT)
            ->where(static function (Builder $query) use ($matched, $iurs): void {
                $query->whereIn('id', $matched);

                foreach ($iurs as $iur) {
                    $query->orWhereRaw("LOWER(COALESCE(reference, '') || ' ' || COALESCE(description, '') || ' ' || COALESCE(remittance_information, '')) LIKE ?", ['%'.mb_strtolower((string) $iur).'%']);
                }
            })
            ->orderByDesc('booking_date')
            ->limit(self::FLOW_LIMIT)
            ->get();
    }

    /**
     * @param  Builder<PagoPaDebtPosition>  $query
     * @param  array<string, mixed>  $filters
     */
    private function dated(Builder $query, array $filters, string $column): void
    {
        if (! empty($filters['from'])) {
            $query->whereDate($column, '>=', (string) $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate($column, '<=', (string) $filters['to']);
        }
    }

    private function state(PagoPaDebtPosition $notice, ?PagoPaRtReceipt $receipt, ?PagoPaFdrFlow $flow): ReconState
    {
        if ($receipt?->reconciliation_status === ReceiptStatus::Discrepancy || $flow?->reconciliation_status === FdrStatus::Discrepancy) {
            return ReconState::Discrepancy;
        }

        if ($notice->payment_status === PaymentStatus::ReconciledFdr && $flow?->reconciliation_status === FdrStatus::ReconciledLedger) {
            return ReconState::Reconciled;
        }

        if ($notice->payment_status === PaymentStatus::Unpaid && $receipt === null) {
            return ReconState::Open;
        }

        return ReconState::Partial;
    }
}
