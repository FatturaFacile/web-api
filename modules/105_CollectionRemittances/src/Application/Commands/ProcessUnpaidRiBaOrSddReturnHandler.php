<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Commands;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\CollectionRemittances\Application\Services\CollectionLedgerPoster;
use Modules\CollectionRemittances\Application\Services\CreditLineService;
use Modules\CollectionRemittances\Application\Services\CreditRatingService;
use Modules\CollectionRemittances\Domain\Data\ParsedReturn;
use Modules\CollectionRemittances\Domain\Enums\BatchStatus;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Enums\ItemStatus;
use Modules\CollectionRemittances\Domain\Enums\MandateStatus;
use Modules\CollectionRemittances\Domain\Enums\ReturnType;
use Modules\CollectionRemittances\Domain\Enums\RTransaction;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Domain\Services\ReasonCodeCatalog;
use Modules\CollectionRemittances\Domain\Strategies\BankingCollectionStrategyResolver;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;
use Modules\CollectionRemittances\Models\PenaltyDebitNote;
use Modules\CollectionRemittances\Models\ReopenedInstallment;
use Modules\CollectionRemittances\Models\UnpaidReturnAndRecall;

/**
 * Unpaid Ri.Ba., SEPA R-transactions and LSV+ rejections. Each return is matched to its remittance item by the end-to-end id, recorded with its ISO or
 * CBI reason and the bank charges, booked (the transitory account of the batch is reversed, the advance goes back to the bank, the principal and the
 * charges hit the bank account), the receivable is reopened as UNPAID_REOPENED with the new due date, the credit line gets the advance back, the customer
 * collection rating falls, a revoked or missing mandate is revoked or suspended, and the expense recovery debit note is drafted when a penalty is charged.
 * A return of an already processed item is skipped, so the same file can be uploaded twice.
 */
