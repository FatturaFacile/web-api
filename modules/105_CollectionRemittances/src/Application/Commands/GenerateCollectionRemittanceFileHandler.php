<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Commands;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\CollectionRemittances\Application\Services\CollectionLedgerPoster;
use Modules\CollectionRemittances\Application\Services\CreditLineService;
use Modules\CollectionRemittances\Application\Services\RemittanceFileGenerator;
use Modules\CollectionRemittances\Application\Services\RemittancePlanner;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Enums\BatchStatus;
use Modules\CollectionRemittances\Domain\Enums\ItemStatus;
use Modules\CollectionRemittances\Domain\Enums\MandateStatus;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Domain\Strategies\BankingCollectionStrategyResolver;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;

/**
 * Validates the selected installments, creates the batch with its items, draws the credit line, books the Prima Nota, moves the mandate sequences
 * (FRST to RCUR; one-off and final mandates close) and, after the commit, generates and stores the bank file through the strategy of the country.
 * If the file generation fails after the commit the batch stays VALIDATED (books and credit line are right) and the file can be generated again.
 */
final readonly class GenerateCollectionRemittanceFileHandler
{
    public function __construct(
        private RemittancePlanner $planner,
        private CollectionLedgerPoster $poster,
        private CreditLineService $creditLines,
        private RemittanceFileGenerator $files,
        private TenantContext $tenantContext,
        private BankingCollectionStrategyResolver $resolver,
    ) {}

    /**
     * @throws CollectionException
     */
    public function handle(GenerateCollectionRemittanceFileCommand $command): CollectionRemittanceBatch
    {
        $plan = $this->planner->plan($command, $this->nextNumber());

        if ($plan['errors'] !== []) {
            throw CollectionException::because('remittance_validation_failed', ['errors' => $plan['errors']]);
        }

        // The generators run on the plan before anything is written, so that a malformed receivable cannot leave a batch behind.
        $this->dryRun($command, $plan);

        $first = array_values(array_filter($plan['mandates']))[0] ?? null;
        $costs = Calc::add($plan['interest'], $plan['commission']);

        $batch = DB::transaction(function () use ($command, $plan, $first, $costs): CollectionRemittanceBatch {
            $number = $this->nextNumber();

            $batch = CollectionRemittanceBatch::query()->create([
                'tenant_id' => (string) $plan['tenant']->id,
                'company_id' => (string) $plan['tenant']->id,
                'company_bank_account_id' => $plan['bank']->id,
                'bank_credit_line_id' => $plan['line']?->id,
                'batch_number' => $number,
                'remittance_date' => $command->remittanceDate,
                'execution_date' => $command->executionDate,
                'batch_type' => $command->batchType->value,
                'accounting_mode' => $plan['mode']->value,
                'status' => BatchStatus::VALIDATED->value,
                'currency' => $plan['currency'],
                'total_amount' => $plan['total'],
                'advance_percentage' => $plan['advance_percentage'],
                'advance_amount' => $plan['advance_total'],
                'credit_line_limit_used' => $plan['advance_total'],
                'accrued_interest_estimate' => $plan['interest'],
                'commission_amount' => $plan['commission'],
                'grace_days' => $command->graceDays,
                'creditor_identifier' => $first?->creditor_identifier,
                'sia_code' => $command->siaCode,
                'factor_name' => $command->factorName,
                'factor_iban' => $command->factorIban,
                'pain008_version' => $command->pain008Version,
                'created_by' => $command->userId,
            ]);

            $remainingFees = $plan['mode'] === AccountingMode::PRO_SOLUTO ? $costs : '0.00';
            $count = count($plan['lines']);

            foreach ($plan['lines'] as $index => $line) {
                $mandate = $plan['mandates'][$index];
                $isLast = $index === $count - 1;
                $fee = '0.00';

                if ($plan['mode'] === AccountingMode::PRO_SOLUTO) {
                    $fee = $isLast ? $remainingFees : Calc::halfUp(bcdiv(bcmul($line->amount, $costs, 8), $plan['total'], 8));
                    $remainingFees = Calc::sub($remainingFees, $fee);
                }

                CollectionRemittanceItem::query()->create([
                    'tenant_id' => (string) $plan['tenant']->id,
                    'company_id' => (string) $plan['tenant']->id,
                    'batch_id' => $batch->id,
                    'installment_id' => $plan['installments'][$index]->id,
                    'customer_id' => $plan['installments'][$index]->invoice->contact_id,
                    'mandate_id' => $mandate?->id,
                    'amount' => $line->amount,
                    'advance_amount' => $plan['advances'][$index],
                    'fee_amount' => $fee,
                    'refund_window_ends_at' => $plan['refund_ends'][$index],
                    'due_date' => $line->dueDate,
                    'mandate_reference' => $line->mandateReference,
                    'sequence_type' => $line->sequenceType?->value,
                    'debtor_iban' => $line->debtorIban !== '' ? $line->debtorIban : null,
                    'debtor_abi' => $line->debtorAbi,
                    'debtor_cab' => $line->debtorCab,
                    'qrr_reference' => $line->qrrReference,
                    'end_to_end_id' => $line->endToEndId,
                    'status' => ItemStatus::PENDING->value,
                    'created_by' => $command->userId,
                ]);

                if ($mandate !== null) {
                    // First collection of a mandate in the batch moves the sequence; the next ones were already built as RCUR.
                    $fresh = $mandate->fresh();
                    $mandate = $fresh ?? $mandate;
                    $mandate->sequence_type = $line->sequenceType?->afterCollection() ?? $mandate->sequence_type;
                    $mandate->last_collection_date = $command->executionDate;

                    if ($line->sequenceType?->closesMandate() === true) {
                        $mandate->status = MandateStatus::EXPIRED;
                    }

                    $mandate->save();
                }
            }

            if ($plan['line'] !== null) {
                $this->creditLines->reserve((string) $plan['line']->id, $plan['advance_total']);
            }

            $entry = $this->poster->postPresentation($batch->refresh(), $costs, $command->userId);
            $batch->presentation_journal_entry_id = (string) $entry->id;
            $batch->save();

            return $batch->refresh();
        });

        $this->files->generate($batch, $plan['bank'], $plan['tenant']);

        return $batch->refresh();
    }

    /**
     * Generates the file of a batch again (same lines, same references), for a batch whose file failed or was lost.
     */
    public function regenerate(string $batchId): CollectionRemittanceBatch
    {
        $batch = CollectionRemittanceBatch::query()->find($batchId) ?? throw CollectionException::because('batch_not_found', [], 404);
        $tenant = $this->tenantContext->getTenant() ?? throw CollectionException::because('tenant_missing', [], 400);
        $this->files->generate($batch, $batch->bankAccount()->firstOrFail(), $tenant);

        return $batch->refresh();
    }

    private function nextNumber(): int
    {
        return ((int) CollectionRemittanceBatch::query()->withTrashed()->max('batch_number')) + 1;
    }

    /**
     * Runs the generators on the plan with a provisional batch number: any structural problem of the data shows up here.
     *
     * @param  array<string, mixed>  $plan
     */
    private function dryRun(GenerateCollectionRemittanceFileCommand $command, array $plan): void
    {
        $provisional = new CollectionRemittanceBatch([
            'batch_type' => $command->batchType,
            'accounting_mode' => $plan['mode'],
            'batch_number' => $this->nextNumber(),
            'remittance_date' => $command->remittanceDate,
            'execution_date' => $command->executionDate,
            'currency' => $plan['currency'],
            'advance_percentage' => $plan['advance_percentage'],
            'advance_amount' => $plan['advance_total'],
            'creditor_identifier' => (array_values(array_filter($plan['mandates']))[0] ?? null)?->creditor_identifier,
            'sia_code' => $command->siaCode,
            'factor_name' => $command->factorName,
            'factor_iban' => $command->factorIban,
            'pain008_version' => $command->pain008Version,
        ]);
        $strategy = $this->resolver->resolve((string) $plan['tenant']->country, $command->batchType);
        $strategy->generate($this->files->context($provisional, $plan['bank'], $plan['tenant']), $plan['lines']);
    }
}
