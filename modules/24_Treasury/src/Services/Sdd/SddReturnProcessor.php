<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use InvalidArgumentException;
use Modules\Invoicing\Models\ReceivableAllocation;
use Modules\Invoicing\Services\Receivables\ReceivableReconciliationService;
use Modules\Treasury\Models\BankAccount;
use Modules\Treasury\Models\SddCollectionBatch;
use Modules\Treasury\Models\SddCollectionItem;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Models\SddMandateEvent;
use Modules\Treasury\Models\SddReturnEvent;
use Modules\Treasury\Services\PaymentFlows\Pain002\Pain002Parser;
use Modules\Treasury\Services\TreasuryLedgerAccounts;
use Modules\Treasury\Services\TreasuryLedgerPoster;

/**
 * Unpaid, rejected and refunded direct debits (R-transactions). For every one:
 *
 * 1. the collection entry of the ledger is reversed (customer credit restored, bank entry reversed) and the payment
 *    allocation of the receivable is reversed, so the receivable is open again;
 * 2. the bank fee of the return, if any, is booked to the bank charges;
 * 3. the mandate is revoked or suspended when the ISO 20022 reason code says the authorisation or the account is no
 *    longer usable (no mandate, closed account, deceased debtor, blocked account).
 */
final readonly class SddReturnProcessor
{
    public const string SOURCE_FEE = 'sdd_return_fee';

    /**
     * Reason code => what happens to the mandate. Codes not listed leave the mandate as it is.
     *
     * @var array<string, string>
     */
    public const array MANDATE_ACTIONS = [
        'MD01' => 'revoke',
        'AC04' => 'revoke',
        'MD07' => 'revoke',
        'AC06' => 'suspend',
        'AG01' => 'suspend',
    ];

    public function __construct(
        private Pain002Parser $parser,
        private TreasuryLedgerAccounts $accounts,
        private TreasuryLedgerPoster $poster,
        private ReceivableReconciliationService $receivables,
        private SddMandateService $mandates,
        private TenantContext $tenantContext,
    ) {}

    /**
     * Reads a pain.002 report (or the unpaid file of the bank in that format) and processes every rejected debit.
     *
     * @return array{processed: int, already_processed: int, unmatched: list<string>, events: list<SddReturnEvent>}
     *
     * @throws ValidationException when the file is not a pain.002 report
     */
    public function import(string $xml, ?string $fileName, string $fee, ?string $date, ?string $userId): array
    {
        try {
            $report = $this->parser->parse($xml);
        } catch (InvalidArgumentException $exception) {
            throw ValidationException::withMessages(['file' => $exception->getMessage()]);
        }

        $result = ['processed' => 0, 'already_processed' => 0, 'unmatched' => [], 'events' => []];

        foreach ($report->transactions as $transaction) {
            if (! $transaction->isRejected() || $transaction->endToEndId === null) {
                continue;
            }

            $item = SddCollectionItem::query()->where('end_to_end_id', $transaction->endToEndId)->first();

            if ($item === null) {
                $result['unmatched'][] = $transaction->endToEndId;

                continue;
            }

            if ($item->status === SddCollectionItem::RETURNED) {
                $result['already_processed']++;

                continue;
            }

            $result['events'][] = $this->record($item, (string) ($transaction->reasonCode ?? 'MS03'), $transaction->additionalInfo, $fee, $date ?? CarbonImmutable::today()->toDateString(), $fileName, $userId);
            $result['processed']++;
        }

        return $result;
    }

    /**
     * Records the return of one debit.
     *
     * @throws ValidationException when the debit was returned before or the ledger refuses a posting
     */
    public function record(SddCollectionItem $item, string $reasonCode, ?string $description, string $fee, string $date, ?string $fileName, ?string $userId): SddReturnEvent
    {
        return DB::transaction(function () use ($item, $reasonCode, $description, $fee, $date, $fileName, $userId): SddReturnEvent {
            $item = SddCollectionItem::query()->lockForUpdate()->findOrFail($item->id);
            $existing = SddReturnEvent::query()->where('sdd_collection_item_id', $item->id)->first();

            if ($existing !== null) {
                return $existing;
            }

            if ($item->status === SddCollectionItem::RETURNED) {
                throw ValidationException::withMessages(['item' => __('treasury_sdd.errors.item_returned')]);
            }

            $tenantId = (string) ($this->tenantContext->getTenantId() ?? $item->tenant_id);
            $code = strtoupper(trim($reasonCode));
            $batch = SddCollectionBatch::query()->findOrFail($item->sdd_collection_batch_id);
            $journalId = null;

            if ($item->status === SddCollectionItem::COLLECTED) {
                $reason = __('treasury_sdd.posting.return', ['reference' => (string) $item->end_to_end_id, 'code' => $code]);
                $journalId = $this->poster->reverse($tenantId, SddCollectionBatchService::SOURCE_COLLECTION, (string) $item->id, $date, $reason, false)?->id;
                $allocation = ReceivableAllocation::query()
                    ->where('receivable_item_id', $item->receivable_item_id)
                    ->where('source_reference', $item->end_to_end_id)
                    ->whereNull('reversed_at')
                    ->first();

                if ($allocation !== null) {
                    $this->receivables->reverse((string) $allocation->id, $userId);
                }
            }

            $fee = bcadd($fee, '0', 2);

            if (bccomp($fee, '0', 2) === 1) {
                $this->bookFee($tenantId, $batch, $item, $fee, $date, $userId);
            }

            $mandate = SddMandate::query()->find($item->mandate_id);
            $action = self::MANDATE_ACTIONS[$code] ?? null;

            if ($mandate !== null) {
                $this->mandates->log($mandate, SddMandateEvent::RETURNED, ['code' => $code, 'item' => (string) $item->end_to_end_id, 'action' => $action], $userId);
                $this->applyMandateAction($mandate, $action, $code, $userId);
            }

            $item->update(['status' => SddCollectionItem::RETURNED, 'return_reason_code' => $code, 'returned_at' => CarbonImmutable::parse($date)]);
            $this->refreshBatch($batch);

            return SddReturnEvent::create([
                'tenant_id' => $item->tenant_id,
                'sdd_collection_item_id' => $item->id,
                'mandate_id' => $item->mandate_id,
                'receivable_item_id' => $item->receivable_item_id,
                'reason_code' => $code,
                'reason_description' => $description !== null && $description !== '' ? mb_substr($description, 0, 255) : __('treasury_sdd.reasons.'.$code),
                'amount' => $item->amount,
                'bank_fee' => $fee,
                'source_file' => $fileName,
                'mandate_action' => $action,
                'reversal_journal_id' => $journalId,
                'processed_at' => CarbonImmutable::now(),
                'processed_by' => $userId,
            ]);
        });
    }

    private function applyMandateAction(SddMandate $mandate, ?string $action, string $code, ?string $userId): void
    {
        if ($action === null || ! in_array($mandate->status, [SddMandate::ACTIVE, SddMandate::SUSPENDED], true)) {
            return;
        }

        if ($action === 'revoke') {
            $this->mandates->revoke($mandate, 'R-transaction '.$code, $userId);

            return;
        }

        if ($mandate->status === SddMandate::ACTIVE) {
            $this->mandates->suspend($mandate, 'R-transaction '.$code, $userId);
        }
    }

    private function bookFee(string $tenantId, SddCollectionBatch $batch, SddCollectionItem $item, string $fee, string $date, ?string $userId): void
    {
        $bank = $this->accounts->bank(BankAccount::query()->findOrFail($batch->bank_account_id), 'bank_account_id');
        $expense = $this->accounts->configured($tenantId, 'bank_charges_account_code', 'bank_fee');
        $description = __('treasury_sdd.posting.fee', ['reference' => (string) $item->end_to_end_id]);
        $this->poster->post($tenantId, self::SOURCE_FEE, (string) $item->id, $date, (string) $batch->batch_reference, $description, [
            ['account' => $expense, 'debit' => $fee, 'credit' => '0.00', 'description' => $description],
            ['account' => $bank, 'debit' => '0.00', 'credit' => $fee, 'description' => $description],
        ], false, $userId);
    }

    private function refreshBatch(SddCollectionBatch $batch): void
    {
        $items = $batch->items()->get();
        $returned = $items->where('status', SddCollectionItem::RETURNED)->count();

        if ($returned === 0 || $batch->status === SddCollectionBatch::CANCELLED) {
            return;
        }

        $batch->update(['status' => $returned === $items->count() ? SddCollectionBatch::RETURNED : SddCollectionBatch::PARTIALLY_RETURNED]);
    }
}