final readonly class ProcessUnpaidRiBaOrSddReturnHandler
{
    public function __construct(
        private TenantContext $tenantContext,
        private BankingCollectionStrategyResolver $resolver,
        private CollectionLedgerPoster $poster,
        private CreditLineService $creditLines,
        private CreditRatingService $ratings,
    ) {}

    /**
     * @return array{preview: bool, matched: list<array<string, mixed>>, unmatched: list<array<string, mixed>>, processed: list<UnpaidReturnAndRecall>}
     *
     * @throws CollectionException
     */
    public function handle(ProcessUnpaidRiBaOrSddReturnCommand $command): array
    {
        $entries = $this->entries($command);
        $matched = [];
        $unmatched = [];
        $processed = [];

        foreach ($entries as $entry) {
            $item = $this->match($entry['parsed']);
            $status = $item?->status;

            if ($item === null || ! ($status === ItemStatus::PENDING || $status === ItemStatus::PRESENTED || $status === ItemStatus::COLLECTED)) {
                $unmatched[] = ['end_to_end_id' => $entry['parsed']->endToEndId, 'reason' => $item === null ? 'item_not_found' : 'already_processed'];

                continue;
            }

            $batch = $item->batch()->firstOrFail();

            if ($batch->accounting_mode->value === 'PRO_SOLUTO') {
                $unmatched[] = ['end_to_end_id' => $entry['parsed']->endToEndId, 'reason' => 'pro_soluto_no_recourse'];

                continue;
            }

            if ($status === ItemStatus::COLLECTED && $batch->batch_type !== BatchType::SEPA_SDD_PAIN_008) {
                $unmatched[] = ['end_to_end_id' => $entry['parsed']->endToEndId, 'reason' => 'already_settled'];

                continue;
            }

            $matched[] = [
                'end_to_end_id' => $entry['parsed']->endToEndId,
                'remittance_item_id' => $item->id,
                'batch_id' => $batch->id,
                'batch_number' => $batch->batch_number,
                'installment_id' => $item->installment_id,
                'customer_id' => $item->customer_id,
                'amount' => (string) $item->amount,
                'reason_code' => $entry['parsed']->reasonCode,
                'reason_source' => $entry['parsed']->reasonSource,
                'bank_charges' => $entry['parsed']->bankCharges,
                'customer_fault' => ReasonCodeCatalog::isCustomerFault($entry['parsed']->reasonCode),
            ];

            if (! $command->preview) {
                $processed[] = DB::transaction(fn (): UnpaidReturnAndRecall => $this->register($command, $item, $batch, $entry));
            }
        }

        return ['preview' => $command->preview, 'matched' => $matched, 'unmatched' => $unmatched, 'processed' => $processed];
    }

    /**
     * The returns to work, from the file or from the manual entries.
     *
     * @return list<array{parsed: ParsedReturn, penalty: string, channel: string}>
     */
    private function entries(ProcessUnpaidRiBaOrSddReturnCommand $command): array
    {
        $entries = [];

        if ($command->content !== null && $command->format !== null) {
            $country = (string) ($this->tenantContext->getTenant()?->country ?? 'IT');
            $strategy = $this->resolver->resolveForFormat($country, $command->format);

            foreach ($strategy->parseReturns($command->format, $command->content) as $parsed) {
                $entries[] = [
                    'parsed' => $this->withDefaults($parsed, $command),
                    'penalty' => $command->defaultPenaltyRebill,
                    'channel' => strtoupper($command->format),
                ];
            }
        }

        foreach ($command->manualEntries as $manual) {
            $item = isset($manual['item_id'])
                ? CollectionRemittanceItem::query()->find((string) $manual['item_id'])
                : CollectionRemittanceItem::query()->where('end_to_end_id', (string) ($manual['end_to_end_id'] ?? ''))->first();

            if ($item === null) {
                throw CollectionException::because('item_not_found', [], 404);
            }

            $source = strtoupper((string) ($manual['reason_source'] ?? 'ISO'));
            $iso = ReasonCodeCatalog::toIso((string) ($manual['reason_code'] ?? ''), $source);
            $batch = $item->batch()->firstOrFail();
            $type = $this->returnTypeFor($batch->batch_type);
            $entries[] = [
                'parsed' => new ParsedReturn(
                    endToEndId: $item->end_to_end_id,
                    reasonCode: $iso,
                    reasonSource: $source,
                    returnType: $type,
                    rTransaction: $type === ReturnType::SDD_R_TRANSACTION
                        ? (isset($manual['r_transaction']) ? RTransaction::from((string) $manual['r_transaction']) : ReasonCodeCatalog::rTransactionFor($iso))
                        : null,
                    amount: (string) $item->amount,
                    returnDate: (string) ($manual['return_date'] ?? $command->returnDate ?? now()->toDateString()),
                    bankCharges: Calc::halfUp((string) ($manual['bank_charges'] ?? $command->defaultBankCharges)),
                ),
                'penalty' => Calc::halfUp((string) ($manual['penalty_rebill'] ?? $command->defaultPenaltyRebill)),
                'channel' => 'MANUAL',
            ];
        }

        if ($entries === []) {
            throw CollectionException::because('no_returns_found');
        }

        return $entries;
    }

    private function withDefaults(ParsedReturn $parsed, ProcessUnpaidRiBaOrSddReturnCommand $command): ParsedReturn
    {
        return new ParsedReturn(
            endToEndId: $parsed->endToEndId,
            reasonCode: $parsed->reasonCode,
            reasonSource: $parsed->reasonSource,
            returnType: $parsed->returnType,
            rTransaction: $parsed->returnType === ReturnType::SDD_R_TRANSACTION ? ReasonCodeCatalog::rTransactionFor($parsed->reasonCode, $parsed->rTransaction) : $parsed->rTransaction,
            mandateId: $parsed->mandateId,
            amount: $parsed->amount,
            returnDate: $parsed->returnDate ?? $command->returnDate ?? now()->toDateString(),
            bankCharges: Calc::compare($parsed->bankCharges, '0.00') > 0 ? $parsed->bankCharges : Calc::halfUp($command->defaultBankCharges),
        );
    }

    private function returnTypeFor(BatchType $type): ReturnType
    {
        return match ($type) {
            BatchType::SEPA_SDD_PAIN_008 => ReturnType::SDD_R_TRANSACTION,
            BatchType::CH_LSV_PLUS, BatchType::CH_POSTFINANCE_BDD => ReturnType::CH_LSV_REJECTION,
            default => ReturnType::UNPAID_RIBA,
        };
    }

    private function match(ParsedReturn $parsed): ?CollectionRemittanceItem
    {
        $item = CollectionRemittanceItem::query()->where('end_to_end_id', $parsed->endToEndId)->first();

        if ($item === null && $parsed->mandateId !== null) {
            $item = CollectionRemittanceItem::query()
                ->where('mandate_reference', $parsed->mandateId)
                ->whereIn('status', [ItemStatus::PENDING->value, ItemStatus::PRESENTED->value])
                ->when($parsed->amount !== null, static fn ($query) => $query->where('amount', $parsed->amount))
                ->orderBy('due_date')
                ->first();
        }

        return $item;
    }

    /**
     * @param  array{parsed: ParsedReturn, penalty: string, channel: string}  $entry
     */
    private function register(ProcessUnpaidRiBaOrSddReturnCommand $command, CollectionRemittanceItem $item, CollectionRemittanceBatch $batch, array $entry): UnpaidReturnAndRecall
    {
        $parsed = $entry['parsed'];
        $date = (string) $parsed->returnDate;
        $afterSettlement = $item->status === ItemStatus::COLLECTED;
        $tenantId = (string) $item->tenant_id;
        $invoiceId = (string) $item->installment()->firstOrFail()->invoice_id;

        $entryLine = $this->poster->postUnpaid($batch, $item, $parsed->bankCharges, $date, $command->userId, $afterSettlement);

        $item->status = ItemStatus::UNPAID_RETURNED;
        $item->save();

        if (! $afterSettlement && $batch->bank_credit_line_id !== null && Calc::compare((string) $item->advance_amount, '0.00') > 0) {
            $this->creditLines->release((string) $batch->bank_credit_line_id, (string) $item->advance_amount);
        }

        $reopened = ReopenedInstallment::query()->create([
            'tenant_id' => $tenantId,
            'company_id' => $tenantId,
            'original_installment_id' => $item->installment_id,
            'invoice_id' => $invoiceId,
            'customer_id' => $item->customer_id,
            'due_date' => $date,
            'amount' => (string) $item->amount,
            'status' => ReopenedInstallment::STATUS_REOPENED,
            'created_by' => $command->userId,
        ]);

        $note = null;

        if (Calc::compare($entry['penalty'], '0.00') > 0) {
            $note = PenaltyDebitNote::query()->create([
                'tenant_id' => $tenantId,
                'company_id' => $tenantId,
                'customer_id' => $item->customer_id,
                'invoice_id' => $invoiceId,
                'note_number' => $this->nextNoteNumber($date),
                'issue_date' => $date,
                'currency' => $batch->currency,
                'amount' => $entry['penalty'],
                'status' => 'DRAFT',
                'description' => 'Spese insoluto '.$parsed->reasonCode,
                'created_by' => $command->userId,
            ]);
        }

        $unpaid = UnpaidReturnAndRecall::query()->create([
            'tenant_id' => $tenantId,
            'company_id' => $tenantId,
            'remittance_batch_id' => $batch->id,
            'remittance_item_id' => $item->id,
            'original_installment_id' => $item->installment_id,
            'customer_id' => $item->customer_id,
            'return_type' => $parsed->returnType->value,
            'r_transaction' => $parsed->rTransaction?->value,
            'return_reason_code_iso' => $parsed->reasonCode,
            'return_reason_source' => $parsed->reasonSource,
            'return_date' => $date,
            'original_amount' => (string) $item->amount,
            'bank_unpaid_charges_amount' => $parsed->bankCharges,
            'customer_penalty_rebill_amount' => $entry['penalty'],
            'reopened_installment_id' => $reopened->id,
            'penalty_debit_note_id' => $note?->id,
            'journal_entry_id' => (string) $entryLine->id,
            'input_channel' => $entry['channel'],
            'created_by' => $command->userId,
        ]);

        $this->ratings->recordUnpaid((string) $item->customer_id, (string) $item->amount, ReasonCodeCatalog::isCustomerFault($parsed->reasonCode), $date);
        $this->closeMandateIfNeeded($item, $parsed);
        $this->refreshBatch($batch);

        return $unpaid->refresh();
    }

    /** A revocation ends the mandate; a return for "no mandate" suspends it until the customer signs it again. */
    private function closeMandateIfNeeded(CollectionRemittanceItem $item, ParsedReturn $parsed): void
    {
        $mandate = $item->mandate()->first();

        if ($mandate === null) {
            return;
        }

        if ($parsed->rTransaction === RTransaction::REVOCATION) {
            $mandate->fill(['status' => MandateStatus::REVOKED, 'revoked_at' => now(), 'revocation_reason' => 'R-transaction '.$parsed->reasonCode])->save();
        } elseif ($parsed->reasonCode === 'MD01' && $mandate->status === MandateStatus::ACTIVE) {
            $mandate->fill(['status' => MandateStatus::SUSPENDED])->save();
        }
    }

    private function refreshBatch(CollectionRemittanceBatch $batch): void
    {
        $open = $batch->items()->whereIn('status', [ItemStatus::PENDING->value, ItemStatus::PRESENTED->value])->exists();
        $collected = $batch->items()->where('status', ItemStatus::COLLECTED->value)->exists();

        $batch->status = match (true) {
            $open && $collected => BatchStatus::PARTIALLY_SETTLED,
            $open => $batch->status,
            default => BatchStatus::CLOSED_WITH_UNPAIDS,
        };
        $batch->save();
    }

    private function nextNoteNumber(string $date): string
    {
        $year = substr($date, 0, 4);
        $count = PenaltyDebitNote::query()->withTrashed()->where('note_number', 'like', "ND-{$year}-%")->count();

        return sprintf('ND-%s-%06d', $year, $count + 1);
    }
}
