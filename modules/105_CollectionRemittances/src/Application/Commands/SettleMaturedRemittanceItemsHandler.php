<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Commands;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\CollectionRemittances\Application\Services\CollectionLedgerPoster;
use Modules\CollectionRemittances\Application\Services\CreditLineService;
use Modules\CollectionRemittances\Domain\Enums\BatchStatus;
use Modules\CollectionRemittances\Domain\Enums\ItemStatus;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;

/**
 * Maturity settlement: an item whose due date plus the grace days of the batch has passed without an unpaid return is collected. The transitory
 * accounts (Effetti attivi, Banca c/ anticipi SBF, crediti vs factor) close in one entry per batch, the passive interest on the advance is booked and the
 * credit line gets the advance back. The batch becomes SETTLED, or PARTIALLY_SETTLED while other items are open, or CLOSED_WITH_UNPAIDS when it ends with returns.
 */
final readonly class SettleMaturedRemittanceItemsHandler
{
    public function __construct(private CollectionLedgerPoster $poster, private CreditLineService $creditLines) {}

    /**
     * @return array{batches: int, items: int, amount: string}
     */
    public function handle(SettleMaturedRemittanceItemsCommand $command): array
    {
        $batches = CollectionRemittanceBatch::query()
            ->whereIn('status', [BatchStatus::FILE_GENERATED->value, BatchStatus::SUBMITTED_TO_BANK->value, BatchStatus::PARTIALLY_SETTLED->value])
            ->when($command->batchId !== null, static fn ($query) => $query->whereKey($command->batchId))
            ->orderBy('batch_number')
            ->get();

        $summary = ['batches' => 0, 'items' => 0, 'amount' => '0.00'];

        foreach ($batches as $batch) {
            $matured = $batch->items()
                ->whereIn('status', [ItemStatus::PENDING->value, ItemStatus::PRESENTED->value])
                ->get()
                ->filter(static fn (CollectionRemittanceItem $item): bool => $item->due_date->addDays($batch->grace_days)->toDateString() <= $command->asOf)
                ->values()
                ->all();

            if ($matured === []) {
                continue;
            }

            DB::transaction(function () use ($batch, $matured, $command, &$summary): void {
                $interest = '0.00';
                $advance = '0.00';
                $amount = '0.00';
                $rate = (string) ($batch->creditLine?->interest_rate_percentage ?? '0');

                foreach ($matured as $item) {
                    $advance = Calc::add($advance, (string) $item->advance_amount);
                    $amount = Calc::add($amount, (string) $item->amount);
                    $interest = Calc::add($interest, Calc::interest((string) $item->advance_amount, $rate, $batch->execution_date->toDateString(), $item->due_date->toDateString(), $batch->currency));
                }

                $date = max($command->asOf, CarbonImmutable::parse($batch->execution_date)->toDateString());
                $entry = $this->poster->postSettlement($batch, $matured, $interest, $date, $command->userId);

                foreach ($matured as $item) {
                    $item->fill(['status' => ItemStatus::COLLECTED->value, 'settlement_journal_entry_id' => (string) $entry->id, 'settled_at' => now()])->save();
                }

                if ($batch->bank_credit_line_id !== null && Calc::compare($advance, '0.00') > 0) {
                    $this->creditLines->release((string) $batch->bank_credit_line_id, $advance);
                }

                $this->refreshStatus($batch);
                $summary['batches']++;
                $summary['items'] += count($matured);
                $summary['amount'] = Calc::add($summary['amount'], $amount);
            });
        }

        return $summary;
    }

    private function refreshStatus(CollectionRemittanceBatch $batch): void
    {
        $open = $batch->items()->whereIn('status', [ItemStatus::PENDING->value, ItemStatus::PRESENTED->value])->exists();
        $unpaid = $batch->items()->whereIn('status', [ItemStatus::UNPAID_RETURNED->value, ItemStatus::RECALLED->value])->exists();

        $batch->status = match (true) {
            $open => BatchStatus::PARTIALLY_SETTLED,
            $unpaid => BatchStatus::CLOSED_WITH_UNPAIDS,
            default => BatchStatus::SETTLED,
        };
        $batch->save();
    }
}
